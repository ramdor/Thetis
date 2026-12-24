/*  ivac.c

This file is part of a program that implements a Software-Defined Radio.

Copyright (C) 2015-2025 Warren Pratt, NR0V
Copyright (C) 2015-2016 Doug Wigley, W5WC

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

The author can be reached by email at

warren@wpratt.com

*/

#include "cmcomm.h"
#include "vacroute.h" // MW0LGE(ai)
#include "pa_win_wasapi.h"

__declspec (align (16))			IVAC pvac[MAX_EXT_VACS];
PORT void StopAudioIVAC(int id);

void create_resamps(IVAC a)
{
	// MW0LGE(ai) Match the default feed-forward minimum in create_rmatchV.
	memset(&a->in_clock, 0, sizeof(vac_clock));
	memset(&a->out_clock, 0, sizeof(vac_clock));
	a->in_clock.window = a->out_clock.window = 4096;
	a->INringsize = (int)(2 * a->mic_rate * a->in_latency);		// FROM VAC to mic
	a->OUTringsize = (int)(2 * a->vac_rate * a->out_latency);	// TO VAC from rx audio

	a->rmatchIN  = create_rmatchV (a->vac_size, a->mic_size, a->vac_rate, a->mic_rate, a->INringsize, a->initial_INvar);			// data FROM VAC TO TX MIC INPUT
	forceRMatchVar (a->rmatchIN, a->INforce, a->INfvar);
	if (!a->iq_type)
		a->rmatchOUT = create_rmatchV (a->audio_size, a->vac_size, a->audio_rate, a->vac_rate, a->OUTringsize, a->initial_OUTvar);	// data FROM RADIO TO VAC
	else
		a->rmatchOUT = create_rmatchV (a->iq_size, a->vac_size, a->iq_rate, a->vac_rate, a->OUTringsize, a->initial_OUTvar);		// RX I-Q data going to VAC
	forceRMatchVar (a->rmatchOUT, a->OUTforce, a->OUTfvar);
	a->bitbucket = (double *) malloc0 (getbuffsize (pcm->cmMAXInRate) * sizeof (complex));

}

PORT void create_ivac(
	int id,
	int run,
	int iq_type,				// 1 if using raw IQ samples, 0 for audio
	int stereo,					// 1 for stereo, 0 otherwise
	int iq_rate,				// sample rate of RX I-Q data
	int mic_rate,				// sample rate of data from VAC to TX MIC input
	int audio_rate,				// sample rate of data from RCVR Audio data to VAC
	int txmon_rate,				// sample rate of data from TX Monitor to VAC
	int vac_rate,				// VAC sample rate
	int mic_size,				// buffer size for data from VAC to TX MIC input
	int iq_size,				// buffer size for RCVR IQ data to VAC
	int audio_size,				// buffer size for RCVR Audio data to VAC
	int txmon_size,				// buffer size for TX Monitor data to VAC
	int vac_size				// VAC buffer size
	)
{
	IVAC a = (IVAC)calloc(1, sizeof(ivac));
	if (!a) 
	{ 
		printf("mem failure in ivac \n");
		exit(EXIT_FAILURE);
	}
	a->run = run;
	a->vac_rx_scale = 1.0; // MW0LGE(ai) Same starting level as the legacy mixer.
	a->iq_type = iq_type;
	a->stereo = stereo;
	a->iq_rate = iq_rate;
	a->mic_rate = mic_rate;
	a->audio_rate = audio_rate;
	a->txmon_rate = txmon_rate;
	a->vac_rate = vac_rate;
	a->mic_size = mic_size;
	a->iq_size = iq_size;
	a->audio_size = audio_size;
	a->txmon_size = txmon_size;
	a->vac_size = vac_size;
	a->INforce = 0;
	a->INfvar = 1.0;
	a->OUTforce = 0;
	a->OUTfvar = 1.0;
	a->initial_INvar = 1.0;
	a->initial_OUTvar = 1.0;
	a->swapIQout = 0;
	a->exclusive_in = 0;
	a->exclusive_out = 0;
	a->mono_in_to_stereo_buffer = NULL;
	a->mono_in_to_stereo_capacity = 0;
	InitializeCriticalSectionAndSpinCount(&a->cs_ivac, 2500);
	create_resamps(a);
	{
		int inrate[2] = { a->audio_rate, a->txmon_rate };
		a->mixer = create_aamix(-1, id, a->audio_size, a->audio_size, 2, 3, 3, 1.0, 4096, inrate, a->audio_rate, xvac_out, 0.0, 0.0, 0.0, 0.0);
	}
	pvac[id] = a;
}

void destroy_resamps(IVAC a)
{
	_aligned_free (a->bitbucket);
	destroy_rmatchV (a->rmatchOUT);
	destroy_rmatchV (a->rmatchIN);
}

// MW0LGE(ai) A mixer or DSP write can still be in flight after the driver closes.
static void rebuild_resamps(IVAC a)
{
	AcquireSRWLockExclusive(&a->resamps);
	destroy_resamps(a);
	create_resamps(a);
	ReleaseSRWLockExclusive(&a->resamps);
}

PORT void destroy_ivac(int id)
{
	IVAC a = pvac[id];
	StopAudioIVAC(id); // MW0LGE(ai)
	destroy_aamix(a->mixer, 0);
	destroy_resamps(a);
	_aligned_free(a->mono_in_to_stereo_buffer); // MW0LGE(ai) Owned by the stream, independent of rate changes.
	pvac[id] = NULL;
	DeleteCriticalSection(&a->cs_ivac);
	free (a);
}

// MW0LGE(ai) A failed or disconnected automatic VAC must not pass the local microphone.
PORT void SetVacRequested(int id, int enabled)
{
	if (id >= 0 && id < 2 && pvac[id]) InterlockedExchange(&pvac[id]->requested, enabled);
}

PORT void xvacIN(int id, double* in_tx, int bypass)
{
	// used for MIC data to TX
	IVAC a = pvac[id];
	if (!a->run || !TryAcquireSRWLockShared(&a->resamps)) // MW0LGE(ai)
	{
		if ((a->run || a->requested) && !bypass && !a->vac_bypass)
			memset(in_tx, 0, a->mic_size * sizeof(complex));
		return;
	}
	if (!a->run || !vac_readable(&a->in_clock)) // MW0LGE(ai) A paused driver must not poison the TX clock.
	{
		ReleaseSRWLockShared(&a->resamps);
		if (!a->vac_bypass && !bypass) memset(in_tx, 0, a->mic_size * sizeof(complex));
		return;
	}
	if (!a->vac_bypass && !bypass)
	{
		xrmatchOUT (a->rmatchIN, in_tx);
		if (a->vac_combine_input)
		{
			combinebuff(a->mic_size, in_tx, in_tx);// , 3); //[2.10.3.6]MW0LGE new 17.11.0 version of VS started complaining about this 3, has been there 8 months
			scalebuff(a->mic_size, in_tx, 0.5, in_tx); //[2.10.3.16]MW0LGE scaled by 0.5 to counteract possible +6dB shift, this is a mono downshift
		}
		scalebuff(a->mic_size, in_tx, a->vac_preamp, in_tx);
	}
	else
		xrmatchOUT (a->rmatchIN, a->bitbucket);
	ReleaseSRWLockShared(&a->resamps);
}

PORT void xvacOUT(int id, int stream, double* data)
{
	IVAC a = pvac[id];
	// receiver input data (iq_type) -> stream = 0
	// receiver output data (audio)  -> stream = 1
	// transmitter output data (mon) -> stream = 2
	if (a->run && !(vac_matrix & (1 << id))) // MW0LGE(ai)
	{
		if (!a->iq_type)
		{	// call mixer to synchronize the two streams
			if (stream == 1)
				xMixAudio(a->mixer, -1, 0, data);
			else if (stream == 2)
				xMixAudio(a->mixer, -1, 1, data);
		}
		else if (stream == 0 && TryAcquireSRWLockShared(&a->resamps)) // MW0LGE(ai)
		{
			if (a->run && a->iq_type) vac_write(&a->out_clock, a->rmatchOUT, data);
			ReleaseSRWLockShared(&a->resamps);
		}
	}
}

void xvac_out(int id, int nsamples, double* buff)
{	// called by the mixer with a buffer of output data
	IVAC a = pvac[id];
	if (a && a->run && TryAcquireSRWLockShared(&a->resamps)) // MW0LGE(ai)
	{
		if (a->run && !a->iq_type && nsamples == a->audio_size)
			vac_write(&a->out_clock, a->rmatchOUT, buff);
		ReleaseSRWLockShared(&a->resamps);
	}
	// if (id == 0) WriteAudio (120.0, 48000, a->audio_size, buff, 3);
}

//int CallbackIVAC(const void *input,
//	void *output,
//	unsigned long frameCount,
//	const PaStreamCallbackTimeInfo* timeInfo,
//	PaStreamCallbackFlags statusFlags,
//	void *userData)
//{
//	int id = (int)(intptr_t)userData;		// use 'userData' to pass in the id of this VAC
//	IVAC a = pvac[id];
//	double* out_ptr = (double*)output;
//	double* in_ptr = (double*)input;
//	(void)timeInfo;
//	(void)statusFlags;
//
//	if (!a->run) return 0;
//	xrmatchIN (a->rmatchIN, in_ptr);	// MIC data from VAC
//	xrmatchOUT(a->rmatchOUT, out_ptr);	// audio or I-Q data to VAC
//	// if (id == 0)  WriteAudio (120.0, 48000, a->vac_size, out_ptr, 3); //
//	if (a->iq_type && a->swapIQout)
//		for (int i = 0, j = 1; i < a->vac_size; i++, j+=2)
//			out_ptr[j] = -out_ptr[j];
//	return 0;
//}

int CallbackIVAC(const void* input,
	void* output,
	unsigned long frameCount,
	const PaStreamCallbackTimeInfo* timeInfo,
	PaStreamCallbackFlags statusFlags,
	void* userData)
{
	int id = (int)(intptr_t)userData;
	IVAC a = pvac[id];
	double* out_ptr = (double*)output;
	double* in_ptr = (double*)input;
	(void)timeInfo;
	// MW0LGE(ai) Measure gaps separately from time spent processing this callback.
	LARGE_INTEGER begin, end;
	QueryPerformanceCounter(&begin);
	if (a->previous_tick && a->timer_frequency)
	{
		double gap = (begin.QuadPart - a->previous_tick) * 1e6 / a->timer_frequency;
		LONG gap_us = (LONG)min(gap, 2147483647.0);
		if (gap_us > a->max_gap_us) InterlockedExchange(&a->max_gap_us, gap_us);
	}
	a->previous_tick = begin.QuadPart;
	// MW0LGE(ai) Record driver faults without allocating or logging on the audio thread.
	a->last_callback = GetTickCount();
	if (statusFlags & (paInputUnderflow | paOutputUnderflow)) InterlockedIncrement(&a->driver_under);
	if (statusFlags & (paInputOverflow | paOutputOverflow)) InterlockedIncrement(&a->driver_over);

	// MW0LGE(ai) Allocate conversion space before starting the stream.
	if (!a->run || frameCount != (unsigned long)a->vac_size)
	{
		if (output) memset(output, 0, frameCount * sizeof(complex));
		return paContinue;
	}
	if (id >= 2)
	{
		vac_callback(id, in_ptr, out_ptr, (int)frameCount);
		goto complete;
	}
	if (a->inParam.channelCount == 1)
	{
		unsigned long count = frameCount;
		size_t samples = (size_t)(count * 2u);
		double* tmp_in = a->mono_in_to_stereo_buffer;
		if (in_ptr)
		{
			size_t j = 0;			
			for (unsigned long i = 0; i < count; ++i)
			{
				double s = in_ptr[i];
				tmp_in[j++] = s;
				tmp_in[j++] = s;
			}
		}
		else
		{ 
			memset(tmp_in, 0, samples * sizeof(double));
		}

		in_ptr = tmp_in;
	}

	if (!TryAcquireSRWLockShared(&a->resamps)) // MW0LGE(ai) Never wait for a rebuild in PortAudio.
	{
		memset(out_ptr, 0, frameCount * sizeof(complex));
		goto complete;
	}
	vac_write(&a->in_clock, a->rmatchIN, in_ptr);
	if (vac_matrix & (1 << id)) vac_callback(id, NULL, out_ptr, (int)frameCount);
	else if (vac_readable(&a->out_clock)) xrmatchOUT(a->rmatchOUT, out_ptr);
	else memset(out_ptr, 0, frameCount * sizeof(complex));
	ReleaseSRWLockShared(&a->resamps);
	// if (id == 0)  WriteAudio (120.0, 48000, a->vac_size, out_ptr, 3); //
	if (a->iq_type && a->swapIQout)
	{
		unsigned long count = (unsigned long)a->vac_size; // assumes vac_size is always the same as frameCount
		for (unsigned long i = 0, j = 1; i < count; i++, j += 2)
			out_ptr[j] = -out_ptr[j];
	}
complete:
	QueryPerformanceCounter(&end);
	if ((end.QuadPart - begin.QuadPart) * a->vac_rate > (LONGLONG)frameCount * a->timer_frequency)
		InterlockedIncrement(&a->late_callbacks);
	return paContinue;
}

PORT int StartAudioIVAC(int id)
{
	IVAC a = pvac[id];
	if (a->Stream) return 1; // MW0LGE(ai) Do not orphan an open stream on a repeated start.
	int error = 0;
	int in_dev = a->input_dev_index < 0 ? -1 : Pa_HostApiDeviceIndexToDeviceIndex(a->host_api_index, a->input_dev_index);
	int out_dev = a->output_dev_index < 0 ? -1 : Pa_HostApiDeviceIndexToDeviceIndex(a->host_api_index, a->output_dev_index);

	int inChannelCount = 2;
	int outChannelCount = 2;

	const PaDeviceInfo* inDevInfo = NULL;
	if (in_dev >= 0)
	{
		inDevInfo = Pa_GetDeviceInfo(in_dev);
		if (inDevInfo != NULL) 
		{
			inChannelCount = inDevInfo->maxInputChannels;
			if (inChannelCount > 2) inChannelCount = 2;
		}
	}
	const PaDeviceInfo* outDevInfo = NULL;
	if (out_dev >= 0)
	{
		outDevInfo = Pa_GetDeviceInfo(out_dev);

		//[2.10.3.12]MW0LGE ignore handling of output channels for now, always use 2
		//if (outDevInfo != NULL)
		//{
		//	outChannelCount = outDevInfo->maxOutputChannels;
		//	if (outChannelCount > 2) outChannelCount = 2;
		//}
	}

	a->inParam.device = in_dev;
	a->inParam.channelCount = inChannelCount;
	a->inParam.suggestedLatency = a->pa_in_latency;
	a->inParam.sampleFormat = paFloat64;
	a->inParam.hostApiSpecificStreamInfo = NULL;
	
	a->outParam.device = out_dev;
	a->outParam.channelCount = outChannelCount;
	a->outParam.suggestedLatency = a->pa_out_latency;
	a->outParam.sampleFormat = paFloat64;
	a->outParam.hostApiSpecificStreamInfo = NULL;

	//attempt to get exlusive if wasapi devices
	PaWasapiStreamInfo wasapiInputInfo;
	PaWasapiStreamInfo wasapiOutputInfo;
	if (inDevInfo != NULL && a->exclusive_in)
	{
		const PaHostApiInfo* hostApiInfo = Pa_GetHostApiInfo(inDevInfo->hostApi);
		if (hostApiInfo != NULL && hostApiInfo->type == paWASAPI)
		{
			wasapiInputInfo.size = sizeof(PaWasapiStreamInfo);
			wasapiInputInfo.hostApiType = paWASAPI;
			wasapiInputInfo.version = 1;
			wasapiInputInfo.flags = (paWinWasapiExclusive | paWinWasapiThreadPriority);
			wasapiInputInfo.threadPriority = eThreadPriorityProAudio;

			a->inParam.hostApiSpecificStreamInfo = &wasapiInputInfo;
		}
	}
	if (outDevInfo != NULL && a->exclusive_out)
	{
		const PaHostApiInfo* hostApiInfo = Pa_GetHostApiInfo(outDevInfo->hostApi);
		if (hostApiInfo != NULL && hostApiInfo->type == paWASAPI)
		{
			wasapiOutputInfo.size = sizeof(PaWasapiStreamInfo);
			wasapiOutputInfo.hostApiType = paWASAPI;
			wasapiOutputInfo.version = 1;
			wasapiOutputInfo.flags = (paWinWasapiExclusive | paWinWasapiThreadPriority);
			wasapiOutputInfo.threadPriority = eThreadPriorityProAudio;

			a->outParam.hostApiSpecificStreamInfo = &wasapiOutputInfo;
		}
	}
	//

	// MW0LGE(ai) The extra streams can be input-only or output-only.
	int input = id < 2 || a->input_dev_index >= 0;
	int output = id < 2 || a->output_dev_index >= 0;
	if ((input && (!inDevInfo || inChannelCount < 1)) ||
		(output && (!outDevInfo || outDevInfo->maxOutputChannels < 2))) return paInvalidDevice;
	if (id < 2 && inChannelCount == 1 && a->mono_in_to_stereo_capacity < 2u * a->vac_size)
	{
		_aligned_free(a->mono_in_to_stereo_buffer);
		a->mono_in_to_stereo_capacity = 2u * a->vac_size;
		a->mono_in_to_stereo_buffer = malloc0((int)(a->mono_in_to_stereo_capacity * sizeof(double)));
	}
	PaStream* stream = NULL;
	error = Pa_OpenStream(&stream, input ? &a->inParam : NULL, output ? &a->outParam : NULL,
		a->vac_rate, a->vac_size, 0, CallbackIVAC, (void*)(intptr_t)id);
	if (error != paNoError) return id < 2 ? -1 : error;
	// MW0LGE(ai) Initialise before PortAudio is allowed to call us.
	LARGE_INTEGER frequency;
	QueryPerformanceFrequency(&frequency);
	a->timer_frequency = frequency.QuadPart;
	a->previous_tick = 0;
	a->max_gap_us = a->late_callbacks = 0;
	a->driver_under = a->driver_over = 0;
	a->last_callback = GetTickCount();
	error = Pa_StartStream(stream);
	if (error != paNoError)
	{
		Pa_CloseStream(stream);
		return id < 2 ? -1 : error;
	}
	a->Stream = stream;
	return 1;
}

PORT void SetIVACRBReset(int id, int reset)
{
	IVAC a = pvac[id];
	// a->reset = reset;
}

// MW0LGE(ai) Called from the serialized VAC control path only. Detect stalled drivers as well.
PORT int VacDriverStats(int id, int* under, int* over, int reset)
{
	if (id < 0 || id >= MAX_EXT_VACS || !under || !over) return -1;
	IVAC a = pvac[id];
	if (!a || !a->Stream) return -1;
	if (reset)
	{
		InterlockedExchange(&a->driver_under, 0);
		InterlockedExchange(&a->driver_over, 0);
	}
	*under = a->driver_under;
	*over = a->driver_over;
	DWORD timeout = 2000 + (DWORD)(4000.0 * a->vac_size / a->vac_rate);
	DWORD last = a->last_callback;
	return Pa_IsStreamActive(a->Stream) == 1 && (DWORD)(GetTickCount() - last) <= timeout;
}

// MW0LGE(ai) Called under VacRouter.Sync, never on a device or DSP thread.
PORT int VacStreamTiming(int id, double* input_ms, double* output_ms, double* load, double* gap_ms, int* late, int reset)
{
	if (id < 0 || id >= MAX_EXT_VACS || !pvac[id] || !pvac[id]->Stream) return 0;
	IVAC a = pvac[id];
	const PaStreamInfo* info = Pa_GetStreamInfo(a->Stream);
	*input_ms = info && (id < 2 || a->input_dev_index >= 0) ? info->inputLatency * 1000.0 : -1.0;
	*output_ms = info && (id < 2 || a->output_dev_index >= 0) ? info->outputLatency * 1000.0 : -1.0;
	*load = Pa_GetStreamCpuLoad(a->Stream) * 100.0;
	if (reset)
	{
		InterlockedExchange(&a->max_gap_us, 0);
		InterlockedExchange(&a->late_callbacks, 0);
	}
	*gap_ms = a->max_gap_us * .001;
	*late = a->late_callbacks;
	return 1;
}

PORT void StopAudioIVAC(int id)
{
	IVAC a = pvac[id];
	if (!a) return;
	a->run = 0;
	if (a->Stream) Pa_CloseStream(a->Stream);
	a->Stream = NULL;
	vac_detach(id); // MW0LGE(ai) The callback has stopped.
}

PORT void SetIVACrun(int id, int run)
{
	IVAC a = pvac[id];
	a->run = run;
}

PORT void SetIVACiqType(int id, int type)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (type != a->iq_type)
	{
		a->iq_type = type;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACstereo(int id, int stereo)
{
	IVAC a = pvac[id];
	a->stereo = stereo;
}

PORT void SetIVACvacRate(int id, int rate)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (rate != a->vac_rate)
	{
		a->vac_rate = rate;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACmicRate(int id, int rate)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (rate != a->mic_rate)
	{
		a->mic_rate = rate;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACaudioRate(int id, int rate)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (rate != a->audio_rate)
	{
		a->audio_rate = rate;
		destroy_aamix(a->mixer, 0);
		{
			int inrate[2] = { a->audio_rate, a->txmon_rate };
			a->mixer = create_aamix(-1, id, a->audio_size, a->audio_size, 2, 3, 3, 1.0, 4096, inrate, a->audio_rate, xvac_out, 0.0, 0.0, 0.0, 0.0);
		}
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

void SetIVACtxmonRate(int id, int rate)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (rate != a->txmon_rate)
	{
		a->txmon_rate = rate;
		destroy_aamix(a->mixer, 0);
		{
			int inrate[2] = { a->audio_rate, a->txmon_rate };
			a->mixer = create_aamix(-1, id, a->audio_size, a->audio_size, 2, 3, 3, 1.0, 4096, inrate, a->audio_rate, xvac_out, 0.0, 0.0, 0.0, 0.0);
		}
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACvacSize(int id, int size)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (size != a->vac_size)
	{
		a->vac_size = size;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACmicSize(int id, int size)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (size != a->mic_size)
	{
		a->mic_size = (unsigned int)size;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACiqSizeAndRate(int id, int size, int rate)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (size != a->iq_size || rate != a->iq_rate)
	{
		a->iq_size = size;
		a->iq_rate = rate;
		if (a->iq_type)
		{
			rebuild_resamps(a);
		}
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACaudioSize(int id, int size)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	a->audio_size = (unsigned int)size;
	destroy_aamix(a->mixer, 0);
	{
		int inrate[2] = { a->audio_rate, a->txmon_rate };
		a->mixer = create_aamix(-1, id, a->audio_size, a->audio_size, 2, 3, 3, 1.0, 4096, inrate, a->audio_rate, xvac_out, 0.0, 0.0, 0.0, 0.0);
	}
	rebuild_resamps(a);
	LeaveCriticalSection(&a->cs_ivac);
}

void SetIVACtxmonSize(int id, int size)
{
	IVAC a = pvac[id];
	a->txmon_size = (unsigned int)size;
}

PORT void SetIVAChostAPIindex(int id, int index)
{
	IVAC a = pvac[id];
	a->host_api_index = index;
}

PORT void SetIVACinputDEVindex(int id, int index)
{
	IVAC a = pvac[id];
	a->input_dev_index = index;
}

PORT void SetIVACoutputDEVindex(int id, int index)
{
	IVAC a = pvac[id];
	a->output_dev_index = index;
}

PORT void SetIVACnumChannels(int id, int n)
{
	IVAC a = pvac[id];
	a->num_channels = n;
}

PORT void SetIVACInLatency(int id, double lat, int reset)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (a->in_latency != lat)
	{
		a->in_latency = lat;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACOutLatency(int id, double lat, int reset)
{
	IVAC a = pvac[id];
	EnterCriticalSection(&a->cs_ivac);
	if (a->out_latency != lat)
	{
		a->out_latency = lat;
		rebuild_resamps(a);
	}
	LeaveCriticalSection(&a->cs_ivac);
}

PORT void SetIVACPAInLatency(int id, double lat, int reset)
{
	IVAC a = pvac[id];

	if (a->pa_in_latency != lat)
	{
		a->pa_in_latency = lat;
	}
}

PORT void SetIVACPAOutLatency(int id, double lat, int reset)
{
	IVAC a = pvac[id];

	if (a->pa_out_latency != lat)
	{
		a->pa_out_latency = lat;
	}
}

PORT void SetIVACvox(int id, int vox)
{
	IVAC a = pvac[id];
	a->vox = vox;
}

PORT void SetIVACmox(int id, int mox)
{
	IVAC a = pvac[id];
	a->mox = mox;
	if (!a->mox)
	{
		if (a->mon)
		{
			SetAAudioMixWhat(a->mixer, 0, 1, 1);
			SetAAudioMixWhat(a->mixer, 0, 0, 1);
		}
		else
		{
			SetAAudioMixWhat(a->mixer, 0, 1, 0);
			SetAAudioMixWhat(a->mixer, 0, 0, 1);
		}
	}
	else
	{
		if (a->mon)
		{
			SetAAudioMixWhat(a->mixer, 0, 0, 0);
			SetAAudioMixWhat(a->mixer, 0, 1, 1);
		}
		else
		{
			SetAAudioMixWhat(a->mixer, 0, 0, 0);
			SetAAudioMixWhat(a->mixer, 0, 1, 0);
		}
	}
}

PORT void SetIVACmon(int id, int mon)
{
	IVAC a = pvac[id];
	a->mon = mon;
	if (!a->mox)
	{
		if (a->mon)
		{
			SetAAudioMixWhat(a->mixer, 0, 1, 1);
			SetAAudioMixWhat(a->mixer, 0, 0, 1);
		}
		else
		{
			SetAAudioMixWhat(a->mixer, 0, 1, 0);
			SetAAudioMixWhat(a->mixer, 0, 0, 1);
		}
	}
	else
	{
		if (a->mon)
		{
			SetAAudioMixWhat(a->mixer, 0, 0, 0);
			SetAAudioMixWhat(a->mixer, 0, 1, 1);
		}
		else
		{
			SetAAudioMixWhat(a->mixer, 0, 0, 0);
			SetAAudioMixWhat(a->mixer, 0, 1, 0);
		}
	}
}

PORT void SetIVACmonVol(int id, double vol)
{
	IVAC a = pvac[id];
	a->vac_mon_scale = vol;
	SetAAudioMixVol(a->mixer, 0, 1, a->vac_mon_scale);
}

PORT void SetIVACpreamp(int id, double preamp)
{
	IVAC a = pvac[id];
	a->vac_preamp = preamp;
}

PORT void SetIVACrxscale(int id, double scale)
{
	IVAC a = pvac[id];
	a->vac_rx_scale = scale;
	SetAAudioMixVolume(a->mixer, 0, a->vac_rx_scale);
}

PORT void SetIVACbypass(int id, int bypass)
{
	IVAC a = pvac[id];
	a->vac_bypass = bypass;
	vac_bypass = bypass; // MW0LGE(ai)
}

PORT void SetIVACcombine(int id, int combine)
{
	IVAC a = pvac[id];
	a->vac_combine_input = combine;
}

void combinebuff(int n, double* a, double* combined)
{
	int i;
	for (i = 0; i < 2 * n; i += 2)
		combined[i] = combined[i + 1] = a[i] + a[i + 1];
}

void scalebuff(int size, double* in, double scale, double* out)
{
	int i;
	for (i = 0; i < 2 * size; i++)
		out[i] = scale * in[i];
}

PORT
void getIVACdiags (int id, int type, int* underflows, int* overflows, double* var, int* ringsize, int* nring)
{
	// type:  0 - From VAC; 1 - To VAC
	void* a;
	if (type == 0)
		a = pvac[id]->rmatchOUT;
	else
		a = pvac[id]->rmatchIN;
	//EnterCriticalSection(&pvac[id]->cs_ivac);
	if (type || !vac_diagnostics(id, underflows, overflows, var, ringsize, nring, 0))
		getRMatchDiags (a, underflows, overflows, var, ringsize, nring);
	//LeaveCriticalSection(&pvac[id]->cs_ivac);
}

PORT
void forceIVACvar (int id, int type, int force, double fvar)
{
	// type:  0 - From VAC; 1 - To VAC
	IVAC b = pvac[id];
	void* a;
	if (type == 0)
	{
		a = b->rmatchOUT;
		b->OUTforce = force;
		b->OUTfvar = fvar;
	}
	else
	{
		a = b->rmatchIN;
		b->INforce = force;
		b->INfvar = fvar;
	}
	forceRMatchVar (a, force, fvar);
	if (!type) vac_adjust(id, 7, force ? fvar : 0.0);
}
PORT
void resetIVACdiags(int id, int type)
{
	// type:  0 - From VAC; 1 - To VAC
	void* a;
	if (type == 0)
		a = pvac[id]->rmatchOUT;
	else
		a = pvac[id]->rmatchIN;
	EnterCriticalSection(&pvac[id]->cs_ivac);
	resetRMatchDiags(a);
	if (!type) vac_diagnostics(id, NULL, NULL, NULL, NULL, NULL, 1);
	LeaveCriticalSection(&pvac[id]->cs_ivac);
}

//MW0LGE_21h
PORT void SetIVACFeedbackGain(int id, int type, double feedback_gain)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	setRMatchFeedbackGain(a, feedback_gain);
	if (!type) vac_adjust(id, 0, feedback_gain);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT void SetIVACSlewTime(int id, int type, double slew_time)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	//setRMatchSlewTime(a, slew_time);
	EnterCriticalSection(&b->cs_ivac);
	setRMatchSlewTime1(a, slew_time);
	if (!type) vac_adjust(id, 1, slew_time); // preserve all data in various buffers
	LeaveCriticalSection(&b->cs_ivac);
}
//MW0LGE_21j
PORT void SetIVACPropRingMin(int id, int type, int prop_min)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	setRMatchPropRingMin(a, prop_min);
	if (!type) vac_adjust(id, 2, prop_min);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT void SetIVACPropRingMax(int id, int type, int prop_max)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	setRMatchPropRingMax(a, prop_max);
	if (!type) vac_adjust(id, 3, prop_max);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT void SetIVACFFRingMin(int id, int type, int ff_ringmin)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	(type ? &b->in_clock : &b->out_clock)->window = ff_ringmin;
	setRMatchFFRingMin(a, ff_ringmin);
	if (!type) vac_adjust(id, 4, ff_ringmin);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT void SetIVACFFRingMax(int id, int type, int ff_ringmax)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	setRMatchFFRingMax(a, ff_ringmax);
	if (!type) vac_adjust(id, 5, ff_ringmax);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT void SetIVACFFAlpha(int id, int type, double ff_alpha)
{
	IVAC b = pvac[id];
	// type = 0 out, 1 = in
	void* a;
	if (type == 0)
		a = b->rmatchOUT;
	else
		a = b->rmatchIN;
	EnterCriticalSection(&b->cs_ivac);
	setRMatchFFAlpha(a, ff_alpha);
	if (!type) vac_adjust(id, 6, ff_alpha);
	LeaveCriticalSection(&b->cs_ivac);
}
PORT
void GetIVACControlFlag(int id, int type, int* control_flag)
{
	// type:  0 - From VAC; 1 - To VAC
	void* a;
	if (type == 0)
		a = pvac[id]->rmatchOUT;
	else
		a = pvac[id]->rmatchIN;
	//EnterCriticalSection(&pvac[id]->cs_ivac);
	if (type || !vac_control_flag(id, control_flag)) getControlFlag(a, control_flag); // MW0LGE(ai)
	//LeaveCriticalSection(&pvac[id]->cs_ivac);
}
PORT 
void SetIVACinitialVars(int id, double INvar, double OUTvar)
{
	IVAC a = pvac[id];
	int change = 0;

	if (INvar != a->initial_INvar)
	{
		a->initial_INvar = INvar;
		change = 1;
	}
	if (OUTvar != a->initial_OUTvar)
	{
		a->initial_OUTvar = OUTvar;
		change = 1;
	}
	if (change)
	{
		EnterCriticalSection(&a->cs_ivac);
		rebuild_resamps(a);
		LeaveCriticalSection(&a->cs_ivac);
	}
}

PORT
void SetIVACswapIQout(int id, int swap)
{
	IVAC a = pvac[id];
	a->swapIQout = swap;
}

PORT
void SetIVACExclusiveOut(int id, int exclusive_out)
{
	IVAC a = pvac[id];
	a->exclusive_out = exclusive_out;
}

PORT
void SetIVACExclusiveIn(int id, int exclusive_in)
{
	IVAC a = pvac[id];
	a->exclusive_in = exclusive_in;
}
//