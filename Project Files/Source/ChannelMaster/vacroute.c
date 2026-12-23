// MW0LGE(ai) Independent VAC routes. UI configuration is serialized by Thetis.
// The routed path replaces the old two-input AAMIX ring and worker. The device
// consumes all already available blocks at the start of its callback. No prefill,
// extra output period, source barrier, allocation or resampling on the DSP threads.
#include "cmcomm.h"
#include "vacroute.h"

extern IVAC pvac[MAX_EXT_VACS];
extern int StartAudioIVAC(int id);
extern void StopAudioIVAC(int id);

typedef struct _vac_path
{
	void* match;
	int rate;
	int size;
	double* blocks;
	unsigned int mask;
	volatile LONG written, consumed, dropped, ready;
	vac_clock clock; // MW0LGE(ai) Pause reads on a stalled producer.
} vac_path;

typedef struct _vac_routes
{
	SRWLOCK control, lock, input_lock; // MW0LGE(ai) Only the short publication lock is used by audio.
	vac_path out[VAC_SOURCES], in;
	int group[VAC_SOURCES]; // matching clock and gate, one rate conversion
	int gate[VAC_SOURCES]; // 1 RX, 2 TX, 3 both
	double left[VAC_SOURCES], right[VAC_SOURCES];
	double* scratch;
	double* discard;
	double tuning[2][8];
	volatile LONG missed_reads, missed_writes; // MW0LGE(ai) Survive live path replacement.
} vac_routes;

static vac_routes routes[MAX_EXT_VACS];
volatile LONG vac_sources[VAC_SOURCES];
volatile LONG vac_inputs, vac_matrix, vac_bypass;
volatile LONG vac_tx = -1; // -1 = normal split logic, -2 = radio mic
static volatile LONG transmitting, rx2;


PORT void SetVacState(int tx, int second)
{
	transmitting = tx;
	rx2 = second;
}

PORT void SetVacTX(int id)
{
	if (id >= -2 && id < MAX_EXT_VACS) InterlockedExchange(&vac_tx, id);
}

static int source_rate(int source)
{
	switch (source)
	{
	case VAC_MON:
	case VAC_CW: return pcm->xmtr[0].ch_outrate;
	case VAC_MIC:
	case VAC_TX: return pcm->xcm_inrate[inid(1, 0)];
	case VAC_SPEAKERS: return pcm->audio_outrate;
	case VAC_IQ1:
	case VAC_IQ2: return pcm->xcm_inrate[source - VAC_IQ1];
	default: return pcm->rcvr[source == VAC_RX2].ch_outrate;
	}
}

static void release_path(vac_path* path)
{
	if (path->match) destroy_rmatchV(path->match);
	_aligned_free(path->blocks);
	memset(path, 0, sizeof(*path));
}

static void tune_match(void* match, double* settings)
{
	if (settings[0] > 0 && settings[0] != 4.0e-6) setRMatchFeedbackGain(match, settings[0]);
	// MW0LGE(ai) An explicit legacy clock can have zero slew or alpha. An empty array uses WDSP defaults.
	if ((settings[0] > 0 || settings[1] > 0) && settings[1] != 0.003) setRMatchSlewTime1(match, settings[1]);
	if (settings[2] > 0 && settings[2] != 4096) setRMatchPropRingMin(match, (int)settings[2]);
	if (settings[3] > 0 && settings[3] != 16384) setRMatchPropRingMax(match, (int)settings[3]);
	if (settings[4] > 0 && settings[4] != 4096) setRMatchFFRingMin(match, (int)settings[4]);
	if (settings[5] > 0 && settings[5] != 262144) setRMatchFFRingMax(match, (int)settings[5]);
	if ((settings[0] > 0 || settings[6] > 0) && settings[6] != 0.01) setRMatchFFAlpha(match, settings[6]);
	if (settings[7] > 0) forceRMatchVar(match, 1, settings[7]);
}

// MW0LGE(ai) Allocate and tune the replacement while the previous path is still usable.
static void prepare_path(IVAC a, vac_path* path, int input, int rate, double latency, double* tuning)
{
	path->rate = rate;
	path->size = getbuffsize(rate);
	if (input)
		path->match = create_rmatchV(a->vac_size, path->size, a->vac_rate, rate, (int)(2 * rate * latency), 1.0);
	else
	{
		// Capacity for a device callback plus scheduling jitter. No minimum
		// fill level. Each source has one writer and each cable one reader.
		// MW0LGE(ai) Allow 32 DSP blocks (42.7 ms) for batched device callbacks. No prefill.
		unsigned int count = 32;
		double per_callback = (double)a->vac_size * rate / ((double)a->vac_rate * path->size);
		while (count < 2 * per_callback + 2) count <<= 1;
		path->mask = count - 1;
		path->blocks = malloc0((int)(count * path->size * sizeof(complex)));
		path->match = create_rmatchV(path->size, a->vac_size, rate, a->vac_rate, (int)(2 * a->vac_rate * latency), a->initial_OUTvar);
	}
	path->clock.window = tuning[4] > 0 ? (int)tuning[4] : 4096;
	tune_match(path->match, tuning);
}

static void swap_path(vac_path* live, vac_path* prepared)
{
	vac_path old = *live;
	*live = *prepared;
	*prepared = old;
}

void vac_refresh(void)
{
	LONG active = vac_matrix | vac_inputs;
	for (int id = 0; active; ++id, active >>= 1)
	{
		if (!(active & 1)) continue;
		vac_routes* r = routes + id;
		AcquireSRWLockExclusive(&r->control);
		for (int j = -1; j < VAC_SOURCES; ++j)
		{
			vac_path* live = j < 0 ? &r->in : &r->out[j];
			if (!live->match) continue;
			int rate = source_rate(j < 0 ? VAC_TX : j);
			if (live->rate == rate) continue;
			IVAC a = pvac[id];
			vac_path prepared = { 0 };
			prepare_path(a, &prepared, j < 0, rate, j < 0 ? a->in_latency : a->out_latency, r->tuning[j < 0]);
			SRWLOCK* lock = j < 0 ? &r->input_lock : &r->lock;
			AcquireSRWLockExclusive(lock);
			swap_path(live, &prepared);
			ReleaseSRWLockExclusive(lock);
			release_path(&prepared);
		}
		ReleaseSRWLockExclusive(&r->control);
	}
}

// MW0LGE(ai) Sources produced together can share one clock with independent capture gates.
static void add_source(vac_routes* r, int j, int size, double gain, double* samples, double* output)
{
	double l = gain * r->left[j], h = gain * r->right[j];
	for (int k = 0; k < 2 * size; k += 2)
	{
		double x = samples[k], y = samples[k+1];
		switch (r->gate[j] >> 8)
		{
		case 1: x = y = 0.5 * (x + y); break;
		case 2: y = x; break;
		case 3: x = y; break;
		case 4: x = samples[k+1]; y = samples[k]; break;
		}
		output[k] += x * l;
		output[k+1] += y * h;
	}
}

static void send_block(int source, int size, double* data, double* paired)
{
	unsigned long id;
	unsigned long mask = vac_sources[source];
	while (_BitScanForward(&id, mask))
	{
		mask &= mask - 1;
		vac_routes* r = routes + id;
		if (!TryAcquireSRWLockShared(&r->lock))
		{
			InterlockedIncrement(&r->missed_writes);
			continue;
		}
		vac_path* path = &r->out[source];
		if (path->match && path->size == size && pvac[id]->run)
		{
			int state = transmitting ? 2 : 1;
			int pass = (r->gate[source] & state) && (rx2 || (source != VAC_RX2 && source != VAC_IQ2));
			unsigned int written = path->written;
			if (written - (unsigned int)path->consumed <= path->mask)
			{
				double* target = path->blocks + (written & path->mask) * 2 * size;
				int other = r->group[source];
				if (other > source)
				{
					memset(target, 0, size * sizeof(complex));
					if (pass && data) add_source(r, source, size, 1.0, data, target);
					if ((r->gate[other] & state) && paired) add_source(r, other, size, 1.0, paired, target);
				}
				else if (pass && data) memcpy(target, data, size * sizeof(complex));
				else memset(target, 0, size * sizeof(complex));
				InterlockedIncrement(&path->written);
			}
			else InterlockedIncrement(&path->dropped);
		}
		ReleaseSRWLockShared(&r->lock);
	}
}

void vac_feed(int source, int size, double* data)
{
	send_block(source, size, data, NULL);
}

void vac_pair(int first, int second, int size, double* a, double* b)
{
	if (vac_sources[first]) send_block(first, size, a, b);
	if (vac_sources[second]) send_block(second, size, b, NULL);
}

void vac_callback(int id, double* input, double* output, int size)
{
	vac_routes* r = routes + id;
	IVAC a = pvac[id];
	if (output) memset(output, 0, size * sizeof(complex));
	// MW0LGE(ai) Replacing an IQ matcher must never interrupt a duplex TX input.
	if (input && TryAcquireSRWLockShared(&r->input_lock))
	{
		if (r->in.match)
		{
			if (a->inParam.channelCount == 1)
			{
				for (int j = 0; j < size; ++j)
					r->scratch[2*j] = r->scratch[2*j+1] = input[j];
				input = r->scratch;
			}
			vac_write(&r->in.clock, r->in.match, input);
			if (!r->in.ready) InterlockedExchange(&r->in.ready, 1);
		}
		ReleaseSRWLockShared(&r->input_lock);
	}
	else if (input) InterlockedIncrement(&r->missed_writes);
	if (output && TryAcquireSRWLockShared(&r->lock))
	{
		for (int j = 0; j < VAC_SOURCES; ++j)
		{
			vac_path* path = r->out + j;
			if (!path->match) continue;
			unsigned int end = path->written;
			unsigned int pos = path->consumed;
			// No prefill or source barrier. Do not consume the initial ring before the first block.
			if (!path->ready && pos == end) continue;
			path->ready = 1;
			if (pos != end) path->clock.written_at = path->clock.reads;
			while (pos != end)
			{
				xrmatchIN(path->match, path->blocks + (pos & path->mask) * 2 * path->size);
				++pos;
				InterlockedIncrement(&path->consumed);
			}
			// MW0LGE(ai) Leave silence in this source only. Resume on its next write.
			if (!vac_readable(&path->clock))
			{
				InterlockedIncrement(&r->missed_reads);
				continue;
			}
			xrmatchOUT(path->match, r->scratch);
			// The block was gated when captured. A new PTT edge must not truncate its tail.
			if (!rx2 && (j == VAC_RX2 || j == VAC_IQ2)) continue;
			double gain = j >= VAC_IQ1 ? 1.0 : a->vac_rx_scale;
			if (r->group[j] > j)
			{
				for (int k = 0; k < 2 * size; ++k) output[k] += gain * r->scratch[k];
			}
			else add_source(r, j, size, gain, r->scratch, output);
		}
		ReleaseSRWLockShared(&r->lock);
	}
	else if (output) InterlockedIncrement(&r->missed_reads);
}

void vac_input(int selected, int size, double* data)
{
	unsigned long id, mask = vac_inputs;
	while (_BitScanForward(&id, mask))
	{
		mask &= mask - 1;
		vac_routes* r = routes + id;
		if (!TryAcquireSRWLockShared(&r->input_lock))
		{
			InterlockedIncrement(&r->missed_reads);
			if (selected == (int)id) memset(data, 0, size * sizeof(complex));
			continue;
		}
		if (r->in.ready && r->in.match && r->in.size == size && pvac[id]->run)
		{
			IVAC a = pvac[id];
			if (!vac_readable(&r->in.clock))
			{
				InterlockedIncrement(&r->missed_reads);
				if (selected == (int)id) memset(data, 0, size * sizeof(complex));
			}
			else if (selected == (int)id)
			{
				xrmatchOUT(r->in.match, data);
				if (a->vac_combine_input) combinebuff(size, data, data);
				scalebuff(size, data, a->vac_preamp * (a->vac_combine_input ? 0.5 : 1.0), data);
			}
			else xrmatchOUT(r->in.match, r->discard);
		}
		ReleaseSRWLockShared(&r->input_lock);
	}
}

void vac_detach(int id)
{
	vac_routes* r = routes + id;
	AcquireSRWLockExclusive(&r->control);
	InterlockedBitTestAndReset(&vac_inputs, id);
	InterlockedBitTestAndReset(&vac_matrix, id);
	for (int j = 0; j < VAC_SOURCES; ++j) InterlockedBitTestAndReset(&vac_sources[j], id);
	AcquireSRWLockExclusive(&r->lock);
	AcquireSRWLockExclusive(&r->input_lock);
	for (int j = 0; j < VAC_SOURCES; ++j) release_path(&r->out[j]);
	release_path(&r->in);
	_aligned_free(r->scratch);
	_aligned_free(r->discard);
	r->scratch = r->discard = NULL;
	if (id >= 2)
	{
		free(pvac[id]);
		pvac[id] = NULL;
	}
	ReleaseSRWLockExclusive(&r->input_lock);
	ReleaseSRWLockExclusive(&r->lock);
	ReleaseSRWLockExclusive(&r->control);
}

PORT void CloseVacRoute(int id)
{
	if (id < 0 || id >= MAX_EXT_VACS) return;
	if (id >= 2 && pvac[id]) StopAudioIVAC(id);
	else vac_detach(id);
}

void vac_shutdown(void)
{
	for (int i = 2; i < MAX_EXT_VACS; ++i) if (pvac[i]) CloseVacRoute(i);
	vac_tx = -1;
	vac_bypass = 0;
}

// MW0LGE(ai) Mirror live legacy clock controls onto the selected audio sources.
void vac_adjust(int id, int setting, double value)
{
	if (!(vac_matrix & (1 << id))) return;
	vac_routes* r = routes + id;
	AcquireSRWLockExclusive(&r->control);
	r->tuning[0][setting] = value;
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		void* match = r->out[j].match;
		if (!match) continue;
		switch (setting)
		{
		case 0: setRMatchFeedbackGain(match, value); break;
		case 1: setRMatchSlewTime1(match, value); break;
		case 2: setRMatchPropRingMin(match, (int)value); break;
		case 3: setRMatchPropRingMax(match, (int)value); break;
		case 4:
			r->out[j].clock.window = (int)value;
			setRMatchFFRingMin(match, (int)value);
			break;
		case 5: setRMatchFFRingMax(match, (int)value); break;
		case 6: setRMatchFFAlpha(match, value); break;
		case 7: forceRMatchVar(match, value != 0.0, value == 0.0 ? 1.0 : value); break;
		}
	}
	ReleaseSRWLockExclusive(&r->control);
}

int vac_control_flag(int id, int* flag)
{
	if (!(vac_matrix & (1 << id))) return 0;
	vac_routes* r = routes + id;
	AcquireSRWLockShared(&r->lock);
	*flag = 0;
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		if (!r->out[j].match) continue;
		getControlFlag(r->out[j].match, flag);
		break;
	}
	ReleaseSRWLockShared(&r->lock);
	return 1;
}

// The original VAC page has one ratio and one fill gauge. Report the first
// selected source there and aggregate the errors. The matrix shows each source.
int vac_diagnostics(int id, int* under, int* over, double* var, int* ring, int* fill, int reset)
{
	if (!(vac_matrix & (1 << id))) return 0;
	vac_routes* r = routes + id;
	int found = 0;
	AcquireSRWLockShared(&r->lock);
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		void* match = r->out[j].match;
		if (!match) continue;
		if (reset) resetRMatchDiags(match);
		else if (!found) getRMatchDiags(match, under, over, var, ring, fill);
		else
		{
			int u, o, capacity, used;
			double ratio;
			getRMatchDiags(match, &u, &o, &ratio, &capacity, &used);
			*under += u;
			*over += o;
		}
		if (reset) InterlockedExchange(&r->out[j].dropped, 0);
		else *over += r->out[j].dropped;
		found = 1;
	}
	ReleaseSRWLockShared(&r->lock);
	return found;
}

// MW0LGE(ai) Report a shared queue only once when the caller requests its partner.
PORT int VacRouteStatsGroup(int id, int source, int* under, int* over, double* var, int* ring, int* fill, int* drops, int* partner, int reset)
{
	if (partner) *partner = -1;
	if (drops) *drops = 0;
	if (id < 0 || id >= MAX_EXT_VACS || source < -2 || source >= VAC_SOURCES) return 0;
	vac_routes* r = routes + id;
	// MW0LGE(ai) Routing misses are separate from driver and clock matcher counters.
	if (source == -2)
	{
		if (!((vac_inputs | vac_matrix) & (1 << id))) return 0;
		if (reset)
		{
			InterlockedExchange(&r->missed_reads, 0);
			InterlockedExchange(&r->missed_writes, 0);
		}
		*under = r->missed_reads;
		*over = r->missed_writes;
		*var = 0;
		*ring = *fill = 0;
		return 1;
	}
	SRWLOCK* lock = source < 0 ? &r->input_lock : &r->lock;
	AcquireSRWLockShared(lock);
	if (source >= 0)
	{
		int other = r->group[source];
		int shared = partner && other != source && (r->gate[other] & 3);
		if (!(r->gate[source] & 3) || (shared && other < source))
		{
			ReleaseSRWLockShared(lock);
			return 0;
		}
		if (shared) *partner = other;
		if (other < source) source = other;
	}
	void* match = source == -1 ? r->in.match : r->out[source].match;
	if (match)
	{
		if (reset) resetRMatchDiags(match);
		getRMatchDiags(match, under, over, var, ring, fill);
		if (source >= 0)
		{
			if (reset) InterlockedExchange(&r->out[source].dropped, 0);
			else if (drops) *drops = r->out[source].dropped;
			else *over += r->out[source].dropped;
		}
	}
	ReleaseSRWLockShared(lock);
	return match != NULL;
}

// MW0LGE(ai) Existing callers can still query either source independently.
PORT int VacRouteStatsEx(int id, int source, int* under, int* over, double* var, int* ring, int* fill, int* drops, int reset)
{
	return VacRouteStatsGroup(id, source, under, over, var, ring, fill, drops, NULL, reset);
}

// MW0LGE(ai) Preserve the original export and its combined overflow count for older clients.
PORT int VacRouteStats(int id, int source, int* under, int* over, double* var, int* ring, int* fill, int reset)
{
	return VacRouteStatsEx(id, source, under, over, var, ring, fill, NULL, reset);
}

// MW0LGE(ai) Reuse running matchers and pending audio for gain, pan, channel and gate changes.
// All producer flags and matching buffers are published together under the short lock.
static void configure(int id, int opening, int input, int output, int flags, double* settings, int* gate, double* gains)
{
	vac_routes* r = routes + id;
	AcquireSRWLockExclusive(&r->control);
	IVAC a = pvac[id];
	int group[VAC_SOURCES], replace[VAC_SOURCES] = { 0 };
	vac_path prepared[VAC_SOURCES] = { 0 }, next_input = { 0 };
	double (*tuning)[8] = (double (*)[8])(settings + 6);
	if (id < 2 && !opening) tuning = r->tuning;
	double in_latency = id < 2 ? a->in_latency : settings[0];
	double out_latency = id < 2 ? a->out_latency : settings[1];
	int new_input = input && (opening || a->in_latency != in_latency ||
		memcmp(tuning[1], r->tuning[1], sizeof(r->tuning[1])));
	int new_output = opening || a->out_latency != out_latency ||
		memcmp(tuning[0], r->tuning[0], sizeof(r->tuning[0]));
	if (opening)
	{
		InterlockedExchange(&r->missed_reads, 0);
		InterlockedExchange(&r->missed_writes, 0);
		r->scratch = malloc0(a->vac_size * sizeof(complex));
		if (input) r->discard = malloc0(getbuffsize(pcm->cmMAXInRate) * sizeof(complex));
		if (id < 2 && a->OUTforce) tuning[0][7] = a->OUTfvar;
	}
	if (new_input) prepare_path(a, &next_input, 1, source_rate(VAC_TX), in_latency, tuning[1]);
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		group[j] = j;
		// MW0LGE(ai) Always keep a pair on the same clock, even with just its second source enabled.
#ifndef VAC_TEST_UNPAIRED
		int first = j == VAC_SUB ? VAC_MAIN : j == VAC_CW ? VAC_MON : j == VAC_TX ? VAC_MIC : -1;
		if (first >= 0 && ((gate[first] | gate[j]) & 3))
		{
			group[first] = j;
			group[j] = first;
		}
#endif
	}
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		int use = output && group[j] >= j && ((gate[j] | gate[group[j]]) & 3);
		replace[j] = use ? (new_output || !r->out[j].match || r->group[j] != group[j]) : r->out[j].match != NULL;
		if (use && replace[j]) prepare_path(a, &prepared[j], 0, source_rate(j), out_latency, tuning[0]);
	}

	if (input && (new_input || a->vac_preamp != settings[4] || a->vac_combine_input != (flags & 4)))
	{
		AcquireSRWLockExclusive(&r->input_lock);
		a->in_latency = in_latency;
		a->vac_preamp = settings[4];
		a->vac_combine_input = flags & 4;
		if (new_input) swap_path(&r->in, &next_input);
		InterlockedBitTestAndSet(&vac_inputs, id);
		ReleaseSRWLockExclusive(&r->input_lock);
	}
	if (tuning != r->tuning) memcpy(r->tuning, tuning, sizeof(r->tuning));
	AcquireSRWLockExclusive(&r->lock);
	if (id >= 2)
	{
		a->out_latency = out_latency;
		a->vac_rx_scale = settings[5];
	}
	for (int j = 0; j < VAC_SOURCES; ++j)
	{
		if (replace[j]) swap_path(&r->out[j], &prepared[j]);
		r->gate[j] = output ? gate[j] : 0;
		r->group[j] = group[j];
		r->left[j] = gains[2*j];
		r->right[j] = gains[2*j+1];
		if (r->out[j].match) InterlockedBitTestAndSet(&vac_sources[j], id);
		else InterlockedBitTestAndReset(&vac_sources[j], id);
	}
	if (output) InterlockedBitTestAndSet(&vac_matrix, id);
	ReleaseSRWLockExclusive(&r->lock);
	for (int j = 0; j < VAC_SOURCES; ++j) if (replace[j]) release_path(&prepared[j]);
	if (new_input) release_path(&next_input);
	ReleaseSRWLockExclusive(&r->control);
}

static int valid_sources(int* gate)
{
	if (!gate[VAC_IQ1] && !gate[VAC_IQ2]) return 1;
	if (gate[VAC_IQ1] && gate[VAC_IQ2]) return 0;
	for (int j = 0; j < VAC_IQ1; ++j) if (gate[j]) return 0;
	return 1;
}

PORT int UpdateVacRoute(int id, int flags, double* settings, int* gate, double* gains)
{
	if (id < 0 || id >= MAX_EXT_VACS || !settings || !gate || !gains || !valid_sources(gate)) return -1;
	if (!((vac_inputs | vac_matrix) & (1 << id))) return -1;
	configure(id, 0, vac_inputs & (1 << id), vac_matrix & (1 << id), flags, settings, gate, gains);
	return 1;
}

// All device indices are relative to the selected host API. -1 disables that direction.
// VAC1/2 retain their own devices, clock parameters, IQ mode and transmitter input.
PORT int OpenVacRoute(int id, int host, int input, int output, int rate, int size,
	int flags, double* settings, int* gate, double* gains)
{
	if (id < 0 || id >= MAX_EXT_VACS || !settings || !gate || !gains ||
		(input < 0 && output < 0) || rate < 6000 || rate > 1536000 ||
		size < 8 || size > 65536 || (id >= 2 && pvac[id])) return -1;
	if (output >= 0 && !valid_sources(gate)) return -1;
	if (id < 2)
	{
		if (!pvac[id] || pvac[id]->run || pvac[id]->iq_type) return -1;
		vac_detach(id);
	}
	else
	{
		IVAC a = calloc(1, sizeof(ivac));
		if (!a) return -1;
		a->host_api_index = host;
		a->input_dev_index = input;
		a->output_dev_index = output;
		a->exclusive_in = flags & 1;
		a->exclusive_out = flags & 2;
		a->vac_combine_input = flags & 4;
		a->vac_rate = rate;
		a->vac_size = size;
		a->in_latency = settings[0];
		a->out_latency = settings[1];
		a->pa_in_latency = settings[2];
		a->pa_out_latency = settings[3];
		a->vac_preamp = settings[4];
		a->vac_rx_scale = settings[5];
		a->initial_OUTvar = 1.0;
		pvac[id] = a;
	}
	configure(id, 1, id >= 2 && input >= 0, output >= 0, flags, settings, gate, gains);
	if (id < 2) return 1;
	int result = StartAudioIVAC(id);
	if (result == 1) pvac[id]->run = 1;
	else vac_detach(id);
	return result;
}
