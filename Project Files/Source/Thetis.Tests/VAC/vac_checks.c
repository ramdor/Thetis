/*  vac_checks.c

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2026 Richard Samphire MW0LGE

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

mw0lge@grange-lane.co.uk
*/
//
//============================================================================================//
// Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE) //
// ------------------------------------------------------------------------------------------ //
// For any code originally written by Richard Samphire MW0LGE, or for any modifications       //
// made by him, the copyright holder for those portions (Richard Samphire) reserves the       //
// right to use, license, and distribute such code under different terms, including           //
// closed-source and proprietary licences, in addition to the GNU General Public License      //
// granted above. Nothing in this statement restricts any rights granted to recipients under  //
// the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under      //
// its original terms and is not affected by this dual-licensing statement in any way.        //
// Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk                    //
//============================================================================================//

// MW0LGE(ai) Offline PortAudio transport. Never open a real device.
#include "portaudio.h"
#include <stdio.h>
#include <stdlib.h>
static PaDeviceInfo device = {0};
static int fail, starts, closes, inputs, outputs;
static PaError mock_open(PaStream **stream, const PaStreamParameters *in, const PaStreamParameters *out)
{
	if (fail == 1)
		return paInvalidDevice;
	*stream = (PaStream *)1;
	inputs = in != NULL;
	outputs = out != NULL;
	return 0;
}
#define Pa_HostApiDeviceIndexToDeviceIndex(h, i) (i)
#define Pa_GetDeviceInfo(i) (&device)
#define Pa_OpenStream(s, i, o, ...) mock_open(s, i, o)
#define Pa_StartStream(s) (++starts, fail == 2 ? paInvalidSampleRate : 0)
#define Pa_IsStreamActive(s) (fail != 3)
// MW0LGE(ai) Driver-reported latency may differ from requested latency.
static PaStreamInfo mock_info = {1, .002, .003, 48000};
#define Pa_GetStreamInfo(s) (&mock_info)
#define Pa_GetStreamCpuLoad(s) (.125)
#define Pa_CloseStream(s) (++closes, 0)
#include "ivac.c"
#include "vacroute.c" // MW0LGE(ai) Exercise contention without adding production test hooks.
extern int OpenVacRoute(int, int, int, int, int, int, int, double *, int *, double *);
extern int UpdateVacRoute(int, int, double *, int *, double *);
extern void SetVacState(int, int);
extern void SetVacTX(int);
extern void CloseVacRoute(int);
extern int VacRouteStats(int, int, int *, int *, double *, int *, int *, int);
#define CHECK(test)                                                                                                  \
	do                                                                                                               \
	{                                                                                                                \
		if (!(test))                                                                                                 \
		{                                                                                                            \
			printf("FAIL line %d %s\n", __LINE__, #test);                                                            \
			exit(1);                                                                                                 \
		}                                                                                                            \
	} while (0)
static double settings[22] = {0, 0, 0, 0, 1, 1};
static double gains[20];
static int gate[10];
static int block = 64;
static double signal[8192], out[8192], in[8192], tx[8192], zero[8192];
static int start(int id, int i, int o)
{
	return OpenVacRoute(id, 0, i, o, 48000, block, 0, settings, gate, gains);
}
static void pump(int id)
{
	CallbackIVAC(inputs ? in : NULL, outputs ? out : NULL, block, 0, 0, (void *)(intptr_t)id);
}
static void init(void)
{
	SetErrorMode(SEM_NOGPFAULTERRORBOX | SEM_FAILCRITICALERRORS);
	setbuf(stdout, NULL);
	pcm->cmRCVR = 5;
	pcm->cmSubRCVR = 2;
	pcm->cmMAXInRate = 1536000;
	pcm->audio_outrate = pcm->xmtr[0].ch_outrate = 48000;
	for (int j = 0; j < 8; j++)
		pcm->xcm_inrate[j] = 48000;
	for (int j = 0; j < 5; j++)
		pcm->rcvr[j].ch_outrate = 48000;
	for (int i = 0; i < 20; i++)
		gains[i] = 1;
	device.maxInputChannels = 2;
	device.maxOutputChannels = 2;
	SetVacState(0, 1);
}

extern void xpipe(int, int, double **);
extern void SetTXVAC(int, int);
static double *streams[8];
static volatile LONG stop;
static unsigned __stdcall worker(void *_)
{
	while (!stop)
	{
		vac_feed(0, 64, signal);
		vac_input(-1, 64, tx);
	}
	return 0;
}
// MW0LGE(ai) Test four cables by default, retaining the full-capacity check on request.
static void checks(int count)
{
	const LONG mask = (1L << count) - 1;
	const int input_id = count / 2;
	int under, over, ring, fill;
	double var;
	gate[0] = 3;
	for (int i = -1; i <= 16; i += 17)
		CHECK(start(i, -1, 0) < 0);
	CHECK(start(2, -1, -1) < 0);
	fail = 1;
	CHECK(start(2, -1, 0) < 0);
	CHECK(!vac_matrix && !vac_inputs && !pvac[2]);
	fail = 2;
	CHECK(start(2, 0, 0) < 0);
	CHECK(!vac_matrix && !vac_inputs && !pvac[2] && closes == 1);
	fail = 0;
	for (int i = 0; i < count; i++)
	{
		if (i < 2)
		{
			create_ivac(i, 0, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, block);
			SetIVACrxscale(i, 1);
			SetIVACpreamp(i, 1);
		}
		CHECK(start(i, 0, 0) == 1);
		if (i < 2)
		{
			CHECK(StartAudioIVAC(i) == 1);
			SetIVACrun(i, 1);
		}
	}
	CHECK(vac_matrix == mask && vac_inputs == (mask & ~3L) && vac_sources[0] == mask);
	for (int k = 0; k < 128; k++)
	{
		signal[k] = .125;
		in[k] = .25;
	}
	double peak = 0;
	for (int b = 0; b < 50; b++)
	{
		VAC_FEED(VAC_MAIN, 64, signal);
		for (int i = 0; i < count; i++)
		{
			pump(i);
			if (i == 0)
				peak = out[0];
			else
				CHECK(fabs(peak - out[0]) < 1e-8);
		}
		vac_input(input_id, 64, tx);
	}
	CHECK(fabs(peak - .125) < .005 && fabs(tx[0] - .25) < .005);
	CHECK(VacRouteStats(input_id, 0, &under, &over, &var, &ring, &fill, 1) && ring >= 128);
	CHECK(!VacRouteStats(input_id, 2, &under, &over, &var, &ring, &fill, 0));
	for (int i = 0; i < count; i++)
	{
		if (i < 2)
			destroy_ivac(i);
		else
			CloseVacRoute(i);
	}
	CHECK(!vac_matrix && !vac_inputs && !vac_sources[0]);
	printf("%d cables, duplication, stats and failure cleanup passed\n", count);
	gate[0] = 1;
	gate[2] = 2;
	gains[0] = 0;
	gains[5] = 0;
	CHECK(start(3, -1, 0) == 1 && !inputs && outputs);
	for (int b = 0; b < 30; b++)
	{
		vac_feed(0, 64, signal);
		vac_feed(2, 64, in);
		pump(3);
	}
	CHECK(fabs(out[0]) < .001 && fabs(out[1] - .125) < .005);
	SetVacState(1, 1);
	// MW0LGE(ai) Captured RX audio drains at its normal sample time across the PTT edge.
	vac_feed(0, 64, signal);
	vac_feed(2, 64, in);
	pump(3);
	CHECK(fabs(out[1] - .125) < .005);
	for (int b = 0; b < 30; b++)
	{
		vac_feed(0, 64, signal);
		vac_feed(2, 64, in);
		pump(3);
	}
	CHECK(fabs(out[0] - .25) < .005 && out[1] == 0);
	SetVacState(1, 0);
	pump(3);
	CHECK(out[0] == 0 && out[1] == 0);
	CloseVacRoute(3);
	SetVacState(0, 1);
	gate[8] = 3;
	CHECK(start(3, -1, 0) < 0);
	gate[0] = gate[2] = 0;
	gains[17] = -1;
	CHECK(start(3, -1, 0) == 1);
	for (int b = 0; b < 30; b++)
	{
		vac_feed(8, 64, signal);
		pump(3);
	}
	CHECK(fabs(out[0] - .125) < .005 && fabs(out[1] + .125) < .005);
	pcm->xcm_inrate[0] = 192000;
	vac_refresh();
	for (int b = 0; b < 40; b++)
	{
		vac_feed(8, 64, signal);
		vac_feed(8, 256, signal);
		pump(3);
	}
	CloseVacRoute(3);
	gate[8] = 0;
	device.maxInputChannels = 1;
	CHECK(start(2, 0, -1) == 1 && inputs && !outputs);
	for (int b = 0; b < 30; b++)
	{
		pump(2);
		vac_input(2, 64, tx);
	}
	CHECK(fabs(tx[0] - .25) < .005 && fabs(tx[1] - .25) < .005);
	CloseVacRoute(2);
	create_ivac(0, 0, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, block);
	int previous = starts;
	CHECK(StartAudioIVAC(0) == 1 && StartAudioIVAC(0) == 1 && starts == previous + 1);
	SetIVACrun(0, 1);
	SetIVACmicRate(0, 96000);
	SetIVACmicSize(0, 128);
	CHECK(pvac[0]->mono_in_to_stereo_buffer != NULL);
	pump(0);
	StopAudioIVAC(0);
	CHECK(StartAudioIVAC(0) == 1 && starts == previous + 2);
	destroy_ivac(0);
	CHECK(!pvac[0]);
	device.maxInputChannels = 2;
	printf("Mono input rate change and repeated legacy start passed\n");
	printf("RX/TX gating, pan, IQ isolation, rate changes and one-way devices passed\n");
	for (int i = 0; i < 10; i++)
	{
		gate[i] = 3;
		gains[2 * i] = gains[2 * i + 1] = 1;
	}
	gate[8] = gate[9] = 0;
	CHECK(start(3, -1, 0) == 1);
	for (int b = 0; b < 30; b++)
	{
		vac_pair(VAC_MAIN, VAC_SUB, 64, signal, signal);
		vac_feed(VAC_RX2, 64, signal);
		vac_pair(VAC_MON, VAC_CW, 64, signal, signal);
		vac_pair(VAC_MIC, VAC_TX, 64, signal, signal);
		vac_feed(VAC_SPEAKERS, 64, signal);
		pump(3);
	}
	CHECK(fabs(out[0] - 1) < .005);
	CloseVacRoute(3);
	memset(gate, 0, sizeof(gate));
	gate[VAC_MAIN] = 1;
	gains[0] = 0.5;
	gains[1] = gains[2] = 0;
	gains[3] = 0.75;
	for (int sub = 1; sub <= 2; ++sub)
	{
		gate[VAC_SUB] = sub;
		CHECK(start(3, -1, 0) == 1);
		CHECK(VacRouteStats(3, VAC_SUB, &under, &over, &var, &ring, &fill, 0));
		for (int state = 0; state < 2; ++state)
		{
			SetVacState(state, 1);
			for (int b = 0; b < 30; ++b)
			{
				vac_pair(VAC_MAIN, VAC_SUB, 64, signal, in);
				pump(3);
			}
			CHECK(fabs(out[0] - (state ? 0 : .0625)) < .005);
			CHECK(fabs(out[1] - (state + 1 == sub ? .1875 : 0)) < .005);
		}
		CloseVacRoute(3);
	}
	printf("Paired and independent receive gates, channel gains and pan passed\n");
	SetVacState(0, 1);
	gate[VAC_SUB] = 0;
	gate[0] = 3;
	HANDLE handle = (HANDLE)_beginthreadex(NULL, 0, worker, NULL, 0, NULL);
	for (int n = 0; n < 50; n++)
	{
		int id = 2 + n % 14;
		CHECK(start(id, 0, 0) == 1);
		pump(id);
		CloseVacRoute(id);
	}
	InterlockedExchange(&stop, 1);
	CHECK(WaitForSingleObject(handle, 5000) == WAIT_OBJECT_0);
	CloseHandle(handle);
	CHECK(!vac_matrix && !vac_inputs && !vac_sources[0]);
	printf("8-source sum, 50 concurrent open and removal cycles passed\n");
}
static int transmit(void)
{
	init();
	pcm->cmXMTR = 1;
	for (int i = 0; i < 2; i++)
	{
		create_ivac(i, 1, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, 64);
		SetIVACpreamp(i, 1);
	}
	pcm->xcm_insize[5] = 64;
	streams[5] = tx;
	for (int i = 2; i <= 3; i++)
		CHECK(start(i, 0, -1) == 1);
	for (int k = 0; k < 128; k++)
		in[k] = .25;
	for (int t = 0; t < 70; t++)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int k = 0; k < 128; k++)
				in[k] = .1 * (i + 1);
			CallbackIVAC(in, out, 64, 0, 0, (void *)(intptr_t)i);
		}
		SetTXVAC(0, t % 2);
		int source = t % 7 - 2;
		SetVacTX(source);
		for (int k = 0; k < 128; k++)
			tx[k] = .8;
		pcm->xmtr[0].use_tci_audio = t % 9 == 0;
		SetIVACbypass(0, t % 10 == 0);
		SetIVACbypass(1, t % 10 == 0);
		xpipe(5, 0, streams);
		if (t > 10)
		{
			double expected = source == -2 || t % 9 == 0 || t % 10 == 0 ? .8
			                  : source == -1                            ? .1 * (1 + t % 2)
			                  : source == 4                             ? 0
			                                                            : .1 * (1 + source);
			if (fabs(tx[0] - expected) >= .002)
				printf("iteration=%d expected=%f actual=%f\n", t, expected, tx[0]);
			CHECK(fabs(tx[0] - expected) < .002);
		}
	}
	// MW0LGE(ai) Neither VFO may fall through to mic after driver loss. Keep deliberate overrides.
	SetVacTX(-1);
	for (int id = 0; id <= 1; ++id)
	{
		SetTXVAC(0, id);
		SetVacRequested(id, 1);
		StopAudioIVAC(id);
		for (int mode = 0; mode < 5; ++mode)
		{
			pcm->xmtr[0].use_tci_audio = mode == 2;
			SetIVACbypass(id, mode == 1);
			SetVacTX(mode == 3 ? -2 : -1);
			if (mode == 4) SetVacRequested(id, 0);
			for (int k = 0; k < 128; ++k) tx[k] = .8;
			xpipe(5, 0, streams);
			for (int k = 0; k < 128; ++k) CHECK(tx[k] == (mode == 0 ? 0 : .8));
		}
	}
	CloseVacRoute(2);
	CloseVacRoute(3);
	destroy_ivac(0);
	destroy_ivac(1);
	printf("TX selection, split, override, TCI and missing device checks passed\n");
	return 0;
}

// MW0LGE(ai) VAC3 records selected TX input continuously while the muted RX1 is gated.
// A 32 ms device gap delivers 24 DSP blocks before six 256-frame callbacks.
static int queue_checks(void)
{
	int under, over, ring, fill, drops;
	double var, previous = 0;
	init();
	block = 256;
	memset(gate, 0, sizeof(gate));
	gate[VAC_MAIN] = 1;
	gate[VAC_TX] = 3;
	settings[1] = .090;
	CHECK(start(2, -1, 0) == 1);
	for (int batch = 0; batch < 100; ++batch)
	{
		SetVacState((batch / 20) & 1, 0);
		for (int i = 0; i < 24; ++i)
		{
			for (int k = 0; k < 64; ++k)
				tx[2*k] = tx[2*k+1] = .25 * sin(2 * 3.141592653589793 * 997 * ((batch * 24 + i) * 64 + k) / 48000);
			vac_pair(VAC_MAIN, VAC_SUB, 64, zero, zero);
			vac_pair(VAC_MIC, VAC_TX, 64, zero, tx);
		}
		for (int i = 0; i < 6; ++i)
		{
			double peak = 0;
			pump(2);
			for (int k = 0; k < block; ++k)
			{
				if (batch > 3) CHECK(fabs(out[2*k] - previous) < .05);
				previous = out[2*k];
				if (fabs(previous) > peak) peak = fabs(previous);
			}
			if (batch > 3) CHECK(peak > .24 && peak < .26);
		}
	}
	for (int j = 0; j < 2; ++j)
	{
		CHECK(VacRouteStatsEx(2, j ? VAC_TX : VAC_MAIN, &under, &over, &var, &ring, &fill, &drops, 0));
		CHECK(!under && !over && !drops && ring == 8640);
	}

	// Fill only the selected input's queue, before any data reaches WDSP.
	for (unsigned int i = 0; i < routes[2].out[VAC_MIC].mask + 4; ++i)
		vac_pair(VAC_MIC, VAC_TX, 64, zero, tx);
	CHECK(VacRouteStatsEx(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, 0) && !over && drops == 3);
	CHECK(VacRouteStatsEx(2, VAC_MAIN, &under, &over, &var, &ring, &fill, &drops, 0) && !over && !drops);
	CHECK(VacRouteStats(2, VAC_TX, &under, &over, &var, &ring, &fill, 0) && over == 3);
	CHECK(VacRouteStatsEx(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, 1) && !over && !drops);
	CHECK(VacRouteStatsEx(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, 0) && !over && !drops);
	CloseVacRoute(2);

	// MW0LGE(ai) A normal burst must stay in the routing queue until needed.
	settings[1] = 0;
	CHECK(start(2, -1, 0) == 1);
	for (int i = 0; i < 16; ++i) vac_pair(VAC_MIC, VAC_TX, 64, zero, tx);
	pump(2);
	double ms[3];
	int partner;
	CHECK(VacRouteTiming(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, &partner, 0, ms));
	CHECK(!over && !under && !drops && fill == 256 && ms[1] == 16 && fabs(ms[2] - 64.0 / 3) < 1e-8);
	for (int i = 0; i < 3; ++i) pump(2);
	CHECK(VacRouteTiming(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, &partner, 1, ms));
	CHECK(!ms[1] && !ms[2]);
	// Exercise WDSP overflow accounting directly, independently of pacing.
	for (int i = 0; i < 16; ++i) xrmatchIN(routes[2].out[VAC_MIC].match, tx);
	CHECK(VacRouteStatsEx(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, 0) && over > 0 && !drops);
	CHECK(VacRouteStatsEx(2, VAC_TX, &under, &over, &var, &ring, &fill, &drops, 1) && !over && !drops);
	CloseVacRoute(2);
	printf("VAC3 batched callbacks, separate queue and WDSP counters, legacy totals and reset passed\n");
	return 0;
}

static int latency(int frames, int ms, int peak, int mode)
{
	init();
	memset(signal, 0, sizeof(signal));
	memset(in, 0, sizeof(in));
	block = frames;
	int delay = ms, expected = peak;
	settings[0] = settings[1] = delay * .001;

	int id = mode == 1 ? 0 : 15;
	if (id == 0)
	{
		create_ivac(0, 0, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, block);
		SetIVACInLatency(0, settings[0], 0);
		SetIVACOutLatency(0, settings[1], 0);
		SetIVACrxscale(0, 1);
		SetIVACpreamp(0, 1);
		SetIVACmon(0, 0);
		SetIVACmox(0, 0);
	}
	gate[0] = 3;
	if (mode == 2)
		gate[2] = gate[3] = 3;
	CHECK(start(id, 0, 0) == 1);
	if (id == 0)
	{
		CHECK(StartAudioIVAC(0) == 1);
		SetIVACrun(0, 1);
	}
	double rxpeak = 0, txpeak = 0;
	int rx = -1, tt = -1;
	for (int t = 0; t < 8192; t += block)
	{
		for (int b = 0; b < block; b += 64)
		{
			signal[0] = (t + b == 0) ? .5 : 0;
			vac_feed(0, 64, signal);
			if (mode == 2)
				vac_feed(3, 64, zero); // RX2 deliberately missing
		}
		in[0] = (t == 0) ? .5 : 0;
		pump(id);
		for (int j = 0; j < block; j++)
			if (fabs(out[2 * j]) > rxpeak)
			{
				rxpeak = fabs(out[2 * j]);
				rx = t + j;
			}
		for (int b = 0; b < block; b += 64)
		{
			if (id == 0)
				xvacIN(0, tx, 0);
			else
				vac_input(id, 64, tx);
			for (int j = 0; j < 64; j++)
				if (fabs(tx[2 * j]) > txpeak)
				{
					txpeak = fabs(tx[2 * j]);
					tt = t + b + j;
				}
		}
	}
	printf("mode %d block %d %dms rx=%d tx=%d delta %d %d\n", mode, block, delay, rx, tt, rx - expected,
	       tt - expected);
	CHECK(rx == expected && tt == expected && fabs(rxpeak - .4275) < .0001 && fabs(txpeak - .4275) < .0001);
	if (id == 0)
		destroy_ivac(0);
	else
		CloseVacRoute(id);
	CHECK(!vac_matrix && !vac_inputs);
	return 0;
}

// MW0LGE(ai) Compare every sample for 31 seconds including adaptive control and clock drift.
// Wait only in the test for the original asynchronous AAMIX worker to finish each block.
static void sustained(int id, int frames, int rate, int ppm)
{
	double reference[2048], mic[128], ratio;
	int under, over, capacity, fill, flag;
	long long sent = 0, read = 0;
	init();
	block = frames;
	memset(signal, 0, sizeof(signal));
	memset(in, 0, sizeof(in));
	settings[0] = settings[1] = .020;
	create_ivac(id, 0, 0, 1, 192000, 48000, 48000, 48000, rate, 64, 256, 64, 64, block);
	SetIVACInLatency(id, .020, 0);
	SetIVACOutLatency(id, .020, 0);
	SetIVACrxscale(id, 1);
	SetIVACpreamp(id, 1);
	SetIVACmon(id, 0);
	SetIVACmox(id, 0);
	CHECK(StartAudioIVAC(id) == 1);
	SetIVACrun(id, 1);
	// MW0LGE(ai) Legacy input and output rings use different sample clocks.
	double ms[3];
	int drops, partner;
	CHECK(VacRouteTiming(id, -3, &under, &over, &ratio, &capacity, &fill, &drops, &partner, 0, ms));
	CHECK(ms[0] == 1000.0 * fill / rate && ms[1] < 0 && ms[2] < 0);
	CHECK(VacRouteTiming(id, -1, &under, &over, &ratio, &capacity, &fill, &drops, &partner, 0, ms));
	CHECK(ms[0] == 1000.0 * fill / 48000 && ms[1] < 0 && ms[2] < 0);
	gate[0] = 3;
	CHECK(OpenVacRoute(2, 0, 0, 0, rate, block, 0, settings, gate, gains) == 1);
	long long period = rate * (1000000LL + ppm) * 64;
	for (long long t = 0; t < rate * 31; t += block)
	{
		long long bound = ((t + block) * 48000 * 1000000 + period - 1) / period;
		for (; sent < bound; ++sent)
		{
			signal[0] = (sent % 750 == 0) ? .5 : 0;
			getIVACdiags(id, 0, &under, &over, &ratio, &capacity, &fill);
			int old = fill, errors = over;
			xvacOUT(id, 1, signal);
			xvacOUT(id, 2, zero);
			vac_feed(0, 64, signal);
			for (int k = 0; k < 100000 && fill == old && errors == over; ++k)
			{
				SwitchToThread();
				getIVACdiags(id, 0, &under, &over, &ratio, &capacity, &fill);
			}
			CHECK(fill != old || over != errors);
		}
		in[0] = (t % rate < block) ? .5 : 0;
		CallbackIVAC(in, reference, block, 0, 0, (void *)(intptr_t)id);
		pump(2);
		CHECK(!memcmp(reference, out, block * sizeof(complex)));
		for (; read < bound; ++read)
		{
			xvacIN(id, mic, 0);
			vac_input(2, 64, tx);
			CHECK(!memcmp(mic, tx, 64 * sizeof(complex)));
		}
	}
	GetIVACControlFlag(id, 0, &flag);
	CHECK(flag);
	printf("31s VAC%d, %d frames, %d Hz, %+d ppm: RX/TX sample comparison passed\n", id + 1, block, rate, ppm);
	CloseVacRoute(2);
	destroy_ivac(id);
}

// MW0LGE(ai) Run the DSP and device independently, with up to four blocks of skew.
// Before clock correction starts, every sample must match a lockstep run.
#define ASYNC_BLOCKS 2000
static double reference_rx[ASYNC_BLOCKS][128], reference_tx[ASYNC_BLOCKS][128];
static volatile LONG produced, received;

static void dsp_block(int i)
{
	signal[0] = i % 47 == 0 ? .5 : 0;
	signal[1] = i % 27 == 0 ? -.2 : 0;
	vac_feed(VAC_MAIN, 64, signal);
}

static void device_block(int i)
{
	in[0] = i % 37 == 0 ? -.5 : 0;
	in[1] = i % 41 == 0 ? .2 : 0;
	pump(2);
}

static unsigned __stdcall dsp_worker(void *arg)
{
	for (int i = 1; i < ASYNC_BLOCKS; ++i)
	{
		while (i - received > 4) SwitchToThread();
		dsp_block(i);
		vac_input(2, 64, tx);
		CHECK(!memcmp(tx, reference_tx[i], sizeof(reference_tx[i])));
		InterlockedExchange(&produced, i);
	}
	return 0;
}

static int asynchronous(void)
{
	init();
	gate[VAC_MAIN] = 3;
	settings[0] = settings[1] = .020;
	CHECK(start(2, 0, 0) == 1);
	for (int i = 0; i < ASYNC_BLOCKS; ++i)
	{
		dsp_block(i);
		device_block(i);
		vac_input(2, 64, reference_tx[i]);
		memcpy(reference_rx[i], out, sizeof(reference_rx[i]));
	}
	CHECK(fabs(reference_rx[16][10] - .4275) < .0001 && fabs(reference_tx[16][10] + .4275) < .0001);
	CloseVacRoute(2);
	CHECK(start(2, 0, 0) == 1);
	dsp_block(0);
	device_block(0);
	vac_input(2, 64, tx);
	HANDLE worker_thread = (HANDLE)_beginthreadex(NULL, 0, dsp_worker, NULL, 0, NULL);
	CHECK(worker_thread);
	for (int i = 1; i < ASYNC_BLOCKS; ++i)
	{
		while (i - produced > 4) SwitchToThread();
		device_block(i);
		CHECK(!memcmp(out, reference_rx[i], sizeof(reference_rx[i])));
		InterlockedExchange(&received, i);
	}
	CHECK(WaitForSingleObject(worker_thread, 5000) == WAIT_OBJECT_0);
	CloseHandle(worker_thread);
	CloseVacRoute(2);
	printf("Independent DSP and device callbacks, stereo RX and TX sample comparison passed\n");
	return 0;
}

// MW0LGE(ai) Toggle the other member of each pair without dropping the running audio.
static int pairing(void)
{
	init();
	const int pairs[][2] = {{VAC_MAIN, VAC_SUB}, {VAC_MON, VAC_CW}, {VAC_MIC, VAC_TX}};
	settings[1] = .020;
	for (int p = 0; p < 3; ++p)
	{
		int a = pairs[p][0], b = pairs[p][1];
		for (int side = 0; side < 2; ++side)
		{
			int keep = side ? b : a, toggle = side ? a : b;
			int under, over, ring, fill, drops, partner;
			double var;
			memset(gate, 0, sizeof(gate));
			gate[keep] = 3;
			CHECK(start(2, -1, 0) == 1);
			for (int t = 0; t < 120; ++t)
			{
				if (t == 40 || t == 75)
				{
					gate[toggle] = t == 40 ? 3 : 0;
					CHECK(UpdateVacRoute(2, 0, settings, gate, gains) == 1);
				}
				// MW0LGE(ai) A single active source keeps its own name, even when it uses its partner's queue.
				int first = gate[a] ? a : b;
				CHECK(VacRouteStatsGroup(2, first, &under, &over, &var, &ring, &fill, &drops, &partner, 0));
				CHECK(partner == (gate[toggle] ? b : -1) && !drops && !under && !over);
				CHECK(VacRouteStats(2, keep, &under, &over, &var, &ring, &fill, 0));
				CHECK(!under && !over);
				CHECK(!!VacRouteStats(2, toggle, &under, &over, &var, &ring, &fill, 0) == !!gate[toggle]);
				for (int k = 0; k < 128; k += 2)
				{
					signal[k] = .2; signal[k+1] = -.1;
					in[k] = .1; in[k+1] = .3;
				}
				vac_pair(a, b, 64, side ? in : signal, side ? signal : in);
				pump(2);
				if (t < 24 || abs(t - 56) < 3 || abs(t - 91) < 3) continue;
				int both = t > 56 && t < 91;
				for (int k = 0; k < 128; k += 2)
				{
					CHECK(fabs(out[k] - (both ? .3 : .2)) < .003);
					CHECK(fabs(out[k+1] - (both ? .2 : -.1)) < .003);
				}
			}
			// MW0LGE(ai) Errors arriving after the first reset must survive the second source's turn.
			gate[toggle] = 1;
			CHECK(UpdateVacRoute(2, 0, settings, gate, gains) == 1);
			CHECK(VacRouteStatsGroup(2, a, &under, &over, &var, &ring, &fill, &drops, &partner, 1) && partner == b);
			for (unsigned int i = 0; i < routes[2].out[a].mask + 2; ++i) vac_pair(a, b, 64, zero, zero);
			pump(2);
			// MW0LGE(ai) Force a distinct matcher fault after pacing protected the queue.
			for (int j = 0; j < 32; ++j) xrmatchIN(routes[2].out[a].match, zero);
			CHECK(!VacRouteStatsGroup(2, b, &under, &over, &var, &ring, &fill, &drops, &partner, 1));
			CHECK(VacRouteStatsEx(2, b, &under, &over, &var, &ring, &fill, &drops, 0) && drops == 1 && over > 0);
			CHECK(VacRouteStatsGroup(2, a, &under, &over, &var, &ring, &fill, &drops, &partner, 1) && !drops && !over);
			CHECK(VacRouteStatsEx(2, b, &under, &over, &var, &ring, &fill, &drops, 0) && !drops && !over);
			CloseVacRoute(2);
		}
	}
	CHECK(starts == 6 && closes == 6);
	printf("Live stereo continuity and shared counter resets on all three pairs in both directions passed\n");
	return 0;
}

// MW0LGE(ai) Stop each producer after WDSP has entered adaptive control. The
// interruption exceeds the entire short clock window but not the device timeout.
static int stalls(void)
{
	init();
	gate[0] = 3;
	settings[0] = settings[1] = .020;
	for (int k = 0; k < 128; ++k) signal[k] = in[k] = .125;
	for (int id = 0; id < 3; ++id)
	{
		for (int trial = 0; trial < 2; ++trial)
		{
			double alpha = trial ? .01 : 0;
			int under, over, ring, fill;
			double ratio;
			for (int pos = 6; pos < 22; pos += 8)
			{
				settings[pos] = 4e-6;
				settings[pos+1] = .003;
				settings[pos+4] = settings[pos+5] = 256;
				settings[pos+6] = alpha;
			}
			if (id < 2)
			{
				create_ivac(id, 0, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, 64);
				SetIVACInLatency(id, .020, 0);
				SetIVACOutLatency(id, .020, 0);
				SetIVACpreamp(id, 1);
				if (id == 1) CHECK(start(id, 0, 0) == 1);
				for (int dir = 0; dir < 2; ++dir)
				{
					SetIVACFFRingMin(id, dir, 256);
					SetIVACFFRingMax(id, dir, 256);
					SetIVACFFAlpha(id, dir, alpha);
				}
				CHECK(StartAudioIVAC(id) == 1);
				SetIVACrun(id, 1);
			}
			else CHECK(start(id, 0, 0) == 1);
			// MW0LGE(ai) A live driver can have a stalled source. Silent progress counts too.
			unsigned int last_write = 0, reads, written;
			double events, interval;
			for (int i = 0; i < 12000; ++i)
			{
				int pause_rx = i >= 3000 && i < 3400;
				int pause_device = i >= 6500 && i < 6900;
				if (!pause_device)
				{
					if (!pause_rx)
					{
						if (id == 0) xvac_out(id, 64, signal);
						else vac_feed(0, 64, signal);
					}
					pump(id);
				}
				tx[0] = .8;
				if (id < 2) xvacIN(id, tx, 0);
				else vac_input(id, 64, tx);
				CHECK(isfinite(tx[0]) && isfinite(out[0]));
				if (i == 2999 || i == 3399 || i == 6499)
				{
					CHECK(VacRouteProgress(id, id ? 0 : -3, &reads, &written, &events, &interval));
					CHECK(events == 1500 && interval == 1.0 / 750 && reads > 0);
					CHECK(i == 3399 ? written == last_write : written > last_write);
					last_write = written;
					CHECK(VacRouteProgress(id, -1, &reads, &written, &events, &interval) && written > 0);
				}
				if (i == 3399) CHECK(out[0] == 0 && fabs(tx[0] - .125) < .003);
				if (i == 6899) CHECK(tx[0] == 0);
				if (i == 2999 || i == 6499 || i == 11999)
					CHECK(fabs(tx[0] - .125) < .003 && fabs(out[0] - .125) < .003);
			}
			for (int dir = 0; dir < 2; ++dir)
			{
				if (id < 2) getIVACdiags(id, dir, &under, &over, &ratio, &ring, &fill);
				else CHECK(VacRouteStats(id, -dir, &under, &over, &ratio, &ring, &fill, 0));
				CHECK(under > 0 && isfinite(ratio) && ratio > .96 && ratio < 1.04);
			}
			if (id < 2)
			{
				// MW0LGE(ai) A legacy replacement must never block DSP or PortAudio.
				AcquireSRWLockExclusive(&pvac[id]->resamps);
				tx[0] = out[0] = .5;
				xvacIN(id, tx, 0);
				xvac_out(id, 64, signal);
				pump(id);
				CHECK(tx[0] == 0 && out[0] == 0);
				ReleaseSRWLockExclusive(&pvac[id]->resamps);
				destroy_ivac(id);
			}
			else CloseVacRoute(id);
		}
	}
	printf("Stalled RX and TX clocks recovered on automatic, custom and extra cables with zero and default alpha: passed\n");
	return 0;
}

// MW0LGE(ai) Hold the publication locks on another thread to exercise every
// non-blocking failure branch deterministically, even on a single CPU.
static HANDLE editing, resume_edit;
static unsigned __stdcall edit_worker(void *arg)
{
	vac_routes* r = routes + 2;
	AcquireSRWLockExclusive(&r->lock);
	AcquireSRWLockExclusive(&r->input_lock);
	SetEvent(editing);
	CHECK(WaitForSingleObject(resume_edit, 5000) == WAIT_OBJECT_0);
	ReleaseSRWLockExclusive(&r->input_lock);
	ReleaseSRWLockExclusive(&r->lock);
	return 0;
}

static int contention(void)
{
	init();
	gate[0] = 3;
	int reads, writes, ring, fill;
	double ratio;
	CHECK(start(2, 0, 0) == 1);
	editing = CreateEvent(NULL, FALSE, FALSE, NULL);
	resume_edit = CreateEvent(NULL, FALSE, FALSE, NULL);
	HANDLE thread = (HANDLE)_beginthreadex(NULL, 0, edit_worker, NULL, 0, NULL);
	CHECK(thread && WaitForSingleObject(editing, 5000) == WAIT_OBJECT_0);
	for (int j = 0; j < 128; ++j) tx[j] = out[j] = .75;
	vac_feed(0, 64, signal);
	pump(2);
	vac_input(2, 64, tx);
	for (int j = 0; j < 128; ++j) CHECK(!out[j] && !tx[j]);
	SetEvent(resume_edit);
	CHECK(WaitForSingleObject(thread, 5000) == WAIT_OBJECT_0);
	CloseHandle(thread);
	CloseHandle(editing);
	CloseHandle(resume_edit);
	CHECK(UpdateVacRoute(2, 0, settings, gate, gains) == 1);
	CHECK(VacRouteStats(2, -2, &reads, &writes, &ratio, &ring, &fill, 0) && reads == 2 && writes == 2);
	CHECK(VacRouteStats(2, -2, &reads, &writes, &ratio, &ring, &fill, 1) && !reads && !writes);
	for (int j = 0; j < 128; ++j) signal[j] = in[j] = .25;
	for (int i = 0; i < 50; ++i)
	{
		vac_feed(0, 64, signal);
		pump(2);
		vac_input(2, 64, tx);
	}
	CHECK(fabs(out[0] - .25) < .003 && fabs(tx[0] - .25) < .003);
	CHECK(VacRouteStats(2, -2, &reads, &writes, &ratio, &ring, &fill, 0) && !reads && !writes);
	CloseVacRoute(2);
	CHECK(!VacRouteStats(2, -2, &reads, &writes, &ratio, &ring, &fill, 0));
	printf("Concurrent edit, missed reads and writes, counter reset and audio recovery passed\n");
	return 0;
}

static int transitions(void)
{
	init();
	int under, over, ring, fill, flag;
	double var;
	settings[0] = settings[1] = .050;
	gate[VAC_MAIN] = 2;
	CHECK(start(2, 0, 0) == 1);
	for (int i = 0; i < 100; ++i) pump(2);
	CHECK(VacRouteStats(2, 0, &under, &over, &var, &ring, &fill, 0));
	CHECK(!under && !over && fill == 2400);
	int count = starts;
	for (int t = 0; t < 9600; t += 64)
	{
		// A 40 ms TX burst ends before it leaves the 50 ms buffer.
		SetVacState(t < 1920 || (t >= 2880 && t < 4800), 1);
		for (int j = 0; j < 64; ++j)
			signal[j*2+1] = signal[j*2] = (t < 2880) ? .5 * sin(2 * 3.141592653589793 * 700 * (t+j) / 48000) : 0;
		vac_feed(0, 64, signal);
		pump(2);
		if (t == 1024)
		{
			gains[1] = .3;
			CHECK(UpdateVacRoute(2, 0, settings, gate, gains) == 1);
		}
		for (int j = 0; j < 64; ++j)
		{
			int sample = t + j;
			if (sample < 2300 || sample > 4550) CHECK(fabs(out[2*j]) < .001);
			if (sample > 2600 && sample < 4200)
			{
				double expected = .5 * sin(2 * 3.141592653589793 * 700 * (sample - 2469) / 48000);
				CHECK(fabs(out[2*j] - expected) < .06);
				// Verify the changed right channel on both sides of the buffered gain edge.
				if (sample < 3400 || sample > 3670)
					CHECK(fabs(out[2*j+1] - expected * (sample < 3400 ? 1 : .3)) < .06);
			}
		}
	}
	CHECK(starts == count && !closes);
	// MW0LGE(ai) Test driver measurements without relying on scheduler timing.
	double input_ms, output_ms, load, gap_ms;
	int late;
	pvac[2]->previous_tick -= pvac[2]->timer_frequency / 10;
	CallbackIVAC(in, out, 64, 0, paInputOverflow | paOutputUnderflow, (void *)2);
	CHECK(VacStreamTiming(2, &input_ms, &output_ms, &load, &gap_ms, &late, 0));
	CHECK(input_ms == 2 && output_ms == 3 && load == 12.5 && gap_ms >= 99);
	pvac[2]->late_callbacks = 2;
	CHECK(VacStreamTiming(2, &input_ms, &output_ms, &load, &gap_ms, &late, 1) && !late && !gap_ms);
	CHECK(VacDriverStats(2, &under, &over, 0) == 1 && under == 1 && over == 1);
	CHECK(VacDriverStats(2, &under, &over, 1) == 1 && !under && !over);
	pvac[2]->last_callback -= 5000;
	CHECK(!VacDriverStats(2, &under, &over, 0));
	pump(2);
	fail = 3;
	CHECK(!VacDriverStats(2, &under, &over, 0));
	fail = 0;
	CloseVacRoute(2);
	CHECK(!VacStreamTiming(2, &input_ms, &output_ms, &load, &gap_ms, &late, 0));
	CHECK(start(2, 0, 0) == 1);
	CHECK(VacDriverStats(2, &under, &over, 0) == 1);
	CloseVacRoute(2);
	SetVacState(0, 1);
	gate[0] = 3;
	create_ivac(0, 0, 0, 1, 192000, 48000, 48000, 48000, 48000, 64, 256, 64, 64, block);
	CHECK(start(0, 0, 0) == 1);
	CHECK(StartAudioIVAC(0) == 1);
	SetIVACrun(0, 1);
	for (int i = 0; i < 2400; ++i)
	{
		vac_feed(0, 64, signal);
		pump(0);
		xvacIN(0, tx, 1);
	}
	GetIVACControlFlag(0, 0, &flag);
	CHECK(flag);
	getControlFlag(pvac[0]->rmatchOUT, &flag);
	CHECK(!flag);
	destroy_ivac(0);
	printf("Startup, PTT tail, live gain, driver faults, recovery and active clock flag passed\n");
	return 0;
}

// MW0LGE(ai) Gated blocks must advance the 192 kHz monitor exactly like real
// zeros, including old audio still in flight when the radio changes direction.
static void gated_monitor(void)
{
	init();
	block = 64;
	pcm->xmtr[0].ch_outrate = 192000;
	settings[1] = .010;
	gate[VAC_MON] = 2;
	CHECK(start(2, -1, 0) == 1);
	void* reference = create_rmatchV(256, 64, 192000, 48000, 960, 1.0);
	double expected[128], input_ms, output_ms, load, gap;
	int late, heard = 0, quiet = 0;
	CHECK(VacStreamTiming(2, &input_ms, &output_ms, &load, &gap, &late, 0));
	CHECK(input_ms < 0 && output_ms == 3);
	for (int t = 0; t < 4000; ++t)
	{
		int tx_on = t % 89 < 12;
		SetVacState(tx_on, 0);
		for (int k = 0; k < 512; ++k) signal[k] = .2 * sin((t * 512 + k) * .04);
		vac_pair(VAC_MON, VAC_CW, 256, signal, NULL);
		xrmatchIN(reference, tx_on ? signal : zero);
		pump(2);
		xrmatchOUT(reference, expected);
		CHECK(!memcmp(out, expected, sizeof(expected)));
		if (!tx_on && fabs(out[0]) > .01) ++heard;
		if (!tx_on && !memcmp(out, zero, sizeof(expected))) ++quiet;
	}
	CHECK(heard && quiet);
	destroy_rmatchV(reference);
	CloseVacRoute(2);
	printf("Gated 192 kHz monitor, buffered tails and clock correction sample-identical\n");
}

// MW0LGE(ai) Compare both directions with bare WDSP through clock acquisition.
// At minimum ring sizes report any WDSP overflows and reject added delay or faults.
static void settling(int frames, int ms, int ppm)
{
	init();
	block = frames;
	settings[0] = settings[1] = ms * .001;
	gate[VAC_MAIN] = 3;
	CHECK(start(2, 0, 0) == 1);
	void* reference[2] = {create_rmatchV(64, block, 48000, 48000, ms * 96, 1.0),
		create_rmatchV(block, 64, 48000, 48000, ms * 96, 1.0)};
	double expected[512];
	long long period = 64 * (1000000LL + ppm);
	int sent = 0, read = 0;
	for (int t = 0; t < 31 * 48000; t += block)
	{
		int bound = (int)(((t + block) * 1000000LL + period - 1) / period);
		for (; sent < bound; ++sent)
		{
			signal[0] = sent % 47 == 0 ? .5 : 0;
			signal[1] = sent % 31 == 0 ? -.2 : 0;
			vac_pair(VAC_MAIN, VAC_SUB, 64, signal, NULL);
			xrmatchIN(reference[0], signal);
		}
		in[0] = t % 48000 < block ? .5 : 0;
		pump(2);
		xrmatchIN(reference[1], in);
		xrmatchOUT(reference[0], expected);
		CHECK(!memcmp(out, expected, block * sizeof(complex)));
		for (; read < bound; ++read)
		{
			vac_input(2, 64, tx);
			xrmatchOUT(reference[1], expected);
			CHECK(!memcmp(tx, expected, 64 * sizeof(complex)));
		}
	}
	printf("31s adaptive %df %dms %+dppm, sample-identical to WDSP", frames, ms, ppm);
	for (int j = 0; j < 2; ++j)
	{
		double var;
		int u, o, under, over, cap, fill, drops, active;
		getControlFlag(reference[j], &active);
		CHECK(active);
		getRMatchDiags(reference[j], &u, &o, &var, &cap, &fill);
		CHECK(VacRouteStatsEx(2, -j, &under, &over, &var, &cap, &fill, &drops, 0));
		CHECK(!drops && u == under && o == over);
		if (ms) CHECK(!under && !over);
		printf(" %s U/O %d/%d", j ? "TX" : "RX", u, o);
		destroy_rmatchV(reference[j]);
	}
	printf("\n");
	CloseVacRoute(2);
}

// MW0LGE(ai) A fixed per-callback limit conceals drift until the queue fills.
// Compare equal clocks against evenly spaced callbacks, including fractional periods.
static void batched(int rate, int frames, int batch, int ppm, int ms, int seconds)
{
	init();
	block = frames;
	memset(signal, 0, sizeof(signal));
	settings[1] = ms * .001;
	gate[VAC_MAIN] = 3;
	CHECK(OpenVacRoute(2, 0, -1, 0, rate, block, 0, settings, gate, gains) == 1);
	int under, over, ring, fill, drops, partner, sent = 0, written = 0;
	double ratio, times[3], expected[512];
	long long period = rate * (1000000LL + ppm);
	void* reference = ppm ? NULL : create_rmatchV(64, block, 48000, rate, ms * rate / 500, 1.0);
	for (int t = 0; t < seconds * rate; t += batch * block)
	{
		int bound = (int)(((t + batch * block) * 750000000LL + period - 1) / period);
		for (; sent < bound; ++sent)
		{
			signal[0] = sent % 41 == 0 ? .5 : 0;
			signal[1] = sent % 33 == 0 ? -.3 : 0;
			vac_pair(VAC_MAIN, VAC_SUB, 64, signal, NULL);
		}
		for (int j = 1; j <= batch; ++j)
		{
			pump(2);
			if (reference)
			{
				int target = (int)(((t + j * block) * 750LL + rate - 1) / rate);
				for (; written < target; ++written)
				{
					signal[0] = written % 41 == 0 ? .5 : 0;
					signal[1] = written % 33 == 0 ? -.3 : 0;
					xrmatchIN(reference, signal);
				}
				xrmatchOUT(reference, expected);
				CHECK(!memcmp(out, expected, block * sizeof(complex)));
			}
		}
	}
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &ring, &fill, &drops, &partner, 0, times));
	printf("%ds burst %dHz %df %dms %+dppm U/O %d/%d, drops %d, queue %.2f ms peak %.2f ms\n",
		seconds, rate, block, ms, ppm, under, over, drops, times[1], times[2]);
	// A zero ring retains the WDSP settling limits, without accumulating routing delay.
	double gap = batch * block * 1000.0 / rate;
	CHECK(!under && (!ms || !over) && !drops && times[1] < 1.34 && times[2] >= gap - .001 && times[2] < gap + 3);
	if (reference) destroy_rmatchV(reference);
	CloseVacRoute(2);
}

// MW0LGE(ai) One missing stretch of playback, then ordinary device periods.
// Compare the live route with an uninterrupted clock, including the 3 s handover.
static void recovery(int rate, int frames, int ms, int at, int extra, int fixed, int seconds)
{
	init();
	block = frames;
	memset(gate, 0, sizeof(gate));
	memset(settings, 0, sizeof(settings));
	settings[4] = settings[5] = 1;
	settings[1] = ms * .001;
	settings[13] = fixed;
	gate[VAC_MAIN] = 3;
	CHECK(OpenVacRoute(2, 0, -1, 0, rate, block, 0, settings, gate, gains) == 1);
	void* reference = create_rmatchV(64, block, 48000, rate, (int)(2 * rate * settings[1]), 1.0);
	if (fixed) forceRMatchVar(reference, 1, 1.0);
	double expected[512], ratio, times[3];
	int under, over, cap, fill, drops, partner;
	memset(signal, 0, sizeof(signal));
	int sent = 0;
	for (int t = 0; t < seconds * rate / block; ++t)
	{
		// Distinct impulses on each channel detect a hidden offset after recovery.
		signal[0] = t % 43 == 0 ? .375 : 0;
		signal[1] = t % 37 == 0 ? -.25 : 0;
		if (t == at)
			for (int j = 0; j < extra; ++j) vac_feed(VAC_MAIN, 64, zero);
		int bound = (int)(((t + 1) * block * 750LL + rate - 1) / rate);
		for (; sent < bound; ++sent)
		{
			vac_feed(VAC_MAIN, 64, signal);
			xrmatchIN(reference, signal);
		}
		pump(2);
		xrmatchOUT(reference, expected);
		if (t < at || t > at + (20 + 2 * ms) * rate / (1000 * block))
			CHECK(!memcmp(out, expected, block * sizeof(complex)));
		if (t == at + 2 * max(1, rate / (750 * block)))
		{
			CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 0, times));
			CHECK(drops == extra && !times[1]);
		}
	}
	int ref_under, ref_over, ref_fill;
	double ref_ratio;
	getRMatchDiags(reference, &ref_under, &ref_over, &ref_ratio, &cap, &ref_fill);
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 0, times));
	CHECK(!under && under == ref_under && over == ref_over && fill == ref_fill && ratio == ref_ratio);
	CHECK(!times[1] && drops == extra && times[0] == 1000.0 * ref_fill / rate);
	CHECK(VacRouteStats(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, 0) && over == ref_over + extra);
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 1, times));
	CHECK(!under && !over && !drops && !times[2]);
	printf("%ds recovery %dHz %df %dms %s at %d, retired %d, matching reference, queue 0\n",
		seconds, rate, block, ms, fixed ? "fixed" : "adaptive", at, extra);
	destroy_rmatchV(reference);
	CloseVacRoute(2);
}

// MW0LGE(ai) A driver catching up after one ordinary interval must keep the batch.
static void catch_up(void)
{
	init();
	block = 256;
	memset(gate, 0, sizeof(gate));
	gate[VAC_MAIN] = 3;
	settings[1] = .010;
	settings[13] = 0;
	CHECK(start(2, -1, 0) == 1);
	double ratio, times[3];
	int under, over, cap, fill, drops, partner;
	for (int i = 0; i < 20; ++i) vac_feed(VAC_MAIN, 64, zero);
	pump(2);
	for (int i = 0; i < 4; ++i) vac_feed(VAC_MAIN, 64, zero);
	pump(2);
	vac_path* path = &routes[2].out[VAC_MAIN];
	// Simulate polling after the ring write but before the queue read is published.
	path->transferring_to++;
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 0, times));
	CHECK(times[1] < 0 && times[0] == 10 && !drops);
	path->transferring_to--;
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 0, times));
	CHECK(fabs(times[1] - 64.0 / 3) < 1e-8);
	for (int i = 0; i < 4; ++i) pump(2);
	CHECK(VacRouteTiming(2, VAC_MAIN, &under, &over, &ratio, &cap, &fill, &drops, &partner, 0, times));
	CHECK(!times[1] && !drops && !under && !over && fill == 480);
	CloseVacRoute(2);
	printf("Interleaved batch catch-up and statistics during a transfer passed\n");
}

// MW0LGE(ai) One mock device callback per cable. Report scheduling misses
// separately from sample delay, which must match the baseline exactly.
static HANDLE wake[16], done[16];
static unsigned __stdcall device_callback(void *arg)
{
	double buffer[512];
	int id = (int)(intptr_t)arg;
	for (;;)
	{
		WaitForSingleObject(wake[id], INFINITE);
		if (stop) return 0;
		CallbackIVAC(in, buffer, block, 0, 0, arg);
		SetEvent(done[id]);
	}
}

static int timing(int frames, int count)
{
	HANDLE workers[16];
	LARGE_INTEGER frequency, begin, middle, end;
	double dsp = 0, total = 0;
	int late = 0;
	const int trials = 2000;
	init();
	block = frames;
	for (int j = 0; j < 8; ++j) gate[j] = (j % 3) + 1;
	for (int j = 0; j < 512; ++j) signal[j] = .05 * sin(j * .1);
	pcm->xmtr[0].ch_outrate = 192000;
	settings[0] = settings[1] = .010;
	for (int i = 0; i < count; ++i)
	{
		if (i < 2)
		{
			create_ivac(i, 0, 0, 1, 192000, 48000, 48000, 192000, 48000, 64, 256, 64, 256, block);
			SetIVACrxscale(i, 1);
			SetIVACpreamp(i, 1);
		}
		CHECK(start(i, 0, 0) == 1);
		if (i < 2)
		{
			CHECK(StartAudioIVAC(i) == 1);
			SetIVACrun(i, 1);
		}
		wake[i] = CreateEvent(NULL, FALSE, FALSE, NULL);
		done[i] = CreateEvent(NULL, FALSE, FALSE, NULL);
		CHECK(wake[i] && done[i]);
		workers[i] = (HANDLE)_beginthreadex(NULL, 0, device_callback, (void *)(intptr_t)i, 0, NULL);
		CHECK(workers[i]);
	}
	QueryPerformanceFrequency(&frequency);
	for (int n = -30; n < trials; ++n)
	{
		QueryPerformanceCounter(&begin);
		for (int x = 0; x < block; x += 64)
		{
			SetVacState((n / 90) & 1, 1);
			vac_pair(VAC_MAIN, VAC_SUB, 64, signal, signal);
			VAC_FEED(VAC_RX2, 64, signal);
			vac_pair(VAC_MON, VAC_CW, 256, signal, signal);
			vac_pair(VAC_MIC, VAC_TX, 64, signal, signal);
			VAC_FEED(VAC_SPEAKERS, 64, signal);
			xvacIN(0, tx, 1);
			xvacIN(1, tx, 1);
			vac_input(count - 1, 64, tx);
		}
		QueryPerformanceCounter(&middle);
		for (int i = 0; i < count; ++i) SetEvent(wake[i]);
		CHECK(WaitForMultipleObjects(count, done, TRUE, 2000) == WAIT_OBJECT_0);
		QueryPerformanceCounter(&end);
		if (n >= 0)
		{
			double us = (end.QuadPart - begin.QuadPart) * 1e6 / frequency.QuadPart;
			dsp += (middle.QuadPart - begin.QuadPart) * 1e6 / frequency.QuadPart;
			total += us;
			if (us > block * 1e6 / 48000) ++late;
		}
	}
	printf("%d cables x 8 sources, %d frames: DSP %.1f us, total %.1f us, late %d/%d\n",
	       count, block, dsp / trials, total / trials, late, trials);
	if (late) printf("WARNING: %d callback deadlines missed at %d frames on %d devices\n", late, block, count);
	InterlockedExchange(&stop, 1);
	for (int i = 0; i < count; ++i) SetEvent(wake[i]);
	CHECK(WaitForMultipleObjects(count, workers, TRUE, 2000) == WAIT_OBJECT_0);
	for (int i = 0; i < count; ++i)
	{
		CloseHandle(workers[i]);
		CloseHandle(wake[i]);
		CloseHandle(done[i]);
		if (i < 2) destroy_ivac(i);
		else CloseVacRoute(i);
	}
	return late ? 3 : 0;
}

int main(int argc, char **argv)
{
	// Measured with the pre-vac-rework sources and the same WDSP 2.2.0 build.
	const int baseline[][3] = {{64, 0, 137},    {64, 10, 549},   {128, 5, 309},
	                           {256, 20, 1029}, {512, 30, 1509}, {1024, 50, 2469}};
	if (argc == 2 && !strcmp(argv[1], "stalls")) return stalls();
	if (argc == 2 && !strcmp(argv[1], "contention")) return contention();
	if (argc == 2 && !strcmp(argv[1], "async")) return asynchronous();
	if (argc == 2 && !strcmp(argv[1], "pairing")) return pairing();
	if (argc == 2 && !strcmp(argv[1], "transitions")) return transitions();
	if (argc == 2 && !strcmp(argv[1], "settling"))
	{
		for (int frames = 64; frames <= 256; frames *= 2) settling(frames, 0, 0);
		for (int ppm = -100; ppm <= 100; ppm += 100) settling(64, 5, ppm);
		return 0;
	}
	// MW0LGE(ai) Drive actual device callbacks before, across and after clock acquisition.
	if (argc == 2 && !strcmp(argv[1], "recovery"))
	{
		catch_up();
		recovery(48000, 256, 0, 559, 16, 0, 12);
		recovery(48000, 256, 0, 562, 8, 0, 12);
		recovery(48000, 256, 0, 562, 16, 0, 12);
		recovery(48000, 256, 10, 562, 16, 0, 31);
		recovery(48000, 256, 10, 1500, 16, 0, 31);
		recovery(48000, 256, 10, 562, 16, 1, 60);
		recovery(48000, 256, 10, 600, 4, 1, 12);
		recovery(48000, 128, 5, 1125, 8, 0, 12);
		recovery(48000, 64, 0, 3000, 8, 1, 12);
		recovery(48000, 32, 10, 4500, 16, 1, 8);
		recovery(48000, 8, 0, 18000, 16, 1, 8);
		recovery(44100, 256, 10, 516, 16, 0, 12);
		recovery(48000, 256, 12, 562, 5, 1, 12);
		return 0;
	}
	if (argc == 2 && !strcmp(argv[1], "batched"))
	{
		gated_monitor();
		memset(gate, 0, sizeof(gate));
		batched(48000, 8, 192, 0, 10, 8);
		batched(48000, 32, 48, 0, 10, 8);
		batched(48000, 64, 2, 0, 10, 8);
		batched(44100, 256, 5, 0, 10, 8);
		batched(96000, 128, 24, 0, 10, 8);
		batched(48000, 256, 6, -100, 0, 125);
		for (int ppm = -100; ppm <= 100; ppm += 100)
			for (int ms = 10; ms <= 20; ms += 10)
				batched(48000, 256, 6, ppm, ms, ppm < 0 ? 125 : 31);
		return 0;
	}
	if (argc == 2 && !strcmp(argv[1], "sustained"))
	{
		sustained(0, 64, 48000, 0);
		sustained(1, 256, 48000, 100);
		sustained(0, 256, 48000, -100);
		sustained(0, 128, 44100, 100);
		sustained(1, 256, 96000, -100);
		return 0;
	}
	if (argc == 2 && !strcmp(argv[1], "four64")) return timing(64, 4);
	if (argc == 2 && !strcmp(argv[1], "four256")) return timing(256, 4);
	if (argc == 2 && !strcmp(argv[1], "timing64")) return timing(64, 16);
	if (argc == 2 && !strcmp(argv[1], "timing256")) return timing(256, 16);
	if (argc == 2 && (!strcmp(argv[1], "stress4") || !strcmp(argv[1], "stress")))
	{
		init();
		checks(!strcmp(argv[1], "stress4") ? 4 : 16);
		return 0;
	}
	if (argc == 2 && !strcmp(argv[1], "tx"))
		return transmit();
	for (int mode = 0; mode < 3; mode++)
		for (int i = 0; i < 6; i++)
		{
			memset(gate, 0, sizeof(gate));
			latency(baseline[i][0], baseline[i][1], baseline[i][2], mode);
		}
	return queue_checks();
}
