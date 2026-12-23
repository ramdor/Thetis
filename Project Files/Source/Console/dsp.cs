/*  wdsp.cs

This file is part of a program that implements a Software-Defined Radio.

Copyright (C) 2013-2017 Warren Pratt, NR0V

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

namespace Thetis
{
    using System;
    using System.Runtime.InteropServices;

    unsafe class WDSP
	{

        #region WDSP method definitions

        [DllImport("wdsp.dll", EntryPoint = "OpenChannel", CallingConvention = CallingConvention.Cdecl)]
        public static extern int OpenChannel(int channel, int in_size, int dsp_size, int input_samplerate, int dsp_rate, int output_samplerate, int type, int state, double tdelayup, double tslewup, double tdelaydown, double tslewdown, int bfo);

        [DllImport("wdsp.dll", EntryPoint = "CloseChannel", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CloseChannel(int channel);

        [DllImport("wdsp.dll", EntryPoint = "SetInputBuffsize", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetInputBuffsize(int channel, int in_size);

        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int CMSetDSP(int channel, int size, int rate);

        public static bool SetDSPBuffsize(int channel, int size)
        {
            int rc = CMSetDSP(channel, size, 0);
            // MW0LGE(ai)
            if (rc < 0) Audio.console?.DspWarning(cmaster.CMChannelStatus() < 0 ?
                $"WDSP recovery failed. Channel {channel} remains off." :
                $"WDSP channel {channel} rejected DSP size {size} ({rc}).");
            return rc >= 0;
        }

        [DllImport("wdsp.dll", EntryPoint = "SetInputSamplerate", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetInputSamplerate(int channel, int rate);

        public static void SetDSPSamplerate(int channel, int rate)
        {
            int rc = CMSetDSP(channel, 0, rate);
            if (rc < 0) throw new InvalidOperationException(cmaster.CMChannelStatus() < 0 ?
                $"WDSP recovery failed. Channel {channel} remains off." :
                $"WDSP channel {channel} rejected {rate} Hz ({rc})");
        }

        [DllImport("wdsp.dll", EntryPoint = "SetOutputSamplerate", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetOutputSamplerate(int channel, int rate);

        [DllImport("wdsp.dll", EntryPoint = "SetAllRates", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetAllRates(int channel, int in_rate, int dsp_rate, int out_rate);

        [DllImport("ChannelMaster.dll", EntryPoint = "CMSetChannelState", CallingConvention = CallingConvention.Cdecl)]
        private static extern int CMSetChannelState(int channel, int state, int dmode);

        // MW0LGE(ai) 0 and 1 are valid previous states.
        public static int SetChannelState(int channel, int state, int dmode)
        {
            int previous = CMSetChannelState(channel, state, dmode);
            if (previous < 0)
            {
                string message = $"WDSP channel {channel} failed to turn {(state == 1 ? "on" : "off")} ({previous}).";
                if (Audio.console != null) Audio.console.DspWarning(message);
                else System.Diagnostics.Trace.TraceWarning(message);
            }
            return previous;
        }

        [DllImport("wdsp.dll", EntryPoint = "SetChannelTDelayUp", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetChannelTDelayUp(int channel, double time);

        [DllImport("wdsp.dll", EntryPoint = "SetChannelTSlewUp", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetChannelTSlewUp(int channel, double time);

        [DllImport("wdsp.dll", EntryPoint = "SetChannelTDelayDown", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetChannelTDelayDown(int channel, double time);

        [DllImport("wdsp.dll", EntryPoint = "SetChannelTSlewDown", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetChannelTSlewDown(int channel, double time);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAuSlewTime", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAuSlewTime(int channel, double time);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAMode", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetRXAModeNative(int channel, int mode);

        // MW0LGE(ai) Mode 12 means WBFM on receive and AM_LSB on transmit.
        public static void SetRXAMode(int channel, DSPMode mode, bool broadcast = false)
        {
            int receiveMode = mode == DSPMode.AM_LSB || mode == DSPMode.AM_USB ? (int)DSPMode.AM : (int)mode;
            SetRXAModeNative(channel, broadcast && mode == DSPMode.FM ? 12 : receiveMode);
        }

        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAWBFMdmph(int channel, int run, int continent);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAWBFMSQThreshold(int channel, double threshold);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetRXAWBFMSignalQuality(int channel);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetRXAWBFMStereoIndicator(int channel);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAMode(int channel, DSPMode mode);

        [DllImport("wdsp.dll", EntryPoint = "fexchange0", CallingConvention = CallingConvention.Cdecl)]
        public static extern void fexchange0 (int channel, double* Cin, double* Cout, int* error);

        [DllImport("wdsp.dll", EntryPoint = "fexchange2", CallingConvention = CallingConvention.Cdecl)]
        public static extern void fexchange2(int channel, float* Iin, float* Qin, float* Iout, float* Qout, int* error);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCMode(int channel, AGCMode mode);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCFixed", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCFixed(int channel, double fixed_agc);

        [DllImport("wdsp.dll", EntryPoint = "GetRXAAGCTop", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetRXAAGCTop(int channel, double* max_agc);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCTop", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCTop(int channel, double max_agc);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCAttack", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCAttack(int channel, int attack);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCDecay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCDecay(int channel, int decay);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCHang", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCHang(int channel, int hang);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCSlope", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCSlope(int channel, int slope);

        [DllImport("wdsp.dll", EntryPoint = "GetRXAAGCHangThreshold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetRXAAGCHangThreshold(int channel, int* hangthreshold);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCHangThreshold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCHangThreshold(int channel, int hangthreshold);

        [DllImport("wdsp.dll", EntryPoint = "GetRXAAGCThresh", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetRXAAGCThresh(int channel, double* thresh, double size, double rate);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCThresh", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCThresh(int channel, double thresh, double size, double rate);

        [DllImport("wdsp.dll", EntryPoint = "GetRXAAGCHangLevel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetRXAAGCHangLevel(int channel, double* hanglevel);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAGCHangLevel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAGCHangLevel(int channel, double hanglevel);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAALCDecay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAALCDecay(int channel, int decay);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAALCMaxGain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAALCMaxGain(int channel, double maxgain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAMDSBMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAMDSBMode(int channel, int sbmode);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAMDFadeLevel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAMDFadeLevel(int channel, int fadelevel);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAMSQRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAMSQRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAMSQThreshold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAMSQThreshold(int channel, double threshold);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAAMSQMaxTail", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAAMSQMaxTail(int channel, double tail);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAAMCarrierLevel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAAMCarrierLevel(int channel, double carrier);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANFRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFVals", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANFVals(int channel, int taps, int delay, double gain, double leak);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFTaps", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANFTaps(int channel, int taps);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFDelay", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANFDelay(int channel, int delay);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFGain", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANFGain(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFLeakage", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANFLeakage(int channel, double leakage);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANFPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANFPosition(int channel, int position);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANRRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRVals", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANRVals(int channel, int taps, int delay, double gain, double leak);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRTaps", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANRTaps(int channel, int taps);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRDelay", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANRDelay(int channel, int delay);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRGain", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANRGain(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRLeakage", CallingConvention = CallingConvention.Cdecl)]
        public extern static void SetRXAANRLeakage(int channel, double leakage);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAANRPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAANRPosition(int channel, int position);

        [DllImport("wdsp.dll", EntryPoint = "SetRXABandpassFreqs", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXABandpassFreqs(int channel, double low, double high);

        [DllImport("wdsp.dll", EntryPoint = "SetRXABandpassWindow", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXABandpassWindow(int channel, int wintype);

        [DllImport("wdsp.dll", EntryPoint = "SetTXABandpassFreqs", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXABandpassFreqs(int channel, double low, double high);

        [DllImport("wdsp.dll", EntryPoint = "SetTXABandpassWindow", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXABandpassWindow(int channel, int wintype);

        [DllImport("wdsp.dll", EntryPoint = "SetRXACBLRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXACBLRun(int channel, bool run);

        

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFIRRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFIRRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACompressorRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACompressorRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACompressorGain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACompressorGain(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAosctrlRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAosctrlRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRRun(int channel, int run);

        // MW0LGE(ai) WDSP 2.2.0
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXANNRRun(int channel, int run);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetRXANNRModel(int channel, int slot);

        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetRXANNRModel(int channel);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXANNRMaskFloor(int channel, double floor);
        // MW0LGE(ai) WDSP 2.2.0 EQ endpoint behaviour.
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEQCtfmode(int channel, int mode);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAEQCtfmode(int channel, int mode);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEQCurve(int channel, int degree, int weighted, int knots);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEQWeights(int channel, int count, double* weights);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetRXAEQDraw(int channel, [Out] double[] x, [Out] double[] y);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAEQCurve(int channel, int degree, int weighted, int knots);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAEQWeights(int channel, int count, double* weights);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetTXAEQDraw(int channel, [Out] double[] x, [Out] double[] y);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPCompCurve(int channel, int degree, int weighted, int knots);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPCompWeights(int channel, int count, double* weights);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetTXACFCOMPCompDraw(int channel, [Out] double[] x, [Out] double[] y);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPeqCurve(int channel, int degree, int weighted, int knots);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPeqWeights(int channel, int count, double* weights);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetTXACFCOMPPeqDraw(int channel, [Out] double[] x, [Out] double[] y);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetTXACFCOMPFFTSize(int channel, int size);

        public static string VersionString
        {
            get
            {
                int v = GetWDSPVersion();
                return $"{v / 100}.{v / 10 % 10}.{v % 10}";
            }
        }

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRPosition(int channel, int position);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRgainMethod", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRgainMethod(int channel, int method);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRnpeMethod", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRnpeMethod(int channel, int method);

        //post processing - page 55-57 v1.27 manual
        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRaeRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRaeRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRpost2Run", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRpost2Run(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRpost2Nlevel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRpost2Nlevel(int channel, double nlevel);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRpost2Factor", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRpost2Factor(int channel, double factor);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRpost2Rate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRpost2Rate(int channel, double tc);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRpost2Taper", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRpost2Taper(int channel, int taper);
        //end post processing

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRtrainZetaThresh", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRtrainZetaThresh(int channel, double thresh);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEMNRtrainT2", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEMNRtrainT2(int channel, double t2);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAEQRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEQRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAEQRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAEQRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAGrphEQ", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAGrphEQ(int channel, int* ptr);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAGrphEQ", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAGrphEQ(int channel, int* ptr);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAGrphEQ10", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAGrphEQ10(int channel, int* ptr);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAGrphEQ10", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAGrphEQ10(int channel, int* ptr);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMDeviation", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMDeviation(int channel, double deviation);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMSQRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMSQRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMSQThreshold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMSQThreshold(int channel, double threshold);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMLimRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMLimRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMLimGain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMLimGain(int channel, double gaindB);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAFMAFFilter", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAFMAFFilter(int channel, double low, double high);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAFMAFFilter", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAFMAFFilter(int channel, double low, double high);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAFMDeviation", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAFMDeviation(int channel, double deviation);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAFMEmphPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAFMEmphPosition(int channel, bool position);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACTCSSRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACTCSSRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACTCSSFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACTCSSFreq(int channel, double freq_hz);

        [DllImport("wdsp.dll", EntryPoint = "SetRXACTCSSRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXACTCSSRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXACTCSSFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXACTCSSFreq(int channel, double freq_hz);

        [DllImport("wdsp.dll", EntryPoint = "SetTXALevelerTop", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXALevelerTop(int channel, double maxgain);

        [DllImport("wdsp.dll", EntryPoint = "SetTXALevelerDecay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXALevelerDecay(int channel, int decay);

        [DllImport("wdsp.dll", EntryPoint = "SetTXALevelerSt", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXALevelerSt(int channel, bool state);

        [DllImport("wdsp.dll", EntryPoint = "GetRXAMeter", CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetRXAMeter(int channel, rxaMeterType meter);

        [DllImport("wdsp.dll", EntryPoint = "GetTXAMeter", CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetTXAMeter(int channel, txaMeterType meter);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPanelRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPanelRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPanelSelect", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPanelSelect(int channel, int select);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPanelGain1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPanelGain1(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPanelPan", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPanelPan(int channel, double pan);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPanelBinaural", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPanelBinaural(int channel, bool bin);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPanelRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPanelRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPanelGain1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPanelGain1(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAShiftFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAShiftFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASpectrum", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASpectrum(int channel, int flag, int disp, int ss, int LO);

        [DllImport("wdsp.dll", EntryPoint = "TXAGetSpecF1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXAGetSpecF1(int channel, float* results);

        [DllImport("wdsp.dll", EntryPoint = "RXAGetaSipF", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXAGetaSipF(int channel, float* results, int size);

        [DllImport("wdsp.dll", EntryPoint = "RXAGetaSipF1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXAGetaSipF1(int channel, float* results, int size);

        [DllImport("wdsp.dll", EntryPoint = "TXASetSipPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXASetSipPosition(int channel, int pos);

        [DllImport("wdsp.dll", EntryPoint = "TXASetSipMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXASetSipMode(int channel, int mode);

        [DllImport("wdsp.dll", EntryPoint = "TXASetSipDisplay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXASetSipDisplay(int channel, int disp);

        [DllImport("wdsp.dll", EntryPoint = "TXAGetaSipF", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXAGetaSipF(int channel, float* results, int size);

        [DllImport("wdsp.dll", EntryPoint = "TXAGetaSipF1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXAGetaSipF1(int channel, float* results, int size);

        [DllImport("wdsp.dll", EntryPoint = "create_resampleFV", CallingConvention = CallingConvention.Cdecl)]
        public static extern void* create_resampleFV(int in_rate, int out_rate);

        [DllImport("wdsp.dll", EntryPoint = "xresampleFV", CallingConvention = CallingConvention.Cdecl)]
        public static extern void xresampleFV(float* input, float* output, int numsamps, int* outsamps, void* ptr);

        [DllImport("wdsp.dll", EntryPoint = "destroy_resampleFV", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_resampleFV(void* ptr);

        [DllImport("wdsp.dll", EntryPoint = "WDSPwisdom", CallingConvention = CallingConvention.Cdecl)]
        public static extern int WDSPwisdom(string directory);
        // MW0LGE(ai) WDSP owns this string.
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr wisdom_get_status();
        public static string WisdomStatus => Marshal.PtrToStringAnsi(wisdom_get_status());

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenMode(int channel, int mode);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenToneMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenToneMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenToneFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenNoiseMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenNoiseMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenSweepMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenSweepMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenSweepFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenSweepFreq(int channel, double freq1, double freq2);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAPreGenSweepRate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAPreGenSweepRate(int channel, double rate);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenMode(int channel, int mode);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenToneMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenToneMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenToneFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenNoiseMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenNoiseMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenSweepMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenSweepMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenSweepFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenSweepFreq(int channel, double freq1, double freq2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenSweepRate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenSweepRate(int channel, double rate);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenSawtoothMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenSawtoothMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenSawtoothFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenSawtoothFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenTriangleMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenTriangleMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenTriangleFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenTriangleFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenPulseMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenPulseMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenPulseFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenPulseFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenPulseDutyCycle", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenPulseDutyCycle(int channel, double dc);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenPulseToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenPulseToneFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPreGenPulseTransition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPreGenPulseTransition(int channel, double transtime);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenMode(int channel, int mode);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenToneFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenToneMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenToneMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTMag(int channel, double mag1, double mag2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTFreq(int channel, double freq1, double freq2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenSweepMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenSweepMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenSweepFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenSweepFreq(int channel, double freq1, double freq2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenSweepRate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenSweepRate(int channel, double rate);

        // post tune pulse
        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseMag(int channel, double mag);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseDutyCycle", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseDutyCycle(int channel, double dc);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseToneFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseTransition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseTransition(int channel, double transtime);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenPulseIQout", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenPulseIQout(int channel, int IQout);
        //

        // post two tone pulse
        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseMag", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseMag(int channel, double mag1, double mag2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseFreq(int channel, double freq1);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseDutyCycle", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseDutyCycle(int channel, double dc);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseToneFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseToneFreq(int channel, double freq1, double freq2);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseTransition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseTransition(int channel, double transtime);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPostGenTTPulseIQout", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPostGenTTPulseIQout(int channel, int IQout);
        //

        [DllImport("wdsp.dll", EntryPoint = "GetWDSPVersion", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetWDSPVersion();

        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetWDSPBuildInfo(System.Text.StringBuilder info, int size);

        // diversity

        [DllImport("wdsp.dll", EntryPoint = "create_divEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void create_divEXT(int id, int run, int nr, int size);

        [DllImport("wdsp.dll", EntryPoint = "destroy_divEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_divEXT (int id);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTDIVRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTDIVRun(int id, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTDIVNr", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTDIVNr (int id, int nr);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTDIVOutput", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTDIVOutput (int id, int output);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTDIVRotate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTDIVRotate(int id, int nr, double* Irotate, double* Qrotate);

        // MW0LGE(ai) WDSP 2.2.0 diversity auto-null
        [DllImport("wdsp.dll", EntryPoint = "SetEXTDIVAutoNull", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTDIVAutoNull(int id, int anull_id);

        [DllImport("wdsp.dll", EntryPoint = "create_anullEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void create_anullEXT(int id, int run, int nr, int reference, int rate);

        [DllImport("wdsp.dll", EntryPoint = "destroy_anullEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_anullEXT(int id);

        [DllImport("wdsp.dll", EntryPoint = "flush_anullEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void flush_anullEXT(int id);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLRun(int id, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLNr", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLNr(int id, int nr, int reference);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLSamplerate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLSamplerate(int id, int rate);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLPassband", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLPassband(int id, double low, double high);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLShift", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLShift(int id, double shift);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLNNRModel", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLNNRModel(int id, int slot);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLMode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLMode(int id, int mode);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLAcquire", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLAcquire(int id);

        [DllImport("wdsp.dll", EntryPoint = "SetEXTANULLHold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANULLHold(int id, int hold);

        [DllImport("wdsp.dll", EntryPoint = "GetEXTANULLInfo", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetEXTANULLInfo(int id, [Out] double[] info);

        [DllImport("wdsp.dll", EntryPoint = "GetEXTANULLSearchInfo", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetEXTANULLSearchInfo(int id, [Out] double[] info);

        // eer

        [DllImport("wdsp.dll", EntryPoint = "create_eerEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void create_eerEXT(int id, int run, int size, int rate, double mgain, double pgain, bool rundelays, double mdelay, double pdelay, int amiq);

        [DllImport("wdsp.dll", EntryPoint = "destroy_eerEXT", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_eerEXT(int id);


        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERRun(int id, bool run);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERAMIQ", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERAMIQ(int id, bool amiq);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERMgain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERMgain (int id, double gain);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERPgain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERPgain(int id, double gain);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERRunDelays", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERRunDelays(int id, bool run);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERMdelay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERMdelay(int id, double delay);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERPdelay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERPdelay(int id, double delay);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERSize", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERSize(int id, int size);

        [DllImport("ChannelMaster.dll", EntryPoint = "SetEERSamplerate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEERSamplerate(int id, int rate);

        // apf

        [DllImport("wdsp.dll", EntryPoint = "SetRXASPCWRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASPCWRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASPCWFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASPCWFreq(int channel, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASPCWBandwidth", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASPCWBandwidth(int channel, double bw);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASPCWGain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASPCWGain(int channel, double gain);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASPCWSelection", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASPCWSelection(int channel, int selection);

        // dolly filter

        [DllImport("wdsp.dll", EntryPoint = "SetRXAmpeakRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAmpeakRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAmpeakFilFreq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAmpeakFilFreq(int channel, int fil, double freq);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAmpeakFilBw", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAmpeakFilBw(int channel, int fil, double bw);

        [DllImport("wdsp.dll", EntryPoint = "SetRXAmpeakFilGain", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAmpeakFilGain(int channel, int fil, double gain);

        // snba

        [DllImport("wdsp.dll", EntryPoint = "SetRXASNBARun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASNBARun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASNBAk1", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASNBAk1(int channel, double k1);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASNBAk2", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASNBAk2(int channel, double k2);

        // notched bandpass

        [DllImport("wdsp.dll", EntryPoint = "RXANBPAddNotch", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RXANBPAddNotch(int channel, int notch, double fcenter, double fwidth, bool active);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPGetNotch", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RXANBPGetNotch(int channel, int notch, double* fcenter, double* fwidth, int* active);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPDeleteNotch", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RXANBPDeleteNotch(int channel, int notch);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPEditNotch", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RXANBPEditNotch(int channel, int notch, double fcenter, double fwidth, bool active);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPGetNumNotches", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPGetNumNotches(int channel, int* nnotches);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetTuneFrequency", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetTuneFrequency(int channel, double tunefreq);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetShiftFrequency", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetShiftFrequency(int channel, double shift);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetNotchesRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetNotchesRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetFreqs", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetFreqs(int channel, double flow, double fhigh);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetWindow", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetWindow(int channel, int wintype);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPGetMinNotchWidth", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPGetMinNotchWidth(int channel, double* minwidth);

        [DllImport("wdsp.dll", EntryPoint = "RXANBPSetAutoIncrease", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXANBPSetAutoIncrease(int channel, bool autoincr);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASNBAOutputBandwidth", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASNBAOutputBandwidth(int channel, double flow, double fhigh);

        [DllImport("wdsp.dll", EntryPoint = "RXASetMP", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RXASetMP(int channel, bool mp);

        [DllImport("wdsp.dll", EntryPoint = "TXASetMP", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TXASetMP(int channel, bool mp);

        [DllImport("wdsp.dll", EntryPoint = "RXASetNC", CallingConvention = CallingConvention.Cdecl)]
        public static extern int RXASetNC(int channel, int nc);

        [DllImport("wdsp.dll", EntryPoint = "TXASetNC", CallingConvention = CallingConvention.Cdecl)]
        public static extern int TXASetNC(int channel, int nc);

        // cfcomp
        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPprofile", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPprofile(int channel, int nfreqs, double* F, double* G, double* E);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPPosition", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPosition(int channel, int pos);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPPrecomp", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPrecomp(int channel, double precomp);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPPeqRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPeqRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXACFCOMPPrePeq", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXACFCOMPPrePeq(int channel, double prepeq);

        // phrot
        [DllImport("wdsp.dll", EntryPoint = "SetTXAPHROTRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTRun(int channel, int run);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPHROTCorner", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTCorner(int channel, double corner);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPHROTNstages", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTNstages(int channel, int nstages);

        [DllImport("wdsp.dll", EntryPoint = "SetTXAPHROTReverse", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTReverse(int channel, int reverse);

        // MW0LGE(ai) Phase rotator optimisation and ALC
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTAutoMode(int channel, int run);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAPHROTAutoReset(int channel);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetTXAPHROTAsymmetry(int channel, out double inPos, out double inNeg, out double inRatio,
            out double outPos, out double outNeg, out double outRatio, out double frequency, out double step);
        [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAALCTruePeak(int channel, int run);

        // TXEQ
        [DllImport("wdsp.dll", EntryPoint = "SetTXAEQProfile", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetTXAEQProfile(int channel, int nfreqs, double* F, double* G);

        // RXEQ
        [DllImport("wdsp.dll", EntryPoint = "SetRXAEQProfile", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXAEQProfile(int channel, int nfreqs, double* F, double* G);


        // GetTXACFCOMPDisplayCompression
        [DllImport("wdsp.dll", EntryPoint = "GetTXACFCOMPDisplayCompression", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetTXACFCOMPDisplayCompression(int channel, double* comp_values, int* ready);

        // SSQL
        [DllImport("wdsp.dll", EntryPoint = "SetRXASSQLThreshold", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASSQLThreshold(int channel, double threshold);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASSQLRun", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASSQLRun(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASSQLTauMute", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASSQLTauMute(int channel, double tau_mute);

        [DllImport("wdsp.dll", EntryPoint = "SetRXASSQLTauUnMute", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetRXASSQLTauUnMute(int channel, double tau_unmute);

        // filter characteristics utility
        [DllImport("wdsp.dll", EntryPoint = "create_bfcu", CallingConvention = CallingConvention.Cdecl)]
        public static extern int create_bfcu(int id, int min_size, int max_size, double rate, double corner, int points);

        [DllImport("wdsp.dll", EntryPoint = "getFilterCorners", CallingConvention = CallingConvention.Cdecl)]
        public static extern void getFilterCorners(int id, int* lower_index, int* upper_index);

        [DllImport("wdsp.dll", EntryPoint = "getFilterCurve", CallingConvention = CallingConvention.Cdecl)]
        public static extern void getFilterCurve(int id, int size, int w_type, int index_low, int index_high, double* segment);

        [DllImport("wdsp.dll", EntryPoint = "destroy_bfcu", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_bfcu(int id);

        //

        // WDSP peak display bin
        [DllImport("wdsp.dll", EntryPoint = "SetupDetectMaxBin", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetupDetectMaxBin(int run, int disp, int ss, int LO, double rate, double fLow, double fHigh, double tau, int frame_rate);

        [DllImport("wdsp.dll", EntryPoint = "GetDetectMaxBin", CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetDetectMaxBin(int disp);
        //

        #endregion

        #region Enums

        public enum MeterType
        {
            SIGNAL_STRENGTH = 0,
            AVG_SIGNAL_STRENGTH,
            ADC_REAL,
            ADC_IMAG,
            AGC_GAIN,
            MIC,
            PWR,
            ALC,
            EQ,
            LEVELER,
            COMP,
            CPDR,
            ALC_G,
            LVL_G,
            MIC_PK,
            ALC_PK,
            EQ_PK,
            LEVELER_PK,
            COMP_PK,
            CPDR_PK,
            CFC_PK,
            CFC_G,
            AGC_PK, // MW0LGE [2.9.0.7] added pk + av + last
            AGC_AV,
            CFC_AV, // MW0LGE [2.9.0.7] added av
            METERTYPE_LAST
        }

        public enum rxaMeterType
        {
            RXA_S_PK,
            RXA_S_AV,
            RXA_ADC_PK,
            RXA_ADC_AV,
            RXA_AGC_GAIN,
            RXA_AGC_PK,
            RXA_AGC_AV,
            RXA_METERTYPE_LAST
        };

        public enum txaMeterType
        {
            TXA_MIC_PK,
            TXA_MIC_AV,
            TXA_EQ_PK,
            TXA_EQ_AV,
            TXA_LVLR_PK,
            TXA_LVLR_AV,
            TXA_LVLR_GAIN,
            TXA_CFC_PK,
            TXA_CFC_AV,
            TXA_CFC_GAIN,
            TXA_COMP_PK,
            TXA_COMP_AV,
            TXA_ALC_PK,
            TXA_ALC_AV,
            TXA_ALC_GAIN,
            TXA_OUT_PK,
            TXA_OUT_AV,
            TXA_METERTYPE_LAST
        };

        #endregion


        #region wdsp map methods

        public static int id(uint thread, uint subrx)
        {	// (thread, subrx) => channel mapping
            switch (2 * thread + subrx)
            {
                case 0:
                    return  0;	        // rx0, subrx0
                case 1:
                    return  1;	        // rx0, subrx1
                case 2:
                    return cmaster.CMsubrcvr * cmaster.CMrcvr;	// txa
                case 3:
                    return cmaster.CMsubrcvr * cmaster.CMrcvr;	// txa
                case 4:
                    return  2;	        // rx1, subrx0
                case 5:
                    return  3;	        // rx1, subrx1
                default:
                    return -1;	        // error
            }
        }

        public static float CalculateRXMeter (uint thread, uint subrx, MeterType MT)
        {
	        int channel = id(thread, subrx);
	        double val;
	        switch (MT)
	        {
	        case MeterType.SIGNAL_STRENGTH:
		        val = GetRXAMeter (channel, rxaMeterType.RXA_S_PK);
		        break;
	        case MeterType.AVG_SIGNAL_STRENGTH:
                val = GetRXAMeter(channel, rxaMeterType.RXA_S_AV);
		        break;
	        case MeterType.ADC_REAL:  // MW0LGE [2.9.0.7] not sure how these are real + imaginary values, they are ADC peak, and ADC average, according to rxa.c and rxa.h
                val = GetRXAMeter(channel, rxaMeterType.RXA_ADC_PK); // input peak MW0LGE [2.9.0.7]
                    break;
	        case MeterType.ADC_IMAG:
                //val = GetRXAMeter(channel, rxaMeterType.RXA_ADC_PK);
                val = GetRXAMeter(channel, rxaMeterType.RXA_ADC_AV); // input average MW0LGE [2.9.0.7]
                    break;
	        case MeterType.AGC_GAIN:
                val = GetRXAMeter(channel, rxaMeterType.RXA_AGC_GAIN);
		        break;
            case MeterType.AGC_PK:
                val = GetRXAMeter(channel, rxaMeterType.RXA_AGC_PK);
                break;
            case MeterType.AGC_AV:
                val = GetRXAMeter(channel, rxaMeterType.RXA_AGC_AV);
                break;
            default:
		        val = -400.0;
		        break;
	        }
	        return (float)val;
        }

        private static double alcgain = 3.0;
        public static double ALCGain
        {
            get { return alcgain; }
            set
            { 
                alcgain = value;
            }
        }

        public static float CalculateTXMeter (uint thread, MeterType MT)
        {
            int channel = cmaster.CMsubrcvr * cmaster.CMrcvr;   // txachannel
	        double val;
	        switch (MT)
	        {
	        case MeterType.MIC:
                val = GetTXAMeter(channel, txaMeterType.TXA_MIC_AV);
		        break;
	        case MeterType.PWR:
                val = GetTXAMeter(channel, txaMeterType.TXA_OUT_PK);
		        break;
	        case MeterType.ALC:
                val = GetTXAMeter(channel, txaMeterType.TXA_ALC_AV);
		        break;
	        case MeterType.EQ:
                val = GetTXAMeter(channel, txaMeterType.TXA_EQ_AV);
		        break;
	        case MeterType.LEVELER:
                val = GetTXAMeter(channel, txaMeterType.TXA_LVLR_AV);
		        break;
	        case MeterType.COMP:
                val = GetTXAMeter(channel, txaMeterType.TXA_COMP_AV);
		        break;
	        case MeterType.CPDR:
                val = GetTXAMeter(channel, txaMeterType.TXA_COMP_AV);
		        break;
	        case MeterType.ALC_G:
                val = GetTXAMeter(channel, txaMeterType.TXA_ALC_GAIN) + alcgain;
		        break;
	        case MeterType.LVL_G:
                val = GetTXAMeter(channel, txaMeterType.TXA_LVLR_GAIN);
		        break;
	        case MeterType.MIC_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_MIC_PK);
		        break;
	        case MeterType.ALC_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_ALC_PK);
		        break;
	        case MeterType.EQ_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_EQ_PK);
		        break;
	        case MeterType.LEVELER_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_LVLR_PK);
		        break;
	        case MeterType.COMP_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_COMP_PK);
		        break;
	        case MeterType.CPDR_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_COMP_PK);
		        break;
            case MeterType.CFC_PK:
                val = GetTXAMeter(channel, txaMeterType.TXA_CFC_PK);
                break;
            case MeterType.CFC_G:
                val = GetTXAMeter(channel, txaMeterType.TXA_CFC_GAIN);
                break;
            case MeterType.CFC_AV:
                val = GetTXAMeter(channel, txaMeterType.TXA_CFC_AV);
                break;
            default:
		        val = -400.0;
		        break;
	        }
	        return -(float)val;
        }

        #endregion
    }
}
