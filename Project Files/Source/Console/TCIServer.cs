/*  TCIServer.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2020-2026 Richard Samphire MW0LGE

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


// info from
// https://www.codeproject.com/Articles/5733/A-TCP-IP-Server-written-in-C
// https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API/Writing_WebSocket_server
// https://stackoverflow.com/questions/10200910/creating-a-hello-world-websocket-example
// https://github.com/ExpertSDR3/TCI

// from my SunSDR2PRO as reference
// protocol: ExpertSDR3,1.8;
// device: SunSDR2PRO;
// receive_only: false;
// trx_count: 2;
// channels_count: 2;
// vfo_limits: 0.0,160000000.0;
// if_limits: -156250,156250;
// modulations_list: AM,LSB,USB,CW,NFM,WSPR,FT8,FT4,JT65,JT9,RTTY,BPSK,DIGL,DIGU,WFM,DRM;
// iq_samplerate: 48000;
// audio_samplerate: 48000;
// volume: -8;
// mute: false;
// mon_volume: -45;
// mon_enable: false;
// digl_offset: 0;
// digu_offset: 0;
// dds: 0,144559730;
// dds: 1,1950000;
// if:0,0,106320;
// if:0,1,-429530;
// if:1,0,0;
// if:1,1,0;
// vfo: 0,0,144666050;
// vfo: 0,1,144130200;
// vfo: 1,0,1950000;
// vfo: 1,1,1950000;
// modulation: 0,USB;
// modulation: 1,AM;
// agc_mode: 0,normal;
// agc_gain: 0,100;
// agc_mode: 1,normal;
// agc_gain: 1,80;
// rx_filter_band: 0,10,3960;
// rx_filter_band: 1,-3000,3000;
// rx_nb_enable: 0,false;
// rx_nb_param: 0,70,20;
// rx_nb_enable: 1,false;
// rx_nb_param: 1,70,20;
// rx_bin_enable: 0,false;
// rx_bin_enable: 1,false;
// rx_nr_enable: 0,false;
// rx_nr_enable: 1,false;
// rx_anc_enable: 0,false;
// rx_anc_enable: 1,false;
// rx_anf_enable: 0,false;
// rx_anf_enable: 1,false;
// rx_apf_enable: 0,false;
// rx_apf_enable: 1,false;
// rx_dse_enable: 0,false;
// rx_dse_enable: 1,false;
// rx_nf_enable: 0,false;
// rx_nf_enable: 1,false;
// rx_enable: 1,false;
// tx_enable: 0,true;
// tx_enable: 1,true;
// lock:0,false;
// lock:1,false;
// rx_channel_enable: 0,1,false;
// rit_enable: 0,false;
// xit_enable: 0,false;
// split_enable: 0,false;
// rit_offset: 0,0;
// xit_offset: 0,0;
// sql_enable: 0,false;
// sql_level: 0,-80;
// rx_mute: 0,false;
// rx_volume: 0,0,0;
// rx_balance: 0,0,0;
// rx_volume: 0,1,0;
// rx_balance: 0,1,0;
// rx_channel_enable: 1,1,false;
// rit_enable: 1,false;
// xit_enable: 1,false;
// split_enable: 1,false;
// rit_offset: 1,0;
// xit_offset: 1,0;
// sql_enable: 1,false;
// sql_level: 1,-80;
// rx_mute: 1,false;
// rx_volume: 1,0,0;
// rx_balance: 1,0,0;
// rx_volume: 1,1,0;
// rx_balance: 1,1,0;
// cw_macros_speed: 30;
// cw_macros_delay: 10;
// cw_keyer_speed: 30;
// drive: 0,0;
// tune_drive: 0,100;
// drive: 1,50;
// tune_drive: 1,50;
// trx: 0,false;
// tune: 0,false;
// iq_stop: 0;
// trx: 1,false;
// tune: 1,false;
// iq_stop: 1;
// app_focus: false;
// tx_frequency: 1900000;
// stop;
// ready;
//

//from initial connect to ExpertSDR3 version 1.1.7
//protocol: ExpertSDR3,2.0;
//device: SunSDR2PRO;
//receive_only: false;
//trx_count: 2;
//channels_count: 2;
//vfo_limits: 0,160000000;
//if_limits: -19531,19531;
//modulations_list: AM,LSB, USB, CW, NFM, WSPR, FT8, FT4, JT65, JT9, RTTY, BPSK, DIGL, DIGU, WFM, DRM;
//iq_samplerate: 48000;
//audio_samplerate: 48000;
//volume: 0;
//mute: false;
//mon_volume: 0;
//mon_enable: false;
//digl_offset: 0;
//digu_offset: 0;
//dds: 0,3520000;
//dds: 1,3520000;
//if:0,0,0;
//if:0,1,0;
//if:1,0,0;
//if:1,1,0;
//vfo: 0,0,3520000;
//vfo: 0,1,3520000;
//vfo: 1,0,3520000;
//vfo: 1,1,3520000;
//modulation: 0,LSB;
//modulation: 1,LSB;
//agc_mode: 0,normal;
//agc_gain: 0,100;
//agc_mode: 1,normal;
//agc_gain: 1,100;
//rx_filter_band: 0,-3500,-40;
//rx_filter_band: 1,-3500,-40;
//rx_nb_enable: 0,false;
//rx_nb_param: 0,70,20;
//rx_nb_enable: 1,false;
//rx_nb_param: 1,70,20;
//rx_bin_enable: 0,false;
//rx_bin_enable: 1,false;
//rx_nr_enable: 0,false;
//rx_nr_enable: 1,false;
//rx_anc_enable: 0,false;
//rx_anc_enable: 1,false;
//rx_anf_enable: 0,false;
//rx_anf_enable: 1,false;
//rx_apf_enable: 0,false;
//rx_apf_enable: 1,false;
//rx_dse_enable: 0,false;
//rx_dse_enable: 1,false;
//rx_nf_enable: 0,false;
//rx_nf_enable: 1,false;
//rx_enable: 1,false;
//tx_enable: 0,true;
//tx_enable: 1,true;
//lock:0,false;
//lock:1,false;
//rx_channel_enable: 0,1,false;
//rit_enable: 0,false;
//xit_enable: 0,false;
//split_enable: 0,false;
//rit_offset: 0,0;
//xit_offset: 0,0;
//sql_enable: 0,false;
//sql_level: 0,-80;
//rx_mute: 0,false;
//rx_volume: 0,0,0;
//rx_balance: 0,0,0;
//rx_volume: 0,1,0;
//rx_balance: 0,1,0;
//rx_channel_enable: 1,1,false;
//rit_enable: 1,false;
//xit_enable: 1,false;
//split_enable: 1,false;
//rit_offset: 1,0;
//xit_offset: 1,0;
//sql_enable: 1,false;
//sql_level: 1,-80;
//rx_mute: 1,false;
//rx_volume: 1,0,0;
//rx_balance: 1,0,0;
//rx_volume: 1,1,0;
//rx_balance: 1,1,0;
//cw_macros_speed: 30;
//cw_macros_delay: 10;
//cw_keyer_speed: 30;
//drive: 0,0;
//tune_drive: 0,0;
//drive: 1,0;
//tune_drive: 1,0;
//trx: 0,false;
//tune: 0,false;
//iq_stop: 0;
//trx: 1,false;
//tune: 1,false;
//iq_stop: 1;
//app_focus: false;
//tx_frequency: 3520000;
//audio_stream_sample_type: float32;
//audio_stream_channels: 2;
//start;
//vfo_lock: 0,0,false;
//vfo_lock: 0,1,false;
//vfo_lock: 1,0,false;
//vfo_lock: 1,1,false;
//ready;

//from Thetis 2.10.3.9 dev3n5
//protocol: ExpertSDR3,2.0;
//device: SunSDR2PRO;
//receive_only: false;
//trx_count: 2;
//channels_count: 2;
//vfo_limits: 0,61440000;
//if_limits: -192000,192000;
//modulations_list: AM,SAM, DSB, LSB, USB, NFM, FM, DIGL, DIGU, CWL, CWU;
//dds: 0,7074000;
//dds: 1,14026729;
//if:0,0,3532;
//if:0,1,0;
//if:1,1,600;
//if:1,1,600;
//vfo: 0,0,7070468;
//vfo: 0,1,14027329;
//vfo: 1,0,14027329;
//vfo: 1,1,14027329;
//tx_frequency: 7070468;
//tx_frequency_thetis: 7070468,b40m,false,false;    /// THIS HAS CHANGED TO tx_frequency_ex as of 2.10.3.14
//modulation: 0,DIGU;
//modulation: 1,CWU;
//rx_filter_band: 0,0,3000;
//rx_filter_band: 1,475,725;
//rx_enable: 0,true;
//rx_enable: 1,false;
//split_enable: 0,false;
//split_enable: 1,false;
//tx_enable: 0,true;
//tx_enable: 1,false;
//trx: 0,false;
//trx: 1,false;
//tune: 0,false;
//tune: 1,false;
//iq_samplerate: 384000;
//audio_samplerate: 48000;
//audio_stream_sample_type: float32;
//audio_stream_channels: 2;
//audio_stream_samples: 2048;
//tx_stream_audio_buffering: 50;
//mute: false;
//rx_mute: 0,false;
//rx_mute: 1,false;
//mon_enable: false;
//mon_volume: -30.0;
//start;
//ready;


using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.IO;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Globalization;

namespace Thetis
{
    public enum TCICWSpotForce
    {
        CWU = 0,
        CWL,
        DEFAULT = 99
    }

    public enum TCITxStereoInputMode
    {
        Left = 0,
        Right,
        Both
    }

    internal enum TCIStreamType : uint
    {
        IQ_STREAM = 0,
        RX_AUDIO_STREAM = 1,
        TX_AUDIO_STREAM = 2,
        TX_CHRONO = 3,
        LINEOUT_STREAM = 4
    }

    internal enum TCISampleType : uint
    {
        INT16 = 0,
        INT24 = 1,
        INT32 = 2,
        FLOAT32 = 3,
        UINT8 = 4,
        OPUS = 10,
    }

    internal sealed class TCIQueuedTxAudio
    {
        public int Receiver;
        public int SampleRate;
        public TCISampleType SampleType;
        public int Channels;
        public int ComplexSamples;
        public double[] Samples;
    }

    internal sealed class TCIPendingFloatBuffer
    {
        private float[] m_buffer;
        private int m_readIndex;
        private int m_count;

        public TCIPendingFloatBuffer(int initialCapacity = 16)
        {
            m_buffer = new float[Math.Max(16, initialCapacity)];
        }

        public int Count
        {
            get { return m_count; }
        }

        public void Enqueue(float[] source, int sourceOffset, int count)
        {
            if (source == null || count <= 0)
                return;

            ensureCapacity(count);
            Array.Copy(source, sourceOffset, m_buffer, m_readIndex + m_count, count);
            m_count += count;
        }

        public void CopyTo(float[] destination, int destinationOffset, int count)
        {
            if (count <= 0)
                return;

            Array.Copy(m_buffer, m_readIndex, destination, destinationOffset, count);
        }

        public float Peek(int index)
        {
            return m_buffer[m_readIndex + index];
        }

        public void Advance(int count)
        {
            if (count <= 0)
                return;

            if (count >= m_count)
            {
                m_readIndex = 0;
                m_count = 0;
                return;
            }

            m_readIndex += count;
            m_count -= count;

            if (m_count == 0)
            {
                m_readIndex = 0;
            }
            else if (m_readIndex >= m_buffer.Length / 2)
            {
                Array.Copy(m_buffer, m_readIndex, m_buffer, 0, m_count);
                m_readIndex = 0;
            }
        }

        private void ensureCapacity(int additionalCount)
        {
            int requiredCount = m_count + additionalCount;
            if (m_readIndex + requiredCount <= m_buffer.Length)
                return;

            if (requiredCount <= m_buffer.Length)
            {
                Array.Copy(m_buffer, m_readIndex, m_buffer, 0, m_count);
                m_readIndex = 0;
                return;
            }

            int newLength = m_buffer.Length;
            while (newLength < requiredCount)
                newLength *= 2;

            float[] newBuffer = new float[newLength];
            if (m_count > 0)
                Array.Copy(m_buffer, m_readIndex, newBuffer, 0, m_count);

            m_buffer = newBuffer;
            m_readIndex = 0;
        }
    }

    public sealed class clsTCISensorManager
    {
        private sealed class clsRxReadingState
        {
            public double Signal = -200.0;
            public double AvgSignal = -200.0;
            public double PeakBinSignal = -200.0;
            public bool Updated = false;
        }

        private sealed class clsTxReadingState
        {
            public double MicLevelDbm = -200.0;
            public double PowerWatts = 0.0;
            public double PeakPowerWatts = 0.0;
            public double Swr = 1.0;
            public bool Updated = false;
        }

        private readonly object _lock = new object();
        private readonly clsRxReadingState[,] _rxChannelReadings = new clsRxReadingState[2, 2];
        private readonly clsTxReadingState _txReadings = new clsTxReadingState();
        private readonly bool[,] _rxChannelSensorsExEnabled = new bool[2, 2];
        private readonly int[,] _rxChannelSensorsExIntervalMs = new int[2, 2];
        private readonly long[,] _rxChannelSensorsExLastSentTicks = new long[2, 2];
        private bool _rxSensorsEnabled = false;
        private bool _txSensorsEnabled = false;
        private int _rxIntervalMs = 200;
        private int _txIntervalMs = 200;
        private long _rxSensorsLastSentTicks = 0;

        public clsTCISensorManager()
        {
            for (int rx = 0; rx < 2; rx++)
            {
                for (int channel = 0; channel < 2; channel++)
                {
                    _rxChannelReadings[rx, channel] = new clsRxReadingState();
                    _rxChannelSensorsExIntervalMs[rx, channel] = 200;
                }
            }
        }

        private static int clampIntervalMs(int intervalMs)
        {
            if (intervalMs < 30) return 30;
            if (intervalMs > 1000) return 1000;
            return intervalMs;
        }

        public int RxIntervalMs
        {
            get { lock (_lock) return _rxIntervalMs; }
        }

        public int TxIntervalMs
        {
            get { lock (_lock) return _txIntervalMs; }
        }

        public int MinimumRxIntervalMs
        {
            get
            {
                lock (_lock)
                {
                    int intervalMs = _rxSensorsEnabled ? _rxIntervalMs : int.MaxValue;

                    for (int rx = 0; rx < 2; rx++)
                    {
                        for (int channel = 0; channel < 2; channel++)
                        {
                            if (_rxChannelSensorsExEnabled[rx, channel] && _rxChannelSensorsExIntervalMs[rx, channel] < intervalMs)
                                intervalMs = _rxChannelSensorsExIntervalMs[rx, channel];
                        }
                    }

                    return intervalMs;
                }
            }
        }

        public bool RxSensorsEnabled
        {
            get { lock (_lock) return _rxSensorsEnabled; }
        }

        public bool TxSensorsEnabled
        {
            get { lock (_lock) return _txSensorsEnabled; }
        }

        public void ConfigureRxSensors(bool enabled, int intervalMs)
        {
            lock (_lock)
            {
                _rxSensorsEnabled = enabled;
                _rxIntervalMs = clampIntervalMs(intervalMs);
                _rxSensorsLastSentTicks = 0;
                for (int rx = 0; rx < 2; rx++)
                {
                    for (int channel = 0; channel < 2; channel++)
                    {
                        clsRxReadingState state = _rxChannelReadings[rx, channel];
                        state.Updated = false;
                    }
                }
            }
        }

        public void ConfigureRxChannelSensorsEx(int receiver, int channel, bool enabled, int intervalMs)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return;

                _rxChannelSensorsExEnabled[receiver, channel] = enabled;
                _rxChannelSensorsExIntervalMs[receiver, channel] = clampIntervalMs(intervalMs);
                _rxChannelSensorsExLastSentTicks[receiver, channel] = 0;
                if (enabled)
                    _rxChannelReadings[receiver, channel].Updated = false;
            }
        }

        public void ConfigureTxSensors(bool enabled, int intervalMs)
        {
            lock (_lock)
            {
                _txSensorsEnabled = enabled;
                _txIntervalMs = clampIntervalMs(intervalMs);
                _txReadings.Updated = false;
            }
        }

        public bool RequiresRxChannelUpdate(int receiver, int channel)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return false;
                if (!_rxSensorsEnabled && !_rxChannelSensorsExEnabled[receiver, channel]) return false;

                clsRxReadingState state = _rxChannelReadings[receiver, channel];
                return !state.Updated;
            }
        }

        public bool RequiresTxUpdate()
        {
            lock (_lock)
            {
                return _txSensorsEnabled && !_txReadings.Updated;
            }
        }

        public bool SensorRequiresUpdate(int receiver, Reading reading)
        {
            lock (_lock)
            {
                switch (reading)
                {
                    case Reading.AVG_SIGNAL_STRENGTH:
                    case Reading.SIGNAL_MAX_BIN:
                    case Reading.SIGNAL_STRENGTH:
                        {
                            int rx = receiver - 1;
                            if (rx < 0 || rx > 1) return false;
                            clsRxReadingState state = _rxChannelReadings[rx, 0];
                            return (_rxSensorsEnabled || _rxChannelSensorsExEnabled[rx, 0]) && !state.Updated;
                        }
                    case Reading.MIC:
                    case Reading.PWR:
                    case Reading.SWR:
                        return _txSensorsEnabled && !_txReadings.Updated;
                    default:
                        return false;
                }
            }
        }

        public void SetRxChannelReading(int receiver, int channel, double signal, double avg_signal, double peak_bin_signal)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return;

                clsRxReadingState state = _rxChannelReadings[receiver, channel];
                state.Signal = signal;
                state.AvgSignal = avg_signal;
                state.PeakBinSignal = peak_bin_signal;
                state.Updated = true;
            }
        }

        public void SetTxReadings(double micLevelDbm, double powerWatts, double peakPowerWatts, double swr)
        {
            lock (_lock)
            {
                _txReadings.MicLevelDbm = micLevelDbm;
                _txReadings.PowerWatts = powerWatts;
                _txReadings.PeakPowerWatts = peakPowerWatts;
                _txReadings.Swr = swr;
                _txReadings.Updated = true;
            }
        }

        public bool TryGetRxChannelReadingForSend(int receiver, int channel, out double signal, out double avg_signal, out double peak_bin_signal)
        {
            lock (_lock)
            {
                signal = -200.0;
                avg_signal = -200.0;
                peak_bin_signal = -200.0;
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return false;

                clsRxReadingState state = _rxChannelReadings[receiver, channel];
                if (!state.Updated) return false;

                signal = state.Signal;
                avg_signal = state.AvgSignal;
                peak_bin_signal = state.PeakBinSignal;
                return true;
            }
        }

        public void ConsumeRxChannelReading(int receiver, int channel)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return;

                clsRxReadingState state = _rxChannelReadings[receiver, channel];
                state.Updated = false;
            }
        }

        public bool IsRxSensorsDue(long nowTicks)
        {
            lock (_lock)
            {
                if (!_rxSensorsEnabled) return false;
                if (_rxSensorsLastSentTicks == 0) return true;
                return new TimeSpan(nowTicks - _rxSensorsLastSentTicks).TotalMilliseconds >= _rxIntervalMs;
            }
        }

        public void MarkRxSensorsSent(long nowTicks)
        {
            lock (_lock)
            {
                _rxSensorsLastSentTicks = nowTicks;
            }
        }

        public bool IsRxChannelSensorsExDue(int receiver, int channel, long nowTicks)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return false;
                if (!_rxChannelSensorsExEnabled[receiver, channel]) return false;
                if (_rxChannelSensorsExLastSentTicks[receiver, channel] == 0) return true;
                return new TimeSpan(nowTicks - _rxChannelSensorsExLastSentTicks[receiver, channel]).TotalMilliseconds >= _rxChannelSensorsExIntervalMs[receiver, channel];
            }
        }

        public void MarkRxChannelSensorsExSent(int receiver, int channel, long nowTicks)
        {
            lock (_lock)
            {
                if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return;
                _rxChannelSensorsExLastSentTicks[receiver, channel] = nowTicks;
            }
        }

        public bool TryGetTxReadingsForSend(out double micLevelDbm, out double powerWatts, out double peakPowerWatts, out double swr)
        {
            lock (_lock)
            {
                micLevelDbm = -200.0;
                powerWatts = 0.0;
                peakPowerWatts = 0.0;
                swr = 1.0;

                if (!_txSensorsEnabled || !_txReadings.Updated) return false;

                micLevelDbm = _txReadings.MicLevelDbm;
                powerWatts = _txReadings.PowerWatts;
                peakPowerWatts = _txReadings.PeakPowerWatts;
                swr = _txReadings.Swr;
                return true;
            }
        }

        public void ConsumeTxReadings()
        {
            lock (_lock)
            {
                _txReadings.Updated = false;
            }
        }
    }

    public class TCPIPtciSocketListener
    {
        private enum TCIOutboundPriority
        {
            Urgent = 0,
            Binary = 1,
            Control = 2
        }

        private const int SOCKET_READ_TIMEOUT_MS = 250;
        private const int SOCKET_READ_BUFFER_SIZE = 8192;
        private sealed class TCIOutboundFrame
        {
            public byte[] Frame;
            public string LogText;
        }

        private sealed class TCIRxAudioResamplerState
        {
            public int InputRate;
            public int OutputRate;
            public IntPtr LeftResampler = IntPtr.Zero;
            public IntPtr RightResampler = IntPtr.Zero;
        }

        private sealed class TCIDisplaySubscription
        {
            public int Receiver;
            public int Pixels;
            public int FrameRate;
            public int FFTSize;
            public int WindowType;
            public int DetectorType;
            public int AverageMode;
            public float AverageTimeMs;
            public bool NormOneHz;
            public float MinDbm;
            public float MaxDbm;
            public double ZoomSlider;
            public double PanSlider;
            public bool HasZoomCentreFrequency;
            public bool ZoomCentreTracksReceiverCentre;
            public double ZoomCentreFrequencyHz;
            public double ZoomCentreOffsetHz;
            public int LastDataIndex;
            public int LastHzLeft;
            public int LastHzSpan;
            public float[] PixelBuffer;
            public clsDisplayCompression.Settings DisplayCompressionSettings;
            public clsDisplayCompression.State DisplayCompressionState;
        }

        private sealed class TCIDisplayPayloadWork
        {
            public TCIDisplaySubscription Subscription;
            public int Receiver;
            public float[] Pixels;
            public int PixelCount;
            public float MinDbm;
            public float MaxDbm;
            public clsDisplayCompression.Settings DisplaySettings;
            public clsDisplayCompression.State DisplayState;
            public int HzLeft;
            public int HzSpan;
            public int DataIndex;
        }

        //
        public delegate void ClientConnected();
        public delegate void ClientDisconnected();
        public delegate void ClientError(SocketException se);
        public ClientConnected ClientConnectedHandlers;
        public ClientDisconnected ClientDisconnectedHandlers;
        public ClientError ClientErrorHandlers;
        //

        public struct VFOData
        {
            public double freqMHz;
            public int offsetHz;
            public double centreMHz;
            public int chan;
            public int duplicate_tochan;
            public bool replace_if_duplicated;
            public bool cen;
            public int rx;
            public bool sendIF;

            //bespoke for tx info only
            public bool SendTXInfo;
            public Band TXfreqBand;
            public bool RX2EnabledForTX;
            public bool TXVFOB;
        }

        private Console _console;
        private TcpClient m_client = null;
        private Stream m_stream = null;
        private bool m_stopClient = false;
        private bool m_disconnected = false;
        private int m_disconnectNotified = 0;
        private Thread m_clientListenerThread = null;
        private bool m_markedForDeletion = false;
        private bool m_bWebSocket = false;
        private Thread m_VFODataThread = null;
        private Thread m_sendThread = null;
        private Thread m_displayThread = null;
        private TCPIPtciServer m_server = null;
        private int m_nRateLimit;
        private LinkedList<VFOData> m_vfoDataList = new LinkedList<VFOData>();
        private List<byte> _m_buffer = new List<byte>();
        private Stopwatch m_swVFO = new Stopwatch();
        private System.Threading.Timer m_tmVFOtimer;
        private Stopwatch m_swCentre = new Stopwatch();
        private System.Threading.Timer m_tmCentretimer;
        private Stopwatch m_swTXFrequency = new Stopwatch();
        private System.Threading.Timer m_tmTXFrequency;
        private readonly object m_objStreamLock = new object();
        private readonly object m_objOutboundLock = new object();
        private readonly object m_objTxQueueLock = new object();
        private readonly object m_objRxAudioLock = new object();
        private readonly object m_objAudioCompressionLock = new object();
        private readonly object m_objDisplayCompressionLock = new object();
        private const int MAX_TX_AUDIO_QUEUE_BLOCKS = 64;
        private const int MAX_TX_AUDIO_QUEUE_COMPLEX_SAMPLES = 96000;
        private readonly AutoResetEvent m_outboundFrameEvent = new AutoResetEvent(false);
        private readonly AutoResetEvent m_displayFrameEvent = new AutoResetEvent(false);
        private readonly HashSet<int> m_iqStreamEnabled = new HashSet<int>();
        private readonly HashSet<int> m_audioStreamEnabled = new HashSet<int>();
        private readonly Queue<TCIQueuedTxAudio> m_txAudioQueue = new Queue<TCIQueuedTxAudio>();
        private readonly Queue<TCIOutboundFrame> m_outboundUrgentFrames = new Queue<TCIOutboundFrame>();
        private readonly Queue<TCIOutboundFrame> m_outboundBinaryFrames = new Queue<TCIOutboundFrame>();
        private readonly Queue<TCIOutboundFrame> m_outboundControlFrames = new Queue<TCIOutboundFrame>();
        private readonly Queue<string> m_outboundCoalescedOrder = new Queue<string>();
        private readonly HashSet<string> m_outboundCoalescedKeys = new HashSet<string>();
        private readonly Dictionary<string, TCIOutboundFrame> m_outboundCoalescedFrames = new Dictionary<string, TCIOutboundFrame>();
        private readonly Dictionary<int, TCIPendingFloatBuffer> m_rxAudioLeftPending = new Dictionary<int, TCIPendingFloatBuffer>();
        private readonly Dictionary<int, TCIPendingFloatBuffer> m_rxAudioRightPending = new Dictionary<int, TCIPendingFloatBuffer>();
        private readonly Dictionary<int, TCIRxAudioResamplerState> m_rxAudioResamplers = new Dictionary<int, TCIRxAudioResamplerState>();
        private readonly Dictionary<int, TCIDisplaySubscription> m_displaySubscriptions = new Dictionary<int, TCIDisplaySubscription>();
        private readonly clsAudioCompression m_audioCompression = new clsAudioCompression();
        private readonly clsAudioCompression.OpusSettings m_audioOpusSettings = new clsAudioCompression.OpusSettings();
        private readonly clsDisplayCompression m_displayCompression = new clsDisplayCompression();
        private bool m_audioCompressionDisposed = false;
        private int[] m_hwSampleRate = new int[] { 48000, 48000 };
        private int m_audioSampleRate = 48000;
        private TCISampleType m_audioSampleType = TCISampleType.FLOAT32;
        private TCIAudioCodec m_audioCodec = TCIAudioCodec.PCM;
        private int m_audioStreamChannels = 2;
        private int m_audioStreamSamples = 2048;
        private bool m_audioStreamSamplesExplicitlySet = false;
        private int m_txStreamAudioBufferingMs = 50;
        private bool m_txUsesTCIAudio = false;
        private bool m_tciPttActive = false;
        private int m_txQueuedComplexSamples = 0;
        private int m_audioReconfigurationDepth = 0;
        private bool m_audioResetPending = false;
        private bool m_txAudioClearPending = false;
        private bool m_seenModernTxAudioNegotiation = false;
        private readonly bool m_secureConnection = false;
        private readonly string m_authConnectionId = Guid.NewGuid().ToString("N");
        private bool m_authenticationRequired = false;
        private bool m_configuredAuthenticationRequired = false;
        private bool m_authenticated = false;
        private string m_effectiveClientIp = "unknown";
        private readonly clsTCISensorManager m_sensorManager = new clsTCISensorManager();
        private clsSpectrumProcessor m_spectrumProcessor = null;
        private System.Threading.Timer m_tmRxSensors;
        private System.Threading.Timer m_tmTxSensors;
        public TCPIPtciSocketListener(TcpClient client, Console c, TCPIPtciServer server, int rateLimit)
            : this(client, c, server, rateLimit, client.GetStream(), false)
        {
        }
        public TCPIPtciSocketListener(TcpClient client, Console c, TCPIPtciServer server, int rateLimit, Stream stream)
            : this(client, c, server, rateLimit, stream, stream is SslStream)
        {
        }
        public TCPIPtciSocketListener(TcpClient client, Console c, TCPIPtciServer server, int rateLimit, Stream stream, bool secureConnection)
            : this(client, c, server, rateLimit, stream, secureConnection, server != null && server.IsAuthenticationRequired(secureConnection))
        {
        }
        public TCPIPtciSocketListener(TcpClient client, Console c, TCPIPtciServer server, int rateLimit, Stream stream, bool secureConnection, bool authenticationRequired)
        {
            _console = c;
            m_nRateLimit = rateLimit;
            m_server = server;
            m_client = client;
            m_secureConnection = secureConnection;
            m_authenticationRequired = authenticationRequired;
            m_configuredAuthenticationRequired = authenticationRequired;
            m_effectiveClientIp = getDirectClientIp();
            m_client.ReceiveTimeout = 0;
            m_stream = stream;
            if (m_stream != null && m_stream.CanTimeout)
                m_stream.ReadTimeout = SOCKET_READ_TIMEOUT_MS;
            m_audioStreamSamples = getDefaultAudioStreamSamples(m_audioSampleRate);
            for (int i = 0; i < m_hwSampleRate.Length; i++)
            {
                m_hwSampleRate[i] = cmaster.GetInputRate(0, i);
            }
        }
        ~TCPIPtciSocketListener()
        {
            StopSocketListener();
        }
        private void spectrumProcessorFrameAvailable()
        {
            m_outboundFrameEvent.Set();
            m_displayFrameEvent.Set();
        }
        private Console consoleThreadSafe
        {
            get
            {
                if (_console == null) return null;

                if (_console.InvokeRequired)
                {
                    return (Console)_console.Invoke(new Func<Console>(() => _console.ThreadSafeTCIAccessor));
                }
                else
                    return _console.ThreadSafeTCIAccessor;
            }
        }
        //
        public void ClickedOnSpot(string callsign, long frequency, int rx = -1, int chan = -1)
        {
            if (rx == -1 || chan == -1)
            {
                sendClickedOnSpot(callsign, frequency);
            }
            else
            {
                sendClickedOnSpotRX(rx - 1, chan, callsign, frequency);
            }
        }
        public void ThetisFocusChange(bool focus)
        {
            if (m_disconnected) return;
            sendAppFocus(focus);
        }
        public void RX2EnabledChange(bool enabled)
        {
            if (m_disconnected) return;
            sendRXEnable(1, enabled);
            sendTXEnable(1, enabled && !consoleThreadSafe.MOX);
        }
        public void HWSampleRateChange(int rx, int oldSampleRate, int newSampleRate)
        {
            if (m_disconnected) return;

            int publishedRate;
            int halfSample;
            lock (m_objStreamLock)
            {
                int index = rx - 1;
                if (index >= 0 && index < m_hwSampleRate.Length)
                    m_hwSampleRate[index] = newSampleRate;

                publishedRate = getPublishedIQSampleRateLocked();

                int rx1SampleRate = 48000;
                if (m_hwSampleRate != null && m_hwSampleRate.Length > 0 && m_hwSampleRate[0] > 0)
                    rx1SampleRate = m_hwSampleRate[0];

                halfSample = rx1SampleRate / 2;
            }

            sendIQSampleRate(publishedRate);

            //sendIFLimits(-halfSample, halfSample);
            sendIFLimits(-halfSample, halfSample); // sadly this is global in tci, so use rx1
        }
        public void DuplexChange(int rx, bool enabled)
        {
            if (m_disconnected) return;
            sendDuplex(rx -1, enabled);
        }
        public void PureSignalAutoAChange(int rx, bool enabled)
        {
            if (m_disconnected) return;
            sendPureSignalAuto(enabled); // ignore the rx, it is global tx setting anyway
        }
        internal bool RequiresRxSensorUpdate(int receiver, int channel)
        {
            return m_sensorManager.RequiresRxChannelUpdate(receiver, channel);
        }

        internal bool SensorRequiresUpdate(int receiver, Reading reading)
        {
            return m_sensorManager.SensorRequiresUpdate(receiver, reading);
        }

        internal bool RequiresTxSensorUpdate()
        {
            return m_sensorManager.RequiresTxUpdate();
        }

        internal void MeterReadingsChanged(int rx, bool tx, ref Dictionary<Reading, float> readings)
        {
            if (readings == null) return;

            if (tx)
            {
                if (readings.TryGetValue(Reading.MIC, out float micLevel) &&
                    readings.TryGetValue(Reading.PWR, out float power) &&
                    readings.TryGetValue(Reading.SWR, out float swr))
                {
                    m_sensorManager.SetTxReadings(micLevel, power, power, swr);
                }

                return;
            }

            int receiver = rx - 1;
            if (receiver < 0 || receiver > 1) return;

            if (readings.TryGetValue(Reading.SIGNAL_STRENGTH, out float signal) && readings.TryGetValue(Reading.AVG_SIGNAL_STRENGTH, out float avg_signal) && readings.TryGetValue(Reading.SIGNAL_MAX_BIN, out float peak_bin_signal))
            {
                m_sensorManager.SetRxChannelReading(receiver, 0, signal, avg_signal, peak_bin_signal);
            }
        }

        internal int MinimumRequiredRxSensorInterval()
        {
            return m_sensorManager.MinimumRxIntervalMs;
        }

        internal int MinimumRequiredTxSensorInterval()
        {
            return m_sensorManager.TxSensorsEnabled ? m_sensorManager.TxIntervalMs : int.MaxValue;
        }

        private int getPublishedIQSampleRate()
        {
            lock (m_objStreamLock)
            {
                return getPublishedIQSampleRateLocked();
            }
        }

        private int getPublishedIQSampleRateLocked()
        {
            int maxRate = 48000;
            for (int i = 0; i < m_hwSampleRate.Length; i++)
            {
                if (m_hwSampleRate[i] > maxRate)
                    maxRate = m_hwSampleRate[i];
            }

            return Math.Min(maxRate, 384000);
        }

        private unsafe void destroyRxAudioResamplerState(TCIRxAudioResamplerState state)
        {
            if (state == null)
                return;

            if (state.LeftResampler != IntPtr.Zero)
            {
                WDSP.destroy_resampleFV(state.LeftResampler.ToPointer());
                state.LeftResampler = IntPtr.Zero;
            }

            if (state.RightResampler != IntPtr.Zero)
            {
                WDSP.destroy_resampleFV(state.RightResampler.ToPointer());
                state.RightResampler = IntPtr.Zero;
            }

            state.InputRate = 0;
            state.OutputRate = 0;
        }

        private void clearRxAudioStateForReceiver(int receiver)
        {
            lock (m_objRxAudioLock)
            {
                m_rxAudioLeftPending.Remove(receiver);
                m_rxAudioRightPending.Remove(receiver);

                if (m_rxAudioResamplers.TryGetValue(receiver, out TCIRxAudioResamplerState state))
                {
                    destroyRxAudioResamplerState(state);
                    m_rxAudioResamplers.Remove(receiver);
                }
            }
        }

        private void clearRxAudioStreamState()
        {
            lock (m_objRxAudioLock)
            {
                m_rxAudioLeftPending.Clear();
                m_rxAudioRightPending.Clear();

                foreach (TCIRxAudioResamplerState state in m_rxAudioResamplers.Values)
                    destroyRxAudioResamplerState(state);

                m_rxAudioResamplers.Clear();
            }

            resetAudioCompressionState();
        }

        private unsafe int resampleRxAudioSamples(int receiver, int inputRate, int targetRate, float[] left, float[] right, int samples, out float[] leftOut, out float[] rightOut, out bool resampled)
        {
            leftOut = left;
            if (right != null)
                rightOut = right;
            else
                rightOut = left;
            resampled = false;

            if (left == null || samples <= 0)
                return 0;

            if (inputRate <= 0 || targetRate <= 0 || inputRate == targetRate)
                return Math.Min(samples, left.Length);

            if (!m_rxAudioResamplers.TryGetValue(receiver, out TCIRxAudioResamplerState state))
            {
                state = new TCIRxAudioResamplerState();
                m_rxAudioResamplers[receiver] = state;
            }

            if (state.LeftResampler == IntPtr.Zero ||
                state.RightResampler == IntPtr.Zero ||
                state.InputRate != inputRate ||
                state.OutputRate != targetRate)
            {
                destroyRxAudioResamplerState(state);
                state.LeftResampler = (IntPtr)WDSP.create_resampleFV(inputRate, targetRate);
                state.RightResampler = (IntPtr)WDSP.create_resampleFV(inputRate, targetRate);
                state.InputRate = inputRate;
                state.OutputRate = targetRate;
            }

            if (state.LeftResampler == IntPtr.Zero || state.RightResampler == IntPtr.Zero)
                return Math.Min(samples, left.Length);

            float[] rightSource = right;
            if (rightSource == null || rightSource.Length < samples)
            {
                rightSource = new float[samples];
                int copied = 0;
                if (right != null && right.Length > 0)
                {
                    copied = Math.Min(samples, right.Length);
                    Array.Copy(right, 0, rightSource, 0, copied);
                }

                if (copied < samples)
                    Array.Copy(left, copied, rightSource, copied, samples - copied);
            }

            int maxOutputSamples = Math.Max(
                samples + 64,
                (int)Math.Ceiling((double)samples * targetRate / inputRate) + 64);

            float[] leftOutput = new float[maxOutputSamples];
            float[] rightOutput = new float[maxOutputSamples];
            int leftOutputSamples = 0;
            int rightOutputSamples = 0;

            fixed (float* pLeftInput = left)
            fixed (float* pRightInput = rightSource)
            fixed (float* pLeftOutput = leftOutput)
            fixed (float* pRightOutput = rightOutput)
            {
                WDSP.xresampleFV(pLeftInput, pLeftOutput, samples, &leftOutputSamples, state.LeftResampler.ToPointer());
                WDSP.xresampleFV(pRightInput, pRightOutput, samples, &rightOutputSamples, state.RightResampler.ToPointer());
            }

            int outputSamples = Math.Min(leftOutputSamples, rightOutputSamples);
            if (outputSamples <= 0)
            {
                leftOut = Array.Empty<float>();
                rightOut = Array.Empty<float>();
                return 0;
            }

            if (outputSamples != leftOutput.Length)
            {
                float[] resizedLeft = new float[outputSamples];
                float[] resizedRight = new float[outputSamples];
                Array.Copy(leftOutput, resizedLeft, outputSamples);
                Array.Copy(rightOutput, resizedRight, outputSamples);
                leftOutput = resizedLeft;
                rightOutput = resizedRight;
            }

            leftOut = leftOutput;
            rightOut = rightOutput;
            resampled = true;
            return outputSamples;
        }

        public void DrivePowerChange(int rx, int newPower, bool tune)
        {
            if (m_disconnected) return;
            if (tune)
                sendTunePower(rx - 1, newPower);
            else
                sendDrivePower(rx - 1, newPower);
        }
        public void TuneChange(int rx, bool oldTune, bool newTune)
        {
            if (m_disconnected) return;
            sendTune(rx - 1, newTune);
        }
        public void TwoToneChange(int rx, bool oldTwoTone, bool newTwoTone)
        {
            if (m_disconnected) return;
            sendTwoTone(rx - 1, newTwoTone);
        }
        public void SplitChange(int rx, bool newSplit)
        {
            if (m_disconnected) return;
            bool bSplit = consoleThreadSafe.VFOSplit;
            sendSplit(rx - 1, bSplit);
        }
        public void MuteChanged(int rx, bool newState)
        {
            if (m_disconnected) return;
            sendMute(consoleThreadSafe.MUT || (consoleThreadSafe.RX2Enabled && consoleThreadSafe.MUT2));
            sendMuteRX(rx - 1, newState);
        }
        public void AnfChanged(int rx, bool newState)
        {
            if (m_disconnected) return;
            sendAnfEnable(rx - 1, newState);
        }
        public void RxAfGainChanged(int rx, bool is_subrx, int gain)
        {
            if (m_disconnected) return;
            int chan = is_subrx ? 1 : 0;
            double db = audioGainToDb(gain / 100f);
            sendRxVolume(rx - 1, chan, db);
        }
        public void CTUNChanged(int rx, bool enabled)
        {
            updateIF(rx - 1, 0);
            updateIF(rx - 1, 1);
            if (m_disconnected) return;
            sendCTUN(rx - 1, enabled);
            updateDisplayZoomCentreTrackingMode(rx - 1);
        }
        public void VFOSyncChanged(bool enabled)
        {
            if (m_disconnected) return;
            sendVFOSyncEx(enabled);
        }
        public void FMDeviationChanged(int rx, int deviationHz)
        {
            if (m_disconnected) return;
            sendFMDeviationEx(rx - 1, deviationHz);
        }
        public void AGCModeChanged(int rx, AGCMode mode)
        {
            if (m_disconnected) return;
            sendAgcMode(rx - 1, mode);
        }
        public void AGCAutoChanged(int rx, bool enabled)
        {
            if (m_disconnected) return;
            sendAgcAutoEx(rx - 1, enabled);
        }
        public void CalibrationChanged(int rx)
        {
            if (m_disconnected) return;

            float meter_offset;
            float display_offset;
            float xvtr_gain_offset;
            float offset_6m;
            float tx_display_offset;

            meter_offset = rx == 0 ? consoleThreadSafe.RX1MeterCalOffset : consoleThreadSafe.RX2MeterCalOffset;
            display_offset = rx == 0 ? consoleThreadSafe.RX1DisplayCalOffset : consoleThreadSafe.RX2DisplayCalOffset;
            xvtr_gain_offset = rx == 0 ? consoleThreadSafe.RX1XVTRGainOffset : consoleThreadSafe.RX2XVTRGainOffset;
            offset_6m = rx == 0 ? consoleThreadSafe.RX6mGainOffset_RX1 : consoleThreadSafe.RX6mGainOffset_RX2;
            tx_display_offset = consoleThreadSafe.TXDisplayCalOffset;

            sendCalibration(rx, meter_offset, display_offset, xvtr_gain_offset, offset_6m, tx_display_offset);
        }
        public void MicGainChanged(int rx, bool muted, double gain_db, double gain_scalar, int min_db, int max_db)
        {
            if (m_disconnected) return;
            sendMicGain(rx, muted, gain_db, min_db, max_db);
        }
        public void CwPitchChanged(int pitch)
        {
            if (m_disconnected) return;
            sendCwPitch(pitch);
        }
        public void MONChanged(bool newState)
        {
            if (m_disconnected) return;
            sendMONEnable(newState);
        }
        public void MONVolumeChanged(int newVolume)
        {
            if (m_disconnected) return;
            sendMONVolume(linearToDbVolume(newVolume));
        }
        public void VolumeChanged(int newVolume)
        {
            if (m_disconnected) return;
            sendVolume(linearToDbVolume(newVolume));
        }
        public void BalanceChanged(int rx, bool is_subrx, int newBalance)
        {
            if (m_disconnected) return;
            int chan = is_subrx ? 1 : 0;
            double balance = 40.0 - (newBalance * 0.8);
            sendRxBalance(rx - 1, chan, balance);
        }
        public void RxStepAttChanged(int rx, int attenuation)
        {
            if (m_disconnected) return;
            sendRxStepAttEx(rx - 1, attenuation);
        }
        public void RxPreampAttChanged(int rx, PreampMode preamp_mode)
        {
            if (m_disconnected) return;

            int attenuation = preampModeToAttenuation(preamp_mode);
            sendRxPreampAttEx(rx - 1, -attenuation);
        }
        public void RxStepAttEnabledChanged(int rx, bool enabled)
        {
            if (m_disconnected) return;
            sendRxStepAttEnabledEx(rx - 1, enabled);
        }
        public void AGCGainChanged(int rx, int newGain)
        {
            if (m_disconnected) return;
            sendAgcGain(rx - 1, newGain);
        }
        public void RITChanged(bool newState)
        {
            if (m_disconnected) return;
            sendRITEnable(0, newState);
            sendRITEnable(1, newState);
        }
        public void XITChanged(bool newState)
        {
            if (m_disconnected) return;
            sendXITEnable(0, newState);
            sendXITEnable(1, newState);
        }
        public void RITValueChanged(int newValue)
        {
            if (m_disconnected) return;
            sendRITOffset(0, newValue);
            sendRITOffset(1, newValue);
        }
        public void XITValueChanged(int newValue)
        {
            if (m_disconnected) return;
            sendXITOffset(0, newValue);
            sendXITOffset(1, newValue);
        }
        public void CwMacrosSpeedChanged(int newSpeed)
        {
            if (m_disconnected) return;
            sendCwMacrosSpeed(newSpeed);
        }
        public void CwMacrosDelayChanged(int newDelay)
        {
            if (m_disconnected) return;
            sendCwMacrosDelay(newDelay);
        }
        public void CwKeyerSpeedChanged(int newSpeed)
        {
            if (m_disconnected) return;
            sendCwKeyerSpeed(newSpeed);
        }
        public void CwMacrosEmpty(int rx)
        {
            if (m_disconnected) return;
            sendCwMacrosEmpty(rx);
        }
        public void CwCallsignSent(string callsign)
        {
            if (m_disconnected) return;
            sendCallsignSend(callsign);
        }
        public void NBChanged(int rx, int newNB)
        {
            if (m_disconnected) return;
            bool enabled = newNB > 0;
            sendNBEnable(rx - 1, enabled, false, newNB);
            sendNBEnable(rx - 1, enabled, true, newNB);
        }
        public void SNBChanged(int rx, bool enabled)
        {
            if (m_disconnected) return;
            sendSNBEnable(rx - 1, enabled);
        }
        public void NRChanged(int rx, int newNR)
        {
            if (m_disconnected) return;
            bool enabled = newNR > 0;
            sendNREnable(rx - 1, enabled, false, newNR);
            sendNREnable(rx - 1, enabled, true, newNR);
        }
        public void BinChanged(int rx, bool newState)
        {
            if (m_disconnected) return;
            sendRxBinEnable(rx - 1, newState);
        }
        public void LockChanged(int rx, bool newState)
        {
            if (m_disconnected) return;
            sendLock(rx - 1, newState);
        }
        public void VFOLocksChanged()
        {
            if (m_disconnected) return;
            sendAllVFOLocks();
        }
        public void SqlStateChanged(int rx, SquelchState newState)
        {
            if (m_disconnected) return;
            sendSqlEnable(rx - 1, newState != SquelchState.OFF);
            sendSqlEnableEx(rx - 1, newState);
        }
        public void SqlLevelChanged(int rx, int newValue)
        {
            if (m_disconnected) return;
            sendSqlLevel(rx - 1, newValue);
        }
        public void ApfChanged(int rx, bool newState)
        {
            if (m_disconnected) return;
            sendRxApfEnable(rx - 1, newState);
        }
        public void NfChanged(bool newState)
        {
            if (m_disconnected) return;
            sendRxNfEnable(0, newState);
            sendRxNfEnable(1, newState);
        }
        public void DiglOffsetChanged(int newValue)
        {
            if (m_disconnected) return;
            sendDiglOffset(newValue);
        }
        public void DiguOffsetChanged(int newValue)
        {
            if (m_disconnected) return;
            sendDiguOffset(newValue);
        }
        public void TXFrequencyChanged(long new_frequency, Band new_band, bool rx2_enabled, bool tx_vfob)
        {
            if (m_disconnected) return;
            sendTXFrequencyChanged(new_frequency, new_band, rx2_enabled, tx_vfob);
        }
        private void limitList()
        {
            lock (m_objVFODataLock)
            {
                while (m_vfoDataList.Count > 10)
                {
                    m_vfoDataList.RemoveFirst();
                }
            }
        }

        private object m_objVFODataLock = new Object();
        private async void VFOdata()
        {
            while (!m_stopClient)
            {
                int nCount;
                lock (m_objVFODataLock)
                {
                    nCount = m_vfoDataList.Count;
                }

                if (nCount > 0)
                {
                    LinkedListNode<VFOData> vfon = null;
                    VFOData vfoData;

                    lock (m_objVFODataLock)
                    {
                        vfon = m_vfoDataList.First;
                        vfoData = vfon.Value;
                        vfon = null;
                        m_vfoDataList.RemoveFirst();
                    }

                    if (vfoData.SendTXInfo)
                    {
                        // tx info only
                        sendTXFrequencyChanged((long)(vfoData.freqMHz * 1e6), vfoData.TXfreqBand, vfoData.RX2EnabledForTX, vfoData.TXVFOB);
                    }
                    else
                    {
                        if (vfoData.cen)
                        {
                            sendDDS(vfoData.rx, (long)(vfoData.centreMHz * 1e6));
                            if (vfoData.sendIF) sendIF(vfoData.rx, vfoData.chan, (int)vfoData.offsetHz);
                        }
                        else
                        {
                            if (vfoData.duplicate_tochan != -1)
                            {
                                if (!vfoData.replace_if_duplicated)
                                {
                                    if (vfoData.sendIF) sendIF(vfoData.rx, vfoData.chan, (int)vfoData.offsetHz);
                                    sendVFO(vfoData.rx, vfoData.chan, (long)(vfoData.freqMHz * 1e6));
                                }
                                if (vfoData.sendIF) sendIF(vfoData.rx, vfoData.duplicate_tochan, (int)vfoData.offsetHz);
                                sendVFO(vfoData.rx, vfoData.duplicate_tochan, (long)(vfoData.freqMHz * 1e6));
                            }
                            else
                            {
                                if (vfoData.sendIF) sendIF(vfoData.rx, vfoData.chan, (int)vfoData.offsetHz);
                                sendVFO(vfoData.rx, vfoData.chan, (long)(vfoData.freqMHz * 1e6));
                            }
                        }
                    }
                }

                lock (m_objVFODataLock)
                {
                    nCount = m_vfoDataList.Count;
                }

                if (!m_stopClient)
                {
                    if (nCount == 0)
                        await Task.Delay(1);
                }
            }
        }

        private void vfoFrequencyChange(VFOData vfod)
        {
            if (m_disconnected) return;
            lock (m_objVFODataLock)
            {
                limitList();
                m_vfoDataList.AddLast(vfod);
            }
        }
        private void centreFrequencyChange(VFOData vfod)
        {
            if (m_disconnected) return;
            lock (m_objVFODataLock)
            {
                limitList();
                m_vfoDataList.AddLast(vfod);
            }
        }
        private void txFrequencyChange(VFOData vfod)
        {
            if (m_disconnected) return;
            lock (m_objVFODataLock)
            {
                limitList();
                m_vfoDataList.AddLast(vfod);
            }
        }
        public void MoxChange(int rx, bool oldMox, bool newMox)
        {
            if (m_disconnected) return;

            if (newMox)
            {
                if (rx == 1)
                {
                    if (consoleThreadSafe.RX2Enabled) sendTXEnable(1, false);
                }
                else
                {
                    sendTXEnable(0, false);
                }
            }
            else
            {
                if (rx == 1)
                {
                    if (consoleThreadSafe.RX2Enabled) sendTXEnable(1, true);
                }
                else
                {
                    sendTXEnable(0, true);
                }
            }

            sendMOX(rx - 1, newMox);
        }
        public void ModeChange(int rx, DSPMode oldMode, DSPMode newMode, Band oldBand, Band newBand)
        {
            if (m_disconnected) return;
            sendMode(rx - 1, newMode);
        }
        public void BandChange(int rx, Band oldBand, Band newBand)
        {
            if (m_disconnected) return;

            // check band for tx? TODO
            sendTXEnable(rx - 1, rx == 1 ? true : consoleThreadSafe.RX2Enabled); // MW0LGE_22b fixed, rx1 should be tx only, not rx2
        }
        public void FilterChange(int rx, Filter oldFilter, Filter newFilter, Band band, int low, int high)
        {
            if (m_disconnected) return;
            sendFilterBand(rx - 1, low, high);
        }
        public void VfoTxChange(int channel, bool enabled)
        {
            if (m_disconnected) return;
            sendVfoTx(channel, enabled);
        }
        public void SubRxChange(int rx, int chan, bool enabled, double frequency, Band band, bool rx2Enabled)
        {
            if (m_disconnected) return;
            sendSubRx(rx, chan, enabled, frequency);
        }
        public void VfoSubChange(int rx, int chan, double frequency)
        {
            if (m_disconnected) return;
            sendSubVfo(rx, chan, frequency);
        }
        public void FilterEdgesChange(int rx, Filter filter, Band band, int low, int high)
        {
            if (m_disconnected) return;
            sendFilterBand(rx - 1, low, high);
        }
        public void TXFilterBandChanged(int low, int high)
        {
            if (m_disconnected) return;
            sendTXFilterBandEx(low, high);
        }
        public void PowerChange(bool oldPower, bool newPower)
        {
            if (m_disconnected) return;
            sendStartStop(newPower);
        }
        //

        public void StartSocketListener()
        {
            if (m_client != null)
            {
                m_sendThread = new Thread(new ThreadStart(SendThreadProc));
                m_sendThread.Name = "TCI client sender Thread";
                m_sendThread.Priority = ThreadPriority.AboveNormal;
                m_sendThread.Start();

                m_displayThread = new Thread(new ThreadStart(DisplayThreadProc));
                m_displayThread.Name = "TCI display stream Thread";
                m_displayThread.Priority = ThreadPriority.Normal;
                m_displayThread.Start();

                m_VFODataThread = new Thread(new ThreadStart(VFOdata));
                m_VFODataThread.Priority = ThreadPriority.Normal;
                m_VFODataThread.Start();

                m_clientListenerThread =
                    new Thread(new ThreadStart(SocketListenerThreadStart));
                m_clientListenerThread.Name = "TCI client listener Thread";

                m_clientListenerThread.Start();
            }
        }

        private enum EOpcodeType
        {
            Fragment = 0, /* continuation code */
            Text = 1, /*  text code */
            Binary = 2, /*  binary code */
            ClosedConnection = 8, /* closed connection */
            Ping = 9, /* ping */
            Pong = 10 /* pong */
        }

        private static byte[] getFrameFromString(string Message, EOpcodeType Opcode = EOpcodeType.Text)
        {
            byte[] response;
            //byte[] bytesRaw = Encoding.Default.GetBytes(Message);
            byte[] bytesRaw = Encoding.UTF8.GetBytes(Message ?? string.Empty); // utf-8 required for text frame
            byte[] frame = new byte[10];

            long indexStartRawData = -1;
            long length = (long)bytesRaw.Length;

            frame[0] = (byte)(128 + (int)Opcode);
            if (length <= 125)
            {
                frame[1] = (byte)length;
                indexStartRawData = 2;
            }
            else if (length >= 126 && length <= 65535)
            {
                frame[1] = (byte)126;
                frame[2] = (byte)((length >> 8) & 255);
                frame[3] = (byte)(length & 255);
                indexStartRawData = 4;
            }
            else
            {
                frame[1] = (byte)127;
                frame[2] = (byte)((length >> 56) & 255);
                frame[3] = (byte)((length >> 48) & 255);
                frame[4] = (byte)((length >> 40) & 255);
                frame[5] = (byte)((length >> 32) & 255);
                frame[6] = (byte)((length >> 24) & 255);
                frame[7] = (byte)((length >> 16) & 255);
                frame[8] = (byte)((length >> 8) & 255);
                frame[9] = (byte)(length & 255);

                indexStartRawData = 10;
            }

            response = new byte[indexStartRawData + length];

            long i, reponseIdx = 0;

            //Add the frame bytes to the reponse
            for (i = 0; i < indexStartRawData; i++)
            {
                response[reponseIdx] = frame[i];
                reponseIdx++;
            }

            //Add the data bytes to the response
            for (i = 0; i < length; i++)
            {
                response[reponseIdx] = bytesRaw[i];
                reponseIdx++;
            }

            return response;
        }

        private static byte[] GetFrameFromBytes(byte[] payload, EOpcodeType opcode = EOpcodeType.Binary)
        {
            if (payload == null) payload = Array.Empty<byte>();

            byte[] frame = new byte[10];
            long indexStartRawData = -1;
            long length = payload.LongLength;

            frame[0] = (byte)(128 + (int)opcode);
            if (length <= 125)
            {
                frame[1] = (byte)length;
                indexStartRawData = 2;
            }
            else if (length <= 65535)
            {
                frame[1] = (byte)126;
                frame[2] = (byte)((length >> 8) & 255);
                frame[3] = (byte)(length & 255);
                indexStartRawData = 4;
            }
            else
            {
                frame[1] = (byte)127;
                frame[2] = (byte)((length >> 56) & 255);
                frame[3] = (byte)((length >> 48) & 255);
                frame[4] = (byte)((length >> 40) & 255);
                frame[5] = (byte)((length >> 32) & 255);
                frame[6] = (byte)((length >> 24) & 255);
                frame[7] = (byte)((length >> 16) & 255);
                frame[8] = (byte)((length >> 8) & 255);
                frame[9] = (byte)(length & 255);
                indexStartRawData = 10;
            }

            byte[] response = new byte[indexStartRawData + length];
            Buffer.BlockCopy(frame, 0, response, 0, (int)indexStartRawData);
            if (length > 0) Buffer.BlockCopy(payload, 0, response, (int)indexStartRawData, (int)length);
            return response;
        }

        private static string getCoalescedTextFrameKey(string message)
        {
            if (string.IsNullOrEmpty(message))
                return null;

            string trimmed = message.Trim();
            int colonIndex = trimmed.IndexOf(':');
            if (colonIndex <= 0)
                return null;

            string command = trimmed.Substring(0, colonIndex).ToLowerInvariant();
            string[] args = trimmed.Substring(colonIndex + 1).TrimEnd(';').Split(',');

            switch (command)
            {
                case "vfo":
                case "if":
                    if (args.Length >= 2)
                        return command + ":" + args[0] + "," + args[1];
                    break;
                case "dds":
                case "rx_filter_band":
                case "rx_balance":
                case "rx_step_att_ex":
                case "rx_preamp_att_ex":
                case "agc_gain":
                case "drive":
                case "tune_drive":
                case "tune":
                    if (args.Length >= 1)
                        return command + ":" + args[0];
                    break;
                case "tx_filter_band_ex":
                case "tx_frequency":
                case "tx_frequency_ex":
                case "volume":
                    return command;
            }

            return null;
        }

        private bool hasPendingOutboundFramesLocked()
        {
            return m_outboundUrgentFrames.Count > 0 ||
                   m_outboundBinaryFrames.Count > 0 ||
                   m_outboundControlFrames.Count > 0 ||
                   m_outboundCoalescedOrder.Count > 0;
        }

        private bool tryDequeueNextOutboundFrameLocked(out TCIOutboundFrame frame)
        {
            frame = null;

            if (m_outboundUrgentFrames.Count > 0)
            {
                frame = m_outboundUrgentFrames.Dequeue();
                return true;
            }

            if (m_outboundBinaryFrames.Count > 0)
            {
                frame = m_outboundBinaryFrames.Dequeue();
                return true;
            }

            if (m_outboundControlFrames.Count > 0)
            {
                frame = m_outboundControlFrames.Dequeue();
                return true;
            }

            while (m_outboundCoalescedOrder.Count > 0)
            {
                string key = m_outboundCoalescedOrder.Dequeue();
                m_outboundCoalescedKeys.Remove(key);
                if (m_outboundCoalescedFrames.TryGetValue(key, out frame))
                {
                    m_outboundCoalescedFrames.Remove(key);
                    return true;
                }
            }

            return false;
        }

        private void clearOutboundFrames()
        {
            lock (m_objOutboundLock)
            {
                m_outboundUrgentFrames.Clear();
                m_outboundBinaryFrames.Clear();
                m_outboundControlFrames.Clear();
                m_outboundCoalescedOrder.Clear();
                m_outboundCoalescedKeys.Clear();
                m_outboundCoalescedFrames.Clear();
            }
        }

        private void flushOutboundFrames(int timeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                lock (m_objOutboundLock)
                {
                    if (!hasPendingOutboundFramesLocked())
                        return;
                }

                Thread.Sleep(5);
            }
        }

        private void enqueueOutboundFrame(byte[] frameBytes, string logText, TCIOutboundPriority priority, string coalescedKey = null)
        {
            if (frameBytes == null || frameBytes.Length == 0)
                return;

            lock (m_objOutboundLock)
            {
                TCIOutboundFrame frame = new TCIOutboundFrame()
                {
                    Frame = frameBytes,
                    LogText = logText
                };

                if (!string.IsNullOrEmpty(coalescedKey) && priority == TCIOutboundPriority.Control)
                {
                    m_outboundCoalescedFrames[coalescedKey] = frame;
                    if (m_outboundCoalescedKeys.Add(coalescedKey))
                        m_outboundCoalescedOrder.Enqueue(coalescedKey);
                }
                else
                {
                    switch (priority)
                    {
                        case TCIOutboundPriority.Urgent:
                            m_outboundUrgentFrames.Enqueue(frame);
                            break;
                        case TCIOutboundPriority.Binary:
                            m_outboundBinaryFrames.Enqueue(frame);
                            break;
                        default:
                            m_outboundControlFrames.Enqueue(frame);
                            break;
                    }
                }
            }

            m_outboundFrameEvent.Set();
        }

        private void SendThreadProc()
        {
            while (true)
            {
                TCIOutboundFrame outboundFrame = null;

                bool hasFrame = false;
                lock (m_objOutboundLock)
                {
                    hasFrame = tryDequeueNextOutboundFrameLocked(out outboundFrame);
                }

                if (!hasFrame)
                {
                    if (m_stopClient)
                    {
                        lock (m_objOutboundLock)
                        {
                            if (!hasPendingOutboundFramesLocked())
                                break;
                        }
                    }

                    m_outboundFrameEvent.WaitOne(20);
                    continue;
                }

                try
                {
                    if (m_bWebSocket && m_client != null && m_stream != null && m_client.Connected)
                    {
                        m_stream.Write(outboundFrame.Frame, 0, outboundFrame.Frame.Length);
                        if (!string.IsNullOrEmpty(outboundFrame.LogText) && m_server != null && m_server.LogForm != null)
                        {
                            m_server.LogForm.Log(false, outboundFrame.LogText);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.Print("problem writing queued frame");
                    abortSocketTransport();
                }
            }
        }

        private void DisplayThreadProc()
        {
            while (!m_stopClient && !m_disconnected)
            {
                m_displayFrameEvent.WaitOne(20);

                if (m_stopClient || m_disconnected)
                    break;

                bool hasUrgentFrames;
                lock (m_objOutboundLock)
                {
                    hasUrgentFrames = m_outboundUrgentFrames.Count > 0;
                }

                if (!hasUrgentFrames)
                {
                    try
                    {
                        serviceDisplayStreams();
                    }
                    catch (Exception ex)
                    {
                        Debug.Print(ex.ToString());
                    }
                }
            }
        }

        private void abortSocketTransport()
        {
            m_stopClient = true;
            m_outboundFrameEvent.Set();
            m_displayFrameEvent.Set();

            lock (m_objStreamLock)
            {
                try
                {
                    if (m_stream != null)
                    {
                        m_stream.Close();
                        m_stream = null;
                    }
                }
                catch
                {
                }

                try
                {
                    m_client?.Close();
                }
                catch
                {
                }
            }
        }

        private static bool isSocketReadTimeout(IOException ex)
        {
            if (ex?.InnerException is SocketException socketEx)
            {
                return socketEx.SocketErrorCode == SocketError.TimedOut ||
                       socketEx.SocketErrorCode == SocketError.WouldBlock;
            }

            return false;
        }

        private bool upgradeToWebSocket(string msg)
        {
            bool bRet;

            try
            {
                // 1. Obtain the value of the "Sec-WebSocket-Key" request header without any leading or trailing whitespace
                // 2. Concatenate it with "258EAFA5-E914-47DA-95CA-C5AB0DC85B11" (a special GUID specified by RFC 6455)
                // 3. Compute SHA-1 and Base64 hash of the new value
                // 4. Write the hash back as the value of "Sec-WebSocket-Accept" response header in an HTTP response
                string swk = Regex.Match(msg, "Sec-WebSocket-Key: (.*)").Groups[1].Value.Trim();
                string swka = swk + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
                byte[] swkaSha1 = System.Security.Cryptography.SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(swka));
                string swkaSha1Base64 = Convert.ToBase64String(swkaSha1);

                // HTTP/1.1 defines the sequence CR LF as the end-of-line marker
                byte[] response = Encoding.UTF8.GetBytes(
                    "HTTP/1.1 101 Switching Protocols\r\n" +
                    "Connection: Upgrade\r\n" +
                    "Upgrade: websocket\r\n" +
                    "Sec-WebSocket-Accept: " + swkaSha1Base64 + "\r\n\r\n");

                m_stream.Write(response, 0, response.Length);

                bRet = true;
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        //
        private void sendStart()
        {
            sendTextFrame("start;");
        }
        private void sendStop()
        {
            sendTextFrame("stop;");
        }
        private void sendSplit(int rx, bool bSplit)
        {
            string s = "split_enable:" + rx.ToString() + "," + bSplit.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRITEnable(int rx, bool enabled)
        {
            string s = "rit_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendXITEnable(int rx, bool enabled)
        {
            string s = "xit_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRITOffset(int rx, int offset)
        {
            string s = "rit_offset:" + rx.ToString() + "," + offset.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendXITOffset(int rx, int offset)
        {
            string s = "xit_offset:" + rx.ToString() + "," + offset.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendRxBinEnable(int rx, bool enabled)
        {
            string s = "rx_bin_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRxApfEnable(int rx, bool enabled)
        {
            string s = "rx_apf_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRxNfEnable(int rx, bool enabled)
        {
            string s = "rx_nf_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendLock(int rx, bool enabled)
        {
            string s = "lock:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendVFOLock(int rx, int chan, bool enabled)
        {
            string s = "vfo_lock:" + rx.ToString() + "," + chan.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendSqlEnable(int rx, bool enabled)
        {
            string s = "sql_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendSqlEnableEx(int rx, SquelchState state)
        {
            string s = "sql_enable_ex:" + rx.ToString() + "," + ((int)state).ToString() + ";";
            sendTextFrame(s);
        }
        private void sendSqlLevel(int rx, int level)
        {
            string s = "sql_level:" + rx.ToString() + "," + level.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendCwMacrosSpeed(int speed)
        {
            sendTextFrame("cw_macros_speed:" + speed.ToString() + ";");
        }
        private void sendCwMacrosDelay(int delayMs)
        {
            sendTextFrame("cw_macros_delay:" + delayMs.ToString() + ";");
        }
        private void sendCwKeyerSpeed(int speed)
        {
            sendTextFrame("cw_keyer_speed:" + speed.ToString() + ";");
        }
        private void sendCwMacrosEmpty(int rx)
        {
            sendTextFrame("cw_macros_empty:" + rx.ToString() + ";");
        }
        private void sendCallsignSend(string callsign)
        {
            sendTextFrame("callsign_send:" + callsign + ";");
        }
        private bool tryGetVFOLockState(int rx, int chan, out bool enabled)
        {
            enabled = false;

            if (rx < 0 || rx > 1 || chan < 0 || chan > 1)
                return false;

            bool rx2Enabled = consoleThreadSafe != null && consoleThreadSafe.RX2Enabled;

            if (!rx2Enabled)
            {
                if (rx != 0)
                    return false;

                enabled = chan == 0 ? consoleThreadSafe.VFOALock : consoleThreadSafe.VFOBLock;
                return true;
            }

            if (rx == 0)
            {
                if (chan != 0)
                    return false;

                enabled = consoleThreadSafe.VFOALock;
                return true;
            }

            if (rx == 1)
            {
                enabled = consoleThreadSafe.VFOBLock;
                return true;
            }

            return false;
        }
        private bool trySetVFOLockState(int rx, int chan, bool enabled)
        {
            if (rx < 0 || rx > 1 || chan < 0 || chan > 1)
                return false;

            bool rx2Enabled = consoleThreadSafe != null && consoleThreadSafe.RX2Enabled;

            if (!rx2Enabled)
            {
                if (rx != 0)
                    return false;

                if (chan == 0)
                    consoleThreadSafe.VFOALock = enabled;
                else
                    consoleThreadSafe.VFOBLock = enabled;
                return true;
            }

            if (rx == 0)
            {
                if (chan != 0)
                    return false;

                consoleThreadSafe.VFOALock = enabled;
                return true;
            }

            if (rx == 1)
            {
                consoleThreadSafe.VFOBLock = enabled;
                return true;
            }

            return false;
        }
        private void sendAllVFOLocks()
        {
            if (consoleThreadSafe.RX2Enabled)
            {
                if (tryGetVFOLockState(0, 0, out bool lock00))
                    sendVFOLock(0, 0, lock00);
                if (tryGetVFOLockState(1, 0, out bool lock10))
                    sendVFOLock(1, 0, lock10);
                if (tryGetVFOLockState(1, 1, out bool lock11))
                    sendVFOLock(1, 1, lock11);
            }
            else
            {
                if (tryGetVFOLockState(0, 0, out bool lock00))
                    sendVFOLock(0, 0, lock00);
                if (tryGetVFOLockState(0, 1, out bool lock01))
                    sendVFOLock(0, 1, lock01);
            }
        }
        private void sendDiglOffset(int offset)
        {
            string s = "digl_offset:" + offset.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendDiguOffset(int offset)
        {
            string s = "digu_offset:" + offset.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendVFO(int rx, int chan, long vfo = -1)
        {
            bool bVFOaUseRX2;
            if (m_server != null && consoleThreadSafe != null)
                bVFOaUseRX2 = consoleThreadSafe.RX2Enabled && m_server.UseRX1VFOaForRX2VFOa;
            else
                bVFOaUseRX2 = false;

            if (vfo == -1)
            {
                if (rx == 0)
                {
                    if (chan == 0)
                        vfo = (long)(consoleThreadSafe.VFOAFreq * 1e6);
                    else if (chan == 1)
                        vfo = (long)(consoleThreadSafe.VFOBFreq * 1e6);
                }
                else if (rx == 1)
                {
                    if (chan == 0)
                    {
                        if (bVFOaUseRX2)
                            vfo = (long)(consoleThreadSafe.VFOAFreq * 1e6);
                        else
                            vfo = (long)(consoleThreadSafe.VFOBFreq * 1e6);
                    }
                    else if (chan == 1)
                    {
                        vfo = (long)(consoleThreadSafe.VFOBFreq * 1e6);
                    }
                }
            }
            string s = "vfo:" + rx.ToString() + "," + chan.ToString() + "," + vfo.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendIF(int rx, int chan, int offset = -999999999)
        {
            if (offset == -999999999)
            {
                if (rx == 0)
                {
                    if (chan == 0)
                    {
                        offset = (int)consoleThreadSafe.radio.GetDSPRX(0, 0).RXOsc;
                    }
                    else if (chan == 1)
                    {
                        offset = (int)consoleThreadSafe.radio.GetDSPRX(0, 1).RXOsc;
                    }
                    else offset = 0;
                }
                else if (rx == 1)
                    offset = (int)consoleThreadSafe.radio.GetDSPRX(1, 0).RXOsc;
            }

            offset += -consoleThreadSafe.GetDSPcwPitchShiftToZero(rx + 1);

            string s = "if:" + rx.ToString() + "," + chan.ToString() + "," + offset.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendMOX(int rx, bool mox, bool signalTCI = false)
        {
            string sTXSignalFromTCI;
            if (signalTCI)
                sTXSignalFromTCI = ",tci";
            else
                sTXSignalFromTCI = "";

            string s = "trx:" + rx.ToString() + "," + mox.ToString().ToLower() + sTXSignalFromTCI + ";";
            sendTextFrame(s);
        }
        private void sendAudioStartStop(int receiver, bool enable)
        {
            sendTextFrame((enable ? "audio_start:" : "audio_stop:") + receiver.ToString() + ";");
        }
        private void sendDisplayStart(int receiver, int pixels, int frameRate, int fftSize, int windowType, int detectorType, int averageMode, float averageTimeMs, bool normOneHz, float minDbm, float maxDbm)
        {
            string s = "display_start:" + receiver.ToString() + "," + pixels.ToString() + "," + frameRate.ToString() + "," + fftSize.ToString() + "," +
                windowType.ToString() + "," + detectorType.ToString() + "," + averageMode.ToString() + "," +
                averageTimeMs.ToString("F1", CultureInfo.InvariantCulture) + "," + normOneHz.ToString().ToLowerInvariant() + "," +
                minDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + maxDbm.ToString("F1", CultureInfo.InvariantCulture) + ";";
            sendTextFrame(s);
        }
        private void sendDisplayStop(int receiver)
        {
            sendTextFrame("display_stop:" + receiver.ToString() + ";");
        }
        private void sendDisplayPixels(int receiver, int pixels)
        {
            sendTextFrame("display_pixels:" + receiver.ToString() + "," + pixels.ToString() + ";");
        }
        private void sendDisplayZoom(int receiver, double zoomSlider, double frequencyHz)
        {
            sendTextFrame("display_zoom:" + receiver.ToString() + "," + zoomSlider.ToString("F6", CultureInfo.InvariantCulture) + "," + frequencyHz.ToString("F0", CultureInfo.InvariantCulture) + ";");
        }
        private void sendDisplayPan(int receiver, double panSlider)
        {
            sendTextFrame("display_pan:" + receiver.ToString() + "," + panSlider.ToString("F6", CultureInfo.InvariantCulture) + ";");
        }
        private bool isDisplayReceiverInLocalMox(int receiver)
        {
            Console console = consoleThreadSafe;
            if (console == null) return false;
            if (!Display.MOX) return false;

            if (receiver == 0)
                return !console.VFOBTX || (console.VFOBTX && !console.RX2Enabled);

            if (receiver == 1)
                return console.VFOBTX && console.RX2Enabled;

            return false;
        }
        private bool isDisplayReceiverShowingTransmitter(int receiver)
        {
            Console console = consoleThreadSafe;
            if (console == null) return false;

            return isDisplayReceiverInLocalMox(receiver) && !console.DisplayDuplex;
        }
        private double getDisplayReceiverCentreFrequencyHz(int receiver)
        {
            if (receiver < 0 || receiver > 1) return 0.0;

            Console console = consoleThreadSafe;
            if (console == null) return 0.0;

            double frequencyMHz = 0.0;
            if (receiver == 0)
                frequencyMHz = console.CentreFrequency;
            else if (receiver == 1)
                frequencyMHz = console.CentreRX2Frequency;

            return frequencyMHz * 1000000.0 + console.GetDSPcwPitchShiftToZero(receiver + 1);
        }
        private void updateDisplayZoomCentreTrackingMode(int receiver)
        {
            double centreFrequencyHz = getDisplayReceiverCentreFrequencyHz(receiver);
            double frequencyHz = 0.0;
            double zoomSlider = 0.0;
            double panSlider = 0.5;
            bool updated = false;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || !subscription.HasZoomCentreFrequency || m_spectrumProcessor == null) return;

                bool zoomCentreTracksReceiverCentre = true;
                frequencyHz = centreFrequencyHz + subscription.ZoomCentreOffsetHz;

                if (!m_spectrumProcessor.SetReceiverZoomCentreFrequency(receiver, frequencyHz, zoomCentreTracksReceiverCentre)) return;

                m_spectrumProcessor.TryGetReceiverViewport(receiver, out zoomSlider, out panSlider);
                subscription.ZoomSlider = zoomSlider;
                subscription.PanSlider = panSlider;
                subscription.ZoomCentreTracksReceiverCentre = zoomCentreTracksReceiverCentre;
                subscription.ZoomCentreFrequencyHz = frequencyHz;
                subscription.ZoomCentreOffsetHz = frequencyHz - centreFrequencyHz;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
                updated = true;
            }

            if (updated)
            {
                sendDisplayZoom(receiver, zoomSlider, frequencyHz);
                sendDisplayPan(receiver, panSlider);
            }
        }
        private void sendDisplayDeltaMode(int receiver, bool enabled)
        {
            sendTextFrame("display_delta_mode:" + receiver.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendDisplayBlockDeltaMode(int receiver, bool enabled)
        {
            sendTextFrame("display_block_delta_mode:" + receiver.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendDisplayAccuracyMode(int receiver, int mode)
        {
            sendTextFrame("display_accuracy_mode:" + receiver.ToString() + "," + mode.ToString() + ";");
        }
        private void sendDisplayAdaptiveBlocks(int receiver, bool enabled)
        {
            sendTextFrame("display_adaptive_blocks:" + receiver.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendDisplayKeyFrameInterval(int receiver, int intervalFrames)
        {
            sendTextFrame("display_keyframe_interval:" + receiver.ToString() + "," + intervalFrames.ToString() + ";");
        }
        private void sendDisplayQuantBits(int receiver, int quantizationBits)
        {
            sendTextFrame("display_quant_bits:" + receiver.ToString() + "," + quantizationBits.ToString() + ";");
        }
        private void sendDisplayFrameRate(int receiver, int frameRate)
        {
            sendTextFrame("display_framerate:" + receiver.ToString() + "," + frameRate.ToString() + ";");
        }
        private void sendDisplayFFTSize(int receiver, int fftSize)
        {
            sendTextFrame("display_fftsize:" + receiver.ToString() + "," + fftSize.ToString() + ";");
        }
        private void sendDisplayWindow(int receiver, int windowType)
        {
            sendTextFrame("display_window:" + receiver.ToString() + "," + windowType.ToString() + ";");
        }
        private void sendDisplayDetector(int receiver, int detectorType)
        {
            sendTextFrame("display_detector:" + receiver.ToString() + "," + detectorType.ToString() + ";");
        }
        private void sendDisplayAveraging(int receiver, int averageMode)
        {
            sendTextFrame("display_averaging:" + receiver.ToString() + "," + averageMode.ToString() + ";");
        }
        private void sendDisplayAverageTime(int receiver, float averageTimeMs)
        {
            sendTextFrame("display_average_time:" + receiver.ToString() + "," + averageTimeMs.ToString("F1", CultureInfo.InvariantCulture) + ";");
        }
        private void sendDisplayOneHz(int receiver, bool normOneHz)
        {
            sendTextFrame("display_one_hz:" + receiver.ToString() + "," + normOneHz.ToString().ToLowerInvariant() + ";");
        }
        private void sendDisplayDbmRange(int receiver, float minDbm, float maxDbm)
        {
            sendTextFrame("display_dbm_range:" + receiver.ToString() + "," + minDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + maxDbm.ToString("F1", CultureInfo.InvariantCulture) + ";");
        }
        private void sendMode(int rx, DSPMode mode = DSPMode.FIRST)
        {
            if (mode == DSPMode.FIRST)
            {
                if (rx == 0)
                    mode = consoleThreadSafe.RX1DSPMode;
                else if (rx == 1)
                    mode = consoleThreadSafe.RX2DSPMode;
            }
            if (mode == DSPMode.FIRST || mode == DSPMode.LAST) return;

            string sMode;
            if (m_server != null && m_server.CWLUbecomesCW && (mode == DSPMode.CWL || mode == DSPMode.CWU))
            {
                sMode = "cw";
            }
            else
                sMode = mode.ToString().ToLower();

            string s = "modulation:" + rx.ToString() + "," + sMode.ToUpper() + ";"; // MW0LGE_22b mods are uppcase on the sun, replicate
            sendTextFrame(s);
        }
        private void sendMute(bool mute)
        {
            string s = "mute:" + mute.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendMuteRX(int rx, bool mute)
        {
            string s = "rx_mute:" + rx.ToString() + "," + mute.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendMicGain(int rx, bool muted, double gain_db, int min_db, int max_db)
        {
            string s = "mic_gain:" + rx.ToString() + "," + muted.ToString().ToLowerInvariant() + "," + ((int)gain_db).ToString() + "," +
                min_db.ToString() + "," + max_db.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendCwPitch(int pitch)
        {
            //From theits only, no handler for inboud
            //This can be used by a client to adjust its overlays to align with display stream
            //frequencies. Thetis keeps dds+if at 10MHz and 0If if in CWU or CWL and a 10Mhz freq is requested.
            //That 10Mhz tone is placed at cwpitch so it would sound as a 600hz tone, consequently filters have to now
            //alihn on that.
            //Thetis sends shift to the display engine to offet all overlays and we need to also do that on a remote client.
            //The cw shift is already used by the SecttrumProcessor that the TCI display stream uses, so that is
            //already shifted correctly, however any client filter overlay etc would need to be shifted by cwpitch
            //to correctly align with the frequency in question.
            //Also to note, that if you enter 10MHz in CWL you will hear that tone @600hz. If you then switch to LSB
            //that tone will also be placed as 600hz in your filter, so the vfo frequency will adjust by 600hz.
            string s = "cw_pitch:" + pitch.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendMONEnable(bool enable)
        {
            string s = "mon_enable:" + enable.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendVolume(double volume)
        {
            if (volume < -60f || volume > 0f) return;

            string s = "volume:" + volume.ToString("F1", CultureInfo.InvariantCulture).ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendMONVolume(double volume)
        {
            if (volume < -60f || volume > 0f) return;

            string s = "mon_volume:" + volume.ToString("F1", CultureInfo.InvariantCulture).ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRxBalance(int rx, int chan, double balance)
        {
            string s = "rx_balance:" + rx.ToString() + "," + chan.ToString() + "," + balance.ToString("F2", CultureInfo.InvariantCulture) + ";";
            sendTextFrame(s);
        }
        private void sendRxStepAttEx(int rx, int attenuation)
        {
            string s = "rx_step_att_ex:" + rx.ToString() + "," + Math.Abs(attenuation).ToString(CultureInfo.InvariantCulture) + ";";
            sendTextFrame(s);
        }
        private void sendRxPreampAttEx(int rx, int attenuation)
        {
            string s = "rx_preamp_att_ex:" + rx.ToString() + "," + attenuation.ToString(CultureInfo.InvariantCulture) + ";";
            sendTextFrame(s);
        }
        private void sendRxStepAttEnabledEx(int rx, bool enabled)
        {
            string s = "rx_step_att_enabled_ex:" + rx.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";";
            sendTextFrame(s);
        }
        private void sendVFOSyncEx(bool enabled)
        {
            string s = "vfo_sync_ex:" + enabled.ToString().ToLowerInvariant() + ";";
            sendTextFrame(s);
        }
        private void sendFMDeviationEx(int rx, int deviationHz)
        {
            string s = "fm_deviation_ex:" + rx.ToString() + "," + deviationHz.ToString(CultureInfo.InvariantCulture) + ";";
            sendTextFrame(s);
        }
        private void sendAgcAutoEx(int rx, bool enabled)
        {
            string s = "agc_auto_ex:" + rx.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";";
            sendTextFrame(s);
        }
        private string agcModeToTciMode(AGCMode mode)
        {
            switch (mode)
            {
                case AGCMode.FIXD:
                    return "off";
                case AGCMode.LONG:
                    return "long";
                case AGCMode.SLOW:
                    return "slow";
                case AGCMode.FAST:
                    return "fast";
                case AGCMode.CUSTOM:
                    return "custom";
                case AGCMode.MED:
                    return "normal";
                default:
                    return "normal";
            }
        }
        private AGCMode tciModeToAgcMode(string mode)
        {
            switch (mode.Trim().ToLowerInvariant())
            {
                case "off":
                case "fixd":
                case "fixed":
                    return AGCMode.FIXD;
                case "long":
                    return AGCMode.LONG;
                case "slow":
                    return AGCMode.SLOW;
                case "fast":
                    return AGCMode.FAST;
                case "custom":
                    return AGCMode.CUSTOM;
                case "normal":
                case "med":
                case "medium":
                    return AGCMode.MED;
                default:
                    return AGCMode.MED;
            }
        }
        private void sendAgcMode(int rx, AGCMode mode)
        {
            string s = "agc_mode:" + rx.ToString() + "," + agcModeToTciMode(mode) + ";";
            sendTextFrame(s);
        }
        private void sendAgcGain(int rx, int gain)
        {
            string s = "agc_gain:" + rx.ToString() + "," + gain.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendTXFrequencyChanged(long new_frequency, Band new_band, bool rx2_enabled, bool tx_vfob)
        {
            string s = $"tx_frequency:{new_frequency};";
            sendTextFrame(s.ToLower());

            // bespoke TCI command for anan to make life easier determining active TX frequency
            // format is : tx_frequency_ex:3700000,b80m,false,false;
            // arg1 freq (long)
            // arg2 band b80m, b40m etc
            // arg3 rx2 enabled  true/false
            // arg4 tx on vfoB  true/false
            s = $"tx_frequency_ex:{new_frequency},{new_band.ToString()},{rx2_enabled.ToString()},{tx_vfob.ToString()};";
            sendTextFrame(s.ToLower());
        }
        private void sendTunePower(int rx, int drive)
        {
            if (drive < 0 || drive > 100) return;

            string s = "tune_drive:" + rx.ToString() + "," + drive.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendDrivePower(int rx, int drive)
        {
            if (drive < 0 || drive > 100) return;

            string s = "drive:" + rx.ToString() + "," + drive.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendTune(int rx, bool tune)
        {
            string s = "tune:" + rx.ToString() + "," + tune.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendTwoTone(int rx, bool twotone)
        {
            string s = "tune_twotone:" + rx.ToString() + "," + twotone.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendRXEnable(int rx, bool enable)
        {
            string s = "rx_enable:" + rx.ToString() + "," + enable.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendTXEnable(int rx, bool bEnable)
        {
            string s = "tx_enable:" + rx.ToString() + "," + bEnable.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendVFOLimits(int low, int high)
        {
            string s = "vfo_limits:" + low.ToString() + "," + high.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendAppFocus(bool focus)
        {
            string s = "app_focus:" + focus.ToString().ToLower() + ";";
            sendTextFrame(s);
        }
        private void sendIFLimits(int low, int high)
        {
            string s = "if_limits:" + low.ToString() + "," + high.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendClickedOnSpot(string callsign, long frequency)
        {
            string s = "clicked_on_spot:" + callsign.Trim() + "," + frequency.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendClickedOnSpotRX(int rx, int chan, string callsign, long frequency)
        {
            string s = "rx_clicked_on_spot:" + rx.ToString() + "," + chan.ToString() + "," + callsign.Trim() + "," + frequency.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendRxSensors(int rx, double levelDbm)
        {
            sendTextFrame("rx_sensors:" + rx.ToString() + "," + levelDbm.ToString("F1", CultureInfo.InvariantCulture) + ";");
        }
        private void sendRxChannelSensors(int rx, int channel, double levelDbm, double avgLevelDbm, double peakBinDbm)
        {
            sendTextFrame("rx_channel_sensors:" + rx.ToString() + "," + channel.ToString() + "," + levelDbm.ToString("F1", CultureInfo.InvariantCulture) + ";");
            sendTextFrame("rx_channel_sensors_ex:" + rx.ToString() + "," + channel.ToString() + "," + levelDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + avgLevelDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + peakBinDbm.ToString("F1", CultureInfo.InvariantCulture) + ";");
        }
        private void sendRxChannelSensorsEx(int rx, int channel, double levelDbm, double avgLevelDbm, double peakBinDbm, double noiseFloor)
        {
            // minimum data, short tag, and includes noise floor with this data
            // sr - rx sensor readingse, enabled with command rx_sensors_enable_ex
            // tag of sr used to minimise data sent as this will be repeating
            // it is the preferred method for a remote client
            sendTextFrame("sr:" + rx.ToString() + "," + channel.ToString() + "," + levelDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + avgLevelDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + peakBinDbm.ToString("F1", CultureInfo.InvariantCulture) + "," + noiseFloor.ToString("F1", CultureInfo.InvariantCulture) + ";");
        }
        private void sendTxSensors(int rx, double micLevelDbm, double rmsPowerWatts, double peakPowerWatts, double swr)
        {
            string message = string.Format(
                "tx_sensors:{0},{1:F1},{2:F1},{3:F1},{4:F2};",
                rx,
                micLevelDbm,
                rmsPowerWatts,
                peakPowerWatts,
                swr);
            sendTextFrame(message);
        }
        private void sendDDS(int rx, long ddsFreq = -1)
        {
            if (ddsFreq == -1)
            {
                if (rx == 0)
                    ddsFreq = (long)(consoleThreadSafe.CentreFrequency * 1e6);
                else if (rx == 1)
                    ddsFreq = (long)(consoleThreadSafe.CentreRX2Frequency * 1e6);
            }

            ddsFreq += consoleThreadSafe.GetDSPcwPitchShiftToZero(rx + 1);

            string s = "dds:" + rx.ToString() + "," + ddsFreq.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendFilterBand(int rx, int low, int high)
        {
            string s = "rx_filter_band:" + rx.ToString() + "," + low.ToString() + "," + high.ToString() + ";";
            sendTextFrame(s);
        }
        private void normalizeTXFilterBandForSet(ref int low, ref int high)
        {
            low = Math.Max(0, low);
            high = Math.Max(0, high);

            if (low > high)
            {
                int tmp = low;
                low = high;
                high = tmp;
            }

            if (high < low + 100)
                high = low + 100;
        }
        private void normalizeTXFilterBandForSend(ref int low, ref int high)
        {
            low = Math.Abs(low);
            high = Math.Abs(high);
            normalizeTXFilterBandForSet(ref low, ref high);
        }
        private void sendTXFilterBandEx(int low, int high)
        {
            normalizeTXFilterBandForSend(ref low, ref high);
            string s = "tx_filter_band_ex:" + low.ToString() + "," + high.ToString() + ";";
            sendTextFrame(s);
        }
        private void sendDuplex(int rx, bool enabled)
        {
            sendTextFrame("duplex:" + rx.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendPureSignalAuto(bool enabled)
        {
            sendTextFrame("ps-a:" + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendVfoTx(int chan, bool enabled)
        {
            sendTextFrame("vfo_tx:" + chan.ToString() + "," + enabled.ToString().ToLowerInvariant() + ";");
        }
        private void sendSubRx(int rx, int chan, bool enabled, double frequency)
        {
            long freq = enabled ? (long)(frequency * 1e6) : 0;
            sendTextFrame("subrx:" + rx.ToString() + "," + chan.ToString() + "," + enabled.ToString().ToLowerInvariant() + "," + freq.ToString() + ";");
        }
        private void sendSubVfo(int rx, int chan, double frequency)
        {
            long freq = (long)(frequency * 1e6);
            sendTextFrame("subvfo:" + rx.ToString() + "," + chan.ToString() + "," + freq.ToString() + ";");
        }
        private void sendStartStop(bool bPower)
        {
            if (bPower)
                sendStart();
            else
                sendStop();
        }
        //
        private int preampModeToAttenuation(PreampMode mode)
        {
            switch (mode)
            {
                case PreampMode.HPSDR_OFF:
                    return 20;
                case PreampMode.HPSDR_ON:
                    return 0;
                case PreampMode.HPSDR_MINUS10:
                    return 10;
                case PreampMode.HPSDR_MINUS20:
                    return 20;
                case PreampMode.HPSDR_MINUS30:
                    return 30;
                case PreampMode.HPSDR_MINUS40:
                    return 40;
                case PreampMode.HPSDR_MINUS50:
                    return 50;
                case PreampMode.SA_MINUS10:
                    return 10;
                case PreampMode.SA_MINUS20:
                    return -20;
                case PreampMode.SA_MINUS30:
                    return 30;
                default:
                    return 0;
            }
        }

        private void sendInitialRadioState()
        {
            bool bSend = m_server != null ? m_server.SendInitialFrequencyStateOnConnect : true;
            bool bRX2Enabled = consoleThreadSafe.RX2Enabled;

            if (bSend)
            {
                sendDDS(0);
                sendDDS(1);
                sendIF(0, 0);
                sendIF(0, 1);
                sendIF(1, 1);
                sendIF(1, 1);
                sendVFO(0, 0);
                sendVFO(0, 1);
                sendVFO(1, 0);
                sendVFO(1, 1);

                //bespoke
                sendTXFrequencyChanged((long)(consoleThreadSafe.TXFreq * 1e6), consoleThreadSafe.TXBand, consoleThreadSafe.RX2Enabled, consoleThreadSafe.VFOBTX);
            }

            sendMode(0);
            sendMode(1);

            sendCwPitch(consoleThreadSafe.CWPitch);

            sendFilterBand(0, consoleThreadSafe.RX1FilterLow, consoleThreadSafe.RX1FilterHigh);
            sendFilterBand(1, consoleThreadSafe.RX2FilterLow, consoleThreadSafe.RX2FilterHigh);
            sendTXFilterBandEx(consoleThreadSafe.TXFilterLow, consoleThreadSafe.TXFilterHigh);

            sendDuplex(0, consoleThreadSafe.DisplayDuplex); // only rx1

            sendPureSignalAuto(consoleThreadSafe.PSA);

            sendRXEnable(0, !consoleThreadSafe.MOX);
            sendRXEnable(1, bRX2Enabled && !consoleThreadSafe.MOX);

            //NR
            for (int rx = 1; rx <= 2; rx++)
            {
                int nr = consoleThreadSafe.GetSelectedNR(rx);
                int zeroBaseRx = rx - 1;

                sendNREnable(zeroBaseRx, nr > 0, false, nr);
                sendNREnable(zeroBaseRx, nr > 0, true, nr);
            }
            //NB
            for (int rx = 1; rx <= 2; rx++)
            {
                int nb = consoleThreadSafe.GetSelectedNB(rx);
                int zeroBaseRx = rx - 1;

                sendNBEnable(zeroBaseRx, nb > 0, false, nb);
                sendNBEnable(zeroBaseRx, nb > 0, true, nb);
            }
            //SNB
            sendSNBEnable(0, consoleThreadSafe.GetSNB(1));
            sendSNBEnable(1, consoleThreadSafe.GetSNB(2));

            sendRxBinEnable(0, consoleThreadSafe.GetBin(1));
            sendRxBinEnable(1, consoleThreadSafe.GetBin(2));

            sendAnfEnable(0, consoleThreadSafe.GetANF(1));
            sendAnfEnable(1, consoleThreadSafe.GetANF(2));
            if (!consoleThreadSafe.IsSetupFormNull)
            {
                sendRxApfEnable(0, consoleThreadSafe.SetupForm.RX1APFEnable);
                sendRxApfEnable(1, consoleThreadSafe.SetupForm.RX2APFEnable);
            }
            sendRxNfEnable(0, consoleThreadSafe.GetMNF(1));
            sendRxNfEnable(1, consoleThreadSafe.GetMNF(2));

            double rx1vol = audioGainToDb(consoleThreadSafe.RX0Gain / 100f);
            double rx1Subvol = audioGainToDb(consoleThreadSafe.RX1Gain / 100f);
            double rx2vol = audioGainToDb(consoleThreadSafe.RX2Gain / 100f);

            sendRxVolume(0, 0, rx1vol);
            sendRxVolume(0, 1, rx1Subvol);
            sendRxVolume(1, 0, rx2vol);
            sendRxVolume(1, 1, rx2vol);
            sendRxBalance(0, 0, 40.0 - (consoleThreadSafe.GetBal(1, false) * 0.8));
            sendRxBalance(0, 1, 40.0 - (consoleThreadSafe.GetBal(1, true) * 0.8));
            sendRxBalance(1, 0, 40.0 - (consoleThreadSafe.GetBal(2, false) * 0.8));
            sendRxBalance(1, 1, 40.0 - (consoleThreadSafe.GetBal(2, true) * 0.8));
            sendVFOSyncEx(consoleThreadSafe.VFOSync);
            sendRxStepAttEnabledEx(0, consoleThreadSafe.RX1StepAttEnabled);
            sendRxStepAttEnabledEx(1, consoleThreadSafe.RX2StepAttEnabled);
            sendRxStepAttEx(0, consoleThreadSafe.RX1AttenuatorData);
            sendRxStepAttEx(1, consoleThreadSafe.RX2AttenuatorData);
            sendRxPreampAttEx(0, -preampModeToAttenuation(consoleThreadSafe.RX1PreampMode));
            sendRxPreampAttEx(1, -preampModeToAttenuation(consoleThreadSafe.RX2PreampMode));
            sendAgcMode(0, consoleThreadSafe.GetAGCMode(1));
            sendAgcMode(1, consoleThreadSafe.GetAGCMode(2));
            sendAgcGain(0, consoleThreadSafe.GetAgcT(1));
            sendAgcGain(1, consoleThreadSafe.GetAgcT(2));
            sendAgcAutoEx(0, consoleThreadSafe.GetAGCAuto(1));
            sendAgcAutoEx(1, consoleThreadSafe.GetAGCAuto(2));
            sendFMDeviationEx(0, consoleThreadSafe.FMDeviation_Hz);
            sendFMDeviationEx(1, consoleThreadSafe.FMDeviation_Hz);

            sendMicGain(0, consoleThreadSafe.MicMuted, consoleThreadSafe.MicGainDb, consoleThreadSafe.MicGainMin, consoleThreadSafe.MicGainMax);
            //sendMicGain(1, consoleThreadSafe.MicMuted, consoleThreadSafe.MicGainDb, consoleThreadSafe.MicGainMin, consoleThreadSafe.MicGainMax);// for completeness

            sendCTUN(0, consoleThreadSafe.GetCTUN(1));
            sendCTUN(1, consoleThreadSafe.GetCTUN(2));

            handleProcessing(); // MW0LGE(ai)

            CalibrationChanged(0);
            CalibrationChanged(1);

            sendRITEnable(0, consoleThreadSafe.RITOn);
            sendRITEnable(1, consoleThreadSafe.RITOn);
            sendXITEnable(0, consoleThreadSafe.XITOn);
            sendXITEnable(1, consoleThreadSafe.XITOn);
            sendRITOffset(0, consoleThreadSafe.RITValue);
            sendRITOffset(1, consoleThreadSafe.RITValue);
            sendXITOffset(0, consoleThreadSafe.XITValue);
            sendXITOffset(1, consoleThreadSafe.XITValue);
            sendLock(0, consoleThreadSafe.VFOALock);
            if (bRX2Enabled)
            {
                sendLock(1, consoleThreadSafe.VFOBLock);
            }
            sendAllVFOLocks();
            sendSqlEnable(0, consoleThreadSafe.GetSqlMode(1) != SquelchState.OFF);
            sendSqlEnable(1, consoleThreadSafe.GetSqlMode(2) != SquelchState.OFF);
            sendSqlEnableEx(0, consoleThreadSafe.GetSqlMode(1));
            sendSqlEnableEx(1, consoleThreadSafe.GetSqlMode(2));
            sendSqlLevel(0, consoleThreadSafe.GetSql(1));
            sendSqlLevel(1, consoleThreadSafe.GetSql(2));
            sendDiglOffset(consoleThreadSafe.DIGLClickTuneOffset);
            sendDiguOffset(consoleThreadSafe.DIGUClickTuneOffset);

            if (m_server != null)
            {
                sendCwMacrosSpeed(m_server.GetCwMacrosSpeed());
                sendCwMacrosDelay(m_server.GetCwMacrosDelay());
                sendCwKeyerSpeed(m_server.GetCwKeyerSpeed());
            }

            sendSplit(0, consoleThreadSafe.VFOSplit);
            sendSplit(1, bRX2Enabled && consoleThreadSafe.VFOSplit);

            sendTXEnable(0, !consoleThreadSafe.MOX);
            sendTXEnable(1, bRX2Enabled && !consoleThreadSafe.MOX);

            sendVfoTx(0, consoleThreadSafe.VFOATX); // i know they flip, but in tci we send both
            sendVfoTx(1, consoleThreadSafe.VFOBTX);

            bool subRxInUse = consoleThreadSafe.GetSubRX(1);
            sendSubRx(0, 1, subRxInUse, consoleThreadSafe.VFOASubFreq);
            sendSubRx(1, 1, false, 0); // send for completeness

            sendSubVfo(0, 1, consoleThreadSafe.VFOASubFreq);
            sendSubVfo(1, 1, 0); // for completeness

            sendRxChannelEnable(0, 0, true);
            sendRxChannelEnable(0, 1, consoleThreadSafe.GetSubRX(1));
            sendRxChannelEnable(1, 0, bRX2Enabled);
            sendRxChannelEnable(1, 1, false); // no sub rx on rx2

            //sendDrivePower()
            //sendTunePower()
            handleDrive(new string[] { "0" });
            handleDrive(new string[] { "1" });
            handleTuneDrive(new string[] { "0" });
            handleTuneDrive(new string[] { "1" });

            sendMOX(0, consoleThreadSafe.MOX && !(consoleThreadSafe.VFOBTX && bRX2Enabled));
            sendMOX(1, consoleThreadSafe.MOX && (consoleThreadSafe.VFOBTX && bRX2Enabled));

            sendTune(0, consoleThreadSafe.TUN && !(consoleThreadSafe.VFOBTX && bRX2Enabled));
            sendTune(1, consoleThreadSafe.TUN && (consoleThreadSafe.VFOBTX && bRX2Enabled));

            sendTwoTone(0, consoleThreadSafe.TwoTone && !(consoleThreadSafe.VFOBTX && bRX2Enabled));
            sendTwoTone(1, consoleThreadSafe.TwoTone && (consoleThreadSafe.VFOBTX && bRX2Enabled));

            sendIQStartStop(0, false);
            sendIQStartStop(1, false);

            sendIQSampleRate(getPublishedIQSampleRate());
            sendAudioSampleRate(m_audioSampleRate);
            sendAudioCodec(m_audioCodec);
            sendAudioStreamSampleType(getPublishedAudioSampleTypeLocked());
            sendAudioStreamChannels(m_audioStreamChannels);
            sendAudioStreamSamples(m_audioStreamSamples);

            sendAudioOpusApplication(m_audioOpusSettings.Application);
            sendAudioOpusSignal(m_audioOpusSettings.Signal);
            sendAudioOpusBandwidth(m_audioOpusSettings.Bandwidth);
            sendAudioOpusBitrate(m_audioOpusSettings.Bitrate);
            sendAudioOpusVbr(m_audioOpusSettings.UseVbr);
            sendAudioOpusCvbr(m_audioOpusSettings.UseConstrainedVbr);
            sendAudioOpusComplexity(m_audioOpusSettings.Complexity);
            sendAudioOpusFec(m_audioOpusSettings.UseFec);
            sendAudioOpusDtx(m_audioOpusSettings.UseDtx);
            sendAudioOpusPacketLoss(m_audioOpusSettings.PacketLossPercent);
            sendAudioOpusFrameMs(m_audioOpusSettings.FrameMs);

            sendTxStreamAudioBuffering(m_txStreamAudioBufferingMs);

            sendMute(consoleThreadSafe.MUT || (consoleThreadSafe.MUT2 && bRX2Enabled));
            sendMuteRX(0, consoleThreadSafe.MUT);
            sendMuteRX(1, consoleThreadSafe.MUT2);
            sendVolume(linearToDbVolume(consoleThreadSafe.AF));

            sendMONEnable(consoleThreadSafe.MON);
            sendMONVolume(linearToDbVolume(consoleThreadSafe.TXAF));

            sendStartStop(consoleThreadSafe.PowerOn);// MW0LGE_22b moved here to replicate sun

            Debug.Print("SENT INITIAL STATE");
        }

        private void startAuthenticationOrInitialisation()
        {
            m_authenticationRequired = m_configuredAuthenticationRequired;
            m_effectiveClientIp = getDirectClientIp();

            if (m_authenticationRequired)
            {
                m_authenticated = false;
                sendTextFrame("authentication_required:true;");
                return;
            }

            m_authenticated = true;
            sendInitialisationData();
        }

        private bool handleAuthenticationAndPermissions(string cmd, string argsText, string[] args)
        {
            if (string.Equals(cmd, "authentication_pincode", StringComparison.OrdinalIgnoreCase))
            {
                handleAuthenticationPincode(argsText);
                return false;
            }

            if (m_authenticationRequired && !m_authenticated)
            {
                sendTextFrame("authentication_required:true;");
                return false;
            }

            if (m_authenticationRequired && !TCIpermissions.IsAllowed(m_authConnectionId, cmd, args))
            {
                string permission = TCIpermissions.GetPermissionForCommand(cmd, args);
                if (string.IsNullOrEmpty(permission))
                    sendTextFrame("permission_denied:" + cmd + ";");
                else
                    sendTextFrame("permission_denied:" + permission + ";");
                return false;
            }

            return true;
        }

        private void handleAuthenticationPincode(string accessCode)
        {
            if (!m_authenticationRequired)
                return;

            if (m_authenticated)
                return;

            TCIpermissions.AuthenticationResult result = TCIpermissions.Authenticate(m_authConnectionId, m_effectiveClientIp, accessCode == null ? string.Empty : accessCode.Trim());

            if (result.Locked)
            {
                sendTextFrame("authentication_locked:" + result.LockedSeconds.ToString(CultureInfo.InvariantCulture) + ";");
                return;
            }

            if (!result.Success)
            {
                sendTextFrame("authentication_fail:" + result.AttemptsLeft.ToString(CultureInfo.InvariantCulture) + ";");
                return;
            }

            m_authenticated = true;
            sendTextFrame("authentication_ok;");
            sendTextFrame("authentication_permissions:" + result.PermissionsCsv + ";");
            sendInitialisationData();
        }

        private bool isAuthenticationProtocolMessage(string sMsg)
        {
            if (string.IsNullOrEmpty(sMsg)) return false;
            string msg = sMsg.Trim().ToLowerInvariant();
            return msg.StartsWith("authentication_required:") ||
                   msg.StartsWith("authentication_ok") ||
                   msg.StartsWith("authentication_fail:") ||
                   msg.StartsWith("authentication_locked:") ||
                   msg.StartsWith("authentication_permissions:") ||
                   msg.StartsWith("permission_denied:");
        }

        private string getDirectClientIp()
        {
            try
            {
                if (m_client == null || m_client.Client == null) return "unknown";
                IPEndPoint remoteEndPoint = m_client.Client.RemoteEndPoint as IPEndPoint;
                if (remoteEndPoint == null || remoteEndPoint.Address == null) return "unknown";
                return remoteEndPoint.Address.ToString();
            }
            catch
            {
                return "unknown";
            }
        }

        private string getSafeIncomingLogText(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return msg;

            string trimmed = msg.Trim();
            if (trimmed.StartsWith("authentication_pincode:", StringComparison.OrdinalIgnoreCase))
                return "authentication_pincode:<hidden>;";

            List<string> commands = splitTextCommands(trimmed);
            if (commands.Count <= 1) return msg;

            for (int i = 0; i < commands.Count; i++)
            {
                if (commands[i].TrimStart().StartsWith("authentication_pincode:", StringComparison.OrdinalIgnoreCase))
                    commands[i] = "authentication_pincode:<hidden>";
            }

            return string.Join(";", commands.ToArray()) + ";";
        }

        private void sendInitialisationData()
        {
            string sProtocol; //MW0LGE_22 emulate ee3 protocol
            if (m_server != null && m_server.EmulateExpertSDR3Protocol)
                sProtocol = "ExpertSDR3";
            else
                sProtocol = "Thetis";

            sendTextFrame("protocol:" + sProtocol + ",2.0;");

            string sDevice; //MW0LGE_22 emulate sunsdr
            if (m_server != null && m_server.EmulateSunSDR2Pro)
                sDevice = "SunSDR2PRO";
            else
                sDevice = HardwareSpecific.Model.ToString();

            sendTextFrame("device:" + sDevice + ";");
            sendReceiveOnly(consoleThreadSafe.TCIReceiveOnly); // MW0LGE(ai)
            sendTextFrame("trx_count:2;");
            sendTextFrame("channels_count:2;");

            sendVFOLimits(0, (int)(consoleThreadSafe.MaxFreq * 1e6));

            int halfSample = consoleThreadSafe.SampleRateRX1 / 2;
            sendIFLimits(-halfSample, halfSample); // only VFOA/rx1

            string sCW;
            if (m_server != null)
                sCW = m_server.CWLUbecomesCW ? "cwl,cwu,cw" : "cwl,cwu";
            else
                sCW = "cwl,cwu";

            sendTextFrame("modulations_list:" + ("am,sam,dsb,lsb,usb,nfm,fm,digl,digu," + sCW).ToUpper() + ";"); // MW0LGE_22b modulations are upper in sun, so replicate

            sendInitialRadioState();

            sendTextFrame("ready;");

            Debug.Print("SENT INIT DATA");
            m_server?.RefreshStreamRunState();
        }

        private void setRxSensorsEnabled(bool enabled, int intervalMs, bool fireImmediately)
        {
            m_sensorManager.ConfigureRxSensors(enabled, intervalMs);
            updateRxSensorsTimer(fireImmediately);
        }

        private void setRxChannelSensorsExEnabled(int receiver, int channel, bool enabled, int intervalMs, bool fireImmediately)
        {
            m_sensorManager.ConfigureRxChannelSensorsEx(receiver, channel, enabled, intervalMs);
            updateRxSensorsTimer(fireImmediately);
        }

        private void updateRxSensorsTimer(bool fireImmediately)
        {
            int intervalMs = m_sensorManager.MinimumRxIntervalMs;

            if (intervalMs == int.MaxValue)
            {
                if (m_tmRxSensors != null)
                {
                    m_tmRxSensors.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmRxSensors.Dispose();
                    m_tmRxSensors = null;
                }

                return;
            }

            if (m_tmRxSensors == null)
                m_tmRxSensors = new System.Threading.Timer(RxSensorsTimerCallback, null, fireImmediately ? 0 : intervalMs, intervalMs);
            else
                m_tmRxSensors.Change(fireImmediately ? 0 : intervalMs, intervalMs);
        }

        private void setTxSensorsEnabled(bool enabled, int intervalMs, bool fireImmediately)
        {
            m_sensorManager.ConfigureTxSensors(enabled, intervalMs);

            if (m_tmTxSensors != null)
            {
                m_tmTxSensors.Change(Timeout.Infinite, Timeout.Infinite);
                m_tmTxSensors.Dispose();
                m_tmTxSensors = null;
            }

            if (enabled)
                m_tmTxSensors = new System.Threading.Timer(TxSensorsTimerCallback, null, fireImmediately ? 0 : m_sensorManager.TxIntervalMs, m_sensorManager.TxIntervalMs);
        }

        private bool shouldSendNormalRxSensorsPair(int receiver, int channel, bool rx2Enabled, bool rx1SubEnabled)
        {
            if (receiver == 0 && channel == 0) return true;
            if (receiver == 0 && channel == 1) return rx1SubEnabled;
            if (receiver == 1 && channel == 0) return rx2Enabled;
            return false;
        }

        private bool isReceiverTransmittingForSensors(int receiver, bool mox, bool rx2Enabled, bool vfoBtx)
        {
            if (!mox) return false;

            if (receiver == 0)
                return !(vfoBtx && rx2Enabled);

            if (receiver == 1)
                return vfoBtx && rx2Enabled;

            return false;
        }

        private void RxSensorsTimerCallback(object state)
        {
            if (m_stopClient || m_disconnected) return;

            bool rx2Enabled = false;
            bool rx1SubEnabled = false;
            bool mox = false;
            bool vfoBtx = false;
            try
            {
                Console console = consoleThreadSafe;
                if (console != null)
                {
                    rx2Enabled = console.RX2Enabled;
                    rx1SubEnabled = !rx2Enabled && console.GetSubRX(1);
                    mox = console.MOX;
                    vfoBtx = console.VFOBTX;
                }
            }
            catch
            { }

            long nowTicks = DateTime.UtcNow.Ticks;
            bool normalSensorsDue = m_sensorManager.IsRxSensorsDue(nowTicks);
            bool normalSensorsSent = false;

            for (int receiver = 0; receiver < 2; receiver++)
            {
                for (int channel = 0; channel < 2; channel++)
                {
                    bool normalPairDue = normalSensorsDue && shouldSendNormalRxSensorsPair(receiver, channel, rx2Enabled, rx1SubEnabled);
                    bool exPairDue = m_sensorManager.IsRxChannelSensorsExDue(receiver, channel, nowTicks);

                    if (!normalPairDue && !exPairDue) continue;

                    if (isReceiverTransmittingForSensors(receiver, mox, rx2Enabled, vfoBtx))
                    {
                        if (normalPairDue)
                            normalSensorsSent = true;

                        if (exPairDue)
                            m_sensorManager.MarkRxChannelSensorsExSent(receiver, channel, nowTicks);

                        m_sensorManager.ConsumeRxChannelReading(receiver, channel);
                        continue;
                    }

                    if (!m_sensorManager.TryGetRxChannelReadingForSend(receiver, channel, out double signal, out double avg_signal, out double peak_bin_signal))
                        continue;

                    bool sent = false;

                    if (normalPairDue)
                    {
                        if (channel == 0)
                            sendRxSensors(receiver, signal);

                        sendRxChannelSensors(receiver, channel, signal, avg_signal, peak_bin_signal);
                        normalSensorsSent = true;
                        sent = true;
                    }

                    if (exPairDue)
                    {
                        if (!normalPairDue)
                        {
                            double noise_floor = -200.0;
                            tryGetReceiverNoiseFloorForSensors(receiver, out noise_floor);
                            sendRxChannelSensorsEx(receiver, channel, signal, avg_signal, peak_bin_signal, noise_floor);
                            sent = true;
                        }

                        m_sensorManager.MarkRxChannelSensorsExSent(receiver, channel, nowTicks);
                    }

                    if (sent)
                        m_sensorManager.ConsumeRxChannelReading(receiver, channel);
                }
            }

            if (normalSensorsSent)
                m_sensorManager.MarkRxSensorsSent(nowTicks);
        }

        private void TxSensorsTimerCallback(object state)
        {
            if (m_stopClient || m_disconnected) return;

            if (m_sensorManager.TryGetTxReadingsForSend(out double micLevelDbm, out double powerWatts, out double peakPowerWatts, out double swr))
            {
                sendTxSensors(0, micLevelDbm, powerWatts, peakPowerWatts, swr);
                sendTxSensors(1, micLevelDbm, powerWatts, peakPowerWatts, swr);
                m_sensorManager.ConsumeTxReadings();
            }
        }

        private int findEndOfHeader(byte[] bytes)
        {
            int nFind = 0;
            for (int i = 0; i <= bytes.Length - 4; i++)
            {
                if (bytes[i] == '\r' &&
                    bytes[i + 1] == '\n' &&
                    bytes[i + 2] == '\r' &&
                    bytes[i + 3] == '\n')
                {
                    nFind = i + 4;
                    break;
                }
            }
            return nFind;
        }

        private void SocketListenerThreadStart()
        {
            System.Threading.Timer t = new System.Threading.Timer(new TimerCallback(PingFrameTimer),
                null, 1000 * 20, 1000 * 20); // per websock spec ping frames are every 20 seconds.
                                             // Ideally we should receive something
                                             // back within 20 seconds, but just use it to cause exception
                                             // on socket if client has dc'ed without telling us with a disconnect frame
            byte[] bytes = new byte[SOCKET_READ_BUFFER_SIZE];

            Debug.Print("TCPIP TCI Client Connected !");
            ClientConnectedHandlers?.Invoke();

            //SendClientData("# Thetis TCP/IP TCI #" + Environment.NewLine);

            while (!m_stopClient)
            {
                try
                {
                    if (m_stream == null || m_client == null)
                    {
                        m_stopClient = true;
                        continue;
                    }

                    int nRead = m_stream.Read(bytes, 0, bytes.Length);
                    if (nRead < 1)
                    {
                        m_stopClient = true;
                        continue;
                    }

                    _m_buffer.AddRange(bytes.Take(nRead));

                    if (!m_bWebSocket)
                    {
                        byte[] bufferedBytes = _m_buffer.ToArray();
                        int nStart = findEndOfHeader(bufferedBytes);
                        if (nStart > 0)
                        {
                            string msg = Encoding.UTF8.GetString(bufferedBytes, 0, nStart);
                            if (Regex.IsMatch(msg, "^GET", RegexOptions.IgnoreCase))
                            {

                                if (upgradeToWebSocket(msg))
                                {
                                    m_bWebSocket = true;
                                    Debug.Print("Upgraded to websocket");

                                    _m_buffer.RemoveRange(0, nStart);
                                    startAuthenticationOrInitialisation();
                                }
                                else
                                {
                                    Debug.Print("Not Upgraded to websocket");
                                    m_stopClient = true;
                                }
                            }
                        }
                    }

                    if (m_bWebSocket)
                    {
                        byte[] bytesAsArray = _m_buffer.ToArray();
                        int frameLen = GetFrameLength(bytesAsArray);
                        while (!m_stopClient && frameLen > -1 && bytesAsArray.Length >= frameLen)
                        {
                            byte[] frameBytes = new byte[frameLen];
                            Buffer.BlockCopy(bytesAsArray, 0, frameBytes, 0, frameLen);
                            // enough data to process a frame, dump bytes from the buffer
                            _m_buffer.RemoveRange(0, frameLen);

                            try
                            {
                                ParseReceiveBuffer(frameBytes);
                            }
                            catch (Exception ex)
                            {
                                Debug.Print(ex.ToString());
                            }

                            bytesAsArray = _m_buffer.ToArray();
                            frameLen = GetFrameLength(bytesAsArray);
                        }
                    }
                }
                catch (IOException ioEx) when (isSocketReadTimeout(ioEx))
                {
                    continue;
                }
                catch (SocketException se)
                {
                    m_stopClient = true;
                    ClientErrorHandlers?.Invoke(se);
                }
                catch
                {
                    m_stopClient = true;
                }
            }

            m_markedForDeletion = true;

            t.Change(Timeout.Infinite, Timeout.Infinite);
            t = null;

            Debug.Print("TCPIP TCI Client Disconnected !");
            m_disconnected = true;
            notifyServerDisconnected();
            ClientDisconnectedHandlers?.Invoke();
        }
        private void notifyServerDisconnected(TCPIPtciServer server = null)
        {
            if (Interlocked.Exchange(ref m_disconnectNotified, 1) != 0) return;

            bool displayStreamsRemoved = false;
            lock (m_objStreamLock)
            {
                displayStreamsRemoved = m_displaySubscriptions.Count > 0;
                m_displaySubscriptions.Clear();
            }

            try
            {
                TCPIPtciServer target = server != null ? server : m_server;
                target?.OnSocketListenerDisconnected(this);
                if (displayStreamsRemoved)
                    target?.OnDisplayStreamsActiveChanged();
            }
            catch { }
        }
        private void sendPingFrame(string sMsg)
        {
            try
            {
                if (!m_stopClient && !m_disconnected && m_bWebSocket && m_client != null && m_stream != null)
                {
                    if (m_client.Connected)
                    {
                        enqueueOutboundFrame(getFrameFromString(sMsg, EOpcodeType.Ping), null, TCIOutboundPriority.Urgent);
                    }
                }
            }
            catch
            {
                Debug.Print("problem writing ping frame");
                m_stopClient = true;
            }
        }
        private void sendPongFrame(string sMsg)
        {
            try
            {
                if (!m_stopClient && !m_disconnected && m_bWebSocket && m_client != null && m_stream != null)
                {
                    if (m_client.Connected)
                    {
                        enqueueOutboundFrame(getFrameFromString(sMsg, EOpcodeType.Pong), null, TCIOutboundPriority.Urgent);
                    }
                }
            }
            catch
            {
                Debug.Print("problem writing pong frame");
                m_stopClient = true;
            }
        }
        private void sendTextFrame(string sMsg)
        {
            try
            {
                if (m_authenticationRequired && !m_authenticated && !isAuthenticationProtocolMessage(sMsg)) return;
                if (!m_stopClient && !m_disconnected && m_bWebSocket && m_client != null && m_stream != null)
                {
                    if (m_client.Connected)
                    {
                        enqueueOutboundFrame(getFrameFromString(sMsg, EOpcodeType.Text),
                            sMsg, TCIOutboundPriority.Control, getCoalescedTextFrameKey(sMsg));
                    }
                }
            }
            catch (Exception)
            {
                Debug.Print("problem writing text frame");
                m_stopClient = true;
            }
        }
        private void sendBinaryFrame(byte[] payload, bool payload_is_audio = false)
        {
            try
            {
                if (m_authenticationRequired && !m_authenticated) return;
                if (!m_stopClient && !m_disconnected && m_bWebSocket && m_client != null && m_stream != null)
                {
                    if (m_client.Connected)
                    {
                        enqueueOutboundFrame(GetFrameFromBytes(payload, EOpcodeType.Binary), null, payload_is_audio ? TCIOutboundPriority.Urgent : TCIOutboundPriority.Binary);
                    }
                }
            }
            catch
            {
                Debug.Print("problem writing binary frame");
                m_stopClient = true;
            }
        }

        private void sendCloseFrame()
        {
            try
            {
                if (!m_stopClient && m_bWebSocket && m_client != null && m_stream != null)
                {
                    if (m_client.Connected)
                    {
                        enqueueOutboundFrame(getFrameFromString("", EOpcodeType.ClosedConnection), null, TCIOutboundPriority.Urgent);
                    }
                }
            }
            catch { }
        }
        public void StopSocketListener()
        {
            TCIpermissions.CloseSession(m_authConnectionId);
            TCPIPtciServer server = m_server;
            notifyServerDisconnected(server);
            bool audioStreamsRemoved;
            lock (m_objStreamLock)
            {
                audioStreamsRemoved = m_audioStreamEnabled.Count > 0 || m_tciPttActive;
                m_audioStreamEnabled.Clear();
                m_txUsesTCIAudio = false;
                m_tciPttActive = false;
            }
            clearQueuedTxAudio();
            clearRxAudioStreamState();
            if (audioStreamsRemoved)
                server?.OnAudioStreamsActiveChanged();
            disposeAudioCompression();
            server?.ReleaseActiveTxAudioListener(this);
            server?.RefreshTxAudioSourceState();
            m_server?.RefreshStreamRunState();
            if (m_client != null)
            {
                if (m_tmVFOtimer != null)
                {
                    m_tmVFOtimer.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmVFOtimer = null;
                }
                if (m_tmCentretimer != null)
                {
                    m_tmCentretimer.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmCentretimer = null;
                }
                if (m_tmTXFrequency != null)
                {
                    m_tmTXFrequency.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmTXFrequency = null;
                }
                if (m_tmRxSensors != null)
                {
                    m_tmRxSensors.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmRxSensors.Dispose();
                    m_tmRxSensors = null;
                }
                if (m_tmTxSensors != null)
                {
                    m_tmTxSensors.Change(Timeout.Infinite, Timeout.Infinite);
                    m_tmTxSensors.Dispose();
                    m_tmTxSensors = null;
                }

                if (m_stream != null)
                {
                    sendStop();

                    sendCloseFrame();

                    flushOutboundFrames(100);

                    m_stream.Close();
                    m_stream = null;
                }

                m_stopClient = true;
                m_outboundFrameEvent.Set();
                m_displayFrameEvent.Set();
                m_client.Close();

                if (m_sendThread != null)
                {
                    m_sendThread.Join(200);

                    if (m_sendThread.IsAlive)
                    {
                        m_sendThread.Abort();
                    }
                    m_sendThread = null;
                }

                if (m_displayThread != null)
                {
                    m_displayThread.Join(200);

                    if (m_displayThread.IsAlive)
                    {
                        m_displayThread.Abort();
                    }
                    m_displayThread = null;
                }

                if (m_spectrumProcessor != null)
                {
                    m_spectrumProcessor.FrameAvailable -= spectrumProcessorFrameAvailable;
                    m_spectrumProcessor.Dispose();
                    m_spectrumProcessor = null;
                }

                if (m_VFODataThread != null)
                {
                    m_VFODataThread.Join(200);

                    if (m_VFODataThread.IsAlive)
                    {
                        m_VFODataThread.Abort();
                    }
                    m_VFODataThread = null;
                }

                if (m_clientListenerThread != null)
                {
                    m_clientListenerThread.Join(200);

                    if (m_clientListenerThread.IsAlive)
                    {
                        m_clientListenerThread.Abort();
                        m_disconnected = true;
                        notifyServerDisconnected(server);
                        ClientDisconnectedHandlers?.Invoke();
                    }

                    m_clientListenerThread = null;
                }

                m_server = null;
                m_client = null;
                clearOutboundFrames();
                m_markedForDeletion = true;
            }
        }

        public bool IsMarkedForDeletion()
        {
            return m_markedForDeletion;
        }
        public bool IsDisconnected()
        {
            return m_disconnected;
        }
        public bool IsSecureConnection
        {
            get { return m_secureConnection; }
        }
        public bool IsAuthenticationRequired
        {
            get { return m_authenticationRequired; }
        }
        private int GetFrameLength(Byte[] bytes)
        {
            //https://noio-ws.readthedocs.io/en/latest/overview_of_websockets.html

            if (bytes.Length < 2) return -1; // at least 2 bytes to get payload length

            bool mask = (bytes[1] & 0b10000000) != 0;	// frame is masked bit
            int payloadLen = bytes[1] & 0b01111111;

            if (payloadLen <= 125)
            {
                return mask ? payloadLen + 6 : payloadLen + 2;
            }
            else if (payloadLen == 126)
            {
                // need more bytes
                if (bytes.Length < 4) return -1;
                int extendedLen = (bytes[2] << 8) | bytes[3];
                return mask ? extendedLen + 8 : extendedLen + 4;
            }
            else if (payloadLen == 127)
            {
                // need more bytes
                if (bytes.Length < 10) return -1;
                ulong extendedLen =
                    ((ulong)bytes[2] << 56) |
                    ((ulong)bytes[3] << 48) |
                    ((ulong)bytes[4] << 40) |
                    ((ulong)bytes[5] << 32) |
                    ((ulong)bytes[6] << 24) |
                    ((ulong)bytes[7] << 16) |
                    ((ulong)bytes[8] << 8) |
                    bytes[9];
                if (extendedLen > int.MaxValue - (mask ? 14UL : 10UL)) return -1;
                return (int)(mask ? extendedLen + 14UL : extendedLen + 10UL);
            }

            return -1;
        }
        private void ParseReceiveBuffer(Byte[] bytes)
        {
            if (bytes.Length == 0) return;

            bool mask = (bytes[1] & 0b10000000) != 0;
            EOpcodeType opcode = (EOpcodeType)(bytes[0] & 0b00001111);

            if (opcode == EOpcodeType.ClosedConnection)
            {
                sendCloseFrame();

                m_stopClient = true;
                return;
            }

            int dataLength = 0;
            int keyIndex = 0;
            int payloadLen = bytes[1] & 0b01111111;

            if (payloadLen <= 125)
            {
                keyIndex = 2;
                dataLength = payloadLen;
            }
            else if (payloadLen == 126)
            {
                keyIndex = 4;
                dataLength = (bytes[2] << 8) | bytes[3];
            }
            else if (payloadLen == 127)
            {
                keyIndex = 10;
                ulong extendedLength =
                    ((ulong)bytes[2] << 56) |
                    ((ulong)bytes[3] << 48) |
                    ((ulong)bytes[4] << 40) |
                    ((ulong)bytes[5] << 32) |
                    ((ulong)bytes[6] << 24) |
                    ((ulong)bytes[7] << 16) |
                    ((ulong)bytes[8] << 8) |
                    bytes[9];
                if (extendedLength > int.MaxValue) return;
                dataLength = (int)extendedLength;
            }

            int dataIndex = keyIndex;
            if (mask)
            {
                if (bytes.Length < keyIndex + 4) return;
                dataIndex += 4;
            }
            if (dataLength < 0 || bytes.Length < dataIndex + dataLength) return;

            if (mask)
            {
                byte[] key = new byte[] { bytes[keyIndex], bytes[keyIndex + 1], bytes[keyIndex + 2], bytes[keyIndex + 3] };

                for (int i = 0; i < dataLength; i++)
                {
                    bytes[dataIndex + i] = (byte)(bytes[dataIndex + i] ^ key[i % 4]);
                }
            }

            if (opcode == EOpcodeType.Text)
            {
                parseTextFrame(Encoding.UTF8.GetString(bytes, dataIndex, dataLength));
            }
            else if (opcode == EOpcodeType.Ping)
            {
                sendPongFrame("Thetis");
            }
            else if (opcode == EOpcodeType.Binary)
            {
                if (!handleAuthenticationAndPermissions("binary_tx_audio", null, null)) return;
                byte[] payload = new byte[dataLength];
                Buffer.BlockCopy(bytes, dataIndex, payload, 0, dataLength);
                handleBinaryFrame(payload);
            }
            //else
            //{
            //	Debug.Print("UNNOWN OPCODE " + opcode.ToString());
            //}
        }
        private void handleSetInFocus()
        {
            consoleThreadSafe.Focus();
        }
        private void handleStart()
        {
            if (!consoleThreadSafe.PowerOn)
                consoleThreadSafe.PowerOn = true;
        }
        private void handleStop()
        {
            if (consoleThreadSafe.PowerOn)
                consoleThreadSafe.PowerOn = false;
        }
        private void handleSpotClear()
        {
            SpotManager2.ClearAllSpots(true, false);
        }
        private void handleSplitEnableMessage(string[] args)
        {
            int rx = 0;
            bool bSplit = false;

            bool bOK = int.TryParse(args[0], out rx);
            if (args.Length == 2)
            {
                // set
                if (bOK)
                    bOK = bool.TryParse(args[1], out bSplit);

                if (bOK)
                {
                    if (!consoleThreadSafe.IsSetupFormNull)
                    {
                        if (consoleThreadSafe.SetupForm.SplitFromCATorTCIcancelsQSPLIT)
                        {
                            if (consoleThreadSafe.SetupForm.QuickSplitEnabled)
                                consoleThreadSafe.SetupForm.QuickSplitEnabled = false;
                        }
                    }
                    if (rx == 0 || rx == 1)
                        if (consoleThreadSafe.VFOSplit != bSplit)
                            consoleThreadSafe.VFOSplit = bSplit;
                }
            }
            else if (args.Length == 1)
            {
                // get
                if (bOK)
                {
                    bool bSplitGet = consoleThreadSafe.VFOSplit;
                    sendSplit(rx, bSplitGet);
                }
            }
        }
        private void handleRITEnableMessage(string[] args)
        {
            if (args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;

            if (args.Length == 2)
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                if (rx == 0 || rx == 1)
                    consoleThreadSafe.RITOn = enabled;
            }
            else
            {
                sendRITEnable(rx, consoleThreadSafe.RITOn);
            }
        }
        private void handleXITEnableMessage(string[] args)
        {
            if (args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;

            if (args.Length == 2)
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                if (rx == 0 || rx == 1)
                    consoleThreadSafe.XITOn = enabled;
            }
            else
            {
                sendXITEnable(rx, consoleThreadSafe.XITOn);
            }
        }
        private void handleRITOffsetMessage(string[] args)
        {
            if (args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;

            if (args.Length == 2)
            {
                if (!int.TryParse(args[1], out int offset)) return;
                if (rx == 0 || rx == 1)
                    consoleThreadSafe.RITValue = offset;
            }
            else
            {
                sendRITOffset(rx, consoleThreadSafe.RITValue);
            }
        }
        private void handleXITOffsetMessage(string[] args)
        {
            if (args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;

            if (args.Length == 2)
            {
                if (!int.TryParse(args[1], out int offset)) return;
                if (rx == 0 || rx == 1)
                    consoleThreadSafe.XITValue = offset;
            }
            else
            {
                sendXITOffset(rx, consoleThreadSafe.XITValue);
            }
        }

        private void handleRxBinEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendRxBinEnable(rx, consoleThreadSafe.GetBin(rx + 1));
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                consoleThreadSafe.SetBin(rx + 1, enabled);
            }
        }
        private void handleRxApfEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;
            if (consoleThreadSafe.IsSetupFormNull) return;

            if (args.Length == 1)
            {
                bool enabled = rx == 0 ? consoleThreadSafe.SetupForm.RX1APFEnable : consoleThreadSafe.SetupForm.RX2APFEnable;
                sendRxApfEnable(rx, enabled);
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                if (rx == 0)
                {
                    consoleThreadSafe.SetupForm.RX1APFEnable = enabled;
                }
                else
                {
                    consoleThreadSafe.SetupForm.RX2APFEnable = enabled;
                }
            }
        }
        private void handleRxNfEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendRxNfEnable(rx, consoleThreadSafe.GetMNF(rx + 1));
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                consoleThreadSafe.TNFActive = enabled;
            }
        }
        private void handleLock(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendLock(rx, rx == 0 ? consoleThreadSafe.VFOALock : consoleThreadSafe.VFOBLock);
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                if (rx == 0)
                    consoleThreadSafe.VFOALock = enabled;
                else
                    consoleThreadSafe.VFOBLock = enabled;
            }
        }
        private void handleVFOLock(string[] args)
        {
            if (args == null || args.Length < 2 || args.Length > 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (!int.TryParse(args[1], out int chan)) return;

            if (args.Length == 2)
            {
                if (tryGetVFOLockState(rx, chan, out bool enabled))
                    sendVFOLock(rx, chan, enabled);
            }
            else
            {
                if (!bool.TryParse(args[2], out bool enabled)) return;
                trySetVFOLockState(rx, chan, enabled);
            }
        }
        private void handleSqlEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendSqlEnable(rx, consoleThreadSafe.GetSqlMode(rx + 1) != SquelchState.OFF);
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                consoleThreadSafe.SetSqlMode(rx + 1, enabled ? SquelchState.SQL : SquelchState.OFF);
            }
        }
        private void handleSqlEnableEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendSqlEnableEx(rx, consoleThreadSafe.GetSqlMode(rx + 1));
            }
            else
            {
                if (int.TryParse(args[1], out int state))
                {
                    if(state < (int)SquelchState.OFF || state >= (int)SquelchState.LAST) return;
                    
                    consoleThreadSafe.SetSqlMode(rx + 1, (SquelchState)state);
                }
            }
        }
        private void handleSqlLevel(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendSqlLevel(rx, consoleThreadSafe.GetSql(rx + 1));
            }
            else
            {
                if (!int.TryParse(args[1], out int level)) return;
                level = Math.Max(-140, Math.Min(0, level));
                consoleThreadSafe.SetSql(rx + 1, level);
            }
        }
        private void handleDiglOffset(string[] args, bool hasArgs = true)
        {
            if (!hasArgs || args == null || args.Length == 0)
            {
                sendDiglOffset(consoleThreadSafe.DIGLClickTuneOffset);
                return;
            }

            if (!int.TryParse(args[0], out int offset)) return;
            offset = Math.Max(0, Math.Min(4000, offset));
            consoleThreadSafe.DIGLClickTuneOffset = offset;
        }
        private void handleDiguOffset(string[] args, bool hasArgs = true)
        {
            if (!hasArgs || args == null || args.Length == 0)
            {
                sendDiguOffset(consoleThreadSafe.DIGUClickTuneOffset);
                return;
            }

            if (!int.TryParse(args[0], out int offset)) return;
            offset = Math.Max(0, Math.Min(4000, offset));
            consoleThreadSafe.DIGUClickTuneOffset = offset;
        }
        private void handleCwMacrosSpeed(string[] args, bool hasArgs = true)
        {
            if (!hasArgs || args == null || args.Length < 1)
            {
                if (m_server != null)
                    sendCwMacrosSpeed(m_server.GetCwMacrosSpeed());
                return;
            }

            if (!int.TryParse(args[0], out int speed)) return;
            m_server?.SetCwMacrosSpeed(speed);
        }
        private void handleCwMacrosDelay(string[] args, bool hasArgs = true)
        {
            if (!hasArgs || args == null || args.Length < 1)
            {
                if (m_server != null)
                    sendCwMacrosDelay(m_server.GetCwMacrosDelay());
                return;
            }

            if (!int.TryParse(args[0], out int delayMs)) return;
            m_server?.SetCwMacrosDelay(delayMs);
        }
        private void handleCwKeyerSpeed(string[] args, bool hasArgs = true)
        {
            if (!hasArgs || args == null || args.Length < 1)
            {
                if (m_server != null)
                    sendCwKeyerSpeed(m_server.GetCwKeyerSpeed());
                return;
            }

            if (!int.TryParse(args[0], out int speed)) return;
            m_server?.SetCwKeyerSpeed(speed);
        }
        private void handleCwMacrosSpeedUp(string[] args)
        {
            if (args == null || args.Length != 1) return;
            if (!int.TryParse(args[0], out int amount)) return;
            m_server?.IncreaseCwMacrosSpeed(amount);
        }
        private void handleCwMacrosSpeedDown(string[] args)
        {
            if (args == null || args.Length != 1) return;
            if (!int.TryParse(args[0], out int amount)) return;
            m_server?.DecreaseCwMacrosSpeed(amount);
        }
        private void handleCwMacros(string[] args, int stop_version)
        {
            if (args == null || args.Length < 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            string text = string.Join(",", args.Skip(1).ToArray());
            m_server?.SendCwMacro(this, rx, text, stop_version);
        }
        private void handleCwTerminal(string[] args)
        {
            if (args == null || args.Length != 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;
            if (!bool.TryParse(args[1], out bool enabled)) return;

            m_server?.SetCwTerminalEnabled(this, rx, enabled);
        }
        private void handleCwMsg(string[] args, int stop_version)
        {
            if (args == null || args.Length < 1) return;

            if (args.Length == 1)
            {
                m_server?.UpdateCwMessageCallsign(this, args[0], stop_version);
                return;
            }

            if (args.Length < 4) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            string prefix = args[1];
            string callsign = args[2];
            string suffix = string.Join(",", args.Skip(3).ToArray());
            m_server?.SendCwMessage(this, rx, prefix, callsign, suffix, stop_version);
        }
        private void handleCwMacrosStop()
        {
            m_server?.StopCwMacros(this);
        }
        private void handleKeyer(string[] args, int stop_version)
        {
            if (args == null || args.Length < 2 || args.Length > 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;
            if (!bool.TryParse(args[1], out bool pressed)) return;

            int durationMs = 0;
            if (args.Length > 2 && !int.TryParse(args[2], out durationMs)) return;

            m_server?.HandleCwKeyer(this, rx, pressed, Math.Max(0, durationMs), stop_version);
        }
        private void handleTrxMessage(string[] args)
        {
            int rx = 0;
            bool bMox = false;

            bool bOK = int.TryParse(args[0], out rx);
            if (bOK && args.Length > 1)
                bOK = bool.TryParse(args[1], out bMox);

            if (args.Length > 1)
            {
                if (bOK && bMox && consoleThreadSafe.TCIReceiveOnly) return; // MW0LGE(ai)
                if (bOK && shouldIgnoreTrxForCurrentCwBreakIn())
                {
                    bool releaseOwner;
                    lock (m_objStreamLock)
                    {
                        releaseOwner = m_tciPttActive;
                        m_txUsesTCIAudio = false;
                        m_tciPttActive = false;
                    }

                    clearQueuedTxAudio();
                    if (releaseOwner)
                        m_server?.ReleaseActiveTxAudioListener(this);

                    m_server?.RefreshTxAudioSourceState();
                    m_server?.RefreshStreamRunState();
                    m_server?.OnAudioStreamsActiveChanged();
                    return;
                }

                bool useTciAudio = args.Length > 2 && args[2].ToLower() == "tci";
                bool alreadyMox = consoleThreadSafe.MOX;
                bool alreadyActiveTciPtt;
                lock (m_objStreamLock)
                {
                    alreadyActiveTciPtt = m_tciPttActive;
                }

                bool wantsActiveTciPtt = useTciAudio && bOK && bMox && (!alreadyMox || alreadyActiveTciPtt);
                bool ownsActiveTciPtt = false;

                if (wantsActiveTciPtt)
                {
                    if (m_server != null)
                        ownsActiveTciPtt = m_server.TryAcquireActiveTxAudioListener(this);
                    else
                        ownsActiveTciPtt = true;
                }
                else
                {
                    if (m_server != null)
                        m_server.ReleaseActiveTxAudioListener(this);
                }

                lock (m_objStreamLock)
                {
                    m_txUsesTCIAudio = useTciAudio;
                    m_tciPttActive = wantsActiveTciPtt && ownsActiveTciPtt;
                }

                if (!m_tciPttActive)
                    clearQueuedTxAudio();

                if (bOK)
                {
                    if (bMox && alreadyMox)
                    {
                        m_server?.RefreshTxAudioSourceState();
                        m_server?.RefreshStreamRunState();
                        return;
                    }

                    if (rx == 0)
                    {
                        if (consoleThreadSafe.RX2Enabled && consoleThreadSafe.VFOBTX)
                            consoleThreadSafe.VFOATX = true;

                        if (consoleThreadSafe.MOX != bMox || (!bMox && consoleThreadSafe.TCIPTT)) // MW0LGE(ai) Cancel pending PTT too.
                            consoleThreadSafe.TCIPTT = bMox;
                    }
                    else if (rx == 1 && consoleThreadSafe.RX2Enabled)
                    {
                        if (!consoleThreadSafe.VFOBTX)
                            consoleThreadSafe.VFOBTX = true;

                        if (consoleThreadSafe.MOX != bMox || (!bMox && consoleThreadSafe.TCIPTT)) // MW0LGE(ai) Cancel pending PTT too.
                            consoleThreadSafe.TCIPTT = bMox;
                    }

                    if (!bMox)
                        m_server?.NotifyCwTciPttReleased(this);
                }

                m_server?.RefreshTxAudioSourceState();
                m_server?.RefreshStreamRunState();
                m_server?.OnAudioStreamsActiveChanged();
            }
            else if (bOK && args.Length == 1)
            {
                sendMOX(rx, consoleThreadSafe.MOX, m_txUsesTCIAudio);
            }
        }

        private bool shouldIgnoreTrxForCurrentCwBreakIn()
        {
            if (consoleThreadSafe == null) return false;

            bool txOnRx2 = consoleThreadSafe.RX2Enabled && consoleThreadSafe.VFOBTX;
            DSPMode mode = txOnRx2 ? consoleThreadSafe.RX2DSPMode : consoleThreadSafe.RX1DSPMode;

            if (mode != DSPMode.CWL && mode != DSPMode.CWU)
                return false;

            BreakIn breakInMode = consoleThreadSafe.CurrentBreakInMode;
            return breakInMode == BreakIn.QSK || breakInMode == BreakIn.Manual;
        }
        private void updateIF(int rx, int chan)
        {
            if(rx < 0 || rx > 1 || chan < 0 || chan > 1) return;

            int IF = 0;
            switch (rx)
            {
                case 0:
                    IF = chan == 0 ? (int)((consoleThreadSafe.VFOAFreq - consoleThreadSafe.CentreFrequency) * 1e6) : (int)((consoleThreadSafe.VFOBFreq - consoleThreadSafe.CentreFrequency) * 1e6);
                    break;
                case 1:
                    // just return vfo b
                    IF = (int)((consoleThreadSafe.VFOBFreq - consoleThreadSafe.CentreRX2Frequency) * 1e6);
                    break;
            }

            sendIF(rx, chan, IF);
        }
        private void handleIF(string[] args)
        {
            int rx = 0;
            int chan = 0;
            long lIF = 0;

            bool bOK = int.TryParse(args[0], out rx);
            if (bOK)
                bOK = int.TryParse(args[1], out chan);
            if (args.Length == 3)
            {
                if (bOK)
                    bOK = long.TryParse(args[2], out lIF);

                if (bOK)
                {
                    double dIF = lIF / 1e6;
                    double vfo;

                    if (rx == 0)
                    {
                        vfo = consoleThreadSafe.CentreFrequency + dIF;
                        vfo = Math.Round(vfo, 6);
                        if (chan == 0)
                        {
                            if (consoleThreadSafe.VFOAFreq != vfo)
                                consoleThreadSafe.VFOAFreq = vfo;
                        }
                        else if (chan == 1)
                        {
                            if (consoleThreadSafe.VFOBFreq != vfo)
                                consoleThreadSafe.VFOBFreq = vfo;
                        }
                    }
                    else if (rx == 1)
                    {
                        if (consoleThreadSafe.RX2Enabled)
                        {
                            vfo = consoleThreadSafe.CentreRX2Frequency + dIF;
                            vfo = Math.Round(vfo, 6);
                            if (chan == 0)
                            {
                                if (consoleThreadSafe.VFOBFreq != vfo)
                                    consoleThreadSafe.VFOBFreq = vfo;
                            }
                            else if (chan == 1)
                            {
                                if (consoleThreadSafe.VFOBFreq != vfo)
                                    consoleThreadSafe.VFOBFreq = vfo;
                            }
                        }
                    }
                }
            }
            else if (args.Length == 2)
            {
                bool bVFOaUseRX2;
                if (m_server != null && consoleThreadSafe != null)
                    bVFOaUseRX2 = consoleThreadSafe.RX2Enabled && m_server.UseRX1VFOaForRX2VFOa;
                else
                    bVFOaUseRX2 = false;

                // query
                if (bOK)
                {
                    double dIF = 0;
                    if (rx == 0)
                    {
                        if (chan == 0)
                        {
                            dIF = consoleThreadSafe.VFOAFreq - consoleThreadSafe.CentreFrequency;
                        }
                        else if (chan == 1)
                        {
                            dIF = consoleThreadSafe.VFOBFreq - consoleThreadSafe.CentreFrequency;
                        }
                    }
                    else if (rx == 1)
                    {
                        if (chan == 0)
                        {
                            if (bVFOaUseRX2)
                                dIF = consoleThreadSafe.VFOAFreq - consoleThreadSafe.CentreFrequency;
                            else
                                dIF = consoleThreadSafe.VFOBFreq - consoleThreadSafe.CentreRX2Frequency;
                        }
                        else
                        {
                            dIF = consoleThreadSafe.VFOBFreq - consoleThreadSafe.CentreRX2Frequency;
                        }
                    }

                    dIF *= 1e6; // into HZ
                    sendIF(rx, chan, (int)dIF);
                }
            }
        }
        private bool isDDSoutsideHWSampleRate(int rx, double dds, double centre_freq)
        {
            if (rx < 0 || rx >= m_hwSampleRate.Length) return false;

            double sample_rate = m_hwSampleRate[rx];
            double half_sample_rate = (sample_rate / 2.0) / 1000000.0;

            return Math.Abs(dds - centre_freq) > half_sample_rate;
        }
        private void handleDDS(string[] args)
        {
            int rx = 0;
            long ddsLong = 0;

            bool bOK = int.TryParse(args[0], out rx);

            if (args.Length == 2)
            {
                if (bOK)
                    bOK = long.TryParse(args[1], out ddsLong);
                if (bOK)
                {
                    //[2.10.3.16]MW0LGE we need to adjust dds here by cw pitch. Outbound dds messages are modified by cw offset if in cw mode,
                    //so we need to do the revers in an inbound
                    ddsLong -= consoleThreadSafe.GetDSPcwPitchShiftToZero(rx + 1);

                    double dds = ddsLong / 1e6;

                    //[2.10.3.16]MW0LGE changes here to fix issue with dds causing multiple IF messages
                    //also, a DDS when ctun is off will cause direct frequency change to the dds, updating the vfo
                    //also, if dds is outside current H/W sample range, then update vfo to dds
                    //this can be followed by an IF message if necessary
                    bool consider_outside = m_server != null && m_server.DistantDDSMovesVFO;
                    if (rx == 0)
                    {
                        double oldCF = consoleThreadSafe.CentreFrequency;
                        consoleThreadSafe.CentreFrequency = dds;
                        bool outsideDDS = !consoleThreadSafe.ClickTuneDisplay || (consider_outside && isDDSoutsideHWSampleRate(rx, dds, oldCF));
                        consoleThreadSafe.MoveSpectrum(1, dds, outsideDDS);

                        //double c = dds - consoleThreadSafe.CentreFrequency;
                        //c = Math.Round(c, 6);
                        //consoleThreadSafe.CentreFrequency = dds;
                        //consoleThreadSafe.VFOAFreq += c;
                    }
                    else if (rx == 1)
                    {
                        double oldCF = consoleThreadSafe.CentreRX2Frequency;
                        consoleThreadSafe.CentreRX2Frequency = dds;
                        bool outsideDDS = !consoleThreadSafe.ClickTuneRX2Display || (consider_outside && isDDSoutsideHWSampleRate(rx, dds, oldCF));
                        consoleThreadSafe.MoveSpectrum(2, dds, outsideDDS);

                        //double c = dds - consoleThreadSafe.CentreRX2Frequency;
                        //c = Math.Round(c, 6);
                        //consoleThreadSafe.CentreRX2Frequency = dds;
                        //consoleThreadSafe.VFOBFreq += c;
                    }
                }
            }
            else if (bOK && args.Length == 1)
            {
                // query
                if (bOK)
                {
                    double dds = 0;
                    if (rx == 0)
                    {
                        dds = consoleThreadSafe.CentreFrequency;
                    }
                    else if (rx == 1)
                    {
                        dds = consoleThreadSafe.CentreRX2Frequency;
                    }

                    sendDDS(rx, (long)(dds * 1e6));
                }
            }
        }

        private void handleVFOMessage(string[] args)
        {
            int rx = 0;
            int chan = 0;
            long freq = 0;

            bool bVFOaUseRX2;
            if (m_server != null && consoleThreadSafe != null)
                bVFOaUseRX2 = consoleThreadSafe.RX2Enabled && m_server.UseRX1VFOaForRX2VFOa;
            else
                bVFOaUseRX2 = false;

            bool bOK = int.TryParse(args[0], out rx);
            if (bOK)
                bOK = int.TryParse(args[1], out chan);
            if (args.Length == 3)
            {
                if (bOK)
                    bOK = long.TryParse(args[2], out freq);

                if (bOK)
                {
                    double vfo = freq / 1e6;
                    vfo = Math.Round(vfo, 6);

                    if (rx == 0)
                    {
                        if (chan == 0)
                        {
                            if (consoleThreadSafe.VFOAFreq != vfo)
                                consoleThreadSafe.VFOAFreq = vfo;
                        }
                        else if (chan == 1)
                        {
                            if (consoleThreadSafe.VFOBFreq != vfo)
                                consoleThreadSafe.VFOBFreq = vfo;
                        }
                    }
                    else if (rx == 1)
                    {
                        if (consoleThreadSafe.RX2Enabled)
                        {
                            if (chan == 0)
                            {
                                if (bVFOaUseRX2)
                                {
                                    if (consoleThreadSafe.VFOAFreq != vfo)
                                        consoleThreadSafe.VFOAFreq = vfo;
                                }
                                else
                                {
                                    if (consoleThreadSafe.VFOBFreq != vfo)
                                        consoleThreadSafe.VFOBFreq = vfo;
                                }
                            }
                            else if (chan == 1)
                            {
                                if (consoleThreadSafe.VFOBFreq != vfo)
                                    consoleThreadSafe.VFOBFreq = vfo;
                            }
                        }
                    }
                }
            }
            else if (args.Length == 2)
            {
                if (bOK)
                {
                    double vfo = 0;
                    if (rx == 0)
                    {
                        if (chan == 0)
                        {
                            vfo = consoleThreadSafe.VFOAFreq;
                        }
                        else if (chan == 1)
                        {
                            vfo = consoleThreadSafe.VFOBFreq;
                        }
                    }
                    else if (rx == 1)
                    {
                        if (chan == 0)
                        {
                            if (bVFOaUseRX2)
                                vfo = consoleThreadSafe.VFOAFreq;
                            else
                                vfo = consoleThreadSafe.VFOBFreq;
                        }
                        else
                        {
                            vfo = consoleThreadSafe.VFOBFreq;
                        }
                    }

                    TCPIPtciSocketListener.VFOData vfod = new TCPIPtciSocketListener.VFOData()
                    {
                        cen = false,
                        centreMHz = -1,
                        rx = bVFOaUseRX2 ? 1 : rx,
                        freqMHz = vfo,
                        offsetHz = -1,
                        chan = chan,
                        duplicate_tochan = -1,
                        replace_if_duplicated = false,
                        sendIF = false
                    };

                    VFOChange(vfod);
                }
            }
        }

        private void handleModulationMessage(string[] args)
        {
            bool bOK = int.TryParse(args[0], out int rx);

            if (args.Length == 2)
            {
                if (bOK)
                {
                    DSPMode mode;

                    switch (args[1].ToLower())
                    {
                        case "lsb":
                            mode = DSPMode.LSB;
                            break;
                        case "usb":
                            mode = DSPMode.USB;
                            break;
                        case "dsb":
                            mode = DSPMode.DSB;
                            break;
                        case "am":
                            mode = DSPMode.AM;
                            break;
                        case "sam":
                            mode = DSPMode.SAM;
                            break;
                        case "nfm":
                        case "fm":
                            mode = DSPMode.FM;
                            break;
                        case "cw":
                            //change if needed [2.10.3.6]MW0LGE fixes #365
                            bool bChange = false;
                            if (m_server != null && consoleThreadSafe != null)
                            {
                                if (m_server.CWbecomesCWUabove10mhz)
                                {
                                    bool bVFOA10orAbove = consoleThreadSafe.VFOAFreq >= 10.0;
                                    bool bVFOB10orAbove = consoleThreadSafe.VFOBFreq >= 10.0;

                                    if (rx == 0)
                                    {
                                        if (consoleThreadSafe.VFOATX)
                                            bChange = bVFOA10orAbove;
                                        else
                                            bChange = bVFOB10orAbove;
                                    }
                                    else if (rx == 1)
                                    {
                                        if (consoleThreadSafe.VFOBTX)
                                            bChange = bVFOB10orAbove;
                                        else
                                            bChange = bVFOA10orAbove;
                                    }
                                }
                            }
                            mode = bChange ? DSPMode.CWU : DSPMode.CWL;
                            break;
                        case "cwl":
                            mode = DSPMode.CWL;
                            break;
                        case "cwu":
                            mode = DSPMode.CWU;
                            break;
                        case "digl":
                            mode = DSPMode.DIGL;
                            break;
                        case "digu":
                            mode = DSPMode.DIGU;
                            break;
                        default:
                            mode = DSPMode.FIRST;
                            break;

                    }
                    if (mode != DSPMode.FIRST)
                    {
                        if (rx == 0)
                        {
                            if (consoleThreadSafe.RX1DSPMode != mode)
                                consoleThreadSafe.RX1DSPMode = mode;
                        }
                        else if (rx == 1)
                        {
                            if (consoleThreadSafe.RX2DSPMode != mode)
                                consoleThreadSafe.RX2DSPMode = mode;
                        }
                    }
                }
            }
            else if (bOK && args.Length == 1)
            {
                //query
                if (rx == 0)
                {
                    sendMode(rx, consoleThreadSafe.RX1DSPMode);
                }
                else if (rx == 1)
                {
                    sendMode(rx, consoleThreadSafe.RX2DSPMode);
                }
            }
        }
        private void handleDeleteSpot(string[] args)
        {
            if (args.Length == 1)
            {
                SpotManager2.DeleteSpot(args[0]);
            }
        }

        // line out to switch vacs
        private void lineOutEnable(int vac_number, bool enable)
        {
            // MW0LGE(ai) Listen-only access must not activate the new TX or microphone routes.
            if (vac_number < 0 || vac_number >= VacRouter.Count) return;
            // MW0LGE(ai) Check the current route and apply the change on the same UI turn.
            if (consoleThreadSafe.InvokeRequired)
            {
                consoleThreadSafe.Invoke(new MethodInvoker(() => lineOutEnable(vac_number, enable)));
                return;
            }
            if (VacRouter.NeedsTransmitPermission(vac_number) && !hasPermission(TCIpermissions.TX_PTT))
            {
                sendTextFrame("permission_denied:" + TCIpermissions.TX_PTT + ";");
                return;
            }
            // MW0LGE(ai) Use the same receive-only guard for automatic, split and explicit TX.
            VacRouter.EnableOnUI(consoleThreadSafe, vac_number, enable);
        }

        private void handleLineOutStart(string[] args)
        {
            if (args.Length == 1)
            {
                bool bOK = int.TryParse(args[0], out int vac_number);

                if (bOK && !consoleThreadSafe.IsSetupFormNull)
                {
                    lineOutEnable(vac_number, true);
                }
            }
        }

        private void handleLineOutStop(string[] args)
        {
            if (args.Length == 1)
            {
                bool bOK = int.TryParse(args[0], out int vac_number);

                if (bOK && !consoleThreadSafe.IsSetupFormNull)
                {
                    lineOutEnable(vac_number, false);
                }
            }
        }
        //
        private void handleDrive(string[] args)
        {
            if (args.Length < 1) return;

            bool bOK = int.TryParse(args[0], out int rx);

            if (bOK && args.Length == 2)
            {
                //set
                bOK = int.TryParse(args[1], out int pwr);
                if (bOK)
                {
                    consoleThreadSafe.PWR = pwr;
                }
            }
            else if (bOK && args.Length == 1)
            {
                //read
                int pwr;
                if (consoleThreadSafe.SendLimitedPowerLevels)
                    pwr = consoleThreadSafe.PWRConstrained;
                else
                    pwr = consoleThreadSafe.PWR;

                sendDrivePower(rx, pwr);
            }
        }
        private void handleTuneDrive(string[] args)
        {
            if (args.Length < 1) return;

            bool bOK = int.TryParse(args[0], out int rx);

            if (bOK && args.Length == 2)
            {
                //set
                bOK = int.TryParse(args[1], out int pwr);
                if (bOK)
                {
                    switch (consoleThreadSafe.TuneDrivePowerOrigin)
                    {
                        case DrivePowerSource.DRIVE_SLIDER:
                            consoleThreadSafe.PWR = pwr;
                            break;
                        case DrivePowerSource.TUNE_SLIDER:
                            consoleThreadSafe.TunePWR = pwr;
                            break;
                    }
                }
            }
            else if (bOK && args.Length == 1)
            {
                //read
                int pwr = 0;
                switch (consoleThreadSafe.TuneDrivePowerOrigin)
                {
                    case DrivePowerSource.DRIVE_SLIDER:
                        if (consoleThreadSafe.SendLimitedPowerLevels)
                            pwr = consoleThreadSafe.PWRConstrained;
                        else
                            pwr = consoleThreadSafe.PWR;
                        break;
                    case DrivePowerSource.TUNE_SLIDER:
                        if (consoleThreadSafe.SendLimitedPowerLevels)
                            pwr = consoleThreadSafe.TunePWRConstrained;
                        else
                            pwr = consoleThreadSafe.TunePWR;
                        break;
                    case DrivePowerSource.FIXED:
                        pwr = consoleThreadSafe.TunePower;
                        break;
                }

                sendTunePower(rx, pwr);
            }
        }
        private void handleMute(string[] args, bool hasArgs = true)
        {
            if (hasArgs && args.Length == 1)
            {
                bool bOK = bool.TryParse(args[0], out bool mute);
                //set
                if (bOK)
                {
                    consoleThreadSafe.MUT = mute;
                    consoleThreadSafe.MUT2 = mute;
                }
            }
            else if (!hasArgs)
            {
                //read
                sendMute(consoleThreadSafe.MUT || consoleThreadSafe.MUT2);
            }
        }
        private void handleMuteRX(string[] args)
        {
            if (args.Length < 1) return;

            bool bOK = int.TryParse(args[0], out int rx);

            if (bOK && args.Length == 2)
            {
                //set
                bOK = bool.TryParse(args[1], out bool mute);
                if (bOK)
                {
                    if (rx == 0)
                        consoleThreadSafe.MUT = mute;
                    else if (rx == 1)
                        consoleThreadSafe.MUT2 = mute;
                }
            }
            else if (bOK && args.Length == 1)
            {
                //read
                sendMuteRX(rx, rx == 0 ? consoleThreadSafe.MUT : consoleThreadSafe.MUT2);
            }
        }
        private void handleMicGain(string[] args)
        {
            if (args.Length < 1) return;

            bool bOK = int.TryParse(args[0], out int rx);

            if (bOK && args.Length >= 2) // we do nothing with min/max if sent in
            {
                //set
                bool mute_ok = bool.TryParse(args[1], out bool mute);
                bool gain_db_ok = int.TryParse(args[2], out int gain_db);
                if (!gain_db_ok)
                {
                    gain_db = -999;
                    gain_db_ok = true;
                }                

                if (mute_ok && gain_db_ok)
                {
                    consoleThreadSafe.MicMute = !mute; // MicMute set to false to mute it
                    if (gain_db != -999) consoleThreadSafe.MicGainDb = gain_db;
                }
            }
            else if (bOK && args.Length == 1)
            {
                //same values whatever rx is queried, as only one setting
                sendMicGain(rx, consoleThreadSafe.MicMuted, consoleThreadSafe.MicGainDb, consoleThreadSafe.MicGainMin, consoleThreadSafe.MicGainMax);
            }
        }
        private void handleMONEnable(string[] args, bool hasArgs = true)
        {
            if (hasArgs && args.Length == 1)
            {
                //set
                bool bOK = bool.TryParse(args[0], out bool enable);
                if (bOK)
                {
                    consoleThreadSafe.MON = enable;
                }
            }
            else if (!hasArgs)
            {
                //read
                sendMONEnable(consoleThreadSafe.MON);
            }
        }
        private double linearToDbVolume(int volume)
        {
            double dbMin = -60f;
            double dbMax = 0;
            double linearMax = 100f;
            double linearMin = 0;

            double dbValue = ((volume - linearMin) / (linearMax - linearMin)) * (dbMax - dbMin) + dbMin;

            return Math.Max(dbMin, Math.Min(dbMax, dbValue));
        }
        private int dbToLinearVolume(double dBLevel)
        {
            double dbMin = -60f;
            double dbMax = 0;
            double linearMax = 100f;
            double linearMin = 0;

            double linearValue = ((dBLevel - dbMin) / (dbMax - dbMin)) * (linearMax - linearMin) + linearMin;
            linearValue = Math.Max(linearMin, Math.Min(linearMax, linearValue));

            return (int)linearValue;
        }
        private void handleMONVolume(string[] args, bool hasArgs = true)
        {
            if (hasArgs && args.Length == 1)
            {
                //set
                bool bOK = double.TryParse(args[0], out double dBLevel);
                if (bOK)
                {
                    consoleThreadSafe.TXAF = dbToLinearVolume(dBLevel);
                }
            }
            else if (!hasArgs)
            {
                //read
                sendMONVolume(linearToDbVolume(consoleThreadSafe.TXAF));
            }
        }
        private void handleVolume(string[] args, bool hasArgs = true)
        {
            if (hasArgs && args.Length == 1)
            {
                if (!double.TryParse(args[0], out double dBLevel)) return;
                consoleThreadSafe.AF = dbToLinearVolume(dBLevel);
            }
            else if (!hasArgs)
            {
                sendVolume(linearToDbVolume(consoleThreadSafe.AF));
            }
        }
        private void handleSpotSimulateClick(string[] args)
        {
            if (m_server == null) return;

            if (args.Length == 2)
            {
                string callsign = args[0];
                bool bOK = long.TryParse(args[1], out long freq);
                if (bOK)
                {
                    m_server.SendSpotSimulationClickToAll(callsign, freq);
                }
            }
        }
        private void handleSpot(string[] args, bool is_json, string msg)
        {
            if (args.Length >= 4) // 4 as argument 5 may contain commas
            {
                long freq = 0;
                uint argb = 0;
                DSPMode mode = DSPMode.FIRST;
                bool json_found = false;

                string sAdditional = "";
                if (!is_json)
                {
                    // join 5+ arguments back together
                    for (int i = 4; i < args.Length; i++)
                    {
                        sAdditional += args[i] + ",";
                    }
                    if (sAdditional.EndsWith(",")) sAdditional = sAdditional.Substring(0, sAdditional.Length - 1);
                }
                else
                {
                    int thetis_tag = msg.ToLower().IndexOf("[json]{");
                    if (thetis_tag > -1)
                    {
                        sAdditional = msg.Substring(thetis_tag + 6); // +8  =  the len of [json]
                        json_found = true;
                    }
                    else
                    {
                        // we should have found a [json] tag, ignore if not
                        return;
                    }
                }

                bool bOK = long.TryParse(args[2], out freq);
                if (bOK)
                    bOK = uint.TryParse(args[3], out argb);
                if (bOK)
                {
                    bOK = Enum.TryParse(args[1].ToUpper(), out mode);
                    if (!bOK)
                    {
                        bool isFreqencyNormallyUSB = freq >= 10000000 || (freq >= 5300000 && freq < 5410000);

                        string mode_filtered = SpotManager2.FilterForRawMode(args[1].ToLower());

                        switch (mode_filtered)
                        {
                            case "lsb":
                                mode = DSPMode.LSB;
                                break;
                            case "usb":
                                mode = DSPMode.USB;
                                break;
                            case "am":
                                mode = DSPMode.AM;
                                break;
                            case "fm":
                            case "nfm":
                                mode = DSPMode.FM;
                                break;
                            case "dsb":
                                mode = DSPMode.DSB;
                                break;
                            case "drm":
                                mode = DSPMode.DRM;
                                break;
                            case "spec":
                                mode = DSPMode.SPEC;
                                break;
                            case "sam":
                                mode = DSPMode.SAM;
                                break;
                            case "cwl":
                                mode = DSPMode.CWL;
                                break;
                            case "cwu":
                                mode = DSPMode.CWU;
                                break;
                            case "digu":
                                mode = DSPMode.DIGU;
                                break;
                            case "digl":
                                mode = DSPMode.DIGL;
                                break;
                            case "ssb":
                                if (isFreqencyNormallyUSB)
                                    mode = DSPMode.USB;
                                else
                                    mode = DSPMode.LSB;
                                break;
                            case "cw":
                                switch (m_server.CWSpotForce)
                                {
                                    case TCICWSpotForce.CWU:
                                        mode = DSPMode.CWU;
                                        break;
                                    case TCICWSpotForce.CWL:
                                        mode = DSPMode.CWL;
                                        break;
                                    case TCICWSpotForce.DEFAULT:
                                    default:
                                        if (isFreqencyNormallyUSB)
                                            mode = DSPMode.CWU;
                                        else
                                            mode = DSPMode.CWL;
                                        break;
                                }
                                break;
                            case "rtty":
                            case "psk":
                            case "olivia":
                            case "jt65":
                            case "jt9":
                            case "contesa":
                            case "fsk":
                            case "mt63":
                            case "domi":
                            case "packtor":
                            case "sstv":
                                if (isFreqencyNormallyUSB)
                                    mode = DSPMode.DIGU;
                                else
                                    mode = DSPMode.DIGL;
                                break;
                            case "ft8":
                                mode = DSPMode.DIGU; // always usb on ft8
                                break;
                            default:
                                // unknown mode, just set to first, so that Display will draw it centred at least
                                mode = DSPMode.FIRST;
                                break;
                        }
                        bOK = true;
                    }
                }
                if (bOK)
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(sAdditional);
                    byte[] converted = Encoding.Convert(Encoding.UTF8, Encoding.Unicode, bytes);

                    string sAdditionalConvertedText = Encoding.Unicode.GetString(converted, 0, converted.Length);

                    if (sAdditionalConvertedText.ToLower() == "nil") sAdditionalConvertedText = ""; //[2.10.3.6]MW0LGE rumlog fills arg5 with Nil - spotted buy GW3JVB
                                                                                                    //downside is that any additional text that is the string 'nil'
                                                                                                    //will be removed, not that it is too much of an issue

                    SpotManager2.JsonSpotData jsonSpotData = null;

                    if (json_found)
                    {
                        try
                        {
                            jsonSpotData = JsonConvert.DeserializeObject<SpotManager2.JsonSpotData>(sAdditionalConvertedText);
                        }
                        catch
                        {
                            // json failed in some way, ignore
                            return;
                        }
                    }

                    SpotManager2.AddSpot(args[0], mode, freq, Color.FromArgb((int)argb), sAdditionalConvertedText, jsonSpotData);
                }
            }
        }

        private void handleTune(string[] args)
        {
            int rx = 0;
            bool tune = false;

            if (args.Length == 2)
            {
                bool bOK = int.TryParse(args[0], out rx);

                if (bOK)
                {
                    bool forRX1 = rx == 0 && (!consoleThreadSafe.RX2Enabled || (consoleThreadSafe.RX2Enabled && !consoleThreadSafe.VFOBTX));
                    bool forRX2 = rx == 1 && consoleThreadSafe.VFOBTX && consoleThreadSafe.RX2Enabled;
                    if (!forRX1 && !forRX2) return;
                }

                if (bOK)
                {                    
                    bOK = bool.TryParse(args[1], out tune);
                }
                if (bOK)
                {
                    if (consoleThreadSafe.TUN != tune)
                        consoleThreadSafe.TUN = tune;
                }
            }
            else if (args.Length == 1)
            {
                //query
                sendTune(rx, consoleThreadSafe.TUN);
            }
        }
        private void handleTwoTone(string[] args)
        {
            int rx = 0;
            bool twotone = false;

            if (args.Length == 2)
            {
                bool bOK = int.TryParse(args[0], out rx);

                if (bOK)
                {
                    bool forRX1 = rx == 0 && (!consoleThreadSafe.RX2Enabled || (consoleThreadSafe.RX2Enabled && !consoleThreadSafe.VFOBTX));
                    bool forRX2 = rx == 1 && consoleThreadSafe.VFOBTX && consoleThreadSafe.RX2Enabled;
                    if (!forRX1 && !forRX2) return;
                }

                if (bOK)
                    bOK = bool.TryParse(args[1], out twotone);
                if (bOK)
                {
                    if (consoleThreadSafe.TwoTone != twotone)
                        consoleThreadSafe.TwoTone = twotone;
                }
            }
            else if (args.Length == 1)
            {
                //query
                sendTwoTone(rx, consoleThreadSafe.TwoTone);
            }
        }
        private void handleRxFilterBand(string[] args)
        {
            if (m_server == null) return;

            int rx = 0;
            int low = 0;
            int high = 0;

            if (args.Length == 1)
            {
                //read
                bool bOK = int.TryParse(args[0], out rx);

                switch (rx)
                {
                    case 0:
                        low = consoleThreadSafe.RX1FilterLow;
                        high = consoleThreadSafe.RX1FilterHigh;
                        break;
                    case 1:
                        low = consoleThreadSafe.RX2FilterLow;
                        high = consoleThreadSafe.RX2FilterHigh;
                        break;
                }

                sendFilterBand(rx, low, high);
            }
            else if (args.Length == 3)
            {
                //set
                bool bOK = int.TryParse(args[0], out rx);
                if (bOK) bOK = int.TryParse(args[1], out low);
                if (bOK) bOK = int.TryParse(args[2], out high);
                if (bOK)
                {
                    switch (rx)
                    {
                        case 0:
                            consoleThreadSafe.SelectRX1VarFilter(false, true);
                            consoleThreadSafe.UpdateRX1Filters(low, high);
                            break;
                        case 1:
                            consoleThreadSafe.SelectRX2VarFilter(false, true);
                            consoleThreadSafe.UpdateRX2Filters(low, high);
                            break;
                    }
                }
            }
        }
        private void handleTXFilterBandEx(string[] args)
        {
            if (m_server == null) return;
            if (args != null && args.Length != 0 && args.Length != 2) return;

            if (args == null || args.Length == 0)
            {
                sendTXFilterBandEx(consoleThreadSafe.TXFilterLow, consoleThreadSafe.TXFilterHigh);
                return;
            }

            if (!int.TryParse(args[0], out int low)) return;
            if (!int.TryParse(args[1], out int high)) return;

            normalizeTXFilterBandForSet(ref low, ref high);

            if (consoleThreadSafe.TXFilterLow != low) consoleThreadSafe.TXFilterLow = low;
            if (consoleThreadSafe.TXFilterHigh != high) consoleThreadSafe.TXFilterHigh = high;
        }
        private void handleRXEnable(string[] args)
        {
            int rx = 0;
            bool enable = false;

            bool bOK = int.TryParse(args[0], out rx);
            if (rx < 0 || rx > 1) return;

            if (args.Length == 2)
            {
                if (bOK)
                    bOK = bool.TryParse(args[1], out enable);
                if (bOK)
                {
                    // rx0 is always enabled
                    if (rx == 1)
                    {
                        if (consoleThreadSafe.RX2Enabled != enable)
                            consoleThreadSafe.RX2Enabled = enable;
                    }
                }
            }
            else if (bOK && args.Length == 1)
            {
                //query
                if (rx == 0)
                {
                    sendRXEnable(rx, !consoleThreadSafe.MOX);
                }
                else if (rx == 1)
                {
                    sendRXEnable(rx, consoleThreadSafe.RX2Enabled && !consoleThreadSafe.MOX);
                }
            }
        }

        private void handleDuplex(string[] args)
        {
            int rx = 0;
            bool enable = false;

            bool bOK = int.TryParse(args[0], out rx);
            if (rx < 0 || rx > 1) return;

            if (args.Length == 2)
            {
                if (bOK)
                    bOK = bool.TryParse(args[1], out enable);
                if (bOK)
                {
                    // there is no dup for rx1, return
                    if (rx != 0) return;
                    consoleThreadSafe.SetDisplayDuplex(1, enable);
                }
            }
            else if (bOK && args.Length == 1)
            {
                //query
                if (rx == 0)
                {
                    sendDuplex(rx, consoleThreadSafe.DisplayDuplex);
                }
                else if (rx == 1)
                {
                    sendDuplex(rx, false); // no rx2 dup
                }
            }
        }
        private void handlePureSignalAuto(string[] args)
        {
            bool enable = false;

            if (args.Length == 1)
            {
                bool bOK = bool.TryParse(args[0], out enable);
                if (bOK)
                {
                    consoleThreadSafe.PSA = enable;
                }
            }
            else if (args.Length == 0)
            {
                //query
                sendPureSignalAuto(consoleThreadSafe.PSA);
            }
        }
        private void handleVfoTx(string[] args)
        {
            if (args.Length == 1)
            {
                bool bOK = int.TryParse(args[0], out int rx);
                if (bOK && rx >= 0 && rx <= 1)
                {
                    consoleThreadSafe.VFOATX = rx == 0;
                    consoleThreadSafe.VFOBTX = rx == 1;
                }
            }
            else if (args.Length == 0)
            {
                //query
                sendVfoTx(0, consoleThreadSafe.VFOATX);
                sendVfoTx(1, consoleThreadSafe.VFOBTX);
            }
        }
        private void handleVfoControl(string[] args)
        {
            //inbound only, vfo freqs will go out if anything changes
            if (args.Length == 1)
            {
                bool bOK = int.TryParse(args[0], out int control);
                if (bOK && (control >= 0 && control <= 3))
                {
                    // 0 = A>B
                    // 1 = B>A
                    // 2 = A<>B
                    // 3 = IF>VFO (rx1 only)
                    consoleThreadSafe.CATVFOSwap(control);
                }
            }
        }
        private void handleSubRx(string[] args)
        {
            if (args.Length != 2) return;

            bool bOK = int.TryParse(args[0], out int rx);
            if(rx != 0) return; // there is no subrx for rx2

            if (bOK)
            {
                bOK = bool.TryParse(args[1], out bool enable);
                if (bOK)
                {
                    consoleThreadSafe.SetSubRX(1, enable);
                }
            }
        }
        private void handleSubVfo(string[] args)
        {
            if (args.Length != 2) return;

            bool bOK = int.TryParse(args[0], out int rx);
            if (rx != 0) return; // there is no subrx for rx2

            if (bOK)
            {
                bOK = long.TryParse(args[1], out long freq);
                if (bOK)
                {
                    consoleThreadSafe.VFOASubFreq = freq;
                }
            }
        }
        private void handleZeroBeat(string[] args)
        {
            if (args.Length != 1) return;

            bool bOK = int.TryParse(args[0], out int rx);

            if (bOK)
            {
                consoleThreadSafe.ZeroBeat(rx + 1);
            }
        }
        private void handleRxSensorsEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!bool.TryParse(args[0], out bool enabled)) return;

            int intervalMs = m_sensorManager.RxIntervalMs;
            if (args.Length == 2 && !int.TryParse(args[1], out intervalMs))
                return;

            setRxSensorsEnabled(enabled, intervalMs, enabled);
        }
        private void handleRxSensorsEnableEx(string[] args)
        {
            if (args == null || args.Length < 3 || args.Length > 4) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int channel)) return;
            if (!bool.TryParse(args[2], out bool enabled)) return;
            if (receiver < 0 || receiver > 1 || channel < 0 || channel > 1) return;

            int intervalMs = m_sensorManager.RxIntervalMs;
            if (args.Length == 4 && !int.TryParse(args[3], out intervalMs))
                return;

            setRxChannelSensorsExEnabled(receiver, channel, enabled, intervalMs, enabled);
        }
        private void handleTxSensorsEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!bool.TryParse(args[0], out bool enabled)) return;

            int intervalMs = m_sensorManager.TxIntervalMs;
            if (args.Length == 2 && !int.TryParse(args[1], out intervalMs))
                return;

            setTxSensorsEnabled(enabled, intervalMs, enabled);
        }
        //
        private void sendNREnable(int rx, bool enabled, bool is_extended, int nr)
        {
            string s;
            if (is_extended)
                s = "rx_nr_enable_ex:" + rx.ToString() + "," + enabled.ToString().ToLower() + "," + nr.ToString() + ";";
            else
                s = "rx_nr_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";

            sendTextFrame(s);
        }
        private void sendNBEnable(int rx, bool enabled, bool is_extended, int nb)
        {
            string s;
            if (is_extended)
                s = "rx_nb_enable_ex:" + rx.ToString() + "," + enabled.ToString().ToLower() + "," + nb.ToString() + ";";
            else
                s = "rx_nb_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";

            sendTextFrame(s);
        }
        private void sendSNBEnable(int rx, bool enabled)
        {
            string s;

            s = "rx_snb_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";

            sendTextFrame(s);
        }
        private void handleNREnable(string[] args, bool is_extended)
        {
            if (args == null || args.Length < 1 || is_extended && args.Length < 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            int nr = 1;
            bool enable = false;
            if (args.Length == 1)
            {
                //get
                nr = consoleThreadSafe.GetSelectedNR(rx + 1);
                enable = nr > 0;
                sendNREnable(rx, enable, false, nr);
                sendNREnable(rx, enable, true, nr);
            }
            else
            {
                //set
                if (!bool.TryParse(args[1], out enable)) return;
                if (is_extended && !int.TryParse(args[2], out nr)) return;
                if (nr < 0 || nr > 4) return;

                if (enable)
                {
                    consoleThreadSafe.SelectNR(rx + 1, false, is_extended ? nr : 1);
                }
                else
                {
                    consoleThreadSafe.SelectNR(rx + 1, false, 0);
                }
            }
        }
        private void handleRxNBEnable(string[] args, bool is_extended)
        {
            if (args == null || args.Length < 1 || is_extended && args.Length < 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            int nb = 1;
            bool enable = false;
            if (args.Length == 1)
            {
                //get
                nb = consoleThreadSafe.GetSelectedNB(rx + 1);
                enable = nb > 0;
                sendNBEnable(rx, enable, false, nb);
                sendNBEnable(rx, enable, true, nb);
            }
            else
            {
                //set
                if (!bool.TryParse(args[1], out enable)) return;
                if (is_extended && !int.TryParse(args[2], out nb)) return;
                if (nb < 0 || nb > 2) return;

                if (enable)
                {
                    consoleThreadSafe.SetSelectedNB(rx + 1, is_extended ? nb : 1);
                }
                else
                {
                    consoleThreadSafe.SetSelectedNB(rx + 1, 0);
                }
            }
        }
        private void handleRxSNBEnable(string[] args)
        {
            if (args == null || args.Length < 1) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            bool enable = false;
            if (args.Length == 1)
            {
                //get
                enable = consoleThreadSafe.GetSNB(rx + 1);
                sendSNBEnable(rx, enable);
            }
            else
            {
                //set
                if (!bool.TryParse(args[1], out enable)) return;

                consoleThreadSafe.SetSNB(rx + 1, enable);
            }
        }
        private void sendAnfEnable(int rx, bool enabled)
        {
            string s = "rx_anf_enable:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";

            sendTextFrame(s);
        }
        private void handleAnfEnable(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            bool enable = false;
            if (args.Length == 1)
            {
                // get
                enable = consoleThreadSafe.GetANF(rx + 1);
                sendAnfEnable(rx, enable);
            }
            else
            {
                //set
                if (!bool.TryParse(args[1], out enable)) return;

                consoleThreadSafe.SetANF(rx + 1, enable);
            }
        }
        private double dbToAudioGain(double db)
        {
            if (db <= -60.0)
                return 0.0;

            if (db >= 0.0)
                return 1.0;

            return Math.Pow(10.0, db / 20.0);
        }

        private double audioGainToDb(double gain)
        {
            if (gain <= 0.0)
                return -60.0;

            if (gain >= 1.0)
                return 0.0;

            return 20.0 * Math.Log10(gain);
        }
        private void sendRxVolume(int rx, int chan, double volume)
        {
            string s = "rx_volume:" + rx.ToString() + "," + chan.ToString() + "," + volume.ToString("F2", CultureInfo.InvariantCulture) + ";";

            sendTextFrame(s);
        }
        private void handleRxVolume(string[] args)
        {
            if (args == null || args.Length < 2 || args.Length > 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;
            if (!int.TryParse(args[1], out int chan)) return;
            if (chan < 0 || chan > 1) return;

            int vol = 0;

            if (args.Length == 2)
            {
                //get
                switch (rx + 1)
                {
                    case 1:
                        if (chan == 0)
                        {
                            vol = consoleThreadSafe.RX0Gain; // such horrible naming
                        }
                        else if (chan == 1)
                        {
                            vol = consoleThreadSafe.RX1Gain;
                        }
                        else
                            return;
                        break;
                    case 2:
                        vol = consoleThreadSafe.RX2Gain; // no sub
                        break;
                }
                double perc = vol / 100f;
                double db = audioGainToDb(perc);
                sendRxVolume(rx, chan, db);
            }
            else
            {
                //set
                if (!double.TryParse(args[2], out double db)) return;

                double ag = dbToAudioGain(db) * 100f;

                switch (rx + 1)
                {
                    case 1:
                        if (chan == 0)
                        {
                            consoleThreadSafe.RX0Gain = (int)ag;
                        }
                        else if (chan == 1)
                        {
                            consoleThreadSafe.RX1Gain = (int)ag;
                        }
                        else
                            return;
                        break;
                    case 2:
                        consoleThreadSafe.RX2Gain = (int)ag;
                        break;
                }
            }
        }
        private void handleRxBalance(string[] args)
        {
            if (args == null || args.Length < 2 || args.Length > 3) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;
            if (!int.TryParse(args[1], out int chan)) return;
            if (chan < 0 || chan > 1) return;

            bool subrx = chan == 1;

            if (args.Length == 2)
            {
                int pan = consoleThreadSafe.GetBal(rx + 1, subrx);
                double balance = 40.0 - (pan * 0.8);
                sendRxBalance(rx, chan, balance);
            }
            else
            {
                if (!double.TryParse(args[2], out double balance)) return;
                balance = Math.Max(-40.0, Math.Min(40.0, balance));

                int pan = (int)Math.Round((40.0 - balance) / 0.8, MidpointRounding.AwayFromZero);
                pan = Math.Max(0, Math.Min(100, pan));

                consoleThreadSafe.SetBal(rx + 1, pan, subrx);
            }
        }
        private void handleRxStepAttEnabledEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                bool enabled = rx == 0 ? consoleThreadSafe.RX1StepAttEnabled : consoleThreadSafe.RX2StepAttEnabled;
                sendRxStepAttEnabledEx(rx, enabled);
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                if (consoleThreadSafe == null || consoleThreadSafe.IsSetupFormNull) return;

                if (rx == 0)
                    consoleThreadSafe.SetupForm.RX1EnableAtt = enabled;
                else
                    consoleThreadSafe.SetupForm.RX2EnableAtt = enabled;
            }
        }
        private void handleRxStepAttEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                int attenuation = rx == 0 ? consoleThreadSafe.RX1AttenuatorData : consoleThreadSafe.RX2AttenuatorData;
                sendRxStepAttEx(rx, attenuation);
            }
            else
            {
                if (!int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int attenuation)) return;
                if (attenuation < 0) return; // attenuation is always a +ve value, -ve attenuation would be gain !

                if (rx == 0)
                    consoleThreadSafe.RX1AttenuatorData = attenuation;
                else
                    consoleThreadSafe.RX2AttenuatorData = attenuation;
            }
        }
        private void handleRxPreampAttEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                PreampMode mode = rx == 0 ? consoleThreadSafe.RX1PreampMode : consoleThreadSafe.RX2PreampMode;
                sendRxPreampAttEx(rx, -preampModeToAttenuation(mode));
            }
            else
            {
                if (!int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int attenuation)) return;
                if (attenuation > 0) return;
                consoleThreadSafe.SetATT(rx + 1, Math.Abs(attenuation), Thetis.Console.SetAttMode.PREAMP_MODE);
            }
        }
        private void handleVfoSyncEx(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                sendVFOSyncEx(consoleThreadSafe.VFOSync);
                return;
            }

            if (args.Length != 1) return;
            if (!bool.TryParse(args[0], out bool enabled)) return;

            consoleThreadSafe.VFOSync = enabled;
        }
        private void handleVfoSwapEx()
        {
            consoleThreadSafe.VFOSwap();
        }
        private void handleFMDeviationEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendFMDeviationEx(rx, consoleThreadSafe.FMDeviation_Hz);
            }
            else
            {
                if (!int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int deviationHz)) return;
                if (deviationHz != 2500 && deviationHz != 5000) return;

                consoleThreadSafe.FMDeviation_Hz = deviationHz;
            }
        }
        private void handleAgcAutoEx(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendAgcAutoEx(rx, consoleThreadSafe.GetAGCAuto(rx + 1));
            }
            else
            {
                if (!bool.TryParse(args[1], out bool enabled)) return;
                consoleThreadSafe.SetAGCAuto(rx + 1, enabled);
            }
        }
        private void handleAgcMode(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendAgcMode(rx, consoleThreadSafe.GetAGCMode(rx + 1));
            }
            else
            {
                consoleThreadSafe.SetAGCMode(rx + 1, tciModeToAgcMode(args[1]));
            }
        }
        private void handleAgcGain(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;
            if (rx < 0 || rx > 1) return;

            if (args.Length == 1)
            {
                sendAgcGain(rx, consoleThreadSafe.GetAgcT(rx + 1));
            }
            else
            {
                if (!int.TryParse(args[1], out int gain)) return;
                gain = Math.Max(-20, Math.Min(120, gain));
                consoleThreadSafe.SetAgcT(rx + 1, gain);
            }
        }
        private void sendCTUN(int rx, bool enabled)
        {
            string s = "rx_ctun_ex:" + rx.ToString() + "," + enabled.ToString().ToLower() + ";";

            sendTextFrame(s);
        }
        private void handleCTUN(string[] args)
        {
            if (args == null || args.Length < 1 || args.Length > 2) return;
            if (!int.TryParse(args[0], out int rx)) return;

            bool enable = false;
            if (args.Length == 1)
            {
                //get
                enable = consoleThreadSafe.GetCTUN(rx + 1);
                sendCTUN(rx, enable);
            }
            else
            {
                //set
                if (!bool.TryParse(args[1], out enable)) return;
                consoleThreadSafe.SetCTUN(rx + 1, enable);
            }
        }
        // MW0LGE(ai) Capture on the console thread. A profile recall can update several controls together.
        private readonly Dictionary<string, string> _last_processing = new Dictionary<string, string>();

        private bool hasPermission(string permission)
        {
            return !m_authenticationRequired || TCIpermissions.HasPermission(m_authConnectionId, permission);
        }

        internal static Dictionary<string, string> GetProcessingState(Console c)
        {
            Setup setup = c.SetupForm;
            string threshold = setup.VOXSens.ToString(CultureInfo.InvariantCulture);
            return new Dictionary<string, string>
            {
                ["tx_profiles_ex"] = string.Join(",", setup.GetTXProfileStrings()),
                ["tx_profile_ex"] = c.TXProfile,
                ["pa_profile_locked_ex"] = setup.PAProfileLocked ? "true" : "false",
                ["pa_profiles_ex"] = string.Join(",", setup.GetPAProfileStrings().Select(Uri.EscapeDataString)),
                ["pa_profile_ex"] = Uri.EscapeDataString(setup.PAProfileName),
                ["rx_eq_enable_ex"] = c.RXEQ ? "true" : "false",
                ["tx_eq_enable_ex"] = c.TXEQ ? "true" : "false",
                ["tx_cfc_enable_ex"] = c.CFCEnabled ? "true" : "false",
                ["tx_cfc_post_eq_enable_ex"] = setup.CFCPEQEnabled ? "true" : "false",
                ["tx_phase_rotator_enable_ex"] = c.PhaseRotEnabled ? "true" : "false",
                ["tx_phase_rotator_auto_ex"] = setup.PhaseRotAuto ? "true" : "false",
                ["tx_comp_enable_ex"] = c.CPDR ? "true" : "false",
                ["tx_leveler_enable_ex"] = c.LevelerEnabled ? "true" : "false", // MW0LGE(ai)
                ["tx_true_peak_alc_ex"] = setup.TruePeakALC ? "true" : "false",
                ["tx_comp_level_ex"] = c.CPDRLevel.ToString(CultureInfo.InvariantCulture),
                ["tx_vox_enable_ex"] = c.VOXEnable ? "true" : "false",
                ["tx_vox_threshold_ex"] = threshold,
                ["tx_vox_hang_ex"] = setup.VOXHangTime.ToString(CultureInfo.InvariantCulture),
                ["tx_dexp_enable_ex"] = c.NoiseGateEnabled ? "true" : "false",
                ["tx_dexp_threshold_ex"] = threshold
            };
        }

        private bool? _last_receive_only; // MW0LGE(ai)
        private void sendReceiveOnly(bool receive_only)
        {
            if (_last_receive_only == receive_only) return;
            sendTextFrame(receive_only ? "receive_only:true;" : "receive_only:false;");
            _last_receive_only = receive_only;
        }

        internal void SendProcessingState(Dictionary<string, string> state, string requested = null)
        {
            if (m_disconnected) return;
            if (_last_receive_only.HasValue) sendReceiveOnly(_console.TCIReceiveOnly); // MW0LGE(ai)
            if (!hasPermission(TCIpermissions.VIEW_STATUS)) return;
            foreach (KeyValuePair<string, string> item in state)
            {
                if (requested != item.Key && _last_processing.TryGetValue(item.Key, out string previous) &&
                    previous == item.Value) continue;

                sendTextFrame(item.Key + ":" + item.Value + ";");
                _last_processing[item.Key] = item.Value;
            }
        }

        // MW0LGE(ai) A revision belongs to this connection, curve and current profile.
        private readonly Dictionary<string, string> _curve_snapshots = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _curve_revisions = new Dictionary<string, string>();

        private void handleAudioCurve(Console c, string cmd, string[] args)
        {
            if (!hasPermission(TCIpermissions.VIEW_STATUS)) return;
            bool rx = cmd == "rx_eq_curve_ex";
            bool post = cmd == "tx_cfc_post_eq_curve_ex";
            bool cfc = post || cmd == "tx_cfc_curve_ex";
            if (!cfc && (c.EQForm == null || c.EQForm.IsDisposed)) return;
            TCIAudioCurve read() => cfc ? c.SetupForm.GetTCICFCCurve(post) : c.EQForm.GetTCICurve(rx);
            TCIAudioCurve curve = read();
            string profile = rx ? "" : c.TXProfile + "\n";
            string snapshot = profile + curve;
            bool current = _curve_snapshots.TryGetValue(cmd, out string previous) && previous == snapshot;
            if (args != null && args.Length > 0 && current && args[0] == _curve_revisions[cmd] &&
                hasPermission(rx ? TCIpermissions.CHANGE_RX_DSP : TCIpermissions.TX_SETTINGS) &&
                (rx || !c.TCIReceiveOnly) && curve.TryEdit(args, rx, cfc, post) && profile + curve != snapshot)
            {
                if (cfc) c.SetupForm.SetTCICFCCurve(post, curve);
                else c.EQForm.SetTCICurve(rx, curve);
                current = false;
            }
            if (!current)
            {
                _curve_revisions[cmd] = Guid.NewGuid().ToString("N");
                _curve_snapshots[cmd] = profile + read();
            }
            sendTextFrame(cmd + ":" + _curve_revisions[cmd] + "," + _curve_snapshots[cmd].Substring(profile.Length) + ";");
        }

        private void sendProcessingMeters(Console c, string cmd)
        {
            if (!hasPermission(TCIpermissions.VIEW_STATUS)) return;
            if (cmd == null || cmd == "tx_vox_active_ex")
                sendTextFrame(Audio.VOXActive ? "tx_vox_active_ex:true;" : "tx_vox_active_ex:false;");
            if (cmd != "tx_vox_active_ex")
                sendTextFrame("tx_phase_rotator_status_ex:" + c.SetupForm.GetTCIPhaseStatus() + ";");
        }

        private void handleProcessing(string cmd = null, string[] args = null)
        {
            Console c = _console;
            if (c == null || c.IsDisposed || !c.IsHandleCreated) return;
            MethodInvoker apply = () =>
            {
                if (m_disconnected || m_stopClient || c.IsSetupFormNull) return;
                // MW0LGE(ai) Keep meter reads and graph editing out of the profile broadcast path.
                if (cmd != null && cmd.EndsWith("_curve_ex", StringComparison.Ordinal))
                {
                    handleAudioCurve(c, cmd, args);
                    return;
                }
                if (cmd == "tx_phase_rotator_status_ex" || cmd == "tx_vox_active_ex" || cmd == "tx_phase_rotator_reset_ex")
                {
                    if (cmd == "tx_phase_rotator_reset_ex" && args?.Length == 1 &&
                        bool.TryParse(args[0], out bool reset) && reset && !c.TCIReceiveOnly &&
                        hasPermission(TCIpermissions.TX_SETTINGS)) c.SetupForm.ResetPhaseSearch();
                    sendProcessingMeters(c, cmd);
                    return;
                }
                if (cmd == null) sendProcessingMeters(c, null);
                if (args != null && args.Length == 1 && args[0].Length > 0)
                    setProcessing(c, cmd, args[0]);

                if (cmd == null) _last_processing.Clear();
                SendProcessingState(GetProcessingState(c), cmd);
            };
            if (c.InvokeRequired) c.Invoke(apply);
            else apply();
        }

        private void setProcessing(Console c, string cmd, string value)
        {
            Setup setup = c.SetupForm;
            switch (cmd)
            {
                case "pa_profile_ex":
                    setup.SelectPAProfile(Uri.UnescapeDataString(value));
                    return;
                case "tx_profile_ex":
                    string denied = setup.SelectTCITXProfile(value, hasPermission(TCIpermissions.TX_POWER),
                        hasPermission(TCIpermissions.TX_PTT)); // MW0LGE(ai)
                    if (denied != null) sendTextFrame("permission_denied:" + denied + ";");
                    return;
                case "tx_comp_level_ex":
                case "tx_vox_threshold_ex":
                case "tx_dexp_threshold_ex":
                case "tx_vox_hang_ex":
                    // MW0LGE(ai) Both threshold names and hold time affect keying when VOX is on.
                    if (cmd != "tx_comp_level_ex" && c.VOXEnable && !hasPermission(TCIpermissions.TX_PTT))
                    {
                        sendTextFrame("permission_denied:" + TCIpermissions.TX_PTT + ";");
                        return;
                    }
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int level)) return;
                    if (cmd == "tx_comp_level_ex")
                    {
                        if (level >= c.CPDRMin && level <= c.CPDRMax) c.CPDRLevel = level;
                    }
                    else if (cmd == "tx_vox_hang_ex")
                    {
                        if (level >= 1 && level <= 2000) setup.VOXHangTime = level;
                    }
                    else if (level >= c.VOXSensMin && level <= c.VOXSensMin + c.VOXSensExtent)
                        c.VOXSens = level; // VOX and DEXP share the detector.
                    return;
            }

            if (!bool.TryParse(value, out bool enabled)) return;
            switch (cmd)
            {
                case "rx_eq_enable_ex": c.RXEQ = enabled; break;
                case "tx_eq_enable_ex": c.TXEQ = enabled; break;
                case "tx_cfc_enable_ex": c.CFCEnabled = enabled; break;
                case "tx_cfc_post_eq_enable_ex": setup.CFCPEQEnabled = enabled; break;
                case "tx_phase_rotator_enable_ex": c.PhaseRotEnabled = enabled; break;
                case "tx_phase_rotator_auto_ex": setup.PhaseRotAuto = enabled; break;
                case "tx_leveler_enable_ex": c.LevelerEnabled = enabled; break; // MW0LGE(ai)
                case "tx_true_peak_alc_ex": setup.TruePeakALC = enabled; break;
                case "tx_comp_enable_ex": c.CPDR = enabled; break;
                case "tx_vox_enable_ex":
                    if (enabled && !hasPermission(TCIpermissions.TX_PTT))
                        sendTextFrame("permission_denied:" + TCIpermissions.TX_PTT + ";");
                    else if (!enabled || !c.TCIReceiveOnly) c.VOXEnable = enabled; // MW0LGE(ai)
                    break;
                case "tx_dexp_enable_ex": c.NoiseGateEnabled = enabled; break;
            }
        }
        private void handleReturnTripTime()
        {
            // used by a client to determine total round trip time, it is just an echo
            string s = "rt;";
            sendTextFrame(s);
        }
        private void handleShutdown()
        {
            if (consoleThreadSafe.InvokeRequired)
            {
                consoleThreadSafe.BeginInvoke(new MethodInvoker(() =>
                {
                    consoleThreadSafe.Close();
                }));
            }
            else
            {
                consoleThreadSafe.Close();
            }
        }
        private void sendCalibration(int rx, float meter, float display, float xvtr, float six_meter, float tx_display_offset)
        {
            if (rx < 0 || rx > 1) return;

            string s = $"calibration_ex:{rx},{meter.ToString("F6", CultureInfo.InvariantCulture)}," +
                $"{display.ToString("F6", CultureInfo.InvariantCulture)},{xvtr.ToString("F6", CultureInfo.InvariantCulture)}," +
                $"{six_meter.ToString("F6", CultureInfo.InvariantCulture)},{tx_display_offset.ToString("F6", CultureInfo.InvariantCulture)};";

            sendTextFrame(s);
        }
        private void handleCalibration(string[] args)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int rx)) return;

            CalibrationChanged(rx);
        }

        private void handleRunCatCommand(string msg, int stop_version)
        {
            Debug.Print(msg);
            int col_pos = msg.IndexOf(':');
            if (col_pos == -1 || col_pos == msg.Length - 1) return;

            string cat_com = msg.Substring(col_pos + 1);
            if (string.IsNullOrWhiteSpace(cat_com)) return;

            // single cat command
            try
            {
                // ; will be stripped by parser calling us, lets add it
                cat_com += ";";

                // MW0LGE(ai) CW sent via run_cat_ex belongs to the same frame as native TCI CW.
                string ret;
                if ((cat_com.Length > 3 && cat_com.StartsWith("KY", StringComparison.OrdinalIgnoreCase)) ||
                    (cat_com.Length > 5 && cat_com.StartsWith("ZZKY", StringComparison.OrdinalIgnoreCase)) ||
                    cat_com.StartsWith("ZZKM", StringComparison.OrdinalIgnoreCase))
                {
                    Console c = consoleThreadSafe;
                    Func<string> run_cw = () => stop_version == m_server?.CwStopVersion && !IsDisconnected()
                        ? c.ThreadSafeCatParse(cat_com) : "";
                    ret = c.InvokeRequired ? (string)c.Invoke(run_cw) : run_cw();
                }
                else ret = consoleThreadSafe.ThreadSafeCatParse(cat_com);
                if (!string.IsNullOrEmpty(ret))
                {
                    ret.Replace(";", "");
                    string response = $"run_cat_ex:{cat_com},{ret}";
                    if (response.Right(1) != ";") response += ";";
                    sendTextFrame(response);
                }
            }
            catch
            {
                sendTextFrame($"run_cat_ex:{cat_com},?;");
            }
        }
        //

        private List<string> splitTextCommands(string msg)
        {
            List<string> result = new List<string>();

            if (string.IsNullOrWhiteSpace(msg))
                return result;

            int start = 0;
            bool current_is_spot = false;
            bool spot_json_started = false;
            bool in_quotes = false;
            bool escape_next = false;
            int brace_depth = 0;

            for (int i = 0; i < msg.Length; i++)
            {
                char ch = msg[i];

                if (!current_is_spot && ch == ':')
                {
                    string cmd_name = msg.Substring(start, i - start).Trim();
                    current_is_spot = cmd_name.Equals("spot", StringComparison.OrdinalIgnoreCase);
                }

                if (current_is_spot &&
                    !spot_json_started &&
                    ch == '[' &&
                    i + 6 < msg.Length &&
                    string.Compare(msg, i, "[json]{", 0, 7, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    spot_json_started = true;
                    brace_depth = 1;
                    in_quotes = false;
                    escape_next = false;
                    i += 6;
                    continue;
                }

                if (spot_json_started)
                {
                    if (escape_next)
                    {
                        escape_next = false;
                        continue;
                    }

                    if (ch == '\\')
                    {
                        escape_next = true;
                        continue;
                    }

                    if (ch == '"')
                    {
                        in_quotes = !in_quotes;
                        continue;
                    }

                    if (!in_quotes)
                    {
                        if (ch == '{')
                        {
                            brace_depth++;
                        }
                        else if (ch == '}')
                        {
                            brace_depth--;

                            if (brace_depth <= 0)
                            {
                                spot_json_started = false;
                                brace_depth = 0;
                            }
                        }
                    }

                    continue;
                }

                if (ch == ';')
                {
                    string part = msg.Substring(start, i - start).Trim();

                    if (part.Length > 0)
                        result.Add(part);

                    start = i + 1;
                    current_is_spot = false;
                    spot_json_started = false;
                    in_quotes = false;
                    escape_next = false;
                    brace_depth = 0;
                }
            }

            if (start < msg.Length)
            {
                string tail = msg.Substring(start).Trim();

                if (tail.Length > 0)
                    result.Add(tail);
            }

            return result;
        }

        private void parseTextFrame(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg))
                return;

            // MW0LGE(ai) A stop invalidates all outstanding CW sends in this frame.
            int stop_version = m_server?.CwStopVersion ?? 0;
            foreach (string command in splitTextCommands(msg))
                parseTextCommand(command, stop_version);
        }

        private void parseTextCommand(string msg, int stop_version)
        {
            //Debug.Print("TCI Msg : " + msg);

            if (m_server != null && m_server.LogForm != null) m_server.LogForm.Log(true, getSafeIncomingLogText(msg));

            if (msg.EndsWith(";")) msg = msg.Substring(0, msg.Length - 1).Trim();

            string[] parts = msg.Split(new char[] { ':' }, 2);

            bool json_spot = parts.Length >= 2 && parts[0].ToLower().Trim() == "spot" && msg.ToLower().IndexOf("[json]{") >= 0; // a spot with some json info

            if (parts.Length == 2 || json_spot)
            {
                string cmd = parts[0].ToLower().Trim();
                string argsText = parts[1];
                string[] args = argsText.Split(',');

                if (!handleAuthenticationAndPermissions(cmd, argsText, args)) return;

                switch (cmd)
                {
                    case "modulation":
                        handleModulationMessage(args);
                        break;
                    case "vfo":
                        handleVFOMessage(args);
                        break;
                    case "trx":
                        handleTrxMessage(args);
                        break;
                    case "split_enable":
                        handleSplitEnableMessage(args);
                        break;
                    case "rit_enable":
                        handleRITEnableMessage(args);
                        break;
                    case "xit_enable":
                        handleXITEnableMessage(args);
                        break;
                    case "rit_offset":
                        handleRITOffsetMessage(args);
                        break;
                    case "xit_offset":
                        handleXITOffsetMessage(args);
                        break;
                    case "rx_bin_enable":
                        handleRxBinEnable(args);
                        break;
                    case "rx_apf_enable":
                        handleRxApfEnable(args);
                        break;
                    case "rx_nf_enable":
                        handleRxNfEnable(args);
                        break;
                    case "lock":
                        handleLock(args);
                        break;
                    case "vfo_lock":
                        handleVFOLock(args);
                        break;
                    case "sql_enable":
                        handleSqlEnable(args);
                        break;
                    case "sql_enable_ex":
                        handleSqlEnableEx(args);
                        break;
                    case "sql_level":
                        handleSqlLevel(args);
                        break;
                    case "digl_offset":
                        handleDiglOffset(args);
                        break;
                    case "digu_offset":
                        handleDiguOffset(args);
                        break;
                    case "cw_macros_speed":
                        handleCwMacrosSpeed(args);
                        break;
                    case "cw_macros_delay":
                        handleCwMacrosDelay(args);
                        break;
                    case "cw_keyer_speed":
                        handleCwKeyerSpeed(args);
                        break;
                    case "cw_macros_speed_up":
                        handleCwMacrosSpeedUp(args);
                        break;
                    case "cw_macros_speed_down":
                        handleCwMacrosSpeedDown(args);
                        break;
                    case "cw_macros":
                        handleCwMacros(args, stop_version);
                        break;
                    case "cw_terminal":
                        handleCwTerminal(args);
                        break;
                    case "cw_msg":
                        handleCwMsg(args, stop_version);
                        break;
                    case "keyer":
                        handleKeyer(args, stop_version);
                        break;
                    case "tune":
                        handleTune(args);
                        break;
                    case "tune_twotone":
                        handleTwoTone(args);
                        break;
                    case "rx_enable":
                        handleRXEnable(args);
                        break;
                    case "duplex":
                        handleDuplex(args);
                        break;
                    case "dds":
                        handleDDS(args);
                        break;
                    case "iq_samplerate":
                        handleIQSampleRate(args);
                        break;
                    case "audio_samplerate":
                        handleAudioSampleRate(args);
                        break;
                    case "audio_codec":
                        handleAudioCodec(args);
                        break;
                    case "iq_start":
                        handleIQStart(args, true);
                        break;
                    case "iq_stop":
                        handleIQStart(args, false);
                        break;
                    case "audio_start":
                        handleAudioStart(args, true);
                        break;
                    case "audio_stop":
                        handleAudioStart(args, false);
                        break;
                    case "display_start":
                        handleDisplayStart(args);
                        break;
                    case "display_stop":
                        handleDisplayStop(args);
                        break;
                    case "display_pixels":
                        handleDisplayPixels(args);
                        break;
                    case "display_zoom":
                        handleDisplayZoom(args);
                        break;
                    case "display_pan":
                        handleDisplayPan(args);
                        break;
                    case "display_delta_mode":
                        handleDisplayDeltaMode(args);
                        break;
                    case "display_block_delta_mode":
                        handleDisplayBlockDeltaMode(args);
                        break;
                    case "display_accuracy_mode":
                        handleDisplayAccuracyMode(args);
                        break;
                    case "display_adaptive_blocks":
                        handleDisplayAdaptiveBlocks(args);
                        break;
                    case "display_keyframe_interval":
                        handleDisplayKeyFrameInterval(args);
                        break;
                    case "display_quant_bits":
                        handleDisplayQuantBits(args);
                        break;
                    case "display_framerate":
                        handleDisplayFrameRate(args);
                        break;
                    case "display_fftsize":
                        handleDisplayFFTSize(args);
                        break;
                    case "display_window":
                        handleDisplayWindow(args);
                        break;
                    case "display_detector":
                        handleDisplayDetector(args);
                        break;
                    case "display_averaging":
                        handleDisplayAveraging(args);
                        break;
                    case "display_average_time":
                        handleDisplayAverageTime(args);
                        break;
                    case "display_one_hz":
                        handleDisplayOneHz(args);
                        break;
                    case "display_dbm_range":
                        handleDisplayDbmRange(args);
                        break;
                    case "audio_stream_sample_type":
                        handleAudioStreamSampleType(args);
                        break;
                    case "audio_stream_channels":
                        handleAudioStreamChannels(args);
                        break;
                    case "audio_stream_samples":
                        handleAudioStreamSamples(args);
                        break;
                    case "audio_opus_application":
                        handleAudioOpusApplication(args);
                        break;
                    case "audio_opus_signal":
                        handleAudioOpusSignal(args);
                        break;
                    case "audio_opus_bandwidth":
                        handleAudioOpusBandwidth(args);
                        break;
                    case "audio_opus_bitrate":
                        handleAudioOpusBitrate(args);
                        break;
                    case "audio_opus_vbr":
                        handleAudioOpusVbr(args);
                        break;
                    case "audio_opus_cvbr":
                        handleAudioOpusCvbr(args);
                        break;
                    case "audio_opus_complexity":
                        handleAudioOpusComplexity(args);
                        break;
                    case "audio_opus_fec":
                        handleAudioOpusFec(args);
                        break;
                    case "audio_opus_dtx":
                        handleAudioOpusDtx(args);
                        break;
                    case "audio_opus_packet_loss":
                        handleAudioOpusPacketLoss(args);
                        break;
                    case "audio_opus_frame_ms":
                        handleAudioOpusFrameMs(args);
                        break;
                    case "tx_stream_audio_buffering":
                        handleTxStreamAudioBuffering(args);
                        break;
                    case "if":
                        handleIF(args);
                        break;
                    case "spot":
                        handleSpot(args, json_spot, msg);
                        break;
                    case "spot_delete":
                        handleDeleteSpot(args);
                        break;
                    case "drive":
                        handleDrive(args);
                        break;
                    case "tune_drive":
                        handleTuneDrive(args);
                        break;
                    case "mute":
                        handleMute(args);
                        break;
                    case "volume":
                        handleVolume(args);
                        break;
                    case "rx_mute":
                        handleMuteRX(args);
                        break;
                    case "mic_gain":
                        handleMicGain(args);
                        break;
                    case "mon_volume":
                        handleMONVolume(args);
                        break;
                    case "mon_enable":
                        handleMONEnable(args);
                        break;
                    case "line_out_start":
                        handleLineOutStart(args);
                        break;
                    case "line_out_stop":
                        handleLineOutStop(args);
                        break;
                    case "spot_simulate_click":
                        handleSpotSimulateClick(args);
                        break;
                    case "rx_filter_band":
                        handleRxFilterBand(args);
                        break;
                    case "tx_filter_band_ex":
                        handleTXFilterBandEx(args);
                        break;
                    case "rx_channel_enable":
                        handleRxChannelEnable(args);
                        break;
                    case "rx_sensors_enable":
                        handleRxSensorsEnable(args);
                        break;
                    case "rx_sensors_enable_ex": // will cause sr messages, to reduce bw wasted on the tag
                        handleRxSensorsEnableEx(args);
                        break;
                    case "tx_sensors_enable":
                        handleTxSensorsEnable(args);
                        break;
                    case "rx_nr_enable":
                        handleNREnable(args, false);
                        break;
                    case "rx_nr_enable_ex":
                        handleNREnable(args, true);
                        break;
                    case "rx_nb_enable":
                        handleRxNBEnable(args, false);
                        break;
                    case "rx_snb_enable":
                        handleRxSNBEnable(args);
                        break;
                    case "rx_nb_enable_ex":
                        handleRxNBEnable(args, true);
                        break;
                    case "rx_anf_enable":
                        handleAnfEnable(args);
                        break;
                    case "rx_volume":
                        handleRxVolume(args);
                        break;
                    case "rx_balance":
                        handleRxBalance(args);
                        break;
                    case "rx_step_att_enabled_ex":
                        handleRxStepAttEnabledEx(args);
                        break;
                    case "rx_step_att_ex":
                        handleRxStepAttEx(args);
                        break;
                    case "rx_preamp_att_ex":
                        handleRxPreampAttEx(args);
                        break;
                    case "vfo_sync_ex":
                        handleVfoSyncEx(args);
                        break;
                    case "fm_deviation_ex":
                        handleFMDeviationEx(args);
                        break;
                    case "agc_auto_ex":
                        handleAgcAutoEx(args);
                        break;
                    case "agc_mode":
                        handleAgcMode(args);
                        break;
                    case "agc_gain":
                        handleAgcGain(args);
                        break;
                    case "rx_ctun_ex":
                        handleCTUN(args); // bespoke thetis cmd for ctun
                        break;
                    // MW0LGE(ai)
                    case "pa_profile_ex":
                    case "tx_profile_ex":
                    case "rx_eq_curve_ex": // MW0LGE(ai)
                    case "rx_eq_enable_ex":
                        handleProcessing(cmd, args);
                        break;
                    case "calibration_ex":
                        handleCalibration(args); // bespoke thetis cmd to get calibration data
                        break;
                    case "run_cat_ex":
                        // this is special, we send whole of msg and handle it there
                        handleRunCatCommand(msg, stop_version);
                        break;
                    case "ps-a":
                        handlePureSignalAuto(args);
                        break;
                    case "vfo_tx":
                        handleVfoTx(args);
                        break;
                    case "vfo_control":
                        handleVfoControl(args);
                        break;
                    case "subrx":
                        handleSubRx(args);
                        break;
                    case "subvfo":
                        handleSubVfo(args);
                        break;
                    case "0beat":
                        handleZeroBeat(args);
                        break;
                    default:
                        if (TCIpermissions.TXProcessingCommands.Contains(cmd)) handleProcessing(cmd, args);
                        break;
                }
            }
            else if (parts.Length == 1)
            {
                string cmd = parts[0].ToLower().Trim();
                if (!handleAuthenticationAndPermissions(cmd, null, null)) return;
                // just command
                switch (cmd)
                {
                    case "start":
                        handleStart();
                        break;
                    case "stop":
                        handleStop();
                        break;
                    case "tx_filter_band_ex":
                        handleTXFilterBandEx(null);
                        break;
                    case "set_in_focus":
                        handleSetInFocus();
                        break;
                    case "mute":
                        handleMute(null, false);
                        break;
                    case "vfo_sync_ex":
                        handleVfoSyncEx(null);
                        break;
                    case "vfo_swap_ex":
                        handleVfoSwapEx();
                        break;
                    case "volume":
                        handleVolume(null, false);
                        break;
                    case "mon_enable":
                        handleMONEnable(null, false);
                        break;
                    case "mon_volume":
                        handleMONVolume(null, false);
                        break;
                    case "digl_offset":
                        handleDiglOffset(null, false);
                        break;
                    case "digu_offset":
                        handleDiguOffset(null, false);
                        break;
                    case "cw_macros_speed":
                        handleCwMacrosSpeed(null, false);
                        break;
                    case "cw_macros_delay":
                        handleCwMacrosDelay(null, false);
                        break;
                    case "cw_keyer_speed":
                        handleCwKeyerSpeed(null, false);
                        break;
                    case "cw_macros_stop":
                        handleCwMacrosStop();
                        break;
                    case "iq_samplerate":
                        sendIQSampleRate(getPublishedIQSampleRate());
                        break;
                    case "audio_samplerate":
                        sendAudioSampleRate(m_audioSampleRate);
                        break;
                    case "audio_codec":
                        sendAudioCodec(m_audioCodec);
                        break;
                    case "audio_stream_sample_type":
                        sendAudioStreamSampleType(getPublishedAudioSampleTypeLocked());
                        break;
                    case "audio_stream_channels":
                        sendAudioStreamChannels(m_audioStreamChannels);
                        break;
                    case "audio_stream_samples":
                        sendAudioStreamSamples(m_audioStreamSamples);
                        break;
                    case "audio_opus_application":
                        sendAudioOpusApplication(m_audioOpusSettings.Application);
                        break;
                    case "audio_opus_signal":
                        sendAudioOpusSignal(m_audioOpusSettings.Signal);
                        break;
                    case "audio_opus_bandwidth":
                        sendAudioOpusBandwidth(m_audioOpusSettings.Bandwidth);
                        break;
                    case "audio_opus_bitrate":
                        sendAudioOpusBitrate(m_audioOpusSettings.Bitrate);
                        break;
                    case "audio_opus_vbr":
                        sendAudioOpusVbr(m_audioOpusSettings.UseVbr);
                        break;
                    case "audio_opus_cvbr":
                        sendAudioOpusCvbr(m_audioOpusSettings.UseConstrainedVbr);
                        break;
                    case "audio_opus_complexity":
                        sendAudioOpusComplexity(m_audioOpusSettings.Complexity);
                        break;
                    case "audio_opus_fec":
                        sendAudioOpusFec(m_audioOpusSettings.UseFec);
                        break;
                    case "audio_opus_dtx":
                        sendAudioOpusDtx(m_audioOpusSettings.UseDtx);
                        break;
                    case "audio_opus_packet_loss":
                        sendAudioOpusPacketLoss(m_audioOpusSettings.PacketLossPercent);
                        break;
                    case "audio_opus_frame_ms":
                        sendAudioOpusFrameMs(m_audioOpusSettings.FrameMs);
                        break;
                    case "tx_stream_audio_buffering":
                        sendTxStreamAudioBuffering(m_txStreamAudioBufferingMs);
                        break;
                    case "spot_clear":
                        handleSpotClear();
                        break;
                    // MW0LGE(ai)
                    case "pa_profile_ex":
                    case "tx_profile_ex":
                    case "rx_eq_curve_ex": // MW0LGE(ai)
                    case "tx_phase_rotator_status_ex":
                    case "tx_vox_active_ex":
                    case "rx_eq_enable_ex":
                    case "pa_profiles_ex":
                    case "pa_profile_locked_ex":
                    case "tx_profiles_ex":
                        handleProcessing(cmd);
                        break;
                    case "shutdown_ex":
                        handleShutdown(); // bespoke thetis cmd  to do a full shutdown
                        break;
                    default:
                        if (TCIpermissions.TXProcessingCommands.Contains(cmd)) handleProcessing(cmd);
                        break;
                    case "rt":
                        handleReturnTripTime();
                        break;
                    case "vfo_tx":
                        {
                            string[] tmpArgs = new string[0];
                            handleVfoTx(tmpArgs);
                            break;
                        }
                    case "audio_reconfigure_begin":
                        handleAudioReconfigureBegin();
                        break;
                    case "audio_reconfigure_end":
                        handleAudioReconfigureEnd();
                        break;
                }
            }
        }

        private static int getDefaultAudioStreamSamples(int sampleRate)
        {
            switch (sampleRate)
            {
                case 8000:
                    return 256;
                case 16000:
                    return 512;
                case 12000:
                    return 512;
                case 24000:
                    return 1024;
                case 48000:
                default:
                    return 2048;
            }
        }
        private static bool isStandardTciAudioSampleRate(int sampleRate)
        {
            return sampleRate == 8000 || sampleRate == 12000 || sampleRate == 24000 || sampleRate == 48000;
        }

        private static bool tryGetOpusFrameMsForSamples(int sampleRate, int samples, out double frameMs)
        {
            double[] options = new double[] { 2.5, 5.0, 10.0, 20.0, 40.0, 60.0 };
            for (int i = 0; i < options.Length; i++)
            {
                double candidate = options[i];
                if (clsAudioCompression.GetFrameSamples(sampleRate, candidate) == samples)
                {
                    frameMs = candidate;
                    return true;
                }
            }

            frameMs = 20.0;
            return false;
        }

        private void resetAudioCompressionState()
        {
            lock (m_objAudioCompressionLock)
            {
                if (m_audioCompressionDisposed) return;
                m_audioCompression.Reset();
            }
        }

        private void disposeAudioCompression()
        {
            lock (m_objAudioCompressionLock)
            {
                if (m_audioCompressionDisposed) return;
                m_audioCompression.Dispose();
                m_audioCompressionDisposed = true;
            }
        }

        private void beginAudioReconfiguration()
        {
            lock (m_objStreamLock)
            {
                m_audioReconfigurationDepth++;
            }
        }

        private void endAudioReconfiguration()
        {
            bool resetAudio;
            bool clearTxAudio;

            lock (m_objStreamLock)
            {
                if (m_audioReconfigurationDepth > 0)
                    m_audioReconfigurationDepth--;

                if (m_audioReconfigurationDepth != 0)
                    return;

                resetAudio = m_audioResetPending;
                clearTxAudio = m_txAudioClearPending;
                m_audioResetPending = false;
                m_txAudioClearPending = false;
            }

            if (resetAudio)
                clearRxAudioStreamState();

            if (clearTxAudio)
                clearQueuedTxAudio();
        }

        private void requestAudioCompressionReset()
        {
            bool deferReset;

            lock (m_objStreamLock)
            {
                deferReset = m_audioReconfigurationDepth > 0;
                if (deferReset)
                    m_audioResetPending = true;
            }

            if (!deferReset)
                resetAudioCompressionState();
        }

        private void requestAudioStreamResetAndTxClear()
        {
            bool deferReset;

            lock (m_objStreamLock)
            {
                deferReset = m_audioReconfigurationDepth > 0;
                if (deferReset)
                {
                    m_audioResetPending = true;
                    m_txAudioClearPending = true;
                }
            }

            if (!deferReset)
            {
                clearRxAudioStreamState();
                clearQueuedTxAudio();
            }
        }

        private void handleAudioReconfigureBegin()
        {
            beginAudioReconfiguration();
        }

        private void handleAudioReconfigureEnd()
        {
            endAudioReconfiguration();
        }

        private clsAudioCompression.OpusSettings copyAudioOpusSettingsLocked()
        {
            return new clsAudioCompression.OpusSettings()
            {
                Application = m_audioOpusSettings.Application,
                Signal = m_audioOpusSettings.Signal,
                Bandwidth = m_audioOpusSettings.Bandwidth,
                Bitrate = m_audioOpusSettings.Bitrate,
                UseVbr = m_audioOpusSettings.UseVbr,
                UseConstrainedVbr = m_audioOpusSettings.UseConstrainedVbr,
                Complexity = m_audioOpusSettings.Complexity,
                UseFec = m_audioOpusSettings.UseFec,
                UseDtx = m_audioOpusSettings.UseDtx,
                PacketLossPercent = m_audioOpusSettings.PacketLossPercent,
                FrameMs = m_audioOpusSettings.FrameMs
            };
        }

        private TCISampleType getPublishedAudioSampleTypeLocked()
        {
            if (m_audioCodec == TCIAudioCodec.OPUS)
                return TCISampleType.OPUS;

            return m_audioSampleType;
        }

        private static int getBytesPerSample(TCISampleType sampleType)
        {
            switch (sampleType)
            {
                case TCISampleType.UINT8:
                case TCISampleType.OPUS:
                    return 1;
                case TCISampleType.INT16:
                    return 2;
                case TCISampleType.INT24:
                    return 3;
                case TCISampleType.INT32:
                case TCISampleType.FLOAT32:
                default:
                    return 4;
            }
        }

        private static void writeUInt16(byte[] buffer, int offset, ushort value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
        }

        private static void writeUInt32(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
            buffer[offset + 2] = (byte)((value >> 16) & 0xFF);
            buffer[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        private byte[] buildStreamPayload(int receiver, int sampleRate, TCISampleType sampleType, int length, TCIStreamType streamType, int channels, byte[] samplePayload)
        {
            int samplePayloadLength = samplePayload != null ? samplePayload.Length : 0;
            byte[] payload = new byte[64 + samplePayloadLength];
            int offset = 0;

            writeUInt32(payload, offset, (uint)receiver); offset += 4;
            writeUInt32(payload, offset, (uint)sampleRate); offset += 4;
            writeUInt32(payload, offset, (uint)sampleType); offset += 4;
            writeUInt32(payload, offset, 0); offset += 4;
            writeUInt32(payload, offset, 0); offset += 4;
            writeUInt32(payload, offset, (uint)length); offset += 4;
            writeUInt32(payload, offset, (uint)streamType); offset += 4;
            writeUInt32(payload, offset, (uint)channels); offset += 4;

            if (samplePayloadLength > 0)
                Buffer.BlockCopy(samplePayload, 0, payload, 64, samplePayloadLength);

            return payload;
        }
        private byte[] buildCompactDisplayStreamPayload(int receiver, int hzLeft, int hzSpan, clsDisplayCompression.Result displayResult)
        {
            if (displayResult == null)
                return null;

            byte[] samplePayload = displayResult.SamplePayload ?? Array.Empty<byte>();
            int samplePayloadLength = samplePayload.Length;
            int headerLength = clsDisplayCompression.DisplayCompactHeaderLength;

            if (displayResult.Kind == clsDisplayCompression.PayloadKind.Raw)
                headerLength += 13;
            else if (displayResult.Kind == clsDisplayCompression.PayloadKind.Delta || displayResult.Kind == clsDisplayCompression.PayloadKind.BlockDelta)
                headerLength += 1;

            byte[] payload = new byte[headerLength + samplePayloadLength];

            payload[0] = clsDisplayCompression.DisplayCompactMagic0;
            payload[1] = clsDisplayCompression.DisplayCompactMagic1;
            payload[2] = clsDisplayCompression.DisplayCompactVersion;
            payload[3] = (byte)displayResult.Kind;
            payload[4] = (byte)receiver;

            int offset = clsDisplayCompression.DisplayCompactHeaderLength;

            if (displayResult.Kind == clsDisplayCompression.PayloadKind.Raw)
            {
                payload[offset++] = (byte)displayResult.QuantizationBits;
                writeUInt32(payload, offset, (uint)hzLeft); offset += 4;
                writeUInt32(payload, offset, (uint)hzSpan); offset += 4;
                writeUInt32(payload, offset, (uint)displayResult.LogicalLength); offset += 4;
            }
            else if (displayResult.Kind == clsDisplayCompression.PayloadKind.Delta)
            {
                payload[offset++] = (byte)displayResult.DeltaBits;
            }
            else if (displayResult.Kind == clsDisplayCompression.PayloadKind.BlockDelta)
            {
                payload[offset++] = (byte)displayResult.BlockSize;
            }

            if (samplePayloadLength > 0)
                Buffer.BlockCopy(samplePayload, 0, payload, headerLength, samplePayloadLength);

            return payload;
        }


        private byte[] encodeSamples(float[] samples, TCISampleType sampleType)
        {
            if (samples == null || samples.Length == 0)
                return Array.Empty<byte>();

            int bytesPerSample = getBytesPerSample(sampleType);
            byte[] data = new byte[samples.Length * bytesPerSample];

            if (sampleType == TCISampleType.FLOAT32)
            {
                Buffer.BlockCopy(samples, 0, data, 0, data.Length);
                return data;
            }

            int offset = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float clippedSample = Math.Max(-1.0f, Math.Min(1.0f, samples[i]));
                switch (sampleType)
                {
                    case TCISampleType.INT16:
                        short s16 = (short)Math.Round(clippedSample * short.MaxValue);
                        data[offset++] = (byte)(s16 & 0xFF);
                        data[offset++] = (byte)((s16 >> 8) & 0xFF);
                        break;
                    case TCISampleType.INT24:
                        int s24 = (int)Math.Round(clippedSample * 8388607.0f);
                        data[offset++] = (byte)(s24 & 0xFF);
                        data[offset++] = (byte)((s24 >> 8) & 0xFF);
                        data[offset++] = (byte)((s24 >> 16) & 0xFF);
                        break;
                    case TCISampleType.INT32:
                        int s32 = (int)Math.Round(clippedSample * int.MaxValue);
                        data[offset++] = (byte)(s32 & 0xFF);
                        data[offset++] = (byte)((s32 >> 8) & 0xFF);
                        data[offset++] = (byte)((s32 >> 16) & 0xFF);
                        data[offset++] = (byte)((s32 >> 24) & 0xFF);
                        break;
                }
            }
            return data;
        }

        private static float[] decodeSamples(byte[] payload, int dataOffset, int length, TCISampleType sampleType)
        {
            float[] samples = new float[length];
            int offset = dataOffset;
            for (int i = 0; i < length; i++)
            {
                switch (sampleType)
                {
                    case TCISampleType.INT16:
                        samples[i] = BitConverter.ToInt16(payload, offset) / 32768.0f;
                        offset += 2;
                        break;
                    case TCISampleType.INT24:
                        int s24 = payload[offset] | (payload[offset + 1] << 8) | (payload[offset + 2] << 16);
                        if ((s24 & 0x800000) != 0) s24 |= unchecked((int)0xFF000000);
                        samples[i] = s24 / 8388608.0f;
                        offset += 3;
                        break;
                    case TCISampleType.INT32:
                        samples[i] = BitConverter.ToInt32(payload, offset) / 2147483648.0f;
                        offset += 4;
                        break;
                    case TCISampleType.FLOAT32:
                    default:
                        samples[i] = BitConverter.ToSingle(payload, offset);
                        offset += 4;
                        break;
                }
            }
            return samples;
        }

        private static double[] convertStreamSamplesToComplex(float[] samples, int channels)
        {
            if (channels < 1) channels = 1;
            int complexSamples = channels <= 1 ? samples.Length : samples.Length / channels;
            double[] complex = new double[complexSamples * 2];
            if (channels == 1)
            {
                for (int i = 0; i < complexSamples; i++)
                {
                    double value = samples[i];
                    complex[2 * i] = value;
                    complex[2 * i + 1] = value;
                }
            }
            else
            {
                for (int i = 0, j = 0; i < complexSamples; i++, j += channels)
                {
                    complex[2 * i] = samples[j];
                    complex[2 * i + 1] = samples[j + 1];
                }
            }
            return complex;
        }

        private void sendIQSampleRate(int sampleRate)
        {
            if (sampleRate < 48000) sampleRate = 48000;
            if (sampleRate > 384000) sampleRate = 384000; // iq can only go up to that

            sendTextFrame("iq_samplerate:" + sampleRate.ToString() + ";");
        }

        private void sendAudioSampleRate(int sampleRate)
        {
            sendTextFrame("audio_samplerate:" + sampleRate.ToString() + ";");
        }

        private void sendAudioCodec(TCIAudioCodec codec)
        {
            string codecName;
            switch (codec)
            {
                case TCIAudioCodec.OPUS:
                    codecName = "opus";
                    break;
                case TCIAudioCodec.PCM:
                default:
                    codecName = "pcm";
                    break;
            }

            sendTextFrame("audio_codec:" + codecName + ";");
        }

        private void sendAudioStreamSampleType(TCISampleType sampleType)
        {
            sendTextFrame("audio_stream_sample_type:" + sampleType.ToString().ToLower() + ";");
        }

        private void sendAudioStreamChannels(int channels)
        {
            sendTextFrame("audio_stream_channels:" + channels.ToString() + ";");
        }

        private void sendAudioStreamSamples(int samples)
        {
            sendTextFrame("audio_stream_samples:" + samples.ToString() + ";");
        }

        private void sendTxStreamAudioBuffering(int milliseconds)
        {
            sendTextFrame("tx_stream_audio_buffering:" + milliseconds.ToString() + ";");
        }

        private void sendAudioOpusApplication(clsAudioCompression.OpusApplicationMode application)
        {
            sendTextFrame("audio_opus_application:" + clsAudioCompression.GetApplicationString(application) + ";");
        }

        private void sendAudioOpusSignal(clsAudioCompression.OpusSignalMode signal)
        {
            sendTextFrame("audio_opus_signal:" + clsAudioCompression.GetSignalString(signal) + ";");
        }

        private void sendAudioOpusBandwidth(clsAudioCompression.OpusBandwidthMode bandwidth)
        {
            sendTextFrame("audio_opus_bandwidth:" + clsAudioCompression.GetBandwidthString(bandwidth) + ";");
        }

        private void sendAudioOpusBitrate(int bitrate)
        {
            sendTextFrame("audio_opus_bitrate:" + bitrate.ToString() + ";");
        }

        private void sendAudioOpusVbr(bool enabled)
        {
            sendTextFrame("audio_opus_vbr:" + enabled.ToString().ToLowerInvariant() + ";");
        }

        private void sendAudioOpusCvbr(bool enabled)
        {
            sendTextFrame("audio_opus_cvbr:" + enabled.ToString().ToLowerInvariant() + ";");
        }

        private void sendAudioOpusComplexity(int complexity)
        {
            sendTextFrame("audio_opus_complexity:" + complexity.ToString() + ";");
        }

        private void sendAudioOpusFec(bool enabled)
        {
            sendTextFrame("audio_opus_fec:" + enabled.ToString().ToLowerInvariant() + ";");
        }

        private void sendAudioOpusDtx(bool enabled)
        {
            sendTextFrame("audio_opus_dtx:" + enabled.ToString().ToLowerInvariant() + ";");
        }

        private void sendAudioOpusPacketLoss(int percent)
        {
            sendTextFrame("audio_opus_packet_loss:" + percent.ToString() + ";");
        }

        private void sendAudioOpusFrameMs(double frameMs)
        {
            sendTextFrame("audio_opus_frame_ms:" + frameMs.ToString("0.0##", CultureInfo.InvariantCulture) + ";");
        }

        private bool wantsIQStream(int receiver)
        {
            lock (m_objStreamLock)
            {
                if (m_server != null && m_server.AlwaysStreamIQ) return true;
                return m_iqStreamEnabled.Contains(receiver);
            }
        }

        private bool wantsAudioStream(int receiver)
        {
            lock (m_objStreamLock)
            {
                return m_audioReconfigurationDepth == 0 && m_audioStreamEnabled.Contains(receiver);
            }
        }

        internal bool IsReadyForStreaming()
        {
            return m_bWebSocket && !m_disconnected;
        }

        internal bool WantsAnyRxStream()
        {
            lock (m_objStreamLock)
            {
                return m_iqStreamEnabled.Count > 0 || m_audioStreamEnabled.Count > 0;
            }
        }

        internal int ActiveDisplayStreamCount()
        {
            lock (m_objStreamLock)
            {
                if (!IsReadyForStreaming()) return 0;
                return m_displaySubscriptions.Count;
            }
        }

        internal int ActiveAudioStreamCount()
        {
            lock (m_objStreamLock)
            {
                if (!IsReadyForStreaming()) return 0;
                return m_audioStreamEnabled.Count + (m_tciPttActive ? 1 : 0);
            }
        }

        internal void PublishIQSamples(int receiver, int sampleRate, float[] iqSamples, int complexSamples = -1)
        {
            if (iqSamples == null) return;
            if (!wantsIQStream(receiver)) return;
            if (complexSamples < 0) complexSamples = iqSamples.Length / 2;

            byte[] encoded = encodeSamples(iqSamples, TCISampleType.FLOAT32);
            sendBinaryFrame(buildStreamPayload(receiver, sampleRate, TCISampleType.FLOAT32, complexSamples * 2, TCIStreamType.IQ_STREAM, 2, encoded));
        }

        internal void PublishRxAudioSamples(int receiver, int sampleRate, float[] left, float[] right, int samples = -1)
        {
            if (!wantsAudioStream(receiver) || left == null) return;
            if (samples < 0) samples = left.Length;
            if (samples <= 0) return;
            if (samples > left.Length) samples = left.Length;

            TCISampleType sampleType;
            TCIAudioCodec codec;
            int channels;
            int packetSamples;
            int targetSampleRate;
            clsAudioCompression.OpusSettings opusSettings = null;

            lock (m_objStreamLock)
            {
                codec = m_audioCodec;
                sampleType = m_audioSampleType;
                channels = m_audioStreamChannels;
                packetSamples = m_audioStreamSamples;
                targetSampleRate = m_audioSampleRate;
                if (codec == TCIAudioCodec.OPUS)
                    opusSettings = copyAudioOpusSettingsLocked();
            }

            lock (m_objRxAudioLock)
            {
                if (sampleRate != targetSampleRate)
                {
                    samples = resampleRxAudioSamples(receiver, sampleRate, targetSampleRate, left, right, samples, out left, out right, out bool resampled);
                    if (resampled)
                        sampleRate = targetSampleRate;
                    if (samples <= 0)
                        return;
                }

                if (!m_rxAudioLeftPending.TryGetValue(receiver, out TCIPendingFloatBuffer leftPending))
                {
                    leftPending = new TCIPendingFloatBuffer(samples * 2);
                    m_rxAudioLeftPending[receiver] = leftPending;
                }

                if (!m_rxAudioRightPending.TryGetValue(receiver, out TCIPendingFloatBuffer rightPending))
                {
                    rightPending = new TCIPendingFloatBuffer(samples * 2);
                    m_rxAudioRightPending[receiver] = rightPending;
                }

                leftPending.Enqueue(left, 0, samples);

                int rightSamples = right != null ? Math.Min(samples, right.Length) : 0;
                if (rightSamples > 0)
                    rightPending.Enqueue(right, 0, rightSamples);
                if (rightSamples < samples)
                    rightPending.Enqueue(left, rightSamples, samples - rightSamples);

                while (true)
                {
                    if (packetSamples <= 0 || leftPending.Count < packetSamples || rightPending.Count < packetSamples)
                        break;

                    float[] interleaved = channels <= 1 ? new float[packetSamples] : new float[packetSamples * 2];
                    if (channels <= 1)
                    {
                        leftPending.CopyTo(interleaved, 0, packetSamples);
                    }
                    else
                    {
                        for (int i = 0; i < packetSamples; i++)
                        {
                            interleaved[2 * i] = leftPending.Peek(i);
                            interleaved[2 * i + 1] = rightPending.Peek(i);
                        }
                    }

                    leftPending.Advance(packetSamples);
                    rightPending.Advance(packetSamples);

                    if (codec == TCIAudioCodec.OPUS)
                    {
                        byte[] encoded;
                        int encodedBytes;
                        lock (m_objAudioCompressionLock)
                        {
                            if (m_audioCompressionDisposed)
                                return;
                            encoded = m_audioCompression.EncodeOpus(interleaved, packetSamples, sampleRate, channels, opusSettings, out encodedBytes);
                        }
                        if (encodedBytes > 0)
                            sendBinaryFrame(buildStreamPayload(receiver, sampleRate, TCISampleType.OPUS, interleaved.Length, TCIStreamType.RX_AUDIO_STREAM, channels, encoded), true);
                    }
                    else
                    {
                        byte[] encoded = encodeSamples(interleaved, sampleType);
                        sendBinaryFrame(buildStreamPayload(receiver, sampleRate, sampleType, interleaved.Length, TCIStreamType.RX_AUDIO_STREAM, channels, encoded), true);
                    }
                }
            }
        }

        internal void SendTxChrono(int receiver)
        {
            int sampleRate;
            int samples;
            int channels;
            TCISampleType sampleType;
            bool useModernLengthSemantics;
            lock (m_objStreamLock)
            {
                sampleRate = m_audioSampleRate;
                samples = m_audioStreamSamples;
                channels = m_audioStreamChannels;
                sampleType = getPublishedAudioSampleTypeLocked();
                useModernLengthSemantics = m_seenModernTxAudioNegotiation;
            }

            int requestLength = useModernLengthSemantics ? samples * Math.Max(1, channels) : samples;
            sendBinaryFrame(buildStreamPayload(receiver, sampleRate, sampleType, requestLength, TCIStreamType.TX_CHRONO, channels, Array.Empty<byte>()), true);
        }

        internal bool UsesTCITxAudio()
        {
            lock (m_objStreamLock)
            {
                return m_txUsesTCIAudio;
            }
        }

        internal bool UsesActiveTCITxAudio()
        {
            lock (m_objStreamLock)
            {
                return m_txUsesTCIAudio && m_tciPttActive;
            }
        }
        internal bool TryGetTxAudioRequestSettings(out int sampleRate, out int samples, out int bufferingMs)
        {
            lock (m_objStreamLock)
            {
                sampleRate = m_audioSampleRate;
                samples = m_audioStreamSamples;
                bufferingMs = m_txStreamAudioBufferingMs;
                return m_tciPttActive;
            }
        }
        internal void SyncTciPttToMox(bool expectedMox)
        {
            bool releaseOwner = false;
            lock (m_objStreamLock)
            {
                if (!expectedMox)
                {
                    releaseOwner = m_tciPttActive;
                    m_tciPttActive = false;
                }
            }

            if (releaseOwner)
            {
                clearQueuedTxAudio();
                m_server?.ReleaseActiveTxAudioListener(this);
            }
        }
        private void clearQueuedTxAudio()
        {
            lock (m_objTxQueueLock)
            {
                m_txAudioQueue.Clear();
                m_txQueuedComplexSamples = 0;
            }
        }
        internal bool TryDequeueTxAudio(out TCIQueuedTxAudio queuedAudio)
        {
            lock (m_objTxQueueLock)
            {
                if (m_txAudioQueue.Count > 0)
                {
                    queuedAudio = m_txAudioQueue.Dequeue();
                    if (queuedAudio != null)
                        m_txQueuedComplexSamples = Math.Max(0, m_txQueuedComplexSamples - Math.Max(0, queuedAudio.ComplexSamples));
                    return true;
                }
            }

            queuedAudio = null;
            return false;
        }
        private void handleBinaryFrame(byte[] payload)
        {
            try
            {
                if (payload == null || payload.Length < 64)
                    return;

                int receiver = BitConverter.ToInt32(payload, 0);
                int sampleRate = BitConverter.ToInt32(payload, 4);
                TCISampleType sampleType = (TCISampleType)BitConverter.ToUInt32(payload, 8);
                int length = BitConverter.ToInt32(payload, 20);
                TCIStreamType streamType = (TCIStreamType)BitConverter.ToUInt32(payload, 24);
                int headerChannels = BitConverter.ToInt32(payload, 28);

                if (streamType != TCIStreamType.TX_AUDIO_STREAM || length <= 0)
                    return;

                int dataOffset = 64;
                int actualDataBytes = payload.Length - dataOffset;
                if (actualDataBytes <= 0)
                    return;

                int channels;
                int decodedValueCount;
                float[] decoded;

                if (sampleType == TCISampleType.OPUS)
                {
                    channels = headerChannels == 2 ? 2 : 1;
                    clsAudioCompression.OpusSettings opusSettings;
                    lock (m_objStreamLock)
                    {
                        opusSettings = copyAudioOpusSettingsLocked();
                    }
                    lock (m_objAudioCompressionLock)
                    {
                        if (m_audioCompressionDisposed)
                            return;
                        decoded = m_audioCompression.DecodeOpus(payload, dataOffset, actualDataBytes, sampleRate, channels, opusSettings, out decodedValueCount);
                    }
                    if (decodedValueCount <= 0 || decoded == null || decoded.Length == 0)
                        return;
                }
                else
                {
                    int bytesPerSample = getBytesPerSample(sampleType);
                    if (actualDataBytes < bytesPerSample)
                        return;

                    int actualValueCount = actualDataBytes / bytesPerSample;

                    bool modernHeader = (headerChannels == 1 || headerChannels == 2);

                    if (modernHeader)
                    {
                        channels = headerChannels;
                        decodedValueCount = Math.Min(length, actualValueCount);

                        if (channels > 1)
                            decodedValueCount -= decodedValueCount % channels;
                    }
                    else
                    {
                        if (actualValueCount >= length * 2)
                            channels = 2;
                        else
                            channels = 1;

                        decodedValueCount = Math.Min(length, actualValueCount);

                        if (channels > 1)
                            decodedValueCount -= decodedValueCount % channels;
                    }

                    if (decodedValueCount <= 0)
                        return;

                    decoded = decodeSamples(payload, dataOffset, decodedValueCount, sampleType);
                }
                for (int i = 0; i < decoded.Length; i++)
                {
                    float sample = decoded[i];
                    if (float.IsNaN(sample) || float.IsInfinity(sample))
                    {
                        decoded[i] = 0.0f;
                    }
                    else if (sample > 4.0f)
                    {
                        decoded[i] = 4.0f;
                    }
                    else if (sample < -4.0f)
                    {
                        decoded[i] = -4.0f;
                    }
                }

                int complexSamples = channels <= 1 ? decoded.Length : decoded.Length / channels;

                TCIQueuedTxAudio queuedAudio = new TCIQueuedTxAudio()
                {
                    Receiver = receiver,
                    SampleRate = sampleRate,
                    SampleType = sampleType,
                    Channels = channels,
                    ComplexSamples = complexSamples,
                    Samples = convertStreamSamplesToComplex(decoded, channels)
                };

                lock (m_objTxQueueLock)
                {
                    while (m_txAudioQueue.Count >= MAX_TX_AUDIO_QUEUE_BLOCKS ||
                           (m_txQueuedComplexSamples + queuedAudio.ComplexSamples) > MAX_TX_AUDIO_QUEUE_COMPLEX_SAMPLES)
                    {
                        if (m_txAudioQueue.Count == 0)
                            break;

                        TCIQueuedTxAudio droppedAudio = m_txAudioQueue.Dequeue();
                        if (droppedAudio != null)
                            m_txQueuedComplexSamples = Math.Max(0, m_txQueuedComplexSamples - Math.Max(0, droppedAudio.ComplexSamples));
                    }

                    m_txAudioQueue.Enqueue(queuedAudio);
                    m_txQueuedComplexSamples += Math.Max(0, queuedAudio.ComplexSamples);
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void handleIQSampleRate(string[] args)
        {
            if (args.Length != 1) return;
            if (int.TryParse(args[0], out int sampleRate))
            {
                //just echo out that we have changed to keep client happy, we dont change Thetis H/W sample rate for now
                //
                //if (sampleRate == 48000 || sampleRate == 96000 || sampleRate == 192000 || sampleRate == 384000)
                //{
                //	for (int i = 0; i < m_hwSampleRate.Length; i++)
                //	{
                //		m_hwSampleRate[i] = sampleRate;
                //		applyIQSampleRateToReceiver(0, sampleRate);
                //	}
                //}
                sendIQSampleRate(sampleRate);
            }
        }

        private int getCurrentMaxHWSampleRate()
        {
            int max = 48000;
            try
            {
                for (int receiver = 0; receiver < cmaster.CMrcvr; receiver++)
                {
                    int sampleRate = cmaster.GetInputRate(0, receiver);
                    if (sampleRate > max) max = sampleRate;
                }
            }
            catch { }

            return max;
        }

        private void handleAudioSampleRate(string[] args)
        {
            if (args.Length != 1) return;
            bool samplesChanged = false;
            int audioSampleRate;
            int audioStreamSamples;
            bool rateChanged = false;

            if (int.TryParse(args[0], out int sampleRate))
            {
                bool allowSampleRate;
                lock (m_objStreamLock)
                {
                    if (m_audioCodec == TCIAudioCodec.OPUS)
                        allowSampleRate = clsAudioCompression.IsSupportedSampleRate(sampleRate);
                    else
                        allowSampleRate = isStandardTciAudioSampleRate(sampleRate);
                }

                if (allowSampleRate)
                {
                    lock (m_objStreamLock)
                    {
                        rateChanged = m_audioSampleRate != sampleRate;
                        m_audioSampleRate = sampleRate;

                        if (m_audioCodec == TCIAudioCodec.OPUS)
                        {
                            int opusSamples = clsAudioCompression.GetFrameSamples(m_audioSampleRate, m_audioOpusSettings.FrameMs);
                            if (m_audioStreamSamples != opusSamples)
                            {
                                m_audioStreamSamples = opusSamples;
                                samplesChanged = true;
                            }
                        }
                        else if (!m_audioStreamSamplesExplicitlySet)
                        {
                            int defaultSamples = getDefaultAudioStreamSamples(sampleRate);
                            if (m_audioStreamSamples != defaultSamples)
                            {
                                m_audioStreamSamples = defaultSamples;
                                samplesChanged = true;
                            }
                        }

                        audioSampleRate = m_audioSampleRate;
                        audioStreamSamples = m_audioStreamSamples;
                    }
                }
                else
                {
                    lock (m_objStreamLock)
                    {
                        audioSampleRate = m_audioSampleRate;
                        audioStreamSamples = m_audioStreamSamples;
                    }
                }
            }
            else
            {
                lock (m_objStreamLock)
                {
                    audioSampleRate = m_audioSampleRate;
                    audioStreamSamples = m_audioStreamSamples;
                }
            }

            if (rateChanged)
                requestAudioStreamResetAndTxClear();

            sendAudioSampleRate(audioSampleRate);
            if (samplesChanged)
                sendAudioStreamSamples(audioStreamSamples);
        }

        private void handleIQStart(string[] args, bool enable)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            lock (m_objStreamLock)
            {
                if (enable) m_iqStreamEnabled.Add(receiver);
                else m_iqStreamEnabled.Remove(receiver);
            }
            // not used atm due to the TCI protocol not having per RX IQ sample rate
            // here for the future
            //if (enable)
            //    applyIQSampleRateToReceiver(receiver, m_iqSampleRate);

            sendIQStartStop(receiver, enable);
            m_server?.RefreshStreamRunState();
        }
        private void sendIQStartStop(int receiver, bool enable)
        {
            sendTextFrame((enable ? "iq_start:" : "iq_stop:") + receiver.ToString() + ";");
        }

        private void applyIQSampleRateToReceiver(int receiver, int sampleRate)
        {
            Console localConsole = consoleThreadSafe;
            if (localConsole == null || sampleRate <= 0) return;

            MethodInvoker applyRate = delegate
            {
                if (!localConsole.IsSetupFormNull)
                {
                    if (receiver == 0)
                    {
                        if (localConsole.SetupForm.GetHWSampleRate(1) != sampleRate)
                            localConsole.SetupForm.SetHWSampleRate(1, sampleRate);
                    }
                    else if (receiver == 1)
                    {
                        if (localConsole.RX2Enabled && localConsole.SetupForm.GetHWSampleRate(2) != sampleRate)
                            localConsole.SetupForm.SetHWSampleRate(2, sampleRate);
                    }
                }
            };

            if (localConsole.InvokeRequired)
                localConsole.Invoke(applyRate);
            else
                applyRate();
        }

        private void handleRxChannelEnable(string[] args)
        {
            if (args.Length < 2 || args.Length > 3) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (args.Length == 2)
            {
                if (!int.TryParse(args[1], out int channel)) return;

                //get
                bool enabled = false;
                switch (receiver)
                {
                    case 0:
                        enabled = channel == 0 ? true : consoleThreadSafe.GetSubRX(1);
                        break;
                    case 1:
                        //just return rx2 state as no subrx
                        enabled = channel == 0 ? consoleThreadSafe.RX2Enabled : false;
                        break;
                }
                sendRxChannelEnable(receiver, channel, enabled);
            }
            else
            {
                //set len 3
                if (!int.TryParse(args[1], out int channel)) return;
                if (!bool.TryParse(args[2], out bool enabled)) return;

                if (receiver == 0 && channel == 1)  // rx1 sub rx, cant disable rx1
                {
                    consoleThreadSafe.SetSubRX(1, enabled);
                }
                else if (receiver == 1) // main or sub will set state
                {
                    consoleThreadSafe.RX2Enabled = enabled;
                }

                sendRxChannelEnable(receiver, channel, enabled);
            }
        }
        private void sendRxChannelEnable(int rx, int channel, bool enabled)
        {
            sendTextFrame("rx_channel_enable:" + rx.ToString() + "," + channel.ToString() + "," + enabled.ToString().ToLower() + ";");
        }
        private void handleAudioStart(string[] args, bool enable)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            bool audioStreamChanged;
            lock (m_objStreamLock)
            {
                if (enable) audioStreamChanged = m_audioStreamEnabled.Add(receiver);
                else audioStreamChanged = m_audioStreamEnabled.Remove(receiver);
            }

            if (!enable)
                clearRxAudioStateForReceiver(receiver);

            sendAudioStartStop(receiver, enable);
            m_server?.RefreshStreamRunState();
            if (audioStreamChanged)
                m_server?.OnAudioStreamsActiveChanged();
        }

        private void handleAudioCodec(string[] args)
        {
            if (args.Length != 1) return;

            TCIAudioCodec codec;
            switch (args[0].Trim().ToLowerInvariant())
            {
                case "opus":
                    codec = TCIAudioCodec.OPUS;
                    break;
                case "pcm":
                default:
                    codec = TCIAudioCodec.PCM;
                    break;
            }

            TCISampleType sampleType;
            int audioStreamSamples;
            int audioSampleRate;
            int audioStreamChannels;
            bool samplesChanged = false;
            bool rateChanged = false;
            bool channelsChanged = false;
            bool codecChanged;
            lock (m_objStreamLock)
            {
                TCIAudioCodec previousCodec = m_audioCodec;

                m_audioCodec = codec;
                codecChanged = previousCodec != m_audioCodec;
                if (m_audioCodec == TCIAudioCodec.OPUS)
                {
                    int opusSamples = clsAudioCompression.GetFrameSamples(m_audioSampleRate, m_audioOpusSettings.FrameMs);
                    if (m_audioStreamSamples != opusSamples)
                    {
                        m_audioStreamSamples = opusSamples;
                        samplesChanged = true;
                    }
                }
                else if (!m_audioStreamSamplesExplicitlySet)
                {
                    if (!isStandardTciAudioSampleRate(m_audioSampleRate))
                    {
                        m_audioSampleRate = 48000;
                        rateChanged = true;
                    }

                    int defaultSamples = getDefaultAudioStreamSamples(m_audioSampleRate);
                    if (m_audioStreamSamples != defaultSamples)
                    {
                        m_audioStreamSamples = defaultSamples;
                        samplesChanged = true;
                    }
                }

                sampleType = getPublishedAudioSampleTypeLocked();
                audioStreamSamples = m_audioStreamSamples;
                audioSampleRate = m_audioSampleRate;
                audioStreamChannels = m_audioStreamChannels;
            }

            if (codecChanged || rateChanged || samplesChanged || channelsChanged)
                requestAudioStreamResetAndTxClear();
            if (rateChanged)
                sendAudioSampleRate(audioSampleRate);
            sendAudioCodec(m_audioCodec);
            sendAudioStreamSampleType(sampleType);
            if (channelsChanged)
                sendAudioStreamChannels(audioStreamChannels);
            if (samplesChanged)
                sendAudioStreamSamples(audioStreamSamples);
        }

        private void handleAudioOpusApplication(string[] args)
        {
            if (args.Length != 1) return;
            if (!clsAudioCompression.TryParseApplication(args[0], out clsAudioCompression.OpusApplicationMode application))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.Application = application;
            }

            requestAudioCompressionReset();
            sendAudioOpusApplication(application);
        }

        private void handleAudioOpusSignal(string[] args)
        {
            if (args.Length != 1) return;
            if (!clsAudioCompression.TryParseSignal(args[0], out clsAudioCompression.OpusSignalMode signal))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.Signal = signal;
            }

            requestAudioCompressionReset();
            sendAudioOpusSignal(signal);
        }

        private void handleAudioOpusBandwidth(string[] args)
        {
            if (args.Length != 1) return;
            if (!clsAudioCompression.TryParseBandwidth(args[0], out clsAudioCompression.OpusBandwidthMode bandwidth))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.Bandwidth = bandwidth;
            }

            requestAudioCompressionReset();
            sendAudioOpusBandwidth(bandwidth);
        }

        private void handleAudioOpusBitrate(string[] args)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int bitrate))
                return;

            bitrate = Math.Max(6000, Math.Min(512000, bitrate));
            lock (m_objStreamLock)
            {
                m_audioOpusSettings.Bitrate = bitrate;
            }

            requestAudioCompressionReset();
            sendAudioOpusBitrate(bitrate);
        }

        private void handleAudioOpusVbr(string[] args)
        {
            if (args.Length != 1) return;
            if (!bool.TryParse(args[0], out bool enabled))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.UseVbr = enabled;
            }

            requestAudioCompressionReset();
            sendAudioOpusVbr(enabled);
        }

        private void handleAudioOpusCvbr(string[] args)
        {
            if (args.Length != 1) return;
            if (!bool.TryParse(args[0], out bool enabled))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.UseConstrainedVbr = enabled;
            }

            requestAudioCompressionReset();
            sendAudioOpusCvbr(enabled);
        }

        private void handleAudioOpusComplexity(string[] args)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int complexity))
                return;

            complexity = Math.Max(0, Math.Min(10, complexity));
            lock (m_objStreamLock)
            {
                m_audioOpusSettings.Complexity = complexity;
            }

            requestAudioCompressionReset();
            sendAudioOpusComplexity(complexity);
        }

        private void handleAudioOpusFec(string[] args)
        {
            if (args.Length != 1) return;
            if (!bool.TryParse(args[0], out bool enabled))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.UseFec = enabled;
            }

            requestAudioCompressionReset();
            sendAudioOpusFec(enabled);
        }

        private void handleAudioOpusDtx(string[] args)
        {
            if (args.Length != 1) return;
            if (!bool.TryParse(args[0], out bool enabled))
                return;

            lock (m_objStreamLock)
            {
                m_audioOpusSettings.UseDtx = enabled;
            }

            requestAudioCompressionReset();
            sendAudioOpusDtx(enabled);
        }

        private void handleAudioOpusPacketLoss(string[] args)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int percent))
                return;

            percent = Math.Max(0, Math.Min(100, percent));
            lock (m_objStreamLock)
            {
                m_audioOpusSettings.PacketLossPercent = percent;
            }

            requestAudioCompressionReset();
            sendAudioOpusPacketLoss(percent);
        }

        private void handleAudioOpusFrameMs(string[] args)
        {
            if (args.Length != 1) return;
            if (!double.TryParse(args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double frameMs))
                return;

            double normalizedFrameMs = clsAudioCompression.NormalizeFrameMs(frameMs);
            int audioStreamSamples;
            lock (m_objStreamLock)
            {
                m_audioOpusSettings.FrameMs = normalizedFrameMs;
                m_audioStreamSamples = clsAudioCompression.GetFrameSamples(m_audioSampleRate, normalizedFrameMs);
                m_audioStreamSamplesExplicitlySet = true;
                audioStreamSamples = m_audioStreamSamples;
            }

            requestAudioStreamResetAndTxClear();
            sendAudioOpusFrameMs(normalizedFrameMs);
            sendAudioStreamSamples(audioStreamSamples);
        }

        private void handleAudioStreamSampleType(string[] args)
        {
            if (args.Length != 1) return;
            TCISampleType sampleType;
            int audioStreamSamples;
            int audioSampleRate;
            int audioStreamChannels;
            TCIAudioCodec audioCodec;
            bool rateChanged = false;
            bool samplesChanged = false;
            bool channelsChanged = false;
            lock (m_objStreamLock)
            {
                switch (args[0].Trim().ToLower())
                {
                    case "opus":
                        m_audioCodec = TCIAudioCodec.OPUS;
                        break;
                    case "int16":
                        m_audioSampleType = TCISampleType.INT16;
                        m_audioCodec = TCIAudioCodec.PCM;
                        break;
                    case "int24":
                        m_audioSampleType = TCISampleType.INT24;
                        m_audioCodec = TCIAudioCodec.PCM;
                        break;
                    case "int32":
                        m_audioSampleType = TCISampleType.INT32;
                        m_audioCodec = TCIAudioCodec.PCM;
                        break;
                    case "float32":
                    default:
                        m_audioSampleType = TCISampleType.FLOAT32;
                        m_audioCodec = TCIAudioCodec.PCM;
                        break;
                }

                if (m_audioCodec == TCIAudioCodec.OPUS)
                {
                    int opusSamples = clsAudioCompression.GetFrameSamples(m_audioSampleRate, m_audioOpusSettings.FrameMs);
                    if (m_audioStreamSamples != opusSamples)
                    {
                        m_audioStreamSamples = opusSamples;
                        samplesChanged = true;
                    }
                }
                else if (!m_audioStreamSamplesExplicitlySet)
                {
                    if (!isStandardTciAudioSampleRate(m_audioSampleRate))
                    {
                        m_audioSampleRate = 48000;
                        rateChanged = true;
                    }

                    int defaultSamples = getDefaultAudioStreamSamples(m_audioSampleRate);
                    if (m_audioStreamSamples != defaultSamples)
                    {
                        m_audioStreamSamples = defaultSamples;
                        samplesChanged = true;
                    }
                }

                audioStreamSamples = m_audioStreamSamples;
                audioSampleRate = m_audioSampleRate;
                audioStreamChannels = m_audioStreamChannels;
                audioCodec = m_audioCodec;
                sampleType = getPublishedAudioSampleTypeLocked();
                m_seenModernTxAudioNegotiation = true;
            }
            requestAudioStreamResetAndTxClear();
            if (rateChanged)
                sendAudioSampleRate(audioSampleRate);
            sendAudioCodec(audioCodec);
            sendAudioStreamSampleType(sampleType);
            if (channelsChanged)
                sendAudioStreamChannels(audioStreamChannels);
            if (samplesChanged || audioCodec == TCIAudioCodec.OPUS)
                sendAudioStreamSamples(audioStreamSamples);
        }

        private void handleAudioStreamChannels(string[] args)
        {
            if (args.Length != 1) return;
            int audioStreamChannels;
            lock (m_objStreamLock)
            {
                if (int.TryParse(args[0], out int channels))
                {
                    if (channels == 1 || channels == 2)
                        m_audioStreamChannels = channels;
                }

                audioStreamChannels = m_audioStreamChannels;
                m_seenModernTxAudioNegotiation = true;
            }
            requestAudioStreamResetAndTxClear();
            sendAudioStreamChannels(audioStreamChannels);
        }

        private void handleAudioStreamSamples(string[] args)
        {
            if (args.Length != 1) return;
            int audioStreamSamples;
            TCIAudioCodec audioCodec;
            if (int.TryParse(args[0], out int samples))
            {
                if (samples >= 20 && samples <= 4096)
                {
                    lock (m_objStreamLock)
                    {
                        if (m_audioCodec == TCIAudioCodec.OPUS)
                        {
                            if (tryGetOpusFrameMsForSamples(m_audioSampleRate, samples, out double frameMs))
                            {
                                m_audioStreamSamples = samples;
                                m_audioOpusSettings.FrameMs = frameMs;
                                m_audioStreamSamplesExplicitlySet = true;
                                m_seenModernTxAudioNegotiation = true;
                            }
                        }
                        else
                        {
                            m_audioStreamSamples = samples;
                            m_audioStreamSamplesExplicitlySet = true;
                            m_seenModernTxAudioNegotiation = true;
                        }
                        audioStreamSamples = m_audioStreamSamples;
                        audioCodec = m_audioCodec;
                    }
                }
                else
                {
                    lock (m_objStreamLock)
                    {
                        audioStreamSamples = m_audioStreamSamples;
                        audioCodec = m_audioCodec;
                    }
                }
            }
            else
            {
                lock (m_objStreamLock)
                {
                    audioStreamSamples = m_audioStreamSamples;
                    audioCodec = m_audioCodec;
                }
            }
            requestAudioStreamResetAndTxClear();
            sendAudioStreamSamples(audioStreamSamples);
            if (audioCodec == TCIAudioCodec.OPUS)
                sendAudioOpusFrameMs(m_audioOpusSettings.FrameMs);
        }

        private static int clampDisplayPixels(int pixels)
        {
            if (pixels < 64) return 64;
            if (pixels > clsSpectrumProcessor.MaxDisplayPixels) return clsSpectrumProcessor.MaxDisplayPixels; // MW0LGE(ai)
            return pixels;
        }
        private static int clampDisplayFrameRate(int frameRate)
        {
            if (frameRate < 1) return 1;
            if (frameRate > 120) return 120;
            return frameRate;
        }
        private static int clampDisplayWindowType(int windowType)
        {
            if (windowType < 0) return 0;
            if (windowType > 6) return 6;
            return windowType;
        }
        private static int clampDisplayDetectorType(int detectorType)
        {
            if (detectorType < 0) return 0;
            if (detectorType > 4) return 4;
            return detectorType;
        }
        private static int clampDisplayAverageMode(int averageMode)
        {
            if (averageMode < 0) return 0;
            if (averageMode > 3) return 3;
            return averageMode;
        }
        private static int normalizeDisplayFFTSize(int fftSize)
        {
            int clamped = fftSize;
            if (clamped < 4096) clamped = 4096;
            if (clamped > 262144) clamped = 262144;

            int best = 4096;
            int bestDistance = Math.Abs(clamped - best);

            for (int value = 8192; value <= 262144; value <<= 1)
            {
                int distance = Math.Abs(clamped - value);
                if (distance < bestDistance)
                {
                    best = value;
                    bestDistance = distance;
                }
            }

            return best;
        }
        private static float clampDisplayDbm(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return -140.0f;
            if (value < -200.0f) return -200.0f;
            if (value > 200.0f) return 200.0f;
            return value;
        }
        private static float clampDisplayAverageTimeMs(float averageTimeMs)
        {
            if (float.IsNaN(averageTimeMs) || float.IsInfinity(averageTimeMs)) return 120.0f;
            if (averageTimeMs < 1.0f) return 1.0f;
            if (averageTimeMs > 9999.0f) return 9999.0f;
            return averageTimeMs;
        }
        private static double clampDisplayViewportValue(double value, double fallback)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return fallback;
            if (value < 0.0) return 0.0;
            if (value > 1.0) return 1.0;
            return value;
        }

        private static bool isDisplayFullyZoomedOut(double zoomSlider)
        {
            return Math.Abs(zoomSlider) < 0.000001;
        }
        private static bool tryParseDisplayBool(string value, out bool result)
        {
            if (bool.TryParse(value, out result))
                return true;

            if (value == "1")
            {
                result = true;
                return true;
            }

            if (value == "0")
            {
                result = false;
                return true;
            }

            result = false;
            return false;
        }
        private bool tryGetReceiverNoiseFloorForSensors(int receiver, out double noiseFloor)
        {
            noiseFloor = -200.0;

            float noiseFloorDbm;

            lock (m_objStreamLock)
            {
                if (m_spectrumProcessor != null && m_displaySubscriptions.ContainsKey(receiver))
                {
                    if (m_spectrumProcessor.TryGetReceiverNoiseFloor(receiver, out noiseFloorDbm))
                    {
                        noiseFloor = noiseFloorDbm;
                        return true;
                    }
                    else
                    {
                        noiseFloor = -999;
                        return true; // display client should ignore this, and use last value etc
                    }
                }
            }

            Console c = consoleThreadSafe;
            if (c == null) return false;

            if (receiver == 0)
            {
                noiseFloor = c.LastNFRX1;
                return true;
            }

            if (receiver == 1)
            {
                noiseFloor = c.LastNFRX2;
                return true;
            }

            return false;
        }

        private clsSpectrumProcessor ensureSpectrumProcessor()
        {
            if (m_spectrumProcessor == null && _console != null)
            {
                m_spectrumProcessor = new clsSpectrumProcessor(_console);
                m_spectrumProcessor.FrameAvailable += spectrumProcessorFrameAvailable;
            }

            return m_spectrumProcessor;
        }
        private bool tryGetDisplaySubscription(int receiver, out TCIDisplaySubscription subscription)
        {
            subscription = null;
            if (receiver < 0 || receiver > 1) return false;
            return m_displaySubscriptions.TryGetValue(receiver, out subscription);
        }
        private clsDisplayCompression.Settings ensureDisplayCompressionSettings(TCIDisplaySubscription subscription)
        {
            if (subscription.DisplayCompressionSettings == null)
                subscription.DisplayCompressionSettings = new clsDisplayCompression.Settings();

            return subscription.DisplayCompressionSettings;
        }
        private clsDisplayCompression.Settings copyDisplayCompressionSettings(clsDisplayCompression.Settings settings)
        {
            if (settings == null)
                return new clsDisplayCompression.Settings();

            return new clsDisplayCompression.Settings()
            {
                DeltaMode = settings.DeltaMode,
                BlockDeltaMode = settings.BlockDeltaMode,
                AdaptiveBlocks = settings.AdaptiveBlocks,
                AccuracyMode = settings.AccuracyMode,
                KeyFrameIntervalFrames = settings.KeyFrameIntervalFrames,
                QuantizationBits = settings.QuantizationBits
            };
        }
        private void resetDisplayCompressionState(TCIDisplaySubscription subscription)
        {
            if (subscription == null) return;

            lock (m_objDisplayCompressionLock)
            {
                if (subscription.DisplayCompressionState == null)
                    subscription.DisplayCompressionState = new clsDisplayCompression.State();
                else
                    subscription.DisplayCompressionState.Reset();
            }

            subscription.LastHzLeft = 0;
            subscription.LastHzSpan = 0;
        }
        private void handleDisplayStart(string[] args)
        {
            if (args.Length != 11) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int pixels)) return;
            if (!int.TryParse(args[2], out int frameRate)) return;
            if (!int.TryParse(args[3], out int fftSize)) return;
            if (!int.TryParse(args[4], out int windowType)) return;
            if (!int.TryParse(args[5], out int detectorType)) return;
            if (!int.TryParse(args[6], out int averageMode)) return;
            if (!float.TryParse(args[7], NumberStyles.Float, CultureInfo.InvariantCulture, out float averageTimeMs)) return;
            if (!tryParseDisplayBool(args[8], out bool normOneHz)) return;
            if (!float.TryParse(args[9], NumberStyles.Float, CultureInfo.InvariantCulture, out float minDbm)) return;
            if (!float.TryParse(args[10], NumberStyles.Float, CultureInfo.InvariantCulture, out float maxDbm)) return;
            if (receiver < 0 || receiver > 1) return;

            bool canChangeDisplaySettings = !m_authenticationRequired || TCIpermissions.IsAllowed(m_authConnectionId, "display_zoom", new string[] { receiver.ToString(CultureInfo.InvariantCulture), "0", "0" });
            if (!canChangeDisplaySettings)
            {
                pixels = 512;
                frameRate = 30;
                fftSize = 65536;
                windowType = 2;
                detectorType = 0;
                averageMode = 3;
                averageTimeMs = 120.0f;
                normOneHz = false;
                minDbm = -115.0f;
                maxDbm = -60.0f;
            }

            pixels = clampDisplayPixels(pixels);
            frameRate = clampDisplayFrameRate(frameRate);
            fftSize = normalizeDisplayFFTSize(fftSize);
            windowType = clampDisplayWindowType(windowType);
            detectorType = clampDisplayDetectorType(detectorType);
            averageMode = clampDisplayAverageMode(averageMode);
            averageTimeMs = clampDisplayAverageTimeMs(averageTimeMs);
            minDbm = clampDisplayDbm(minDbm);
            maxDbm = clampDisplayDbm(maxDbm);
            if (maxDbm <= minDbm) maxDbm = minDbm + 1.0f;

            bool displayStreamAdded = false;
            double receiverCentreFrequencyHz = getDisplayReceiverCentreFrequencyHz(receiver);

            lock (m_objStreamLock)
            {
                clsSpectrumProcessor processor = ensureSpectrumProcessor();
                if (processor == null) return;

                TCIDisplaySubscription subscription;
                bool existingSubscription = m_displaySubscriptions.TryGetValue(receiver, out subscription);
                double zoomSlider = existingSubscription ? subscription.ZoomSlider : 0.0;
                double panSlider = existingSubscription ? subscription.PanSlider : 0.5;
                bool hasZoomCentreFrequency = existingSubscription && subscription.HasZoomCentreFrequency;
                bool zoomCentreTracksReceiverCentre = hasZoomCentreFrequency;
                double zoomCentreFrequencyHz = hasZoomCentreFrequency ? subscription.ZoomCentreFrequencyHz : 0.0;
                double zoomCentreOffsetHz = hasZoomCentreFrequency ? subscription.ZoomCentreOffsetHz : 0.0;

                if (!processor.AddReceiver(receiver, pixels, frameRate, fftSize))
                {
                    processor.SetReceiverPixelResolution(receiver, pixels);
                    processor.SetReceiverFrameRate(receiver, frameRate);
                    processor.SetReceiverFFTSize(receiver, fftSize);
                }

                int sampleRate = cmaster.GetInputRate(0, receiver);
                if (sampleRate > 0)
                    processor.SetReceiverSampleRate(receiver, sampleRate);

                processor.SetReceiverWindowType(receiver, windowType);
                processor.SetReceiverDetectorTypePan(receiver, detectorType);
                processor.SetReceiverAverageMode(receiver, averageMode);
                processor.SetReceiverAverageTimeMs(receiver, averageTimeMs);
                processor.SetReceiverNormOneHzPan(receiver, normOneHz);
                processor.SetReceiverPanSlider(receiver, panSlider);
                processor.SetReceiverZoomSlider(receiver, zoomSlider);
                if (hasZoomCentreFrequency)
                {
                    double processorZoomCentreFrequencyHz = receiverCentreFrequencyHz + zoomCentreOffsetHz;
                    processor.SetReceiverZoomCentreFrequency(receiver, processorZoomCentreFrequencyHz, zoomCentreTracksReceiverCentre);
                    zoomCentreFrequencyHz = processorZoomCentreFrequencyHz;
                }
                processor.TryGetReceiverViewport(receiver, out zoomSlider, out panSlider);

                if (!existingSubscription)
                {
                    subscription = new TCIDisplaySubscription();
                    subscription.DisplayCompressionSettings = new clsDisplayCompression.Settings();
                    m_displaySubscriptions[receiver] = subscription;
                    displayStreamAdded = true;
                }

                subscription.Receiver = receiver;
                subscription.Pixels = pixels;
                subscription.FrameRate = frameRate;
                subscription.FFTSize = fftSize;
                subscription.WindowType = windowType;
                subscription.DetectorType = detectorType;
                subscription.AverageMode = averageMode;
                subscription.AverageTimeMs = averageTimeMs;
                subscription.NormOneHz = normOneHz;
                subscription.MinDbm = minDbm;
                subscription.MaxDbm = maxDbm;
                subscription.ZoomSlider = zoomSlider;
                subscription.PanSlider = panSlider;
                subscription.HasZoomCentreFrequency = hasZoomCentreFrequency;
                subscription.ZoomCentreTracksReceiverCentre = zoomCentreTracksReceiverCentre;
                subscription.ZoomCentreFrequencyHz = zoomCentreFrequencyHz;
                subscription.ZoomCentreOffsetHz = zoomCentreOffsetHz;
                subscription.LastDataIndex = 0;
                subscription.PixelBuffer = null;
                ensureDisplayCompressionSettings(subscription);
                resetDisplayCompressionState(subscription);
            }

            sendDisplayStart(receiver, pixels, frameRate, fftSize, windowType, detectorType, averageMode, averageTimeMs, normOneHz, minDbm, maxDbm);
            if (displayStreamAdded)
                m_server?.OnDisplayStreamsActiveChanged();
        }
        private void handleDisplayStop(string[] args)
        {
            if (args.Length != 1) return;
            if (!int.TryParse(args[0], out int receiver)) return;

            bool displayStreamRemoved = false;

            lock (m_objStreamLock)
            {
                if (m_spectrumProcessor != null)
                    m_spectrumProcessor.RemoveReceiver(receiver);

                displayStreamRemoved = m_displaySubscriptions.Remove(receiver);

                if (m_spectrumProcessor != null && m_displaySubscriptions.Count == 0)
                {
                    m_spectrumProcessor.FrameAvailable -= spectrumProcessorFrameAvailable;
                    m_spectrumProcessor.Dispose();
                    m_spectrumProcessor = null;
                }
            }

            sendDisplayStop(receiver);
            if (displayStreamRemoved)
                m_server?.OnDisplayStreamsActiveChanged();
        }
        private void handleDisplayPixels(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int pixels)) return;
            pixels = clampDisplayPixels(pixels);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverPixelResolution(receiver, pixels)) return;
                m_spectrumProcessor.ResetReceiverBuffers(receiver);
                subscription.Pixels = pixels;
                subscription.LastDataIndex = 0;
                subscription.PixelBuffer = null;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayPixels(receiver, pixels);
        }
        private void handleDisplayZoom(string[] args)
        {
            if (args.Length != 3) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!double.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double zoomSlider)) return;
            if (!double.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double frequencyHz)) return;
            if (double.IsNaN(frequencyHz) || double.IsInfinity(frequencyHz)) return;
            zoomSlider = clampDisplayViewportValue(zoomSlider, 0.0);
            double panSlider = 0.5;
            bool displayReceiverShowingTransmitter = isDisplayReceiverShowingTransmitter(receiver);
            double receiverCentreFrequencyHz = getDisplayReceiverCentreFrequencyHz(receiver);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (displayReceiverShowingTransmitter)
                    frequencyHz = receiverCentreFrequencyHz;
                bool zoomCentreTracksReceiverCentre = true;
                double zoomCentreOffsetHz = frequencyHz - receiverCentreFrequencyHz;
                if (!m_spectrumProcessor.SetReceiverZoomCentreFrequency(receiver, frequencyHz, zoomCentreTracksReceiverCentre)) return;
                if (!m_spectrumProcessor.SetReceiverZoomSlider(receiver, zoomSlider)) return;
                m_spectrumProcessor.TryGetReceiverViewport(receiver, out zoomSlider, out panSlider);
                subscription.ZoomSlider = zoomSlider;
                subscription.PanSlider = panSlider;
                subscription.HasZoomCentreFrequency = true;
                subscription.ZoomCentreTracksReceiverCentre = zoomCentreTracksReceiverCentre;
                subscription.ZoomCentreFrequencyHz = frequencyHz;
                subscription.ZoomCentreOffsetHz = zoomCentreOffsetHz;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayZoom(receiver, zoomSlider, frequencyHz);
            sendDisplayPan(receiver, panSlider);
        }
        private void handleDisplayPan(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!double.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double panSlider)) return;
            panSlider = clampDisplayViewportValue(panSlider, 0.5);
            double zoomSlider = 0.0;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverPanSlider(receiver, panSlider)) return;
                m_spectrumProcessor.TryGetReceiverViewport(receiver, out zoomSlider, out panSlider);
                subscription.ZoomSlider = zoomSlider;
                subscription.PanSlider = panSlider;
                if (!isDisplayFullyZoomedOut(zoomSlider))
                {
                    subscription.HasZoomCentreFrequency = false;
                    subscription.ZoomCentreTracksReceiverCentre = false;
                    subscription.ZoomCentreFrequencyHz = 0.0;
                    subscription.ZoomCentreOffsetHz = 0.0;
                }
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayPan(receiver, panSlider);
        }
        private void handleDisplayFrameRate(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int frameRate)) return;
            frameRate = clampDisplayFrameRate(frameRate);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverFrameRate(receiver, frameRate)) return;
                subscription.FrameRate = frameRate;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayFrameRate(receiver, frameRate);
        }
        private void handleDisplayFFTSize(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int fftSize)) return;
            fftSize = normalizeDisplayFFTSize(fftSize);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverFFTSize(receiver, fftSize)) return;
                subscription.FFTSize = fftSize;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayFFTSize(receiver, fftSize);
        }
        private void handleDisplayWindow(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int windowType)) return;
            windowType = clampDisplayWindowType(windowType);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverWindowType(receiver, windowType)) return;
                subscription.WindowType = windowType;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayWindow(receiver, windowType);
        }
        private void handleDisplayDetector(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int detectorType)) return;
            detectorType = clampDisplayDetectorType(detectorType);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverDetectorTypePan(receiver, detectorType)) return;
                subscription.DetectorType = detectorType;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayDetector(receiver, detectorType);
        }
        private void handleDisplayAveraging(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int averageMode)) return;
            averageMode = clampDisplayAverageMode(averageMode);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverAverageMode(receiver, averageMode)) return;
                subscription.AverageMode = averageMode;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayAveraging(receiver, averageMode);
        }
        private void handleDisplayAverageTime(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float averageTimeMs)) return;
            averageTimeMs = clampDisplayAverageTimeMs(averageTimeMs);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverAverageTimeMs(receiver, averageTimeMs)) return;
                subscription.AverageTimeMs = averageTimeMs;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayAverageTime(receiver, averageTimeMs);
        }
        private void handleDisplayOneHz(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!tryParseDisplayBool(args[1], out bool normOneHz)) return;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription) || m_spectrumProcessor == null) return;
                if (!m_spectrumProcessor.SetReceiverNormOneHzPan(receiver, normOneHz)) return;
                subscription.NormOneHz = normOneHz;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayOneHz(receiver, normOneHz);
        }
        private void handleDisplayDbmRange(string[] args)
        {
            if (args.Length != 3) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float minDbm)) return;
            if (!float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float maxDbm)) return;
            minDbm = clampDisplayDbm(minDbm);
            maxDbm = clampDisplayDbm(maxDbm);
            if (maxDbm <= minDbm) maxDbm = minDbm + 1.0f;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                subscription.MinDbm = minDbm;
                subscription.MaxDbm = maxDbm;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayDbmRange(receiver, minDbm, maxDbm);
        }
        private void handleDisplayDeltaMode(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!tryParseDisplayBool(args[1], out bool enabled)) return;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.DeltaMode = enabled;
                if (!enabled)
                    settings.BlockDeltaMode = false;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayDeltaMode(receiver, enabled);
        }
        private void handleDisplayBlockDeltaMode(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!tryParseDisplayBool(args[1], out bool enabled)) return;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.BlockDeltaMode = enabled;
                if (enabled)
                    settings.DeltaMode = true;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayBlockDeltaMode(receiver, enabled);
        }
        private void handleDisplayAccuracyMode(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int mode)) return;
            mode = clsDisplayCompression.ClampAccuracyMode(mode);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.AccuracyMode = mode;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayAccuracyMode(receiver, mode);
        }
        private void handleDisplayAdaptiveBlocks(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!tryParseDisplayBool(args[1], out bool enabled)) return;

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.AdaptiveBlocks = enabled;
                subscription.LastDataIndex = 0;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayAdaptiveBlocks(receiver, enabled);
        }
        private void handleDisplayKeyFrameInterval(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int intervalFrames)) return;
            intervalFrames = clsDisplayCompression.ClampKeyFrameIntervalFrames(intervalFrames);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.KeyFrameIntervalFrames = intervalFrames;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayKeyFrameInterval(receiver, intervalFrames);
        }

        private void handleDisplayQuantBits(string[] args)
        {
            if (args.Length != 2) return;
            if (!int.TryParse(args[0], out int receiver)) return;
            if (!int.TryParse(args[1], out int quantizationBits)) return;
            quantizationBits = clsDisplayCompression.ClampQuantizationBits(quantizationBits);

            lock (m_objStreamLock)
            {
                if (!tryGetDisplaySubscription(receiver, out TCIDisplaySubscription subscription)) return;
                clsDisplayCompression.Settings settings = ensureDisplayCompressionSettings(subscription);
                settings.QuantizationBits = quantizationBits;
                resetDisplayCompressionState(subscription);
            }

            sendDisplayQuantBits(receiver, quantizationBits);
        }
        private void serviceDisplayStreams()
        {
            if (!m_bWebSocket || m_disconnected || m_stopClient)
                return;

            List<byte[]> payloads = null;
            List<TCIDisplayPayloadWork> workItems = null;

            lock (m_objStreamLock)
            {
                if (m_spectrumProcessor == null || m_displaySubscriptions.Count == 0)
                    return;

                foreach (TCIDisplaySubscription subscription in m_displaySubscriptions.Values)
                {
                    if (subscription == null)
                        continue;

                    if (subscription.PixelBuffer == null || subscription.PixelBuffer.Length < subscription.Pixels)
                        subscription.PixelBuffer = new float[subscription.Pixels];

                    if (!m_spectrumProcessor.TryCopyReceiverPixels(subscription.Receiver, subscription.PixelBuffer, out int pixelCount, out int dataIndex))
                        continue;

                    if (dataIndex == 0 || dataIndex == subscription.LastDataIndex || pixelCount <= 0)
                        continue;

                    if (subscription.DisplayCompressionState == null)
                        subscription.DisplayCompressionState = new clsDisplayCompression.State();

                    int hzLeft = 0;
                    if (!m_spectrumProcessor.TryGetReceiverHzLeft(subscription.Receiver, out hzLeft))
                        continue;

                    int hzSpan = 0;
                    if (!m_spectrumProcessor.TryGetReceiverHzSpan(subscription.Receiver, out hzSpan))
                        continue;

                    if (subscription.LastHzSpan != 0 && (subscription.LastHzSpan != hzSpan || subscription.LastHzLeft != hzLeft))
                        resetDisplayCompressionState(subscription);

                    if (workItems == null)
                        workItems = new List<TCIDisplayPayloadWork>();

                    float[] pixels = new float[pixelCount];
                    Array.Copy(subscription.PixelBuffer, pixels, pixelCount);
                    workItems.Add(new TCIDisplayPayloadWork()
                    {
                        Subscription = subscription,
                        Receiver = subscription.Receiver,
                        Pixels = pixels,
                        PixelCount = pixelCount,
                        MinDbm = subscription.MinDbm,
                        MaxDbm = subscription.MaxDbm,
                        DisplaySettings = copyDisplayCompressionSettings(ensureDisplayCompressionSettings(subscription)),
                        DisplayState = subscription.DisplayCompressionState,
                        HzLeft = hzLeft,
                        HzSpan = hzSpan,
                        DataIndex = dataIndex
                    });
                }
            }

            if (workItems == null)
                return;

            foreach (TCIDisplayPayloadWork work in workItems)
            {
                clsDisplayCompression.Result displayResult;
                lock (m_objDisplayCompressionLock)
                {
                    displayResult = m_displayCompression.Encode(work.Pixels, work.PixelCount, work.MinDbm, work.MaxDbm, work.DisplaySettings, work.DisplayState);
                }
                if (displayResult == null)
                    continue;

                byte[] payload = buildCompactDisplayStreamPayload(work.Receiver, work.HzLeft, work.HzSpan, displayResult);

                lock (m_objStreamLock)
                {
                    if (!m_displaySubscriptions.TryGetValue(work.Receiver, out TCIDisplaySubscription subscription) || subscription != work.Subscription)
                        continue;

                    subscription.LastDataIndex = work.DataIndex;
                    subscription.LastHzLeft = work.HzLeft;
                    subscription.LastHzSpan = work.HzSpan;
                }

                if (payloads == null)
                    payloads = new List<byte[]>();
                payloads.Add(payload);
            }

            if (payloads == null)
                return;

            for (int i = 0; i < payloads.Count; i++)
                sendBinaryFrame(payloads[i]);
        }

        private void handleTxStreamAudioBuffering(string[] args)
        {
            if (args.Length != 1) return;
            lock (m_objStreamLock)
            {
                if (int.TryParse(args[0], out int buffering))
                {
                    if (buffering >= 50 && buffering <= 500)
                        m_txStreamAudioBufferingMs = buffering;
                }

                m_seenModernTxAudioNegotiation = true;
            }
            sendTxStreamAudioBuffering(m_txStreamAudioBufferingMs);
        }

        private void PingFrameTimer(object o)
        {
            sendPingFrame("Thetis");
        }

        private void VFOcallback(Object o)
        {
            TCPIPtciSocketListener.VFOData vfod = (TCPIPtciSocketListener.VFOData)o;
            vfoFrequencyChange(vfod);
        }
        private void Centrecallback(Object o)
        {
            TCPIPtciSocketListener.VFOData vfod = (TCPIPtciSocketListener.VFOData)o;
            centreFrequencyChange(vfod);
        }
        public void VFOChange(VFOData vfod)
        {
            if (m_tmVFOtimer != null)
            {
                m_tmVFOtimer.Change(Timeout.Infinite, Timeout.Infinite);
                m_tmVFOtimer = null;
            }

            bool bOK = !m_swVFO.IsRunning || (m_swVFO.IsRunning && m_swVFO.ElapsedMilliseconds > m_nRateLimit);

            if (bOK)
            {
                vfoFrequencyChange(vfod);
                if (m_nRateLimit > 0) m_swVFO.Restart();
            }
            else
            {
                m_tmVFOtimer = new System.Threading.Timer(VFOcallback, vfod, m_nRateLimit, Timeout.Infinite);
            }
        }
        public void CentreChange(VFOData vfod)
        {
            if (m_tmCentretimer != null)
            {
                m_tmCentretimer.Change(Timeout.Infinite, Timeout.Infinite);
                m_tmCentretimer = null;
            }

            bool bOK = !m_swCentre.IsRunning || (m_swCentre.IsRunning && m_swCentre.ElapsedMilliseconds > m_nRateLimit);

            if (bOK)
            {
                centreFrequencyChange(vfod);
                if (m_nRateLimit > 0) m_swCentre.Restart();
            }
            else
            {
                m_tmCentretimer = new System.Threading.Timer(Centrecallback, vfod, m_nRateLimit, Timeout.Infinite);
            }
        }
        public void TXFrequencyChange(VFOData vfod)
        {
            if (m_tmTXFrequency != null)
            {
                m_tmTXFrequency.Change(Timeout.Infinite, Timeout.Infinite);
                m_tmTXFrequency = null;
            }

            bool bOK = !m_swTXFrequency.IsRunning || (m_swTXFrequency.IsRunning && m_swTXFrequency.ElapsedMilliseconds > m_nRateLimit);

            if (bOK)
            {
                txFrequencyChange(vfod);
                if (m_nRateLimit > 0) m_swTXFrequency.Restart();
            }
            else
            {
                m_tmTXFrequency = new System.Threading.Timer(Centrecallback, vfod, m_nRateLimit, Timeout.Infinite);
            }
        }
    }

    public class TCPIPtciServer
    {
        //
        public delegate void ClientConnected();
        public delegate void ClientDisconnected();
        public delegate void ClientError(SocketException se);
        public delegate void ServerError(SocketException se);
        public ClientConnected ClientConnectedHandlers;
        public ClientDisconnected ClientDisconnectedHandlers;
        public ClientError ClientErrorHandlers;
        public ServerError ServerErrorHandlers;
        public event Action<int> DisplayStreamsActiveChanged;
        public event Action<int> AudioStreamsActiveChanged;
        //

        private Console _console;

        private sealed class TCIWssSupport
        {
            private readonly TCPIPtciServer m_owner;
            private readonly TcpListener m_listener;
            private readonly X509Certificate2 m_certificate;
            private readonly bool m_authenticationRequired;
            private const int HandshakeTimeoutMs = 10000;
            private Thread m_thread = null;
            private bool m_stop = false;
            private readonly object m_handshakeLock = new object();
            private TcpClient m_handshakeClient = null;
            private SslStream m_handshakeStream = null;
            private string m_lastError = "";

            public TCIWssSupport(TCPIPtciServer owner, IPEndPoint ipNport, X509Certificate2 certificate, bool authenticationRequired)
            {
                m_owner = owner;
                m_listener = new TcpListener(ipNport);
                m_certificate = certificate;
                m_authenticationRequired = authenticationRequired;
            }

            public bool Start()
            {
                try
                {
                    m_stop = false;
                    m_listener.Start();
                    m_thread = new Thread(new ThreadStart(threadStart));
                    m_thread.Priority = ThreadPriority.BelowNormal;
                    m_thread.Name = "TCI secure server Thread";
                    m_thread.Start();
                    return true;
                }
                catch (Exception ex)
                {
                    m_lastError = ex.Message;
                    Stop();
                    return false;
                }
            }

            public string LastError
            {
                get { return m_lastError; }
            }

            public void Stop()
            {
                m_stop = true;

                try
                {
                    m_listener.Stop();
                }
                catch
                {
                }

                closeActiveHandshakeTransport();

                if (m_thread != null)
                {
                    m_thread.Join(150);
                    if (m_thread.IsAlive)
                        m_thread.Abort();
                    m_thread = null;
                }

                try
                {
                    m_certificate.Dispose();
                }
                catch
                {
                }
            }

            private void setHandshakeTransport(TcpClient client, SslStream stream)
            {
                lock (m_handshakeLock)
                {
                    m_handshakeClient = client;
                    m_handshakeStream = stream;
                }
            }

            private void clearHandshakeTransport(TcpClient client, SslStream stream)
            {
                lock (m_handshakeLock)
                {
                    if (object.ReferenceEquals(m_handshakeClient, client))
                        m_handshakeClient = null;

                    if (object.ReferenceEquals(m_handshakeStream, stream))
                        m_handshakeStream = null;
                }
            }

            private void closeActiveHandshakeTransport()
            {
                TcpClient client;
                SslStream stream;

                lock (m_handshakeLock)
                {
                    client = m_handshakeClient;
                    stream = m_handshakeStream;
                    m_handshakeClient = null;
                    m_handshakeStream = null;
                }

                closeTransport(client, stream);
            }

            private static void closeTransport(TcpClient client, SslStream stream)
            {
                if (stream != null)
                {
                    try
                    {
                        stream.Close();
                    }
                    catch
                    {
                    }
                }

                if (client != null)
                {
                    try
                    {
                        client.Close();
                    }
                    catch
                    {
                    }
                }
            }

            private bool authenticateServerWithTimeout(TcpClient client, SslStream stream)
            {
                try
                {
                    Task task = stream.AuthenticateAsServerAsync(m_certificate, false, SslProtocols.None, false);

                    if (task.Wait(HandshakeTimeoutMs))
                        return true;

                    closeTransport(client, stream);

                    try
                    {
                        task.Wait(100);
                    }
                    catch
                    {
                    }
                }
                catch
                {
                }

                return false;
            }

            ////
            //private void threadStart()
            //{
            //    while (!m_stop && !m_owner.m_stopServer)
            //    {
            //        TcpClient client = null;
            //        SslStream stream = null;

            //        try
            //        {
            //            client = m_listener.AcceptTcpClient();
            //            client.NoDelay = true;

            //            debugPrintClientDetails(client, stream, "accepted");

            //            stream = new SslStream(client.GetStream(), false);
            //            stream.AuthenticateAsServer(m_certificate, false, SslProtocols.None, false);

            //            debugPrintClientDetails(client, stream, "authenticated");

            //            if (m_owner.addAcceptedClient(client, stream))
            //            {
            //                debugPrintClientDetails(client, stream, "added");

            //                client = null;
            //                stream = null;
            //            }
            //        }
            //        catch
            //        {
            //        }
            //        finally
            //        {
            //            if (stream != null)
            //            {
            //                try
            //                {
            //                    stream.Close();
            //                }
            //                catch
            //                {
            //                }
            //            }

            //            if (client != null)
            //            {
            //                try
            //                {
            //                    client.Close();
            //                }
            //                catch
            //                {
            //                }
            //            }
            //        }
            //    }
            //}

            //private void debugPrintClientDetails(TcpClient client, SslStream stream, string stage)
            //{
            //    try
            //    {
            //        System.Diagnostics.Debug.WriteLine("----- Client " + stage + " -----");

            //        if (client != null)
            //        {
            //            System.Net.Sockets.Socket socket = client.Client;

            //            System.Diagnostics.Debug.WriteLine("Connected: " + client.Connected);
            //            System.Diagnostics.Debug.WriteLine("NoDelay: " + client.NoDelay);

            //            if (socket != null)
            //            {
            //                System.Net.IPEndPoint remote_ep = socket.RemoteEndPoint as System.Net.IPEndPoint;
            //                System.Net.IPEndPoint local_ep = socket.LocalEndPoint as System.Net.IPEndPoint;

            //                if (remote_ep != null)
            //                {
            //                    System.Diagnostics.Debug.WriteLine("Remote IP: " + remote_ep.Address);
            //                    System.Diagnostics.Debug.WriteLine("Remote Port: " + remote_ep.Port);
            //                }
            //                else
            //                {
            //                    System.Diagnostics.Debug.WriteLine("Remote: unknown");
            //                }

            //                if (local_ep != null)
            //                {
            //                    System.Diagnostics.Debug.WriteLine("Local IP: " + local_ep.Address);
            //                    System.Diagnostics.Debug.WriteLine("Local Port: " + local_ep.Port);
            //                }
            //                else
            //                {
            //                    System.Diagnostics.Debug.WriteLine("Local: unknown");
            //                }

            //                System.Diagnostics.Debug.WriteLine("AddressFamily: " + socket.AddressFamily);
            //                System.Diagnostics.Debug.WriteLine("SocketType: " + socket.SocketType);
            //                System.Diagnostics.Debug.WriteLine("ProtocolType: " + socket.ProtocolType);
            //                System.Diagnostics.Debug.WriteLine("Available: " + socket.Available);
            //            }
            //        }
            //        else
            //        {
            //            System.Diagnostics.Debug.WriteLine("Client: null");
            //        }

            //        if (stream != null)
            //        {
            //            System.Diagnostics.Debug.WriteLine("SSL IsAuthenticated: " + stream.IsAuthenticated);
            //            System.Diagnostics.Debug.WriteLine("SSL IsEncrypted: " + stream.IsEncrypted);
            //            System.Diagnostics.Debug.WriteLine("SSL IsSigned: " + stream.IsSigned);
            //            System.Diagnostics.Debug.WriteLine("SSL IsMutuallyAuthenticated: " + stream.IsMutuallyAuthenticated);

            //            if (stream.IsAuthenticated)
            //            {
            //                System.Diagnostics.Debug.WriteLine("SSL Protocol: " + stream.SslProtocol);
            //                System.Diagnostics.Debug.WriteLine("Cipher: " + stream.CipherAlgorithm + " " + stream.CipherStrength);
            //                System.Diagnostics.Debug.WriteLine("Hash: " + stream.HashAlgorithm + " " + stream.HashStrength);
            //                System.Diagnostics.Debug.WriteLine("Key Exchange: " + stream.KeyExchangeAlgorithm + " " + stream.KeyExchangeStrength);

            //                string cf_connecting_ip = readHeaderValue(stream, "CF-Connecting-IP");

            //                if (!string.IsNullOrEmpty(cf_connecting_ip))
            //                {
            //                    System.Diagnostics.Debug.WriteLine("CF-Connecting-IP: " + cf_connecting_ip);
            //                }
            //                else
            //                {
            //                    System.Diagnostics.Debug.WriteLine("CF-Connecting-IP: not found");
            //                }
            //            }
            //        }
            //        else
            //        {
            //            System.Diagnostics.Debug.WriteLine("SSL Stream: null");
            //        }

            //        System.Diagnostics.Debug.WriteLine("---------------------------");
            //    }
            //    catch
            //    {
            //    }
            //}

            //private string readHeaderValue(SslStream stream, string header_name)
            //{
            //    try
            //    {
            //        byte[] buffer = new byte[1];
            //        System.Text.StringBuilder headers = new System.Text.StringBuilder();
            //        string header_end = "\r\n\r\n";

            //        while (headers.Length < 32768)
            //        {
            //            int read = stream.Read(buffer, 0, 1);

            //            if (read <= 0)
            //            {
            //                break;
            //            }

            //            headers.Append((char)buffer[0]);

            //            if (headers.Length >= header_end.Length && headers.ToString().EndsWith(header_end))
            //            {
            //                break;
            //            }
            //        }

            //        string[] lines = headers.ToString().Split(new string[] { "\r\n" }, System.StringSplitOptions.None);

            //        for (int i = 0; i < lines.Length; i++)
            //        {
            //            string line = lines[i];

            //            if (line.StartsWith(header_name + ":", System.StringComparison.OrdinalIgnoreCase))
            //            {
            //                return line.Substring(header_name.Length + 1).Trim();
            //            }
            //        }
            //    }
            //    catch
            //    {
            //    }

            //    return null;
            //}
            ////


            private void threadStart()
            {
                while (!m_stop && !m_owner.m_stopServer)
                {
                    TcpClient client = null;
                    SslStream stream = null;

                    try
                    {
                        client = m_listener.AcceptTcpClient();
                        client.NoDelay = true;

                        stream = new SslStream(client.GetStream(), false);
                        setHandshakeTransport(client, stream);

                        if (!authenticateServerWithTimeout(client, stream))
                            continue;

                        clearHandshakeTransport(client, stream);

                        if (m_owner.addAcceptedClient(client, stream, true, m_authenticationRequired))
                        {
                            client = null;
                            stream = null;
                        }
                    }
                    catch
                    {
                    }
                    finally
                    {
                        clearHandshakeTransport(client, stream);

                        if (stream != null)
                        {
                            try
                            {
                                stream.Close();
                            }
                            catch
                            {
                            }
                        }

                        if (client != null)
                        {
                            try
                            {
                                client.Close();
                            }
                            catch
                            {
                            }
                        }
                    }
                }
            }
        }

        public static IPAddress DEFAULT_SERVER = IPAddress.Parse("127.0.0.1");
        public static int DEFAULT_PORT = 31001;
        public static IPEndPoint DEFAULT_IP_END_POINT =
            new IPEndPoint(DEFAULT_SERVER, DEFAULT_PORT);

        private TcpListener m_server = null;
        private TcpListener m_authWsServer = null;
        private TCIWssSupport m_wssSupport = null;
        private IPEndPoint m_ipNport = null;
        private string m_certificatePath = null;
        private string m_certificatePassword = null;
        private bool m_bEnableAuthenticatedWS = false;
        private bool m_bEnableAuthenticatedWSS = false;
        private List<string> m_startupWarnings = new List<string>();
        private bool m_stopServer = false;
        private bool m_stopPurging = false;
        private Thread m_serverThread = null;
        private Thread m_authWsServerThread = null;
        private Thread m_purgingThread = null;
        private List<TCPIPtciSocketListener> m_socketListenersList = null;
        private TCPIPtciSocketListener m_activeTxAudioListener = null;
        private object m_objLocker = new object();
        private bool m_bSleepingInPurge = false;
        private bool m_bDelegatesAdded = false;
        private int m_nRateLimit = 0;
        private bool m_bEmulateSunSDR2Pro = false;
        private bool m_bEmulateExpertSDR3Protocol = true;
        private bool m_bDistantDDSMovesVFO = true;
        private bool m_bIQSwap = true;
        private bool m_bAlwaysStreamIQ = false;
        private bool m_bAuthenticationSystemWS = false;
        private bool m_bAuthenticationSystemWSS = false;
        private TCITxStereoInputMode m_txStereoInputMode = TCITxStereoInputMode.Both;
        private TCICWController m_cwController = null;
        private int m_cwInternalMacroSpeedUpdates = 0;

        private frmLog _log;

        private Console console
        {
            get
            {
                if (_console == null) return null;

                if (_console.InvokeRequired)
                {
                    return (Console)_console.Invoke(new Func<Console>(() => _console));
                }
                else
                    return _console;
            }
        }
        public TCPIPtciServer()
        {
            Init(DEFAULT_IP_END_POINT, null, null);
        }
        public TCPIPtciServer(string certificatePath)
        {
            Init(DEFAULT_IP_END_POINT, certificatePath, null);
        }
        public TCPIPtciServer(string certificatePath, string certificatePassword)
        {
            Init(DEFAULT_IP_END_POINT, certificatePath, certificatePassword);
        }
        public TCPIPtciServer(IPAddress serverIP)
        {
            Init(new IPEndPoint(serverIP, DEFAULT_PORT), null, null);
        }
        public TCPIPtciServer(IPAddress serverIP, string certificatePath, string certificatePassword = null)
        {
            Init(new IPEndPoint(serverIP, DEFAULT_PORT), certificatePath, certificatePassword);
        }

        public TCPIPtciServer(int port)
        {
            Init(new IPEndPoint(DEFAULT_SERVER, port), null, null);
        }
        public TCPIPtciServer(int port, string certificatePath, string certificatePassword = null)
        {
            Init(new IPEndPoint(DEFAULT_SERVER, port), certificatePath, certificatePassword);
        }

        public TCPIPtciServer(IPAddress serverIP, int port)
        {
            Init(new IPEndPoint(serverIP, port), null, null);
        }
        public TCPIPtciServer(IPAddress serverIP, int port, string certificatePath, string certificatePassword = null)
        {
            Init(new IPEndPoint(serverIP, port), certificatePath, certificatePassword);
        }

        public TCPIPtciServer(IPEndPoint ipNport)
        {
            Init(ipNport, null, null);
        }
        public TCPIPtciServer(IPEndPoint ipNport, string certificatePath, string certificatePassword = null)
        {
            Init(ipNport, certificatePath, certificatePassword);
        }
        ~TCPIPtciServer()
        {
            StopServer();
            if (_log != null)
            {
                _log.Close();
                _log = null;
            }
        }

        private void Init(IPEndPoint ipNport, string certificatePath, string certificatePassword)
        {
            try
            {
                if (_log != null)
                {
                    _log = null;
                }
                _log = new frmLog();
                m_ipNport = ipNport;
                m_certificatePath = certificatePath;
                m_certificatePassword = certificatePassword;
                m_server = new TcpListener(ipNport);
                m_authWsServer = null;
                m_wssSupport = null;
            }
            catch
            {
                m_server = null;
                m_authWsServer = null;
                m_wssSupport = null;
            }
        }

        private void addStartupWarning(string warning)
        {
            if (string.IsNullOrEmpty(warning)) return;

            if (m_startupWarnings == null)
                m_startupWarnings = new List<string>();

            m_startupWarnings.Add(warning);
        }

        private TCIWssSupport createWssSupport(IPEndPoint ipNport, string certificatePath, string certificatePassword)
        {
            if (string.IsNullOrEmpty(certificatePath))
            {
                addStartupWarning("Authenticated WSS was enabled, but the certificate path was not configured.");
                return null;
            }

            if (!File.Exists(certificatePath))
            {
                addStartupWarning("Authenticated WSS was enabled, but the certificate file was not found.");
                return null;
            }

            if (ipNport.Port > IPEndPoint.MaxPort - 2)
            {
                addStartupWarning("Authenticated WSS was enabled, but port " + (ipNport.Port + 2).ToString() + " is not valid.");
                return null;
            }

            try
            {
                X509Certificate2 certificate;
                if (certificatePassword == null)
                    certificate = new X509Certificate2(certificatePath);
                else
                    certificate = new X509Certificate2(certificatePath, certificatePassword);

                if (!certificate.HasPrivateKey)
                {
                    certificate.Dispose();
                    addStartupWarning("Authenticated WSS was enabled, but the certificate does not contain a private key.");
                    return null;
                }

                return new TCIWssSupport(this, new IPEndPoint(ipNport.Address, ipNport.Port + 2), certificate, true);
            }
            catch (Exception ex)
            {
                m_sLastError = ex.Message;
                addStartupWarning("Authenticated WSS was enabled, but the certificate could not be loaded. [ " + ex.Message + " ]");
                return null;
            }
        }

        public frmLog LogForm
        {
            get { return _log; }
        }
        private bool m_bCopyRX2VFObToVFOa = false;
        public bool CopyRX2VFObToVFOa
        {
            get { return m_bCopyRX2VFObToVFOa; }
            set { m_bCopyRX2VFObToVFOa = value; }
        }
        private bool _replace_if_copy_RX2VFObToVFOa = false;
        public bool ReplaceRX2VFObIfCopyBtoA
        {
            get { return _replace_if_copy_RX2VFObToVFOa; }
            set { _replace_if_copy_RX2VFObToVFOa = value; }
        }
        private bool m_bCWLUbecomesCW = false;
        public bool CWLUbecomesCW
        {
            get { return m_bCWLUbecomesCW; }
            set { m_bCWLUbecomesCW = value; }
        }
        private bool m_bCWbecomesCWUabove10mhz = false;
        public bool CWbecomesCWUabove10mhz
        {
            get { return m_bCWbecomesCWUabove10mhz; }
            set { m_bCWbecomesCWUabove10mhz = value; }
        }
        private TCICWSpotForce _spot_force = TCICWSpotForce.DEFAULT;
        public TCICWSpotForce CWSpotForce
        {
            get { return _spot_force; }
            set { _spot_force = value; }
        }
        private bool m_bUseRX1VFOaForRX2VFOa = false;
        public bool UseRX1VFOaForRX2VFOa
        {
            get { return m_bUseRX1VFOaForRX2VFOa; }
            set { m_bUseRX1VFOaForRX2VFOa = value; }
        }
        private bool m_bSendInitialStateOnConnect = true;
        public bool SendInitialFrequencyStateOnConnect
        {
            get { return m_bSendInitialStateOnConnect; }
            set { m_bSendInitialStateOnConnect = value; }
        }
        public bool EmulateSunSDR2Pro
        {
            get { return m_bEmulateSunSDR2Pro; }
            set { m_bEmulateSunSDR2Pro = value; }
        }
        public bool EmulateExpertSDR3Protocol
        {
            get { return m_bEmulateExpertSDR3Protocol; }
            set { m_bEmulateExpertSDR3Protocol = value; }
        }
        public bool DistantDDSMovesVFO
        {
            get { return m_bDistantDDSMovesVFO; }
            set { m_bDistantDDSMovesVFO = value; }
        }
        public bool IQSwap
        {
            get { return m_bIQSwap; }
            set { m_bIQSwap = value; }
        }
        public bool AlwaysStreamIQ
        {
            get { return m_bAlwaysStreamIQ; }
            set
            {
                m_bAlwaysStreamIQ = value;
                RefreshStreamRunState();
            }
        }
        public bool AuthenticationSystemWS
        {
            get { return m_bAuthenticationSystemWS; }
            set { m_bAuthenticationSystemWS = value; }
        }
        public bool AuthenticationSystemWSS
        {
            get { return m_bAuthenticationSystemWSS; }
            set { m_bAuthenticationSystemWSS = value; }
        }
        public bool EnableAuthenticatedWS
        {
            get { return m_bEnableAuthenticatedWS; }
            set { m_bEnableAuthenticatedWS = value; }
        }
        public bool EnableAuthenticatedWSS
        {
            get { return m_bEnableAuthenticatedWSS; }
            set { m_bEnableAuthenticatedWSS = value; }
        }
        public string StartupWarnings
        {
            get
            {
                if (m_startupWarnings == null || m_startupWarnings.Count == 0) return "";
                return string.Join(Environment.NewLine, m_startupWarnings.ToArray());
            }
        }
        public string TCIPermissionsJson
        {
            get { return TCIpermissions.SaveToJson(); }
            set { TCIpermissions.LoadFromJson(value); }
        }
        internal bool IsAuthenticationRequired(bool secureConnection)
        {
            return secureConnection ? m_bAuthenticationSystemWSS : m_bAuthenticationSystemWS;
        }

        public TCITxStereoInputMode TXStereoInputMode
        {
            get { return m_txStereoInputMode; }
            set { m_txStereoInputMode = value; }
        }

        private string getSetupString(object setupForm, string propertyName, string defaultValue)
        {
            try
            {
                if (setupForm == null) return defaultValue;
                System.Reflection.PropertyInfo property = setupForm.GetType().GetProperty(propertyName);
                if (property == null || property.PropertyType != typeof(string)) return defaultValue;
                object value = property.GetValue(setupForm, null);
                if (value is string) return (string)value;
            }
            catch
            {
            }

            return defaultValue;
        }

        public void StartServer(Console c, int rateLimit = 0)
        {
            if (m_server != null)
            {
                m_nRateLimit = rateLimit;
                m_stopServer = false;
                m_stopPurging = false;
                m_startupWarnings = new List<string>();

                if (c != null && !c.IsSetupFormNull)
                {
                    m_bSendInitialStateOnConnect = c.SetupForm.TCIsendInitialStateOnConnect; ;

                    m_bCopyRX2VFObToVFOa = c.SetupForm.TCIcopyRX2VFObToVFOa;
                    _replace_if_copy_RX2VFObToVFOa = c.SetupForm.TCIreplaceRX2VFObToVFOa;
                    m_bUseRX1VFOaForRX2VFOa = c.SetupForm.TCIuseRX1vfoaForRX2vfoa;

                    m_bCWLUbecomesCW = c.SetupForm.TCICWLUbecomesCW;
                    m_bCWbecomesCWUabove10mhz = c.SetupForm.TCICWbecomesCWUabove10mhz; //[2.10.3.9]MW0LGE fixes issue #559

                    m_bEmulateSunSDR2Pro = c.SetupForm.EmulateSunSDR2Pro;
                    m_bEmulateExpertSDR3Protocol = c.SetupForm.EmulateExpertSDR3Protocol;

                    m_bDistantDDSMovesVFO = c.SetupForm.DistantDDSMovesVfo;

                    _spot_force = c.SetupForm.CWSpotForce;

                    m_bIQSwap = c.SetupForm.TCISwapIQ;
                    m_bAlwaysStreamIQ = c.SetupForm.TCIAlwaysStreamIQ;
                    m_txStereoInputMode = c.SetupForm.TCITXInputChannel;
                    m_bAuthenticationSystemWS = false;
                    m_bAuthenticationSystemWSS = m_bEnableAuthenticatedWSS;
                    string permissionsJson = getSetupString(c.SetupForm, "TCIPermissionsJson", null);
                    if (!string.IsNullOrWhiteSpace(permissionsJson))
                        TCIpermissions.LoadFromJson(permissionsJson);
                }
                else
                {
                    m_bSendInitialStateOnConnect = true;

                    m_bCopyRX2VFObToVFOa = false;
                    _replace_if_copy_RX2VFObToVFOa = false;
                    m_bUseRX1VFOaForRX2VFOa = false;

                    m_bCWLUbecomesCW = false;
                    m_bCWbecomesCWUabove10mhz = false;

                    m_bEmulateSunSDR2Pro = false;
                    m_bEmulateExpertSDR3Protocol = false;

                    m_bDistantDDSMovesVFO = true;

                    _spot_force = TCICWSpotForce.DEFAULT;

                    m_bIQSwap = true;
                    m_bAlwaysStreamIQ = false;
                    m_bAuthenticationSystemWS = false;
                    m_bAuthenticationSystemWSS = m_bEnableAuthenticatedWSS;
                    m_txStereoInputMode = TCITxStereoInputMode.Both;
                }

                _console = c;
                if (m_cwController != null)
                {
                    m_cwController.Dispose();
                    m_cwController = null;
                }
                if (_console != null)
                    m_cwController = new TCICWController(this);

                m_socketListenersList = new List<TCPIPtciSocketListener>();
                cmaster.SetRXTCIRun(0);

                if (console != null && !m_bDelegatesAdded)
                {
                    console.VFOAFrequencyChangeHandlers += OnVFOAFrequencyChangeHandler;
                    console.VFOBFrequencyChangeHandlers += OnVFOBFrequencyChangeHandler;
                    console.MoxChangeHandlers += OnMoxChangeHandler;
                    console.MoxPreChangeHandlers += OnMoxPreChangeHandler;
                    console.ModeChangeHandlers += OnModeChangeHandler;
                    console.BandChangeHandlers += OnBandChangeHandler;
                    console.CentreFrequencyHandlers += OnCentreFrequencyChanged;
                    console.VFOTXChangedHandlers += OnVFOTXChanged;
                    console.MultiRxHandlers += OnMultiRxChanged;
                    console.VFOASubFrequencyChangeHandlers += OnVFOASub;
                    console.FilterChangedHandlers += OnFilterChanged;
                    console.FilterEdgesChangedHandlers += OnFilterEdgesChanged;
                    console.TXFiltersChangedHandlers += OnTXFiltersChanged;
                    console.PowerChangeHanders += OnPowerChangeHander;
                    console.SplitChangedHandlers += OnSplitChanged;
                    console.TuneChangedHandlers += OnTuneChanged;
                    console.TwoToneChangedHandlers += OnTwoToneChanged;
                    console.DrivePowerChangedHandlers += OnDrivePowerChanged;
                    console.DuplexChangedHandlers += OnDuplexChanged;
                    console.PSAChangedHandlers += OnPSAChanged;
                    console.HWSampleRateChangedHandlers += OnHWSampleRateChanged;
                    console.ThetisFocusChangedHandlers += OnThetisFocusChanged;
                    console.RX2EnabledChangedHandlers += OnRX2EnabledChanged;
                    console.SpotClickedHandlers += OnSpotClicked;
                    console.MuteChangedHandlers += OnMuteChanged;
                    console.MONChangedHandlers += OnMONChanged;
                    console.MONVolumeChangedHandlers += OnMONVolumeChanged;
                    console.VolumeChangedHandlers += OnVolumeChanged;
                    console.BalanceChangedHandlers += OnBalanceChanged;
                    console.StepAttEnabledChangedHandlers += OnStepAttEnabledChanged;
                    console.AttenuatorDataChangedHandlers += OnAttenuatorDataChanged;
                    console.PreampModeChangedHandlers += OnPreampModeChanged;
                    console.FMDeviationChangedHandlers += OnFMDeviationChanged;
                    console.AGCGainChangedHandlers += OnAGCGainChanged;
                    console.RITChangedHandlers += OnRITChanged;
                    console.XITChangedHandlers += OnXITChanged;
                    console.RITValueChangedHandlers += OnRITValueChanged;
                    console.XITValueChangedHandlers += OnXITValueChanged;
                    console.TXFrequncyChangedHandlers += OnTXFrequencyChanged;
                    console.MeterReadingsChangedHandlers += OnMeterReadingsChanged;
                    console.NRChangedHandlers += OnNrChanged;
                    console.NBChangedHandlers += OnNbChanged;
                    console.SNBChangedHandlers += OnSNBChanged;
                    console.ANFChangedHandlers += OnAnfChanged;
                    console.BINChangedHandlers += OnBinChanged;
                    console.AGCModeChangedHandlers += OnAGCModeChanged;
                    console.AGCAutoModeChangedHandlers += OnAGCAutoModeChanged;
                    console.VFOSyncChangedHandlers += OnVFOSyncChanged;
                    console.VfoALockChangedHandlers += OnVfoALockChanged;
                    console.VfoBLockChangedHandlers += OnVfoBLockChanged;
                    console.SQLStateChangedHandlers += OnSqlStateChanged;
                    console.SQLLevelChangedHandlers += OnSqlLevelChanged;
                    console.APFChangedHandlers += OnApfChanged;
                    console.TNFChangedHandlers += OnTnfChanged;
                    console.DIGLOffsetChangedHandlers += OnDiglOffsetChanged;
                    console.DIGUOffsetChangedHandlers += OnDiguOffsetChanged;

                    console.CWXSpeedChangedHandlers += OnCwMacrosSpeedChanged;
                    console.CWXDelayChangedHandlers += OnCwMacrosDelayChanged;
                    console.CWXRemoteCharacterStartedHandlers += OnCwRemoteCharacterStarted;
                    console.CWKeyerSpeedChangedHandlers += OnCwKeyerSpeedChanged;

                    console.RXGainChangedHandlers += OnRxAfGainChanged;
                    console.CTUNChangedHandlers += OnCTUNChanged;
                    // MW0LGE(ai)
                    console.TXProfileChangedHandlers += onProfileChanged;
                    console.TXProfilesChangedHandlers += onProcessingChanged;
                    console.PAProfileChangedHandlers += onProfileChanged;
                    console.GeneralSettingsChangedHandlers += onProcessingButtonChanged;
                    console.AudioProcessingChangedHandlers += onProcessingChanged;

                    console.MeterCalOffsetChangedHandlers += OnCalibrationChanged;
                    console.DisplayOffsetChangedHandlers += OnCalibrationChanged;
                    console.XvtrGainOffsetChangedHandlers += OnCalibrationChanged;
                    console.Rx6mOffsetChangedHandlers += OnCalibrationChanged;

                    console.MicGainChangedHandlers += OnMicGainChanged;

                    console.CWPitchChangedHandlers += OnCwPitchChanged;

                    m_bDelegatesAdded = true;
                }

                try
                {
                    m_server.Start();

                    m_serverThread = new Thread(new ThreadStart(ServerThreadStart));
                    m_serverThread.Priority = ThreadPriority.BelowNormal;
                    m_serverThread.Name = "TCI server Thread";
                    m_serverThread.Start();

                    startAuthenticatedWsServer();
                    startAuthenticatedWssServer();

                    m_purgingThread = new Thread(new ThreadStart(PurgingThreadStart));
                    m_purgingThread.Priority = ThreadPriority.Lowest;
                    m_purgingThread.Name = "TCI purging Thread";
                    m_purgingThread.Start();
                }
                catch (SocketException se)
                {
                    m_sLastError = se.Message;
                    StopServer();

                    ServerErrorHandlers?.Invoke(se);
                }
                catch
                {
                    StopServer();
                }
            }
        }

        private void startAuthenticatedWsServer()
        {
            if (!m_bEnableAuthenticatedWS) return;

            if (m_ipNport == null)
            {
                addStartupWarning("Authenticated WS was enabled, but the server endpoint was not configured.");
                return;
            }

            if (m_ipNport.Port > IPEndPoint.MaxPort - 1)
            {
                addStartupWarning("Authenticated WS was enabled, but port " + (m_ipNport.Port + 1).ToString() + " is not valid.");
                return;
            }

            try
            {
                m_authWsServer = new TcpListener(new IPEndPoint(m_ipNport.Address, m_ipNport.Port + 1));
                m_authWsServer.Start();
                m_authWsServerThread = new Thread(new ThreadStart(AuthWsServerThreadStart));
                m_authWsServerThread.Priority = ThreadPriority.BelowNormal;
                m_authWsServerThread.Name = "TCI authenticated ws server Thread";
                m_authWsServerThread.Start();
            }
            catch (Exception ex)
            {
                m_sLastError = ex.Message;
                addStartupWarning("Unable to start authenticated WS on port " + (m_ipNport.Port + 1).ToString() + ". [ " + ex.Message + " ]");

                try
                {
                    if (m_authWsServer != null) m_authWsServer.Stop();
                }
                catch
                {
                }

                m_authWsServer = null;
            }
        }

        private void startAuthenticatedWssServer()
        {
            if (!m_bEnableAuthenticatedWSS) return;

            if (m_ipNport == null)
            {
                addStartupWarning("Authenticated WSS was enabled, but the server endpoint was not configured.");
                return;
            }

            m_wssSupport = createWssSupport(m_ipNport, m_certificatePath, m_certificatePassword);
            if (m_wssSupport == null) return;

            if (!m_wssSupport.Start())
            {
                string lastError = m_wssSupport.LastError;
                if (string.IsNullOrEmpty(lastError))
                    addStartupWarning("Unable to start authenticated WSS on port " + (m_ipNport.Port + 2).ToString() + ".");
                else
                    addStartupWarning("Unable to start authenticated WSS on port " + (m_ipNport.Port + 2).ToString() + ". [ " + lastError + " ]");

                m_wssSupport = null;
            }
        }

        private string m_sLastError = "";
        public string LastError
        {
            get
            {
                string s = m_sLastError;
                m_sLastError = "";
                return s;
            }
        }

        public void StopServer()
        {
            if (m_server != null)
            {
                if (m_bDelegatesAdded)
                {
                    console.VFOAFrequencyChangeHandlers -= OnVFOAFrequencyChangeHandler;
                    console.VFOBFrequencyChangeHandlers -= OnVFOBFrequencyChangeHandler;
                    console.MoxChangeHandlers -= OnMoxChangeHandler;
                    console.MoxPreChangeHandlers -= OnMoxPreChangeHandler;
                    console.ModeChangeHandlers -= OnModeChangeHandler;
                    console.BandChangeHandlers -= OnBandChangeHandler;
                    console.CentreFrequencyHandlers -= OnCentreFrequencyChanged;
                    console.VFOTXChangedHandlers -= OnVFOTXChanged;
                    console.MultiRxHandlers -= OnMultiRxChanged;
                    console.VFOASubFrequencyChangeHandlers -= OnVFOASub;
                    console.FilterChangedHandlers -= OnFilterChanged;
                    console.FilterEdgesChangedHandlers -= OnFilterEdgesChanged;
                    console.TXFiltersChangedHandlers -= OnTXFiltersChanged;
                    console.PowerChangeHanders -= OnPowerChangeHander;
                    console.SplitChangedHandlers -= OnSplitChanged;
                    console.TuneChangedHandlers -= OnTuneChanged;
                    console.TwoToneChangedHandlers -= OnTwoToneChanged;
                    console.DrivePowerChangedHandlers -= OnDrivePowerChanged;
                    console.DuplexChangedHandlers -= OnDuplexChanged;
                    console.PSAChangedHandlers -= OnPSAChanged;
                    console.HWSampleRateChangedHandlers -= OnHWSampleRateChanged;
                    console.ThetisFocusChangedHandlers -= OnThetisFocusChanged;
                    console.RX2EnabledChangedHandlers -= OnRX2EnabledChanged;
                    console.SpotClickedHandlers -= OnSpotClicked;
                    console.MuteChangedHandlers -= OnMuteChanged;
                    console.MONChangedHandlers -= OnMONChanged;
                    console.MONVolumeChangedHandlers -= OnMONVolumeChanged;
                    console.VolumeChangedHandlers -= OnVolumeChanged;
                    console.BalanceChangedHandlers -= OnBalanceChanged;
                    console.StepAttEnabledChangedHandlers -= OnStepAttEnabledChanged;
                    console.AttenuatorDataChangedHandlers -= OnAttenuatorDataChanged;
                    console.PreampModeChangedHandlers -= OnPreampModeChanged;
                    console.FMDeviationChangedHandlers -= OnFMDeviationChanged;
                    console.AGCGainChangedHandlers -= OnAGCGainChanged;
                    console.RITChangedHandlers -= OnRITChanged;
                    console.XITChangedHandlers -= OnXITChanged;
                    console.RITValueChangedHandlers -= OnRITValueChanged;
                    console.XITValueChangedHandlers -= OnXITValueChanged;
                    console.TXFrequncyChangedHandlers -= OnTXFrequencyChanged;
                    console.MeterReadingsChangedHandlers -= OnMeterReadingsChanged;
                    console.NRChangedHandlers -= OnNrChanged;
                    console.NBChangedHandlers -= OnNbChanged;
                    console.SNBChangedHandlers -= OnSNBChanged;
                    console.ANFChangedHandlers -= OnAnfChanged;
                    console.BINChangedHandlers -= OnBinChanged;
                    console.AGCModeChangedHandlers -= OnAGCModeChanged;
                    console.AGCAutoModeChangedHandlers -= OnAGCAutoModeChanged;
                    console.VFOSyncChangedHandlers -= OnVFOSyncChanged;
                    console.VfoALockChangedHandlers -= OnVfoALockChanged;
                    console.VfoBLockChangedHandlers -= OnVfoBLockChanged;
                    console.SQLStateChangedHandlers -= OnSqlStateChanged;
                    console.SQLLevelChangedHandlers -= OnSqlLevelChanged;
                    console.APFChangedHandlers -= OnApfChanged;
                    console.TNFChangedHandlers -= OnTnfChanged;
                    console.DIGLOffsetChangedHandlers -= OnDiglOffsetChanged;
                    console.DIGUOffsetChangedHandlers -= OnDiguOffsetChanged;

                    console.CWXSpeedChangedHandlers -= OnCwMacrosSpeedChanged;
                    console.CWXDelayChangedHandlers -= OnCwMacrosDelayChanged;
                    console.CWXRemoteCharacterStartedHandlers -= OnCwRemoteCharacterStarted;
                    console.CWKeyerSpeedChangedHandlers -= OnCwKeyerSpeedChanged;

                    console.RXGainChangedHandlers -= OnRxAfGainChanged;
                    console.CTUNChangedHandlers -= OnCTUNChanged;
                    // MW0LGE(ai)
                    console.TXProfileChangedHandlers -= onProfileChanged;
                    console.TXProfilesChangedHandlers -= onProcessingChanged;
                    console.PAProfileChangedHandlers -= onProfileChanged;
                    console.GeneralSettingsChangedHandlers -= onProcessingButtonChanged;
                    console.AudioProcessingChangedHandlers -= onProcessingChanged;

                    console.MeterCalOffsetChangedHandlers -= OnCalibrationChanged;
                    console.DisplayOffsetChangedHandlers -= OnCalibrationChanged;
                    console.XvtrGainOffsetChangedHandlers -= OnCalibrationChanged;
                    console.Rx6mOffsetChangedHandlers -= OnCalibrationChanged;

                    console.MicGainChangedHandlers -= OnMicGainChanged;

                    console.CWPitchChangedHandlers -= OnCwPitchChanged;

                    m_bDelegatesAdded = false;
                }

                // Stop the TCP/IP Server, so can clean up without more clients connecting
                m_stopServer = true;
                try
                {
                    if (m_wssSupport != null)
                    {
                        m_wssSupport.Stop();
                        m_wssSupport = null;
                    }
                }
                catch
                {

                }
                try
                {
                    if (m_authWsServer != null)
                    {
                        m_authWsServer.Stop();
                        m_authWsServer = null;
                    }
                }
                catch
                {

                }
                try
                {
                    m_server.Stop();
                }
                catch
                {

                }

                if (m_serverThread != null)
                {
                    m_serverThread.Join(150); // dont need to wait long here, as we are blocking anyway
                    if (m_serverThread.IsAlive)
                        m_serverThread.Abort();
                    m_serverThread = null;
                }

                if (m_authWsServerThread != null)
                {
                    m_authWsServerThread.Join(150);
                    if (m_authWsServerThread.IsAlive)
                        m_authWsServerThread.Abort();
                    m_authWsServerThread = null;
                }

                m_stopPurging = true;
                if (m_purgingThread != null)
                {
                    if (!m_bSleepingInPurge)
                        m_purgingThread.Join(500);

                    if (m_purgingThread.IsAlive)
                        m_purgingThread.Abort();
                    m_purgingThread = null;
                }


                // Stop All clients.
                StopAllSocketListers();
                cmaster.SetRXTCIRun(0);

                if (m_cwController != null)
                {
                    m_cwController.Dispose();
                    m_cwController = null;
                }

                m_server = null;
            }
        }

        internal int GetCwMacrosSpeed()
        {
            return m_cwController != null ? m_cwController.GetMacroSpeed() : 30;
        }

        internal void SetCwMacrosSpeed(int wpm)
        {
            m_cwController?.SetMacroSpeed(wpm);
        }

        internal int GetCwMacrosDelay()
        {
            return m_cwController != null ? m_cwController.GetMacroDelayMs() : 0;
        }

        internal void SetCwMacrosDelay(int delayMs)
        {
            m_cwController?.SetMacroDelayMs(delayMs);
        }

        internal int GetCwKeyerSpeed()
        {
            return m_cwController != null ? m_cwController.GetKeyerSpeed() : 30;
        }

        internal void SetCwKeyerSpeed(int wpm)
        {
            m_cwController?.SetKeyerSpeed(wpm);
        }

        internal void IncreaseCwMacrosSpeed(int amount)
        {
            m_cwController?.IncreaseMacroSpeed(amount);
        }

        internal void DecreaseCwMacrosSpeed(int amount)
        {
            m_cwController?.DecreaseMacroSpeed(amount);
        }

        internal void SetCwTerminalEnabled(TCPIPtciSocketListener socketListener, int rx, bool enabled)
        {
            m_cwController?.SetTerminalEnabled(socketListener, rx, enabled);
        }

        internal int CwStopVersion => m_cwController?.StopVersion ?? 0; // MW0LGE(ai)
        internal void SendCwMacro(TCPIPtciSocketListener socketListener, int rx, string text, int stop_version)
        {
            m_cwController?.SendMacro(socketListener, rx, text, stop_version);
        }

        internal void SendCwMessage(TCPIPtciSocketListener socketListener, int rx, string prefix, string callsign, string suffix, int stop_version)
        {
            m_cwController?.SendMessage(socketListener, rx, prefix, callsign, suffix, stop_version);
        }

        internal void UpdateCwMessageCallsign(TCPIPtciSocketListener socketListener, string callsign, int stop_version)
        {
            m_cwController?.UpdatePendingCallsign(socketListener, callsign, stop_version);
        }

        internal void StopCwMacros(TCPIPtciSocketListener socketListener)
        {
            m_cwController?.Stop(socketListener);
        }

        internal bool CancelCwMessages(CWX cwx) // MW0LGE(ai)
        {
            TCICWController controller = m_cwController;
            if (controller == null) return false;
            controller.CancelMessages(cwx);
            return true;
        }
        internal void HandleCwKeyer(TCPIPtciSocketListener socketListener, int rx, bool pressed, int durationMs, int stop_version)
        {
            m_cwController?.HandleKeyer(socketListener, rx, pressed, durationMs, stop_version);
        }

        internal void NotifyCwTciPttReleased(TCPIPtciSocketListener socketListener)
        {
            m_cwController?.HandleTciPttReleased(socketListener);
        }

        internal void OnSocketListenerDisconnected(TCPIPtciSocketListener socketListener)
        {
            m_cwController?.DisconnectClient(socketListener);
        }

        internal void OnCwMacrosEmpty(int rx)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwMacrosEmpty(rx);
                }
            }
        }

        internal void OnCwCallsignSent(string callsign)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwCallsignSent(callsign);
                }
            }
        }

        private void OnCwMacrosSpeedChanged(int oldSpeed, int newSpeed)
        {
            if (Interlocked.CompareExchange(ref m_cwInternalMacroSpeedUpdates, 0, 0) > 0)
                return;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwMacrosSpeedChanged(newSpeed);
                }
            }
        }

        private void OnCwMacrosDelayChanged(int oldDelay, int newDelay)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwMacrosDelayChanged(newDelay);
                }
            }
        }

        private void OnCwRemoteCharacterStarted(int remainingRemoteCharacters, int pendingElements)
        {
            m_cwController?.OnRemoteCharacterStarted(remainingRemoteCharacters, pendingElements);
        }

        private void OnCwKeyerSpeedChanged(int oldSpeed, int newSpeed)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwKeyerSpeedChanged(newSpeed);
                }
            }
        }

        public int ClientsConnected
        {
            get
            {
                int nRet = 0;
                lock (m_objLocker)
                {
                    if (m_server == null || m_socketListenersList == null) return nRet;

                    foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                    {
                        if (!socketListener.IsDisconnected()) nRet++;
                    }
                }
                return nRet;
            }
        }
        public int WsClientsConnected
        {
            get
            {
                int nRet = 0;
                lock (m_objLocker)
                {
                    if (m_server == null || m_socketListenersList == null) return nRet;

                    foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                    {
                        if (socketListener != null && !socketListener.IsDisconnected() && !socketListener.IsSecureConnection) nRet++;
                    }
                }
                return nRet;
            }
        }
        public int WssClientsConnected
        {
            get
            {
                int nRet = 0;
                lock (m_objLocker)
                {
                    if (m_server == null || m_socketListenersList == null) return nRet;

                    foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                    {
                        if (socketListener != null && !socketListener.IsDisconnected() && socketListener.IsSecureConnection) nRet++;
                    }
                }
                return nRet;
            }
        }
        public int DisplayStreamsActive
        {
            get { return getActiveDisplayStreamCount(); }
        }
        public int AudioStreamsActive
        {
            get { return getActiveAudioStreamCount(); }
        }
        // MW0LGE(ai) Advertise only a listener that actually started on this interface.
        internal int WebClientPort(IPAddress local_address, bool secure)
        {
            if (m_stopServer || m_server == null || m_ipNport == null) return 0;
            if (!m_ipNport.Address.Equals(IPAddress.Any) && !m_ipNport.Address.Equals(local_address)) return 0;
            if (secure) return m_wssSupport == null ? 0 : m_ipNport.Port + 2;
            if (m_bEnableAuthenticatedWS) return m_authWsServer == null ? 0 : m_ipNport.Port + 1;
            return IPAddress.IsLoopback(local_address) ? m_ipNport.Port : 0;
        }

        public bool IsServerRunning
        {
            get { return m_server != null; }
        }
        private void StopAllSocketListers()
        {
            List<TCPIPtciSocketListener> stopList;

            lock (m_objLocker)
            {
                if (m_socketListenersList == null) return;

                stopList = new List<TCPIPtciSocketListener>(m_socketListenersList);
                m_socketListenersList.Clear();
                m_socketListenersList = null;
            }

            foreach (TCPIPtciSocketListener socketListener in stopList)
            {
                socketListener.ClientConnectedHandlers -= ClientConnectedHandler;
                socketListener.ClientDisconnectedHandlers -= ClientDisconnectedHandler;
                socketListener.ClientErrorHandlers -= ClientErrorHandler;
                socketListener.StopSocketListener();
            }
        }
        private bool addAcceptedClient(TcpClient client, Stream stream)
        {
            bool secureConnection = stream is SslStream;
            return addAcceptedClient(client, stream, secureConnection, IsAuthenticationRequired(secureConnection));
        }
        private bool addAcceptedClient(TcpClient client, Stream stream, bool secureConnection)
        {
            return addAcceptedClient(client, stream, secureConnection, IsAuthenticationRequired(secureConnection));
        }
        private bool addAcceptedClient(TcpClient client, Stream stream, bool secureConnection, bool authenticationRequired)
        {
            TCPIPtciSocketListener socketListener = null;
            bool bAdded = false;

            try
            {
                socketListener = new TCPIPtciSocketListener(client, console, this, m_nRateLimit, stream, secureConnection, authenticationRequired);

                lock (m_objLocker)
                {
                    if (m_socketListenersList == null)
                    {
                        socketListener.StopSocketListener();
                        return false;
                    }

                    m_socketListenersList.Add(socketListener);
                    bAdded = true;
                }

                socketListener.ClientConnectedHandlers += ClientConnectedHandler;
                socketListener.ClientDisconnectedHandlers += ClientDisconnectedHandler;
                socketListener.ClientErrorHandlers += ClientErrorHandler;

                socketListener.StartSocketListener();
                return true;
            }
            catch
            {
                if (socketListener != null)
                {
                    socketListener.ClientConnectedHandlers -= ClientConnectedHandler;
                    socketListener.ClientDisconnectedHandlers -= ClientDisconnectedHandler;
                    socketListener.ClientErrorHandlers -= ClientErrorHandler;

                    if (bAdded)
                    {
                        lock (m_objLocker)
                        {
                            if (m_socketListenersList != null)
                                m_socketListenersList.Remove(socketListener);
                        }
                    }

                    socketListener.StopSocketListener();
                }

                return false;
            }
        }
        private void ServerThreadStart()
        {
            //Socket clientSocket = null;
            TcpClient client = null;

            while (!m_stopServer)
            {
                try
                {
                    //clientSocket = m_server.AcceptSocket();
                    client = m_server.AcceptTcpClient();
                    client.NoDelay = true;

                    if (!addAcceptedClient(client, client.GetStream()))
                        client.Close();

                    client = null;
                }
                catch (SocketException se)
                {
                    m_stopServer = true;
                    m_sLastError = se.Message;
                    ServerErrorHandlers?.Invoke(se);
                }
                catch
                {
                    m_stopServer = true;
                }
            }
        }
        private void AuthWsServerThreadStart()
        {
            TcpClient client = null;

            while (!m_stopServer)
            {
                try
                {
                    client = m_authWsServer.AcceptTcpClient();
                    client.NoDelay = true;

                    if (!addAcceptedClient(client, client.GetStream(), false, true))
                        client.Close();

                    client = null;
                }
                catch (SocketException se)
                {
                    if (!m_stopServer)
                    {
                        m_sLastError = se.Message;
                        ServerErrorHandlers?.Invoke(se);
                    }
                }
                catch
                {
                }
            }
        }
        private void PurgingThreadStart()
        {
            while (!m_stopPurging)
            {
                List<TCPIPtciSocketListener> deleteList = new List<TCPIPtciSocketListener>();

                lock (m_objLocker)
                {
                    if (m_server == null || m_socketListenersList == null) return;

                    foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                    {
                        if (socketListener.IsMarkedForDeletion())
                        {
                            deleteList.Add(socketListener);
                        }
                    }

                    for (int i = 0; i < deleteList.Count; ++i)
                    {
                        m_socketListenersList.Remove(deleteList[i]);
                    }
                }

                foreach (TCPIPtciSocketListener socketListener in deleteList)
                {
                    socketListener.ClientConnectedHandlers -= ClientConnectedHandler;
                    socketListener.ClientDisconnectedHandlers -= ClientDisconnectedHandler;
                    socketListener.ClientErrorHandlers -= ClientErrorHandler;
                    socketListener.StopSocketListener();
                }

                deleteList = null;

                m_bSleepingInPurge = true;
                Thread.Sleep(5000);
                m_bSleepingInPurge = false;
            }
        }
        private void ClientConnectedHandler()
        {
            RefreshStreamRunState();
            ClientConnectedHandlers?.Invoke();
        }
        private void ClientDisconnectedHandler()
        {
            RefreshStreamRunState();
            ClientDisconnectedHandlers?.Invoke();
        }
        private void ClientErrorHandler(SocketException se)
        {
            m_sLastError = se.Message;

            ClientErrorHandlers?.Invoke(se);
        }
        public void OnVFOAFrequencyChangeHandler(Band oldBand, Band newBand, DSPMode oldMode, DSPMode newMode, Filter oldFilter, Filter newFilter, double oldFreq, double newFreq, double oldCentreF, double newCentreF, bool oldCTUN, bool newCTUN, int oldZoomSlider, int newZoomSlider, double offset, int rx)
        {
            bool bVFOaUseRX2;
            if (console != null)
                bVFOaUseRX2 = console.RX2Enabled && UseRX1VFOaForRX2VFOa;
            else
                bVFOaUseRX2 = false;

            TCPIPtciSocketListener.VFOData vfod = new TCPIPtciSocketListener.VFOData()
            {
                cen = false,
                centreMHz = -1,
                rx = bVFOaUseRX2 ? 1 : rx - 1,
                freqMHz = newFreq,
                offsetHz = (int)-offset,
                chan = 0,
                duplicate_tochan = -1,
                replace_if_duplicated = false,
                sendIF = true
            };

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.VFOChange(vfod);
                }
            }
        }
        public void OnVFOBFrequencyChangeHandler(Band oldBand, Band newBand, DSPMode oldMode, DSPMode newMode, Filter oldFilter, Filter newFilter, double oldFreq, double newFreq, double oldCentreF, double newCentreF, bool oldCTUN, bool newCTUN, int oldZoomSlider, int newZoomSlider, double offset, int rx)
        {
            TCPIPtciSocketListener.VFOData vfod = new TCPIPtciSocketListener.VFOData()
            {
                cen = false,
                centreMHz = -1,
                rx = rx - 1,
                freqMHz = newFreq,
                offsetHz = (int)-offset,
                chan = 1,
                duplicate_tochan = m_bCopyRX2VFObToVFOa && console.RX2Enabled ? 0 : -1,
                replace_if_duplicated = m_bCopyRX2VFObToVFOa && _replace_if_copy_RX2VFObToVFOa && console.RX2Enabled,
                sendIF = true
            };

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.VFOChange(vfod);
                }
            }
        }
        public void OnMoxChangeHandler(int rx, bool oldMox, bool newMox)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MoxChange(rx, oldMox, newMox);
                    socketListener.SyncTciPttToMox(newMox);
                }
            }

            RefreshTxAudioSourceState();
        }

        public void OnMoxPreChangeHandler(int rx, bool currentMox, bool expectedMox)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.SyncTciPttToMox(expectedMox);
                }
            }

            RefreshTxAudioSourceState();
        }
        public void OnModeChangeHandler(int rx, DSPMode oldMode, DSPMode newMode, Band oldBand, Band newBand)
        {
            onProcessingChanged(); // MW0LGE(ai) Broadcast FM can change the transmit restriction.
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.ModeChange(rx, oldMode, newMode, oldBand, newBand);

                    //[2.10.3.16]MW0LGE if mode is cw or we are leaving cw then we also need to cause a reparse of dds due to mode based pitch offset changes                    
                    if (newMode == DSPMode.CWL || newMode == DSPMode.CWU ||
                        oldMode == DSPMode.CWL || oldMode == DSPMode.CWU)
                    {
                        double cf;
                        Band b;
                        double offset = 0;
                        switch (rx)
                        {
                            case 1:
                                cf = console.CentreFrequency;
                                b = console.RX1Band;
                                break;
                            case 2:
                                cf = console.CentreRX2Frequency;
                                b = console.RX2Band;
                                break;
                            default:
                                continue;
                        }
                        OnCentreFrequencyChanged(rx, cf, cf, b, offset);
                    }
                }
            }
        }
        public void OnBandChangeHandler(int rx, Band oldBand, Band newBand)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.BandChange(rx, oldBand, newBand);
                }
            }
        }
        public void OnCentreFrequencyChanged(int rx, double oldFreq, double newFreq, Band band, double offset)
        {
            //only want to send IF with this if CTUN is enabled
            bool bCTun = rx == 1 ? console.ClickTuneDisplay : console.ClickTuneRX2Display;

            TCPIPtciSocketListener.VFOData vfod = new TCPIPtciSocketListener.VFOData()
            {
                freqMHz = -1,
                offsetHz = bCTun ? (int)-offset : -1,
                chan = 0,
                centreMHz = newFreq,
                cen = true,
                rx = rx - 1,
                duplicate_tochan = -1,
                replace_if_duplicated = false,
                sendIF = bCTun
            };
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CentreChange(vfod);
                }
            }
        }
        private void OnVFOTXChanged(bool vfoB, bool oldState, bool newState)
        {
            onProcessingChanged(); // MW0LGE(ai) Broadcast FM can change the transmit restriction.
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.VfoTxChange(0, !vfoB && newState);
                    socketListener.VfoTxChange(1, vfoB && newState); // so so that we get both channels sent out
                }
            }
        }
        private void OnMultiRxChanged(int rx, bool newState, bool oldState, double vfoASubFrequency, Band b, bool bRx2Enabled)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    //Debug.Print($"OnMultiRxChanged: rx={rx}, newState={newState}, oldState={oldState}, vfoASubFrequency={vfoASubFrequency}, band={b}, bRx2Enabled={bRx2Enabled}");
                    socketListener.SubRxChange(rx - 1, 1, newState, vfoASubFrequency, b, bRx2Enabled); // always channel 1
                }
            }
        }
        private void OnVFOASub(Band oldBand, Band newBand, DSPMode newMode, Filter newFilter, double oldFreq, double newFreq, double newCentreF, bool newCTUN, int newZoomSlider, double offset, int rx)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    //Debug.Print($"OnVFOASub: rx={rx}, newFreq={newFreq}");
                    socketListener.VfoSubChange(rx - 1, 1, newFreq); //vfo sub always channel 1
                }
            }
        }
        public void OnFilterChanged(int rx, Filter oldFilter, Filter newFilter, Band band, int low, int high, string sName)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.FilterChange(rx, oldFilter, newFilter, band, low, high);
                }
            }
        }
        public void OnFilterEdgesChanged(int rx, Filter filter, Band band, int low, int high, string sName, int max_width, int max_shift)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.FilterEdgesChange(rx, filter, band, low, high);
                }
            }
        }
        public void OnTXFiltersChanged(int low, int high)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.TXFilterBandChanged(low, high);
                }
            }
        }
        public void OnPowerChangeHander(bool oldPower, bool newPower)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.PowerChange(oldPower, newPower);
                }
            }
        }
        public void OnThetisFocusChanged(bool focus)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.ThetisFocusChange(focus);
                }
            }
        }
        public void OnRX2EnabledChanged(bool enabled)
        {
            onProcessingChanged(); // MW0LGE(ai) Broadcast FM can change the transmit restriction.
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RX2EnabledChange(enabled);
                }
            }
        }
        private void OnHWSampleRateChanged(int rx, int oldSampleRate, int newSampleRate)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.HWSampleRateChange(rx, oldSampleRate, newSampleRate);
                }
            }
        }
        private void OnDuplexChanged(int rx, bool oldDuplex, bool newDuplex)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.DuplexChange(rx, newDuplex);
                }
            }
        }
        private void OnPSAChanged(int rx, bool oldDuplex, bool newDuplex)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.PureSignalAutoAChange(rx, newDuplex);
                }
            }
        }
        private void OnDrivePowerChanged(int rx, int newPower, bool tune)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.DrivePowerChange(rx, newPower, tune);
                }
            }
        }
        private void OnTuneChanged(int rx, bool oldTune, bool newTune)
        {
            onProcessingChanged(); // MW0LGE(ai)
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.TuneChange(rx, oldTune, newTune);
                }
            }
        }
        private void OnTwoToneChanged(int rx, bool oldTwoTone, bool newTwoTone)
        {
            onProcessingChanged(); // MW0LGE(ai)
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.TwoToneChange(rx, oldTwoTone, newTwoTone);
                }
            }
        }
        private void OnSplitChanged(int rx, bool oldSplit, bool newSplit)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.SplitChange(rx, newSplit);
                }
            }
        }

        private void OnSpotClicked(string callsign, long frequencyHz, int rx = -1, bool vfoB = false)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.ClickedOnSpot(callsign, frequencyHz); // also send legacy command (EESDR3 does this)	MW0LGE [2.9.0.8]																	
                    socketListener.ClickedOnSpot(callsign, frequencyHz, rx, vfoB ? 1 : 0);
                }
            }
        }
        private void OnMuteChanged(int rx, bool oldState, bool newState)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MuteChanged(rx, newState);
                }
            }
        }
        private void OnNrChanged(int rx, int old_nr, int new_nr)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.NRChanged(rx, new_nr);
                }
            }
        }
        private void OnNbChanged(int rx, int old_nb, int new_nb)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.NBChanged(rx, new_nb);
                }
            }
        }
        private void OnSNBChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.SNBChanged(rx, new_state);
                }
            }
        }
        private void OnAnfChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.AnfChanged(rx, new_state);
                }
            }
        }
        private void OnBinChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.BinChanged(rx, new_state);
                }
            }
        }
        private void OnAGCModeChanged(int rx, AGCMode old_mode, AGCMode new_mode)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.AGCModeChanged(rx, new_mode);
                }
            }
        }
        private void OnAGCAutoModeChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.AGCAutoChanged(rx, new_state);
                }
            }
        }
        private void OnVFOSyncChanged(int rx, bool old_state, bool new_state)
        {
            if (rx != 1) return;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.VFOSyncChanged(new_state);
                }
            }
        }
        private void OnVfoALockChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.LockChanged(1, new_state);
                    socketListener.VFOLocksChanged();
                }
            }
        }
        private void OnVfoBLockChanged(int rx, bool old_state, bool new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (rx == 2)
                        socketListener.LockChanged(2, new_state);
                    socketListener.VFOLocksChanged();
                }
            }
        }
        private void OnSqlStateChanged(int rx, SquelchState old_state, SquelchState new_state)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.SqlStateChanged(rx, new_state);
                }
            }
        }
        private void OnSqlLevelChanged(int rx, int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.SqlLevelChanged(rx, newValue);
                }
            }
        }
        private void OnApfChanged(int rx, bool oldState, bool newState)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.ApfChanged(rx, newState);
                }
            }
        }
        private void OnTnfChanged(bool old_tnf, bool new_tnf)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.NfChanged(new_tnf);
                }
            }
        }
        private void OnDiglOffsetChanged(int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.DiglOffsetChanged(newValue);
                }
            }
        }
        private void OnDiguOffsetChanged(int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.DiguOffsetChanged(newValue);
                }
            }
        }
        private void OnRxAfGainChanged(int rx, bool is_subrx, int old_gain, int new_gain)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RxAfGainChanged(rx, is_subrx, new_gain);
                }
            }
        }
        private void OnCTUNChanged(int rx, bool oldCTUN, bool newCTUN, Band band)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CTUNChanged(rx, newCTUN);
                }
            }
        }
        // MW0LGE(ai) Coalesce desktop, CAT and profile changes after the current UI event.
        private int _processing_pending;

        private void onProcessingChanged()
        {
            Console c = _console;
            if (c == null || !c.IsHandleCreated || c.IsDisposed || Interlocked.Exchange(ref _processing_pending, 1) != 0) return;
            try
            {
                c.BeginInvoke(new MethodInvoker(() =>
                {
                    Interlocked.Exchange(ref _processing_pending, 0);
                    if (c.IsDisposed || c.IsSetupFormNull) return;
                    TCPIPtciSocketListener[] listeners;
                    lock (m_objLocker)
                    {
                        if (m_server == null || m_socketListenersList == null || m_socketListenersList.Count == 0) return;
                        listeners = m_socketListenersList.Cast<TCPIPtciSocketListener>().ToArray();
                    }
                    Dictionary<string, string> state = TCPIPtciSocketListener.GetProcessingState(c);
                    foreach (TCPIPtciSocketListener listener in listeners) listener.SendProcessingState(state);
                }));
            }
            catch (InvalidOperationException) { Interlocked.Exchange(ref _processing_pending, 0); } // Console closing.
        }

        private void onProcessingButtonChanged(int rx, OtherButtonId id, bool old_state, bool new_state,
            Dictionary<OtherButtonId, bool> settings)
        {
            switch (id)
            {
                case OtherButtonId.RX_EQ:
                case OtherButtonId.TX_EQ:
                case OtherButtonId.CFC:
                case OtherButtonId.CFC_EQ:
                case OtherButtonId.PHASE_ROT:
                case OtherButtonId.LEVELER: // MW0LGE(ai)
                case OtherButtonId.COMP:
                case OtherButtonId.VOX:
                case OtherButtonId.DEXP:
                    onProcessingChanged();
                    break;
            }
        }

        private void onProfileChanged(string old_name, string new_name)
        {
            onProcessingChanged();
        }
        private void OnCalibrationChanged(int rx, float oldcal, float newcal)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CalibrationChanged(rx);
                }
            }
        }
        private void OnMicGainChanged(int rx, bool old_mute, bool new_mute, double old_gain_db, double new_gain_db, double old_gain_scalar, double new_gain_scalar, int min_db, int max_db)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MicGainChanged(rx - 1, new_mute, new_gain_db, new_gain_scalar, min_db, max_db);
                }
            }
        }
        private void OnCwPitchChanged(int old_pitch, int new_pitch, bool show_cwzero)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.CwPitchChanged(new_pitch);

                    for (int rx = 1; rx <= 2; rx++)
                    {
                        //[2.10.3.16]MW0LGE if mode is cw then we also need to cause a reparse of dds due to mode based pitch offset changes
                        DSPMode m = DSPMode.FIRST;
                        switch (rx)
                        {
                            case 1:
                                m = console.RX1DSPMode;
                                break;
                            case 2:
                                m = console.RX2DSPMode;
                                break;
                        }
                        if (m == DSPMode.CWL || m == DSPMode.CWU)
                        {
                            double cf;
                            Band b;
                            double offset = 0;
                            switch (rx)
                            {
                                case 1:
                                    cf = console.CentreFrequency;
                                    b = console.RX1Band;
                                    break;
                                case 2:
                                    cf = console.CentreRX2Frequency;
                                    b = console.RX2Band;
                                    break;
                                default:
                                    continue;
                            }
                            OnCentreFrequencyChanged(rx, cf, cf, b, offset);
                        }
                    }
                }
            }
        }
        private void OnMONChanged(bool oldState, bool newState)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MONChanged(newState);
                }
            }
        }
        private void OnMONVolumeChanged(int oldVolume, int newVolume)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MONVolumeChanged(newVolume);
                }
            }
        }
        private void OnVolumeChanged(int oldVolume, int newVolume)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.VolumeChanged(newVolume);
                }
            }
        }
        private void OnBalanceChanged(int rx, bool is_subrx, int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.BalanceChanged(rx, is_subrx, newValue);
                }
            }
        }
        private void OnAttenuatorDataChanged(int rx, int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RxStepAttChanged(rx, newValue);
                }
            }
        }
        private void OnStepAttEnabledChanged(int rx, bool oldEnabled, bool newEnabled)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RxStepAttEnabledChanged(rx, newEnabled);
                }
            }
        }
        private void OnPreampModeChanged(int rx, PreampMode oldMode, PreampMode newMode)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RxPreampAttChanged(rx, newMode);
                }
            }
        }
        private void OnFMDeviationChanged(int rx, int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.FMDeviationChanged(rx, newValue);
                }
            }
        }
        private void OnAGCGainChanged(int rx, int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.AGCGainChanged(rx, newValue);
                }
            }
        }
        private void OnRITChanged(bool oldState, bool newState)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RITChanged(newState);
                }
            }
        }
        private void OnXITChanged(bool oldState, bool newState)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.XITChanged(newState);
                }
            }
        }
        private void OnRITValueChanged(int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.RITValueChanged(newValue);
                }
            }
        }
        private void OnXITValueChanged(int oldValue, int newValue)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.XITValueChanged(newValue);
                }
            }
        }
        private void OnTXFrequencyChanged(double old_frequency, double new_frequency, Band old_band, Band new_band, bool rx2_enabled, bool tx_vfob, double centre_freq)
        {
            TCPIPtciSocketListener.VFOData vfod = new TCPIPtciSocketListener.VFOData()
            {
                cen = false,
                centreMHz = -1,
                //rx = -1,
                rx = rx2_enabled && tx_vfob ? 1 : 0,
                freqMHz = new_frequency,
                offsetHz = -1,
                chan = -1,
                duplicate_tochan = -1,
                replace_if_duplicated = false,
                sendIF = false,

                SendTXInfo = true,
                TXfreqBand = new_band,
                RX2EnabledForTX = rx2_enabled,
                TXVFOB = tx_vfob
            };

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.TXFrequencyChange(vfod);
                }
            }
        }
        private void OnMeterReadingsChanged(int rx, bool tx, ref Dictionary<Reading, float> readings)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.MeterReadingsChanged(rx, tx, ref readings);
                }
            }
        }
        public void ShowLog()
        {
            if (_log != null) _log.ShowWithTitle("TCI");
        }

        public void CloseLog()
        {
            if (_log != null) _log.Hide();
        }
        public void SendSpotSimulationClickToAll(string callsign, long freq)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.ClickedOnSpot(callsign, freq);
                    socketListener.ClickedOnSpot(callsign, freq, 1, 0); //[2.10.3.9]MW0LGE also send out RX_CLICKED_ON_SPOT defaults to rx1 and vfoA
                }
            }
        }
        private int getActiveDisplayStreamCount()
        {
            int activeDisplayStreamCount = 0;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return 0;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener == null) continue;

                    activeDisplayStreamCount += socketListener.ActiveDisplayStreamCount();
                }
            }

            return activeDisplayStreamCount;
        }

        private int getActiveAudioStreamCount()
        {
            int activeAudioStreamCount = 0;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return 0;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener == null) continue;

                    activeAudioStreamCount += socketListener.ActiveAudioStreamCount();
                }
            }

            return activeAudioStreamCount;
        }

        public bool IsAnyAudioStreamActive()
        {
            return getActiveAudioStreamCount() > 0;
        }

        public bool IsAnyDisplayStreamActive()
        {
            return getActiveDisplayStreamCount() > 0;
        }

        internal void OnDisplayStreamsActiveChanged()
        {
            DisplayStreamsActiveChanged?.Invoke(getActiveDisplayStreamCount());
        }

        internal void OnAudioStreamsActiveChanged()
        {
            AudioStreamsActiveChanged?.Invoke(getActiveAudioStreamCount());
        }

        internal void RefreshStreamRunState()
        {
            bool run = false;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                bool hasReadyClient = false;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener == null || !socketListener.IsReadyForStreaming())
                        continue;

                    hasReadyClient = true;

                    if (socketListener.WantsAnyRxStream())
                    {
                        run = true;
                        break;
                    }
                }

                if (!run && hasReadyClient && m_bAlwaysStreamIQ)
                    run = true;
            }

            cmaster.SetRXTCIRun(run ? 1 : 0);
        }

        public void PublishIQSamples(int receiver, int sampleRate, float[] iqSamples, int complexSamples = -1)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.PublishIQSamples(receiver, sampleRate, iqSamples, complexSamples);
                }
            }
        }

        public void PublishRxAudioSamples(int receiver, int sampleRate, float[] left, float[] right, int samples = -1)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    socketListener.PublishRxAudioSamples(receiver, sampleRate, left, right, samples);
                }
            }
        }

        public bool RequiresRxSensorUpdate(int receiver, int channel)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return false;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener != null && socketListener.RequiresRxSensorUpdate(receiver, channel))
                        return true;
                }
            }

            return false;
        }

        public bool SensorRequiresUpdate(int receiver, Reading reading)
        {
            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return false;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener != null && socketListener.SensorRequiresUpdate(receiver, reading))
                        return true;
                }
            }

            return false;
        }

        public int MinimumRequiredRxSensorInterval()
        {
            int interval = int.MaxValue;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return interval;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener == null) continue;

                    int listenerInterval = socketListener.MinimumRequiredRxSensorInterval();
                    if (listenerInterval < interval) interval = listenerInterval;
                }
            }

            return interval;
        }

        public int MinimumRequiredTxSensorInterval()
        {
            int interval = int.MaxValue;

            lock (m_objLocker)
            {
                if (m_server == null || m_socketListenersList == null) return interval;

                foreach (TCPIPtciSocketListener socketListener in m_socketListenersList)
                {
                    if (socketListener == null) continue;

                    int listenerInterval = socketListener.MinimumRequiredTxSensorInterval();
                    if (listenerInterval < interval) interval = listenerInterval;
                }
            }

            return interval;
        }

        private TCPIPtciSocketListener GetActiveTxAudioListener()
        {
            if (m_server == null || m_socketListenersList == null)
            {
                m_activeTxAudioListener = null;
                return null;
            }

            if (m_activeTxAudioListener != null && !m_socketListenersList.Contains(m_activeTxAudioListener))
                m_activeTxAudioListener = null;

            return m_activeTxAudioListener;
        }

        internal bool TryAcquireActiveTxAudioListener(TCPIPtciSocketListener socketListener)
        {
            lock (m_objLocker)
            {
                TCPIPtciSocketListener activeListener = GetActiveTxAudioListener();
                if (activeListener != null && !activeListener.UsesActiveTCITxAudio())
                {
                    m_activeTxAudioListener = null;
                    activeListener = null;
                }

                if (activeListener == null || activeListener == socketListener)
                {
                    m_activeTxAudioListener = socketListener;
                    return true;
                }
            }

            return false;
        }

        internal void ReleaseActiveTxAudioListener(TCPIPtciSocketListener socketListener)
        {
            lock (m_objLocker)
            {
                if (m_activeTxAudioListener == socketListener)
                    m_activeTxAudioListener = null;
            }
        }

        internal bool UsesActiveTCITxAudio()
        {
            lock (m_objLocker)
            {
                TCPIPtciSocketListener activeListener = GetActiveTxAudioListener();
                return activeListener != null && activeListener.UsesActiveTCITxAudio();
            }
        }
        internal bool TryGetTxAudioRequestSettings(out int sampleRate, out int samples, out int bufferingMs)
        {
            sampleRate = 0;
            samples = 0;
            bufferingMs = 0;

            lock (m_objLocker)
            {
                TCPIPtciSocketListener activeListener = GetActiveTxAudioListener();
                if (activeListener == null)
                    return false;

                return activeListener.TryGetTxAudioRequestSettings(out sampleRate, out samples, out bufferingMs);
            }
        }

        // MW0LGE(ai) Let the VAC preview read the selection without taking TCI locks on the UI thread.
        private volatile bool _tx_audio_active;
        internal bool TxAudioActive => _tx_audio_active;

        internal void RefreshTxAudioSourceState()
        {
            bool active = UsesActiveTCITxAudio();
            cmaster.SetTXTCIAudioRun(0, active ? 1 : 0);
            _tx_audio_active = active;
        }

        public void SendTxChrono(int receiver)
        {
            lock (m_objLocker)
            {
                TCPIPtciSocketListener activeListener = GetActiveTxAudioListener();
                if (activeListener == null) return;

                activeListener.SendTxChrono(receiver);
            }
        }

        internal bool TryDequeueTxAudio(out TCIQueuedTxAudio queuedAudio)
        {
            lock (m_objLocker)
            {
                TCPIPtciSocketListener activeListener = GetActiveTxAudioListener();
                if (activeListener != null && activeListener.TryDequeueTxAudio(out queuedAudio))
                    return true;
            }

            queuedAudio = null;
            return false;
        }

        // CW TCI SUPPORT
        #region TCICW_Support
        private sealed class TCICWController : IDisposable
        {
            private const int DirectKeyerWatchdogMs = 3000;

            private sealed class CWTxSegment
            {
                public string Text;
                public int SpeedWpm;
            }

            private sealed class CWTextParseResult
            {
                public readonly List<CWTxSegment> Segments = new List<CWTxSegment>();
                public int FinalSpeedWpm;
                public bool UsedInlineSpeedChanges;
            }

            private sealed class CWTxOperation
            {
                public readonly List<CWTxSegment> Segments = new List<CWTxSegment>();
                public int Rx;
                public int NextSegmentIndex;
                public int ActiveSegmentIndex = -1;
                public int CallsignSegmentIndex = -1;
                public string CallsignBase = string.Empty;
                public int BaseSpeedWpm;
                public bool RestoreBaseSpeed;
                public bool EmptyNotified;
                public bool CallsignNotified;
                public TCPIPtciSocketListener Owner;
            }

            private readonly TCPIPtciServer _server;
            private readonly object _lockObj = new object();
            private readonly System.Threading.Timer _pollTimer;
            private readonly AutoResetEvent _keyerScheduleEvent;
            private readonly Thread _keyerSchedulerThread;
            private readonly Stopwatch _keyerStopwatch;
            private readonly Queue<CWTxOperation> _pendingOperations = new Queue<CWTxOperation>();
            private CWTxOperation _activeOperation = null;
            private readonly bool[] _terminalEnabledByRx = new bool[2];
            private TCPIPtciSocketListener _currentOwner = null;
            private bool _terminalTciPttAsserted = false;
            private int _terminalTciPttRx = -1;
            private bool _releaseTerminalTciPttWhenIdle = false;
            private bool _keyerPressed = false;
            private bool _keyerReleasePending = false;
            private long _keyerPressedAtTicks = -1;
            private long _keyerReleaseAtTicks = -1;
            private int _keyerRx = -1;
            private bool _keyerAssertedMox = false;
            private bool _disposed = false;
            private int _stop_version; // MW0LGE(ai) Invalidate commands waiting to run on the console.
            public int StopVersion => Volatile.Read(ref _stop_version); // MW0LGE(ai)
            private int _poll_pending;
            private bool _cancel_messages;

            public TCICWController(TCPIPtciServer server)
            {
                _server = server;
                _pollTimer = new System.Threading.Timer(PollCallback, null, 50, 50);
                _keyerScheduleEvent = new AutoResetEvent(false);
                _keyerStopwatch = Stopwatch.StartNew();
                _keyerSchedulerThread = new Thread(KeyerSchedulerThreadProc)
                {
                    IsBackground = true,
                    Name = "TCI CW Keyer",
                    Priority = ThreadPriority.Highest
                };
                _keyerSchedulerThread.Start();

                // Best-effort reset so a stale direct-key state from an earlier session
                // does not affect the first keyed element after startup.
                setDirectKeyerState(false);
            }

            public void Dispose()
            {
                CWTxOperation completed; // MW0LGE(ai)
                bool stopKeyer;
                bool shouldReleaseDirectKeyerMox;
                bool releaseTerminalTciPtt;

                lock (_lockObj)
                {
                    if (_disposed) return;
                    _disposed = true;
                    _pendingOperations.Clear();
                    completed = _activeOperation;
                    _activeOperation = null;
                    stopKeyer = _keyerPressed || _keyerReleasePending;
                    _keyerPressed = false;
                    _keyerReleasePending = false;
                    _keyerPressedAtTicks = -1;
                    _keyerReleaseAtTicks = -1;
                    _keyerRx = -1;
                    shouldReleaseDirectKeyerMox = captureDirectKeyerMoxReleaseLocked();
                    releaseTerminalTciPtt = _terminalTciPttAsserted;
                    _terminalTciPttAsserted = false;
                    _terminalTciPttRx = -1;
                    _currentOwner = null;
                }

                _keyerScheduleEvent.Set();
                try
                {
                    _keyerSchedulerThread?.Join(250);
                }
                catch
                {
                }

                _pollTimer?.Dispose();
                if (stopKeyer)
                    setDirectKeyerState(false);
                if (shouldReleaseDirectKeyerMox)
                    releaseDirectKeyerMox();
                if (releaseTerminalTciPtt)
                    _server._console.ReleaseCwTerminalPTT(); // MW0LGE(ai)
                if (completed != null)
                {
                    InvokeOnConsole(c => c.CWXForm.AbortSending());
                    if (completed.RestoreBaseSpeed) SetMacroSpeedSilently(completed.BaseSpeedWpm);
                }
                _keyerScheduleEvent?.Dispose();
            }

            public int GetMacroSpeed()
            {
                lock (_lockObj)
                {
                    if (_activeOperation != null && _activeOperation.RestoreBaseSpeed)
                        return _activeOperation.BaseSpeedWpm;
                }

                return InvokeOnConsole(c => c.CWXForm.WPM, 30);
            }

            public void SetMacroSpeed(int wpm)
            {
                int clamped = clampMacroSpeed(wpm);

                lock (_lockObj)
                {
                    if (_activeOperation != null && _activeOperation.RestoreBaseSpeed)
                        _activeOperation.BaseSpeedWpm = clamped;
                }

                InvokeOnConsole(c => c.CWXForm.WPM = clamped);
            }

            private void SetMacroSpeedSilently(int wpm)
            {
                Interlocked.Increment(ref _server.m_cwInternalMacroSpeedUpdates);
                try
                {
                    InvokeOnConsole(c => c.CWXForm.WPM = clampMacroSpeed(wpm));
                }
                finally
                {
                    Interlocked.Decrement(ref _server.m_cwInternalMacroSpeedUpdates);
                }
            }

            public int GetMacroDelayMs()
            {
                return InvokeOnConsole(c => c.CWXForm.PTTDelayMs, 0);
            }

            public void SetMacroDelayMs(int delayMs)
            {
                InvokeOnConsole(c => c.CWXForm.PTTDelayMs = Math.Max(0, delayMs));
            }

            public int GetKeyerSpeed()
            {
                return InvokeOnConsole(c => c.CATCWSpeed, 30);
            }

            public void SetKeyerSpeed(int wpm)
            {
                InvokeOnConsole(c => c.CATCWSpeed = Math.Max(1, Math.Min(60, wpm)));
            }

            public void IncreaseMacroSpeed(int amount)
            {
                SetMacroSpeed(GetMacroSpeed() + Math.Max(0, amount));
            }

            public void DecreaseMacroSpeed(int amount)
            {
                SetMacroSpeed(GetMacroSpeed() - Math.Max(0, amount));
            }

            public void SetTerminalEnabled(TCPIPtciSocketListener owner, int rx, bool enabled)
            {
                onConsoleLocked(() => // MW0LGE(ai)
                {
                    if (rx < 0 || rx > 1) return;

                    if (enabled)
                    {
                        if (!tryAcquireOwnershipLocked(owner)) return;
                    }
                    else if (!isCurrentOwnerLocked(owner))
                    {
                        return;
                    }

                    _terminalEnabledByRx[rx] = enabled;

                    if (enabled)
                    {
                        if (_activeOperation != null && _activeOperation.Rx == rx)
                            ensureTerminalTciPttLocked();
                        _releaseTerminalTciPttWhenIdle = false;
                    }
                    else if (_activeOperation != null && _activeOperation.Rx == rx)
                    {
                        _releaseTerminalTciPttWhenIdle = true;
                    }
                    else if (_activeOperation == null && _terminalTciPttAsserted && _terminalTciPttRx == rx)
                    {
                        releaseTerminalTciPttIfOwnedLocked();
                    }

                    releaseOwnershipIfIdleLocked();
                });
            }

            // MW0LGE(ai) Never wait for the UI with the controller lock held.
            private void onConsoleLocked(Action action = null)
            {
                InvokeOnConsole(c =>
                {
                    lock (_lockObj)
                    {
                        if (_disposed) return;
                        if (_cancel_messages) cancelMessagesLocked();
                        action?.Invoke();
                    }
                });
            }

            public void CancelMessages(CWX cwx)
            {
                lock (_lockObj)
                {
                    // MW0LGE(ai) ZZSS must drop the key even when the console is busy.
                    Interlocked.Increment(ref _stop_version);
                    cwx.AbortSending();
                    if (_disposed || (_activeOperation == null && _pendingOperations.Count == 0 && !_terminalTciPttAsserted &&
                        ((!_keyerPressed && !_keyerAssertedMox) || cwx.CanTransmit))) return;
                    releaseTerminalTciPttIfOwnedLocked(); // MW0LGE(ai) Cancel any queued PTT assertion immediately.
                    _cancel_messages = true;
                }

                onConsoleLocked();
            }

            private void cancelMessagesLocked()
            {
                _cancel_messages = false;
                _pendingOperations.Clear();
                _releaseTerminalTciPttWhenIdle = true;
                completeActiveOperationLocked();
                if (!_server._console.CanTransmitCWX)
                {
                    releaseKeyerLocked();
                    releaseIdleKeyerMox();
                }
            }

            private void sendMessage(TCPIPtciSocketListener owner, int rx, int stop_version, Func<CWTxOperation> build)
            {
                if (stop_version != StopVersion || !_server._console.CanTransmitCWX) return;
                onConsoleLocked(() =>
                {
                    if (stop_version != StopVersion || !_server._console.CanTransmitCWX) return;
                    if (!isCwTargetAvailableLocked(rx) || !tryAcquireOwnershipLocked(owner) || _keyerPressed) return;

                    CWTxOperation operation = build();
                    operation.Owner = owner;
                    _pendingOperations.Enqueue(operation);
                    startNextOperationLocked();
                });
            }

            public void SendMacro(TCPIPtciSocketListener owner, int rx, string text, int stop_version)
            {
                sendMessage(owner, rx, stop_version, () => buildMacroOperation(rx, text));
            }

            public void SendMessage(TCPIPtciSocketListener owner, int rx, string prefix, string callsign, string suffix, int stop_version)
            {
                sendMessage(owner, rx, stop_version, () => buildMessageOperation(rx, prefix, callsign, suffix));
            }

            public void HandleKeyer(TCPIPtciSocketListener owner, int rx, bool pressed, int durationMs, int stop_version)
            {
                // MW0LGE(ai) Keep release timing independent of UI load.
                if (pressed)
                {
                    if (stop_version != StopVersion || !_server._console.CanTransmitCWX) return;
                    onConsoleLocked(() =>
                    {
                        if (stop_version != StopVersion || !_server._console.CanTransmitCWX) return;
                        // MW0LGE(ai) Reacquire ownership after dropping the previous timed element.
                        if (_keyerReleasePending && isCurrentOwnerLocked(owner))
                            releaseKeyerLocked();

                        if (!tryAcquireOwnershipLocked(owner)) return;
                        if (_activeOperation != null || _pendingOperations.Count > 0 || _keyerPressed) return;

                        if (!selectCwTargetLocked(rx) || !isCWModeLocked())
                        {
                            releaseOwnershipIfIdleLocked();
                            return;
                        }

                        if (!beginDirectKeyerLocked())
                        {
                            releaseOwnershipIfIdleLocked();
                            return;
                        }

                        _keyerPressed = true;
                        _keyerReleasePending = false;
                        _keyerPressedAtTicks = _keyerStopwatch.ElapsedTicks;
                        _keyerRx = rx;
                        // MW0LGE(ai) Arm the watchdog on the keyer thread, even if no release ever arrives.
                        _keyerReleaseAtTicks = _keyerPressedAtTicks + millisecondsToStopwatchTicks(DirectKeyerWatchdogMs);
                        _keyerScheduleEvent.Set();
                    });
                    return;
                }

                lock (_lockObj)
                {
                    if (_disposed || !isCurrentOwnerLocked(owner)) return;
                    if (!_keyerPressed) return;

                    scheduleKeyerReleaseLocked(durationMs);
                }
            }

            public void UpdatePendingCallsign(TCPIPtciSocketListener owner, string callsign, int stop_version)
            {
                lock (_lockObj)
                {
                    if (stop_version != StopVersion || !isCurrentOwnerLocked(owner)) return;
                    if (_activeOperation == null) return;
                    if (_activeOperation.CallsignSegmentIndex < 0) return;
                    if (_activeOperation.NextSegmentIndex > _activeOperation.CallsignSegmentIndex) return;

                    int repeatCount;
                    string callsignBase = parseCallsignBase(decodeTciText(callsign), out repeatCount);
                    if (string.IsNullOrWhiteSpace(callsignBase)) return;

                    _activeOperation.CallsignBase = callsignBase;
                    _activeOperation.Segments[_activeOperation.CallsignSegmentIndex].Text = buildRepeatedCallsign(callsignBase, repeatCount);
                }
            }

            public void OnRemoteCharacterStarted(int remainingRemoteCharacters, int pendingElements)
            {
                bool notifyEmpty = false;
                int rx = 0;

                lock (_lockObj)
                {
                    if (_cancel_messages || _activeOperation == null) return;
                    if (!isTerminalEnabledLocked(_activeOperation.Rx)) return;
                    if (_activeOperation.EmptyNotified) return;
                    if (_pendingOperations.Count > 0) return;
                    if (_activeOperation.NextSegmentIndex < _activeOperation.Segments.Count) return;
                    if (remainingRemoteCharacters > 0) return;
                    if (pendingElements <= 0) return;
                    if (_server._console.ActiveCWX?.RemoteCharacterCancelled != false) return; // MW0LGE(ai)
                    _activeOperation.EmptyNotified = true;
                    rx = _activeOperation.Rx;
                    notifyEmpty = true;
                }

                if (notifyEmpty)
                    _server.OnCwMacrosEmpty(rx);
            }

            public void Stop(TCPIPtciSocketListener owner, bool disconnect = false)
            {
                lock (_lockObj)
                {
                    if (_disposed || !isCurrentOwnerLocked(owner)) return;

                    // MW0LGE(ai) Stop the key and the shared CWX queue before any UI work.
                    Interlocked.Increment(ref _stop_version);
                    if (disconnect) Array.Clear(_terminalEnabledByRx, 0, _terminalEnabledByRx.Length);
                    if (_activeOperation != null) _server._console.ActiveCWX?.AbortSending();
                    if (_keyerPressed) releaseKeyerLocked();
                    releaseTerminalTciPttIfOwnedLocked();
                    _cancel_messages = true;
                }

                // Keep the socket thread free while the console restores WPM.
                postOnConsole(() => onConsoleLocked());
            }

            public void HandleTciPttReleased(TCPIPtciSocketListener owner)
            {
                lock (_lockObj)
                {
                    if (!isCurrentOwnerLocked(owner)) return;
                    if (_activeOperation != null || _pendingOperations.Count > 0) return;
                    if (!_keyerPressed && !_keyerReleasePending) return;

                    Debug.Print("TCI explicit trx:false releasing direct keyer state.");
                    releaseKeyerLocked();
                }
            }

            public void DisconnectClient(TCPIPtciSocketListener owner)
            {
                if (owner != null) Stop(owner, true); // MW0LGE(ai)
            }

            private static int clampMacroSpeed(int speed)
            {
                return Math.Max(1, Math.Min(99, speed));
            }

            private static string decodeTciText(string text)
            {
                if (string.IsNullOrEmpty(text)) return string.Empty;
                return text.Replace('^', ':').Replace('~', ',').Replace('*', ';');
            }

            private static string normalizeMessageField(string text)
            {
                text = decodeTciText(text);
                return text == "_" ? string.Empty : text;
            }

            private static string translateAbbreviationToken(string token)
            {
                string value = token;
                if (value == null)
                    value = string.Empty;

                switch (value.Trim().ToUpperInvariant())
                {
                    case "SK": return "*";
                    case "AR": return "+";
                    case "KN": return "(";
                    case "SN": return "!";
                    case "BT": return "=";
                    case "BK": return "\\";
                    case "AS": return "%";
                    default: return value;
                }
            }

            private static string buildRepeatedCallsign(string callsign, int repeatCount)
            {
                string tmp = callsign != null ? callsign : string.Empty;
                callsign = tmp.Trim();
                if (repeatCount < 2) return callsign;
                return string.Join(" ", Enumerable.Repeat(callsign, repeatCount));
            }

            private static string parseCallsignBase(string callsign, out int repeatCount)
            {
                repeatCount = 1;
                string tmp = callsign != null ? callsign : string.Empty;
                callsign = tmp.Trim();

                int dollarIndex = callsign.LastIndexOf('$');
                if (dollarIndex > 0 && dollarIndex < callsign.Length - 1 &&
                    int.TryParse(callsign.Substring(dollarIndex + 1), out int parsedRepeat))
                {
                    repeatCount = Math.Max(1, parsedRepeat);
                    callsign = callsign.Substring(0, dollarIndex).Trim();
                }

                return callsign;
            }

            private static CWTextParseResult parseMacroText(string text, int startingSpeed)
            {
                CWTextParseResult result = new CWTextParseResult()
                {
                    FinalSpeedWpm = clampMacroSpeed(startingSpeed)
                };

                if (string.IsNullOrEmpty(text))
                {
                    result.Segments.Add(new CWTxSegment() { Text = " ", SpeedWpm = result.FinalSpeedWpm });
                    return result;
                }

                StringBuilder current = new StringBuilder();

                Action flushCurrent = () =>
                {
                    if (current.Length < 1) return;

                    result.Segments.Add(new CWTxSegment()
                    {
                        Text = current.ToString(),
                        SpeedWpm = result.FinalSpeedWpm
                    });
                    current.Clear();
                };

                for (int i = 0; i < text.Length; i++)
                {
                    char ch = text[i];

                    if (ch == '|' && i + 1 < text.Length)
                    {
                        int end = text.IndexOf('|', i + 1);
                        if (end > i + 1)
                        {
                            current.Append(translateAbbreviationToken(text.Substring(i + 1, end - i - 1)));
                            i = end;
                            continue;
                        }
                    }

                    if (ch == '>' || ch == '<')
                    {
                        flushCurrent();
                        result.UsedInlineSpeedChanges = true;
                        result.FinalSpeedWpm = clampMacroSpeed(result.FinalSpeedWpm + (ch == '>' ? 5 : -5));
                        continue;
                    }

                    current.Append(ch);
                }

                flushCurrent();

                if (result.Segments.Count < 1)
                    result.Segments.Add(new CWTxSegment() { Text = " ", SpeedWpm = result.FinalSpeedWpm });

                return result;
            }

            private CWTxOperation buildMacroOperation(int rx, string text)
            {
                int baseSpeed = GetMacroSpeed();
                CWTextParseResult parsed = parseMacroText(decodeTciText(text), baseSpeed);
                CWTxOperation operation = new CWTxOperation()
                {
                    Rx = rx,
                    BaseSpeedWpm = baseSpeed,
                    RestoreBaseSpeed = parsed.UsedInlineSpeedChanges
                };
                operation.Segments.AddRange(parsed.Segments);
                return operation;
            }

            private CWTxOperation buildMessageOperation(int rx, string prefix, string callsign, string suffix)
            {
                int baseSpeed = GetMacroSpeed();
                prefix = normalizeMessageField(prefix);
                suffix = normalizeMessageField(suffix);
                callsign = normalizeMessageField(callsign);

                int repeatCount;
                string callsignBase = parseCallsignBase(callsign, out repeatCount);
                if (string.IsNullOrWhiteSpace(callsignBase))
                    callsignBase = "?";

                CWTextParseResult prefixParsed = parseMacroText(prefix, baseSpeed);
                CWTextParseResult suffixParsed = parseMacroText(suffix, prefixParsed.FinalSpeedWpm);

                CWTxOperation operation = new CWTxOperation()
                {
                    Rx = rx,
                    BaseSpeedWpm = baseSpeed,
                    RestoreBaseSpeed = prefixParsed.UsedInlineSpeedChanges || suffixParsed.UsedInlineSpeedChanges,
                    CallsignBase = callsignBase
                };

                if (!string.IsNullOrEmpty(prefix))
                    operation.Segments.AddRange(prefixParsed.Segments);

                operation.CallsignSegmentIndex = operation.Segments.Count;
                operation.Segments.Add(new CWTxSegment()
                {
                    Text = buildRepeatedCallsign(callsignBase, repeatCount),
                    SpeedWpm = prefixParsed.FinalSpeedWpm
                });

                if (!string.IsNullOrEmpty(suffix))
                    operation.Segments.AddRange(suffixParsed.Segments);

                return operation;
            }

            private void PollCallback(object state)
            {
                // MW0LGE(ai) Coalesce ticks while the UI is busy. Disconnect must never wait on an Invoke.
                lock (_lockObj)
                {
                    if (_disposed || (_activeOperation == null && _pendingOperations.Count == 0 &&
                        !_keyerPressed && !_releaseTerminalTciPttWhenIdle)) return;
                }
                if (Interlocked.Exchange(ref _poll_pending, 1) != 0) return;
                try { InvokeOnConsole(c => pollOnConsole()); }
                finally { Volatile.Write(ref _poll_pending, 0); }
            }

            private void pollOnConsole()
            {
                lock (_lockObj)
                {
                    if (_disposed || _cancel_messages) return;
                    if (_activeOperation != null && (!selectCwTargetLocked(_activeOperation.Rx) || !isCWModeLocked()))
                    {
                        abortOperationsLocked();
                        return;
                    }

                    if ((_keyerPressed || _keyerReleasePending) &&
                        (_keyerRx < 0 || !selectCwTargetLocked(_keyerRx) || !isCWModeLocked()))
                    {
                        abortOperationsLocked();
                        return;
                    }

                    if (tryReleaseDirectKeyerFromPollLocked())
                        return;

                    if (_activeOperation == null)
                    {
                        if (_releaseTerminalTciPttWhenIdle)
                            releaseTerminalTciPttIfOwnedLocked();

                        startNextOperationLocked();
                        return;
                    }

                    int pendingRemote = InvokeOnConsole(c => c.CWXForm.PendingRemoteCharacters, 0);
                    int pendingElements = InvokeOnConsole(c => c.CWXForm.Characters2Send, 0);
                    bool idle = pendingRemote <= 0 && pendingElements <= 0;

                    if (isTerminalEnabledLocked(_activeOperation.Rx) &&
                        !_activeOperation.EmptyNotified &&
                        _pendingOperations.Count < 1 &&
                        _activeOperation.NextSegmentIndex >= _activeOperation.Segments.Count &&
                        pendingRemote <= 0 &&
                        pendingElements > 0)
                    {
                        _activeOperation.EmptyNotified = true;
                        _server.OnCwMacrosEmpty(_activeOperation.Rx);
                    }

                    if (!idle) return;

                    if (_activeOperation.ActiveSegmentIndex == _activeOperation.CallsignSegmentIndex &&
                        !_activeOperation.CallsignNotified)
                    {
                        _activeOperation.CallsignNotified = true;
                        _server.OnCwCallsignSent(_activeOperation.CallsignBase);
                    }

                    if (_activeOperation.NextSegmentIndex < _activeOperation.Segments.Count)
                    {
                        queueNextSegmentLocked();
                    }
                    else
                    {
                        completeActiveOperationLocked();
                    }
                }
            }

            private void startNextOperationLocked()
            {
                if (!_server._console.CanTransmitCWX || _activeOperation != null || _pendingOperations.Count < 1 || _keyerPressed) return;

                CWTxOperation nextOperation = _pendingOperations.Peek();
                if (!selectCwTargetLocked(nextOperation.Rx) || !isCWModeLocked())
                {
                    abortOperationsLocked();
                    return;
                }

                _activeOperation = _pendingOperations.Dequeue();
                if (_terminalTciPttAsserted &&
                    _terminalTciPttRx != _activeOperation.Rx &&
                    !isTerminalEnabledLocked(_activeOperation.Rx))
                {
                    releaseTerminalTciPttIfOwnedLocked();
                }

                ensureTerminalTciPttLocked();
                queueNextSegmentLocked();
            }

            private void queueNextSegmentLocked()
            {
                if (!_server._console.CanTransmitCWX || _activeOperation == null) return;
                if (_activeOperation.NextSegmentIndex >= _activeOperation.Segments.Count) return;
                if (!selectCwTargetLocked(_activeOperation.Rx) || !isCWModeLocked())
                {
                    abortOperationsLocked();
                    return;
                }

                CWTxSegment segment = _activeOperation.Segments[_activeOperation.NextSegmentIndex];
                string text = string.IsNullOrEmpty(segment.Text) ? " " : segment.Text;

                ensureTerminalTciPttLocked();

                SetMacroSpeedSilently(segment.SpeedWpm);
                _activeOperation.ActiveSegmentIndex = _activeOperation.NextSegmentIndex;
                _activeOperation.NextSegmentIndex++;
                InvokeOnConsole(c =>
                {
                    if (!c.CanTransmitCWX) return; // MW0LGE(ai)
                    byte[] bytes = Encoding.ASCII.GetBytes(text);
                    c.CWXForm.RemoteMessage(bytes);
                });
            }

            private void completeActiveOperationLocked()
            {
                CWTxOperation completed = _activeOperation;
                _activeOperation = null;

                if (completed != null && completed.RestoreBaseSpeed)
                    SetMacroSpeedSilently(completed.BaseSpeedWpm);

                if (completed == null || !isTerminalEnabledLocked(completed.Rx) || _releaseTerminalTciPttWhenIdle)
                    releaseTerminalTciPttIfOwnedLocked();

                startNextOperationLocked();
                releaseOwnershipIfIdleLocked();
            }

            private bool isCWModeLocked()
            {
                DSPMode mode = InvokeOnConsole(c =>
                {
                    bool txOnRx2 = c.RX2Enabled && c.VFOBTX;
                    return txOnRx2 ? c.RX2DSPMode : c.RX1DSPMode;
                }, DSPMode.FIRST);
                return mode == DSPMode.CWL || mode == DSPMode.CWU;
            }

            private void abortOperationsLocked()
            {
                Interlocked.Increment(ref _stop_version); // MW0LGE(ai)
                int restoreSpeed = -1;

                cancelKeyerReleaseScheduleLocked();
                _pendingOperations.Clear();

                if (_activeOperation != null && _activeOperation.RestoreBaseSpeed)
                    restoreSpeed = _activeOperation.BaseSpeedWpm;

                _activeOperation = null;
                bool stopKeyer = _keyerPressed || _keyerReleasePending;
                _keyerPressed = false;
                _keyerReleasePending = false;
                _keyerPressedAtTicks = -1;
                _keyerReleaseAtTicks = -1;
                _keyerRx = -1;
                bool shouldReleaseDirectKeyerMox = captureDirectKeyerMoxReleaseLocked();

                if (restoreSpeed > 0)
                    SetMacroSpeedSilently(restoreSpeed);

                InvokeOnConsole(c => c.CWXForm.AbortSending());
                if (stopKeyer)
                    setDirectKeyerState(false);
                if (shouldReleaseDirectKeyerMox)
                    releaseDirectKeyerMox();
                releaseTerminalTciPttIfOwnedLocked();
                releaseOwnershipIfIdleLocked();
            }

            private bool isCurrentOwnerLocked(TCPIPtciSocketListener owner)
            {
                return owner == null || (_currentOwner != null && ReferenceEquals(_currentOwner, owner));
            }

            private bool tryAcquireOwnershipLocked(TCPIPtciSocketListener owner)
            {
                if (owner == null) return true;
                if (owner.IsDisconnected()) return false; // MW0LGE(ai)

                if (_currentOwner == null || ReferenceEquals(_currentOwner, owner))
                {
                    _currentOwner = owner;
                    return true;
                }

                return false;
            }

            private void releaseOwnershipIfIdleLocked()
            {
                if (!isAnyTerminalEnabledLocked() && _activeOperation == null && _pendingOperations.Count < 1 &&
                    !_keyerPressed && !_keyerReleasePending)
                    _currentOwner = null;
            }

            private void KeyerSchedulerThreadProc()
            {
                while (true)
                {
                    _keyerScheduleEvent.WaitOne();

                    while (true)
                    {
                        long releaseAtTicks;

                        lock (_lockObj)
                        {
                            if (_disposed) return;
                            if (!_keyerPressed)
                                break;

                            releaseAtTicks = _keyerReleaseAtTicks;
                        }

                        if (!waitForScheduledKeyerRelease(releaseAtTicks))
                            continue;

                        lock (_lockObj)
                        {
                            if (_disposed) return;
                            if (!_keyerPressed)
                                break;
                            if (_keyerReleaseAtTicks != releaseAtTicks)
                                continue;

                            releaseKeyerLocked();
                        }

                        break;
                    }
                }
            }

            private void scheduleKeyerReleaseLocked(int durationMs)
            {
                long desiredReleaseTicks = _keyerPressedAtTicks + millisecondsToStopwatchTicks(Math.Max(0, durationMs));
                long remainingTicks = desiredReleaseTicks - _keyerStopwatch.ElapsedTicks;

                if (remainingTicks <= 0)
                {
                    releaseKeyerLocked();
                    return;
                }

                _keyerReleasePending = true;
                _keyerReleaseAtTicks = desiredReleaseTicks;
                _keyerScheduleEvent.Set();
            }

            private bool tryReleaseDirectKeyerFromPollLocked()
            {
                // MW0LGE(ai) The scheduler and its polling fallback share one deadline.
                if (!_keyerPressed || _keyerStopwatch.ElapsedTicks < _keyerReleaseAtTicks) return false;
                releaseKeyerLocked();
                return true;
            }

            private void releaseKeyerLocked()
            {
                cancelKeyerReleaseScheduleLocked();

                if (!_keyerPressed && !_keyerReleasePending) return;

                _keyerPressed = false;
                _keyerReleasePending = false;
                _keyerPressedAtTicks = -1;
                _keyerReleaseAtTicks = -1;
                _keyerRx = -1;
                setDirectKeyerState(false);
                releaseOwnershipIfIdleLocked();

                // MW0LGE(ai) The scheduler can drop the key immediately. Never block it waiting for MOX.
                if (!_keyerAssertedMox) return;
                postOnConsole(releaseIdleKeyerMox);
            }

            private void postOnConsole(Action action) // MW0LGE(ai)
            {
                Console c = _server._console;
                if (c == null || c.IsDisposed) return;
                if (!c.InvokeRequired) action();
                else
                {
                    try { c.BeginInvoke(action); }
                    catch (InvalidOperationException) { } // Console closing.
                }
            }

            private void releaseIdleKeyerMox()
            {
                lock (_lockObj)
                {
                    if (!_keyerPressed && captureDirectKeyerMoxReleaseLocked())
                        releaseDirectKeyerMox();
                }
            }

            private void cancelKeyerReleaseScheduleLocked()
            {
                _keyerReleasePending = false;
                _keyerReleaseAtTicks = -1;
                _keyerScheduleEvent.Set();
            }

            private bool isCwTargetAvailableLocked(int rx)
            {
                if (rx != 1) return true;
                return InvokeOnConsole(c => c.RX2Enabled, false);
            }

            private bool selectCwTargetLocked(int rx)
            {
                return InvokeOnConsole(c =>
                {
                    if (rx == 1)
                    {
                        if (!c.RX2Enabled)
                            return false;

                        if (!c.VFOBTX)
                            c.VFOBTX = true;

                        return true;
                    }

                    if (c.RX2Enabled && c.VFOBTX)
                        c.VFOATX = true;

                    return true;
                }, false);
            }

            private void ensureTerminalTciPttLocked()
            {
                if (_activeOperation == null) return;
                if (!isTerminalEnabledLocked(_activeOperation.Rx)) return;
                if (_terminalTciPttAsserted)
                {
                    _terminalTciPttRx = _activeOperation.Rx;
                    return;
                }

                // MW0LGE(ai) Check for cancellation on the UI thread before asserting PTT.
                if (InvokeOnConsole(c =>
                {
                    if (!c.CanTransmitCWX || c.TCIPTT) return false;
                    c.TCIPTT = true;
                    return true;
                }, false))
                {
                    _terminalTciPttAsserted = true;
                    _terminalTciPttRx = _activeOperation.Rx;
                }
            }

            private void releaseTerminalTciPttIfOwnedLocked()
            {
                if (_terminalTciPttAsserted)
                    _server._console.ReleaseCwTerminalPTT(); // MW0LGE(ai)

                _terminalTciPttAsserted = false;
                _terminalTciPttRx = -1;
                _releaseTerminalTciPttWhenIdle = false;
            }

            private bool isTerminalEnabledLocked(int rx)
            {
                return rx >= 0 && rx < _terminalEnabledByRx.Length && _terminalEnabledByRx[rx];
            }

            private bool isAnyTerminalEnabledLocked()
            {
                for (int i = 0; i < _terminalEnabledByRx.Length; i++)
                {
                    if (_terminalEnabledByRx[i])
                        return true;
                }

                return false;
            }

            private bool beginDirectKeyerLocked()
            {
                if (!InvokeOnConsole(c => c.CanTransmitCWX, false))
                    return false;

                if (!ensureDirectKeyerMoxLocked())
                    return false;

                if (setDirectKeyerState(true))
                    return true;

                bool shouldReleaseDirectKeyerMox = captureDirectKeyerMoxReleaseLocked();
                if (shouldReleaseDirectKeyerMox)
                    releaseDirectKeyerMox();

                return false;
            }

            private bool ensureDirectKeyerMoxLocked()
            {
                BreakIn breakInMode = InvokeOnConsole(c => c.CurrentBreakInMode, BreakIn.Manual);
                if (breakInMode != BreakIn.Semi)
                {
                    _keyerAssertedMox = false;
                    return true;
                }

                bool alreadyMox = InvokeOnConsole(c => c.MOX, false);
                if (alreadyMox) return true; // MW0LGE(ai) A scheduled MOX release may still be pending.

                bool externalTciPtt = InvokeOnConsole(c => c.TCIPTT, false);
                bool moxActive = InvokeOnConsole(c =>
                {
                    if (!c.MOX)
                        c.MOX = true;
                    return c.MOX;
                }, false);

                _keyerAssertedMox = moxActive && !externalTciPtt;
                return moxActive;
            }

            private bool captureDirectKeyerMoxReleaseLocked()
            {
                bool releaseDirectKeyerMox = _keyerAssertedMox;
                _keyerAssertedMox = false;
                return releaseDirectKeyerMox;
            }

            private void releaseDirectKeyerMox()
            {
                InvokeOnConsole(c =>
                {
                    if (c.MOX && !c.TCIPTT)
                        c.MOX = false;
                    return 0;
                }, 0);
            }

            private bool waitForScheduledKeyerRelease(long releaseAtTicks)
            {
                while (true)
                {
                    long remainingTicks = releaseAtTicks - _keyerStopwatch.ElapsedTicks;
                    if (remainingTicks <= 0)
                        return true;

                    double remainingMs = stopwatchTicksToMilliseconds(remainingTicks);

                    if (remainingMs > 2.0)
                    {
                        int waitMs = Math.Max(1, (int)Math.Floor(remainingMs) - 1);
                        if (_keyerScheduleEvent.WaitOne(waitMs))
                            return false;
                    }
                    else
                    {
                        Thread.SpinWait(128);
                    }
                }
            }

            private static long millisecondsToStopwatchTicks(int durationMs)
            {
                if (durationMs <= 0) return 0;
                return (long)Math.Round((durationMs / 1000.0) * Stopwatch.Frequency, MidpointRounding.AwayFromZero);
            }

            private static double stopwatchTicksToMilliseconds(long ticks)
            {
                return (ticks * 1000.0) / Stopwatch.Frequency;
            }

            private static bool setDirectKeyerState(bool pressed)
            {
                try
                {
                    NetworkIO.SetCWX(pressed ? 1 : 0);
                    NetworkIO.SendHighPriority(1);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            private T InvokeOnConsole<T>(Func<Console, T> action, T defaultValue)
            {
                Console c = _server._console;
                if (c == null || c.IsDisposed) return defaultValue;

                try
                {
                    if (c.InvokeRequired)
                        return (T)c.Invoke(action, c);

                    return action(c);
                }
                catch
                {
                    return defaultValue;
                }
            }

            private void InvokeOnConsole(Action<Console> action)
            {
                Console c = _server._console;
                if (c == null || c.IsDisposed) return;

                try
                {
                    if (c.InvokeRequired)
                        c.Invoke(action, c);
                    else
                        action(c);
                }
                catch
                {
                }
            }
        }
        #endregion
    }
}
