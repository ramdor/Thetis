/*
*
* Copyright (C) 2010-2018  Doug Wigley 
* 
* This program is free software; you can redistribute it and/or modify
* it under the terms of the GNU General Public License as published by
* the Free Software Foundation; either version 2 of the License, or
* (at your option) any later version.
*
* This program is distributed in the hope that it will be useful,
* but WITHOUT ANY WARRANTY; without even the implied warranty of
* MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
* GNU General Public License for more details.
*
* You should have received a copy of the GNU General Public License
* along with this program; if not, write to the Free Software
* Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace Thetis
{
    public class SpecRX
    {
        private const int NUM_RX_DISP = 8;
        private SpecHPSDR[] spec_rx;
        private readonly SpecHPSDR _rx1_display, _rx2_display, _tx_display; // MW0LGE(ai) Reuse the main analysers on display changes.

        public SpecRX()
        {
            spec_rx = new SpecHPSDR[NUM_RX_DISP];

            // MW0LGE(ai) Only the three main analysers can delegate Peak to DPX.
            int rx1 = cmaster.inid(0, 0), rx2 = cmaster.inid(0, 1), tx = cmaster.inid(1, 0);
            _rx1_display = spec_rx[rx1] = new SpecHPSDR(rx1) { DpxChannel = 0 };
            _rx2_display = spec_rx[rx2] = new SpecHPSDR(rx2) { DpxChannel = 1 };
            _tx_display = spec_rx[tx] = new SpecHPSDR(tx) { DpxChannel = 2 };
        }

        internal void SyncDisplayPeaks()
        {
            _rx1_display.SyncDisplayPeak();
            _rx2_display.SyncDisplayPeak();
            _tx_display.SyncDisplayPeak();
        }

        public SpecHPSDR GetSpecRX(int disp)
        {
            return spec_rx[disp];
        }
    }

    public class SpecHPSDR
    {
        private int disp;
        public SpecHPSDR(int d)
        {
            disp = d;
        }

        private bool update = false;
        public bool Update
        {
            get { return update; }
            set
            {
                update = value;
            }
        }

        private int spur_eliminationtion_ffts = 1;
        public int SpurEliminationFFTS
        {
            get { return spur_eliminationtion_ffts; }
            set
            {
                spur_eliminationtion_ffts = value;
            }
        }

        private int data_type = 1;
        public int DataType
        {
            get { return data_type; }
            set
            {
                data_type = value;
            }
        }

        private int fft_size = 4096;
        public int FFTSize
        {
            get { return fft_size; }
            set
            {
                fft_size = value;
                if (update) initAnalyzer();
            }
        }

        private int blocksize;
        public int BlockSize
        {
            get { return blocksize; }
            set
            {
                blocksize = value;
                if (update) initAnalyzer();
                if (disp == 0)
                    {
                        // cmaster.SetRCVRANBBuffsize(0, 0, blocksize);
                        // cmaster.SetRCVRANBBuffsize(2, 0, blocksize);
                        // cmaster.SetRCVRANBBuffsize(2, 1, blocksize);
                        // cmaster.SetRCVRNOBBuffsize(0, 0, blocksize);
                        // cmaster.SetRCVRNOBBuffsize(2, 0, blocksize);
                        // cmaster.SetRCVRNOBBuffsize(2, 1, blocksize);
                    // for (int i = 0; i < 3; i++)
                    // {
                        // SpecHPSDRDLL.SetEXTANBBuffsize(i, blocksize);
                        // SpecHPSDRDLL.SetEXTNOBBuffsize(i, blocksize);
                    // }
                    }
                if (disp == 1)
                {
                    // cmaster.SetRCVRANBBuffsize(0, 1, blocksize);
                    // cmaster.SetRCVRNOBBuffsize(0, 1, blocksize);
                    // SpecHPSDRDLL.SetEXTANBBuffsize(3, blocksize);
                    // SpecHPSDRDLL.SetEXTNOBBuffsize(3, blocksize);
                }

            }
        }

        private int window_type = 4;
        public int WindowType
        {
            get { return window_type; }
            set
            {
                window_type = value;
                if (update) initAnalyzer();
            }
        }

        private double kaiser_pi = 14.0;
        public double KaiserPi
        {
            get { return kaiser_pi; }
            set
            {
                kaiser_pi = value;
            }
        }

        private int overlap = 30000;
        public int Overlap
        {
            get { return overlap; }
            set
            {
                overlap = value;
            }
        }

        //private bool _use_clip = true;
        //public bool UseClip
        //{
        //    get { return _use_clip; }
        //    set
        //    {
        //        _use_clip = value;
        //        if (update) initAnalyzer();
        //    }
        //}

        private int clip = 0;
        public int Clip
        {
            get { return clip; }
            set
            {
                clip = value;
            }
        }

        private double span_clip_l = 0;
        public double SpanClipL
        {
            get { return span_clip_l; }
            set
            {
                span_clip_l = value;
            }
        }

        private double span_clip_h = 0;
        public double SpanClipH
        {
            get { return span_clip_h; }
            set
            {
                span_clip_h = value;
            }
        }

        private int pixels = 2048;
        public int Pixels
        {
            get { return pixels; }
            set
            {
                pixels = value;
                if (update) initAnalyzer();
            }
        }

        private int stitches = 1;
        public int Stitches
        {
            get { return stitches; }
            set
            {
                stitches = value;
            }
        }

        private int calibration_data_set = 0;
        public int CalibrationDataSet
        {
            get { return calibration_data_set; }
            set
            {
                calibration_data_set = value;
            }
        }

        private double span_min_freq = 0.0;
        public double SpanMinFreq
        {
            get { return span_min_freq; }
            set
            {
                span_min_freq = value;
            }
        }

        private double span_max_freq = 0.0;
        public double SpanMaxFreq
        {
            get { return span_max_freq; }
            set
            {
                span_max_freq = value;
            }
        }

        // MW0LGE(ai) Preserve the user's Peak setting for controls, CAT and events. DPX
        // needs fresh samples on both outputs, with the existing AVG selection applied.
        private readonly object _average_lock = new object();
        private bool average_on;
        private volatile bool peak_on, _wdsp_peak;
        internal int DpxChannel = -1;
        internal volatile int PeakRevision;
        internal bool WdspPeak => _wdsp_peak;

        private void applyAveraging()
        {
            bool native_peak = peak_on && !Display.DpxOwnsPeak(DpxChannel);
            bool discard_held = _wdsp_peak && peak_on && !native_peak;
            SpecHPSDRDLL.SetDisplayAverageMode(disp, 0, native_peak ? -1 : average_on ? av_mode : 0);
            SpecHPSDRDLL.SetDisplayAverageMode(disp, 1, native_peak ? -1 : average_on ? av_mode_wf : 0);
            if (discard_held) resetPixelBuffers();
            _wdsp_peak = native_peak;
        }

        internal void SyncDisplayPeak()
        {
            if (!peak_on) return;
            bool native_peak = !Display.DpxOwnsPeak(DpxChannel);
            if (_wdsp_peak == native_peak) return;
            lock (_average_lock) applyAveraging();
        }

        public bool AverageOn
        {
            get { return average_on; }
            set
            {
                lock (_average_lock)
                {
                    average_on = value;
                    applyAveraging();
                }
            }
        }

        public bool PeakOn
        {
            get { return peak_on; }
            set
            {
                lock (_average_lock)
                {
                    if (peak_on && !value) PeakRevision++;
                    peak_on = value;
                    applyAveraging();
                }
            }
        }

        void updateNormalizePan()
        {
            if (norm_oneHz_pan && (det_type_pan == 2 || det_type_pan == 3 || det_type_pan == 4))
                SpecHPSDRDLL.SetDisplayNormOneHz(disp, 0, true);
            else
                SpecHPSDRDLL.SetDisplayNormOneHz(disp, 0, false);
        }

        public double DisplayENB
        {
            get { return SpecHPSDRDLL.GetDisplayENB(disp); }
        }

        private int det_type_pan;
        public int DetTypePan
        {
            get { return det_type_pan; }
            set
            { 
                det_type_pan = value;
                SpecHPSDRDLL.SetDisplayDetectorMode(disp, 0, value);
                updateNormalizePan();
            }
        }

        private int det_type_wf;
        public int DetTypeWF
        {
            get { return det_type_wf; }
            set
            { 
                det_type_wf = value;
                SpecHPSDRDLL.SetDisplayDetectorMode(disp, 1, value);
            }
        }

        private bool norm_oneHz_pan;
        public bool NormOneHzPan
        {
            get { return norm_oneHz_pan; }
            set 
            {
                norm_oneHz_pan = value;
                updateNormalizePan();
            }
        }

        private int frame_rate = 15;
        public int FrameRate
        {
            get { return frame_rate; }
            set
            {
                frame_rate = value;

                if (update) initAnalyzer();
            }
        }

        //maximum number of frames of pixels to average
        const int MAX_AV_FRAMES = 60;

        internal int AverageFrames { get; private set; } // MW0LGE(ai) Panadapter time window used by the IMD readout.
        private double tau;                             //time-constant for averaging panadapter
        public double AvTau
        {
            get { return tau; }
            set
            {
                tau = value;
                //compute multiplier for weighted averaging
                double avb = Math.Exp(-1.0 / (frame_rate * tau));
                //compute number of frames to average for window averaging
                int display_average = Math.Max(2, (int)Math.Min(MAX_AV_FRAMES, frame_rate * tau));
                SpecHPSDRDLL.SetDisplayAvBackmult(disp, 0, avb);
                SpecHPSDRDLL.SetDisplayNumAverage(disp, 0, display_average);
                AverageFrames = display_average;
            }
        }

        private double tau_wf;                             //time-constant for averaging waterfall
        public double AvTauWF
        {
            get { return tau_wf; }
            set
            {
                tau_wf = value;
                //compute multiplier for weighted averaging
                double avb = Math.Exp(-1.0 / (frame_rate * tau_wf));
                //compute number of frames to average for window averaging
                int display_average = Math.Max(2, (int)Math.Min(MAX_AV_FRAMES, frame_rate * tau_wf));
                SpecHPSDRDLL.SetDisplayAvBackmult(disp, 1, avb);
                SpecHPSDRDLL.SetDisplayNumAverage(disp, 1, display_average);
            }
        }

        private int av_mode;                            // Averaging Mode for panadapter
        public int AverageMode
        {
            get { return av_mode; }
            set
            {
                lock (_average_lock) // MW0LGE(ai) A Setup edit must not re-enable native Peak during DPX.
                {
                    av_mode = value;
                    if (update) SpecHPSDRDLL.SetDisplayAverageMode(disp, 0, _wdsp_peak ? -1 : average_on ? av_mode : 0);
                }
            }
        }

        private int av_mode_wf;                            // Averaging Mode for waterfall
        public int AverageModeWF
        {
            get { return av_mode_wf; }
            set
            {
                lock (_average_lock) // MW0LGE(ai) A Setup edit must not re-enable native Peak during DPX.
                {
                    av_mode_wf = value;
                    if (update) SpecHPSDRDLL.SetDisplayAverageMode(disp, 1, _wdsp_peak ? -1 : average_on ? av_mode_wf : 0);
                }
            }
        }

        private double z_slider;
        public double ZoomSlider
        {
            get { return z_slider; }
            set
            {
                z_slider = value;

                if (update) initAnalyzer();
            }
        }

        private double pan_slider;
        public double PanSlider
        {
            get { return pan_slider; }
            set
            {
                pan_slider = value;

                if (update) initAnalyzer();
            }
        }

        private int sample_rate;
        public int SampleRate
        {
            get { return sample_rate; }
            set
            {
                sample_rate = value;

                if (update) initAnalyzer();
                SpecHPSDRDLL.SetDisplaySampleRate(disp, sample_rate);
            }
        }

        private bool nb_on = false;
        public bool NBOn
        {
            get { return nb_on; }
            set { nb_on = value; }
        }

        private bool nb2_on = false;
        public bool NB2On
        {
            get { return nb2_on; }
            set { nb2_on = value; }
        }

        private int _pixel_out = 2;
        public int PixelOut
        {
            get { return _pixel_out; }
            set
            {
                _pixel_out = value;
                if (update) initAnalyzer();
            }
        }
        private bool _ignore_frequency_offset = false;
        public bool IgnoreFrequencyOffset
        {
            get { return _ignore_frequency_offset; }
            set { _ignore_frequency_offset = value; }
        }
        const double KEEP_TIME = 0.1;
        private int max_w;
       
        public void resetPixelBuffers()
        {
            SpecHPSDRDLL.ResetPixelBuffers(disp);
        }
        private int _low_freq = 0;
        private int _high_freq = 0;
        public int LowFreq
        {
            get { return _low_freq; }
        }
        public int HighFreq
        {
            get { return _high_freq; }
        }
        public void initAnalyzer()
        {
            //no spur elimination => only one spur_elim_fft and it's spectrum is not flipped
            int[] h_flip = { 0 }; // MW0LGE(ai) Pin only for SetAnalyzer.

            _low_freq = 0;
            _high_freq = 0;
            double bw_per_subspan = 0.0;

            switch (data_type)
            {
                case 0:     //real fft - in case we want to use for wideband data in the future
                    {

                        break;
                    }
                case 1:     //complex fft
                    {
                        //fraction of the spectrum to clip off each side of each sub-span
                        const double CLIP_FRACTION = 0.04;

                        //set overlap as needed to achieve the desired frame_rate
                        overlap = (int)Math.Max(0.0, Math.Ceiling(fft_size - (double)sample_rate / (double)frame_rate));

                        //clip is the number of bins to clip off each side of each sub-span
                        //if(_use_clip)
                            clip = (int)Math.Floor(CLIP_FRACTION * fft_size);
                        //else
                        //    clip = 0;

                        //the amount of frequency in each fft bin (for complex samples) is given by:
                        //   this is also equal to the interval width!
                        double bin_width = (double)sample_rate / (double)fft_size;
                        //double bin_width_tx = 96000.0 / (double)fft_size;

                        //the number of useable bins per subspan is
                        //   the '-1' is due to clipping the Nyquist bin
                        int bins_per_subspan = fft_size - 1 - 2 * clip;

                        //the amount of useable bandwidth we get from each subspan is:
                        //  we'd subtract '1' from 'bins_per_subspan' if we wanted the interval_width_per_subspan
                        bw_per_subspan = bins_per_subspan * bin_width;

                        //the total number of bins available to display is:
                        int bins = stitches * bins_per_subspan;

                        //the number of intervals among all the bins equals 'bins - 1'
                        double intervals = (double)(bins - 1);

                        //apply log function to zoom slider value
                        double zoom_slider = Math.Log10(9.0 * z_slider + 1.0);

                        //limits how much you can zoom in; higher value means you zoom more
                        const double zoom_limit = 100;

                        //calculate the width in intervals after applying zoom
                        double width = intervals * (1.0 - (1.0 - 1.0 / zoom_limit) * zoom_slider);

                        //span_clip_l is 0 if pan_slider is 0; it's 'intervals - width' if pan_slider is 1
                        //span_clip_h is 'intervals - width' if pan_slider is 0; it's 0 if pan_slider is 1
                        span_clip_l = pan_slider * (intervals - width);
                        span_clip_h = intervals - width - span_clip_l;

                        //MW0LGE_21a
                        //this was causing an odd warping in the spectrum when zooming fully out    
                        //if (Display.RX1DSPMode == DSPMode.DRM)
                        //{
                        //    //Apply any desired frequency offset
                        //    int bin_offset = (int)(freq_offset / bin_width);
                        //    if ((span_clip_h -= bin_offset) < 0) span_clip_h = 0;
                        //    span_clip_l = bins - width - span_clip_h;
                        //}

                        //As for the low and high frequencies that are being displayed:
                        //   The Thetis grid interface is limited to integer Hertz values.
                        _low_freq = -(int)((intervals / 2.0 - span_clip_l) * bin_width);
                        _high_freq = +(int)((intervals / 2.0 - span_clip_h) * bin_width);
                        
                        max_w = fft_size + (int)Math.Min(KEEP_TIME * sample_rate, KEEP_TIME * fft_size * frame_rate);
                        break;
                    }
            }

            switch (disp)
            {
                case 0:
                    Display.RXDisplayLow = _low_freq;
                    Display.RXDisplayHigh = _high_freq;
                    Debug.Print($"SpecHPSDR: initAnalyzer: disp {disp}, low {_low_freq}, high {_high_freq}");
                    break;
                case 1:
                    Display.RX2DisplayLow = _low_freq;
                    Display.RX2DisplayHigh = _high_freq;
                    Debug.Print($"SpecHPSDR: initAnalyzer: disp {disp}, low {_low_freq}, high {_high_freq}");
                    break;
                case 2:
                case 3:
                case 4:
                case 5:
                    Display.TXDisplayLow = _low_freq;
                    Display.TXDisplayHigh = _high_freq;
                    break;
            }

            if (!_ignore_frequency_offset)
            {
                NetworkIO.LowFreqOffset = bw_per_subspan;
                NetworkIO.HighFreqOffset = bw_per_subspan;
            }

            if (disp == 0)
            {
                if (Display.CurrentDisplayMode != DisplayMode.PANADAPTER &&
                   Display.CurrentDisplayMode != DisplayMode.WATERFALL &&
                   Display.CurrentDisplayMode != DisplayMode.PANAFALL &&
                   Display.CurrentDisplayMode != DisplayMode.PANASCOPE)
                    return;
            }
     
            SpecHPSDRDLL.SetAnalyzer(
                        disp,
                        _pixel_out,
                        spur_eliminationtion_ffts,
                        data_type,
                        h_flip,
                        fft_size,
                        blocksize,
                        window_type,
                        kaiser_pi,
                        overlap,
                        clip,
                        span_clip_l,
                        span_clip_h,
                        pixels,
                        stitches,
                        calibration_data_set,
                        span_min_freq,
                        span_max_freq,
                        max_w);
        }
        public void ZoomToBandwidth(double target_bandwidth_hz)
        {
            const double CLIP_FRACTION = 0.04;
            const double zoom_limit = 100.0;

            double bin_width = (double)sample_rate / (double)fft_size;
            int bins_per_subspan = fft_size - 1 - 2 * (int)Math.Floor(CLIP_FRACTION * fft_size);

            int bins = stitches * bins_per_subspan;
            double intervals = (double)(bins - 1);

            double required_width = target_bandwidth_hz / bin_width;

            double zoom_scaled = 1.0 - required_width / intervals;
            double calculated_zoom = (Math.Pow(10.0, zoom_scaled / (1.0 - 1.0 / zoom_limit)) - 1.0) / 9.0;

            double zoom = Math.Max(0.0, Math.Min(1.0, calculated_zoom));

            bool oldUpdate = Update;
            if (zoom != ZoomSlider)
            {
                Update = false;
                ZoomSlider = zoom;
            }
            Update = oldUpdate;
            PanSlider = 0.5;
        }
        public (int, int) GetFrequencyExtents(double zslider, double panslider)
        {
            // just returns the frequency extents based on passed on info, does not change analayser

            int low = 0;
            int high = 0;

            switch (data_type)
            {
                case 0:     //real fft - in case we want to use for wideband data in the future
                    {

                        break;
                    }
                case 1:     //complex fft
                    {
                        //fraction of the spectrum to clip off each side of each sub-span
                        const double CLIP_FRACTION = 0.04;

                        //clip is the number of bins to clip off each side of each sub-span
                        int clip = (int)Math.Floor(CLIP_FRACTION * fft_size);

                        //the amount of frequency in each fft bin (for complex samples) is given by:
                        //   this is also equal to the interval width!
                        double bin_width = (double)sample_rate / (double)fft_size;
                        //double bin_width_tx = 96000.0 / (double)fft_size;

                        //the number of useable bins per subspan is
                        //   the '-1' is due to clipping the Nyquist bin
                        int bins_per_subspan = fft_size - 1 - 2 * clip;

                        //the amount of useable bandwidth we get from each subspan is:
                        //  we'd subtract '1' from 'bins_per_subspan' if we wanted the interval_width_per_subspan
                        double bw_per_subspan = bins_per_subspan * bin_width;

                        //the total number of bins available to display is:
                        int bins = stitches * bins_per_subspan;

                        //the number of intervals among all the bins equals 'bins - 1'
                        double intervals = (double)(bins - 1);

                        //apply log function to zoom slider value
                        double zoom_slider = Math.Log10(9.0 * zslider + 1.0);

                        //limits how much you can zoom in; higher value means you zoom more
                        const double zoom_limit = 100;

                        //calculate the width in intervals after applying zoom
                        double width = intervals * (1.0 - (1.0 - 1.0 / zoom_limit) * zoom_slider);

                        //span_clip_l is 0 if pan_slider is 0; it's 'intervals - width' if pan_slider is 1
                        //span_clip_h is 'intervals - width' if pan_slider is 0; it's 0 if pan_slider is 1
                        double span_clip_l = panslider * (intervals - width);
                        double span_clip_h = intervals - width - span_clip_l;

                        //As for the low and high frequencies that are being displayed:
                        //   The Thetis grid interface is limited to integer Hertz values.
                        low = -(int)((intervals / 2.0 - span_clip_l) * bin_width);
                        high = +(int)((intervals / 2.0 - span_clip_h) * bin_width);

                        //local_maxw = local_fft_size + (int)Math.Min(KEEP_TIME * local_sample_rate, KEEP_TIME * local_fft_size * frame_rate);
                        break;
                    }
            }
            return (low, high);
        }
        public void CalcSpectrum(int filter_low, int filter_high, int spec_blocksize, int sample_rate)
        {
            //filter_low is the low frequency setting for the filter
            //filter_high is the high frequency setting for the filter
            //samplerate is the current samplerate
            //fft_size is the current FFT size

            //no spur elimination => only one spur_elim_fft and it's spectrum is not flipped
            int[] h_flip = { 0 }; // MW0LGE(ai) Pin only for SetAnalyzer.
 
           // const int extra = 1000;
            //if we allow a little extra spectrum to be displayed on each side of
            //  the filter settings, then, you can look at filter rolloff.  This
            //  seems to happen at least some of the time with the old spectrum display.
            //  "extra" is the amount extra to leave on each side of the filter bandwidth
            //  and is in Hertz.

            //the upper and lower limits of the displayed spectrum would be
            int upper_freq = filter_high;// +extra;
            int lower_freq = filter_low;// -extra;

            //bandwidth to clip off on the high and low sides
            double high_clip_bw = 0.5 * sample_rate - upper_freq;
            double low_clip_bw = 0.5 * sample_rate + lower_freq;

            //calculate the width of each frequency bin
            double bin_width = (double)sample_rate / fft_size;

            //calculate span clip parameters
            int fsclipH = (int)Math.Floor(high_clip_bw / bin_width);
            int fsclipL = (int)Math.Ceiling(low_clip_bw / bin_width);

            //no need for any symmetrical clipping
            int sclip = 0;
            int stitch = 1;
            max_w = fft_size + (int)Math.Min(KEEP_TIME * sample_rate, KEEP_TIME * fft_size * frame_rate);
            //Display.RXSpectrumDisplayLow = lower_freq;
            //Display.RXSpectrumDisplayHigh = upper_freq;
  
            // set overlap as needed to achieve the desired frame rate
            overlap = (int)Math.Max(0.0, Math.Ceiling(fft_size - (double)sample_rate / (double)frame_rate));

            SpecHPSDRDLL.SetAnalyzer (
              disp,
              _pixel_out,
              spur_eliminationtion_ffts,
              data_type,
              h_flip,
              fft_size,
              spec_blocksize,
              window_type,
              kaiser_pi,
              overlap,
              sclip,
              fsclipL,
              fsclipH,
              pixels,
              stitch,
              calibration_data_set,
              span_min_freq,
              span_max_freq,
              max_w);
        }
    }

    unsafe class SpecHPSDRDLL
    {
        #region DLL Method Declarations
        // MW0LGE(ai) A rejected configuration can leave an older, wider pixel buffer in WDSP.
        private sealed class AnalyzerState
        {
            internal bool Configured;
            internal bool Retuned;
            internal int TuneTime;
            internal int WaterfallAverageMode; // MW0LGE(ai)
            internal double Centre = double.NaN;
        }
        private static readonly AnalyzerState[] analyzers =
            Array.ConvertAll(new int[72], _ => new AnalyzerState());

        // MW0LGE(ai) ChannelMaster reserves 40..71 for the MiniSpec and TCI analyzers.
        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetDisplayFrameDemand(int disp, int demand);

        private const int firstAuxiliary = 40;
        private static volatile bool demandAuxiliary;
        internal static void SetAuxiliaryFrameDemand(bool enabled)
        {
            demandAuxiliary = enabled;
            for (int disp = firstAuxiliary; disp < analyzers.Length; disp++)
            {
                AnalyzerState state = analyzers[disp];
                lock (state)
                    if (state.Configured) SetDisplayFrameDemand(disp, enabled ? 1 : 0);
            }
        }

        public static int SetAnalyzer(int disp, int outputs, int fftCount, int type, int[] flip,
            int size, int block, int window, double pi, int overlap, int clip, double low, double high,
            int pixels, int stitch, int calibration, double min, double max, int maxW)
        {
            if ((uint)disp >= analyzers.Length) return -1;
            AnalyzerState state = analyzers[disp];
            int result;
            lock (state)
            {
                state.Configured = false;
                result = flip == null || fftCount > flip.Length ? -1 :
                    SetAnalyzerNative(disp, outputs, fftCount, type, flip, size, block, window, pi,
                        overlap, clip, low, high, pixels, stitch, calibration, min, max, maxW);
                state.Configured = result == 0;
                if (state.Configured && disp >= firstAuxiliary) // MW0LGE(ai)
                    SetDisplayFrameDemand(disp, demandAuxiliary ? 1 : 0);
            }
            if (result != 0) Audio.console?.DspWarning($"WDSP analyzer {disp} rejected its configuration ({result}).", false);
            return result;
        }

        [DllImport("WDSP.dll", EntryPoint = "SetAnalyzer", CallingConvention = CallingConvention.Cdecl)]
        private static extern int SetAnalyzerNative(
                    int disp,           // display identifier
                    int n_pixout,       // number of pixel outputs per display
                    int n_fft,			// number of LO frequencies = number of ffts used in elimination
                    int typ,			// 0 for real input data (I only); 1 for complex input data (I & Q)
                    [In] int[] flp,			// vector with one elt for each LO frequency, 1 if high-side LO, 0 otherwise
                    int sz,				// size of the fft, i.e., number of input samples
                    int bf_sz,			// number of samples transferred for each OpenBuffer()/CloseBuffer()
                    int win_type,		// integer specifying which window function to use
                    double pi,			// PiAlpha parameter for Kaiser window
                    int ovrlp,			// number of samples each fft (other than the first) is to re-use from the previous 
                    int clp,			// number of fft output bins to be clipped from EACH side of each sub-span
                    double fscLin,	    // number of bins to clip from low end of entire span
                    double fscHin,		// number of bins to clip from high end of entire span
                    int n_pix,			// number of pixel values to return.  may be either <= or > number of bins 
                    int n_stch,			// number of sub-spans to concatenate to form a complete span 
                    int calset,			// identifier of which set of calibration data to use 
                    double fmin,		// frequency at first pixel value 
                    double fmax,		// frequency at last pixel value
                    int max_w
                 );

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void XCreateAnalyzer(int disp, ref int success, int m_size, int m_LO, int m_stitch, string app_data_path);
        // public static extern void XCreateAnalyzer(int disp, ref int success, int m_size, int m_LO, int m_stitch);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void ResetPixelBuffers(int disp);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void DestroyAnalyzer(int disp);

        // MW0LGE(ai) WDSP 2.2.0
        public static void SetPixelRef(int disp, double centre)
        {
            if ((uint)disp > 1) return;
            AnalyzerState state = analyzers[disp];
            lock (state)
            {
                state.Centre = centre;
                state.TuneTime = Environment.TickCount;
                state.Retuned = !Display.AllowWaterfallSmear;
                if (!state.Retuned) return;
                if (disp == 0) Display.WaterfallDataReady = false;
                else Display.WaterfallDataReadyBottom = false;
            }
        }

        internal static bool PublishWaterfall(int rx, double centre, bool ready)
        {
            AnalyzerState state = analyzers[rx - 1];
            lock (state)
            {
                // A NaN reference is a TX row. Retunes apply to RX rows only.
                if (ready && !double.IsNaN(centre) && !Display.AllowWaterfallSmear &&
                    (state.Retuned || state.Centre != centre)) ready = false;
                if (ready) Display.SetPendingWaterfallPixelRef(rx, centre);
                if (rx == 1) Display.WaterfallDataReady = ready;
                else Display.WaterfallDataReadyBottom = ready;
                return ready;
            }
        }

        [DllImport("WDSP.dll", EntryPoint = "GetPixels", CallingConvention = CallingConvention.Cdecl)]
        private static extern void GetPixelsNative(int disp, int pixout, float* pix, ref int flag);

        public static void GetPixels(int disp, int pixout, float* pix, ref int flag)
        {
            GetPixels(disp, pixout, pix, ref flag, out _);
        }

        public static void GetPixels(int disp, int pixout, float* pix, ref int flag, out double pixel_ref)
        {
            flag = 0;
            pixel_ref = double.NaN;
            if ((uint)disp >= analyzers.Length) return;
            AnalyzerState state = analyzers[disp];
            lock (state)
            {
                if (!state.Configured) return;
                GetPixelsNative(disp, pixout, pix, ref flag);
                if (pixout == 1 && disp < 2)
                {
                    if (state.Retuned && !Display.AllowWaterfallSmear)
                    {
                        // MW0LGE(ai) Drain unsettled rows. ResetPixelBuffers also stops the live panadapter.
                        flag = 0;
                        float fillTime = disp == 0 ? Display.RX1FFTFillTime : Display.RX2FFTFillTime;
                        if (unchecked((uint)(Environment.TickCount - state.TuneTime)) < 50 + fillTime) return;

                        // Clear only waterfall averaging/peak history once the FFT contains the new frequency.
                        if (state.WaterfallAverageMode != 0)
                        {
                            SetDisplayAverageModeNative(disp, 1, 0);
                            SetDisplayAverageModeNative(disp, 1, state.WaterfallAverageMode);
                        }
                        state.Retuned = false;
                        return;
                    }
                    state.Retuned = false;
                    pixel_ref = state.Centre;
                }
            }
        }

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void Spectrum(int disp, int ss, int LO, double* pI, double* pQ);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetCalibration(int disp, int set, int points, IntPtr cal);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SnapSpectrum(int disp, int ss, int LO, double* snap_buff);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SnapSpectrumTimeout(int disp, int ss, int LO, double* snap_buff, uint timeout, ref int flag);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetDisplayDetectorMode (int disp, int pixout, int mode);

        // MW0LGE(ai) Keep the active waterfall mode in sync with retunes.
        public static void SetDisplayAverageMode(int disp, int pixout, int mode)
        {
            if (pixout != 1 || (uint)disp > 1)
            {
                SetDisplayAverageModeNative(disp, pixout, mode);
                return;
            }

            AnalyzerState state = analyzers[disp];
            lock (state)
            {
                SetDisplayAverageModeNative(disp, pixout, mode);
                state.WaterfallAverageMode = mode;
            }
        }

        [DllImport("WDSP.dll", EntryPoint = "SetDisplayAverageMode", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetDisplayAverageModeNative(int disp, int pixout, int mode);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetDisplayNumAverage (int disp, int pixout, int num);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetDisplayAvBackmult(int disp, int pixout, double mult);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetDisplayNormOneHz(int disp, int pixout, bool norm);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetDisplayENB(int disp);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetDisplaySampleRate (int disp, int rate);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void create_nobEXT(
            int id,
            int run,
            int mode,
            int buffsize,
            double samplerate,
            double tau,
            double hangtime,
            double advtime,
            double backtau,
            double threshold
            );

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_nobEXT(int id);


        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBBuffsize(int id, int size);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBSamplerate(int id, int rate);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBTau(int id, double tau);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBHangtime(int id, double time);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBAdvtime(int id, double time);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBBacktau(int id, double tau);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBThreshold(int id, double thresh);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTNOBMode(int id, int mode);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void create_anbEXT(
            int id,
            int run,
            int buffsize,
            double samplerate,
            double tau,
            double hangtime,
            double advtime,
            double backtau,
            double threshold
            );

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy_anbEXT(int id);


        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBBuffsize(int id, int size);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBSamplerate(int id, int rate);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBTau(int id, double tau);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBHangtime(int id, double time);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBAdvtime(int id, double time);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBBacktau(int id, double tau);

        [DllImport("WDSP.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetEXTANBThreshold(int id, double thresh);

        #endregion
    }
}
