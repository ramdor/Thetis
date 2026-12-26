/*  DisplayPerformance.cs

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

// MW0LGE(ai) Display-thread timing, diagnostics and reusable drawing resources.
namespace Thetis
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading;
    using System.Runtime.InteropServices;
    using Microsoft.Win32.SafeHandles;
    using SharpDX;
    using SharpDX.Direct2D1;
    using SharpDX.DirectWrite;

    partial class Display
    {
        // Keep the absolute deadline across frames. HiPerfTimer.Reset yields the thread.
        internal sealed class FramePacer : IDisposable
        {
            // MW0LGE(ai) One private high-resolution timer per display thread, with a
            // Sleep fallback on Windows versions that don't support the flag.
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
            private static extern SafeWaitHandle CreateWaitableTimerEx(IntPtr attributes, string name, uint flags, uint access);
            [DllImport("kernel32.dll")]
            private static extern bool SetWaitableTimer(SafeWaitHandle timer, ref long due, int period, IntPtr callback, IntPtr state, bool resume);
            [DllImport("kernel32.dll")]
            private static extern uint WaitForSingleObject(SafeWaitHandle timer, uint timeout);

            private const uint _high_resolution = 0x2; // CREATE_WAITABLE_TIMER_HIGH_RESOLUTION
            private const uint _modify_and_wait = 0x100002; // TIMER_MODIFY_STATE | SYNCHRONIZE
            private readonly SafeWaitHandle _timer = CreateWaitableTimerEx(IntPtr.Zero, null, _high_resolution, _modify_and_wait);
            private double _deadline;
            private double _period;

            public void Dispose() { _timer.Dispose(); }

            internal void Wait(long frame_start, double period_ms, bool accurate)
            {
                double ticks_per_ms = Stopwatch.Frequency / 1000.0;
                double period = period_ms * ticks_per_ms;
                if (_period != period || frame_start >= _deadline + period)
                {
                    _period = period;
                    _deadline = frame_start;
                }
                _deadline += period;

                long now = Stopwatch.GetTimestamp();
                // MW0LGE(ai) Only this frame's elapsed time counts towards the 1 ms warning.
                FrameRateIssue = now - frame_start >= period + ticks_per_ms;
                double remaining = (_deadline - now) / ticks_per_ms;
                if (remaining <= 0) return;

                // A negative due time is relative, in 100 ns units. Reserve 0.6 ms for accurate timing.
                double sleep = remaining - (accurate ? 0.6 : 0);
                if (sleep > 0)
                {
                    long due = -(long)(sleep * 10000);
                    if (!_timer.IsInvalid && due < 0 && SetWaitableTimer(_timer, ref due, 0, IntPtr.Zero, IntPtr.Zero, false))
                        WaitForSingleObject(_timer, (uint)remaining + 2);
                    else
                    {
                        int sleep_ms = (int)(remaining + (accurate ? -1.0 : 0.5));
                        if (sleep_ms > 0) Thread.Sleep(sleep_ms);
                    }
                }
                if (accurate)
                    while (Stopwatch.GetTimestamp() < _deadline) Thread.SpinWait(8);
            }
        }

        // A new instance per profile keeps the UI thread out of the render thread's counters.
        internal static volatile FrameProfile Profile;
        private static FrameProfile _render_profile;

        internal sealed class FrameProfile
        {
            private readonly long[] _intervals = new long[1024];
            private long _start, _previous, _bytes;
            private int _frames, _count, _accepted, _busy, _occluded, _rx1, _rx2;
            private long _pixels, _render, _end_draw, _present;
            internal long PanTicks, WaterfallTicks;
            internal readonly List<double> Rates = new List<double>(11); // MW0LGE(ai)
            internal double RenderFps;
            internal double LastValidCheck = double.MinValue;
            internal string Readings = "Measuring...";

            // MW0LGE(ai) Discard the transition frame and old rolling samples, including on fallback.
            private bool _shaders_active;
            internal void SelectRenderer(bool shaders)
            {
                if (_shaders_active == shaders) return;
                _shaders_active = shaders;
                Rates.Clear();
                LastValidCheck = double.MinValue;
                Readings = "Measuring...";
                RenderFps = 0;
                _start = 0;
            }

            internal void Begin(long now)
            {
                if (_start == 0)
                {
                    resetCounters();
                    _start = _previous = now;
                    _bytes = GC.GetAllocatedBytesForCurrentThread();
                    return;
                }
                _intervals[_count++] = now - _previous;
                _previous = now;
                if (now - _start < Stopwatch.Frequency && _count < _intervals.Length) return;

                double seconds = (now - _start) / (double)Stopwatch.Frequency;
                double ms = 1000.0 / Stopwatch.Frequency;
                double average = ms / _count;
                long bytes = GC.GetAllocatedBytesForCurrentThread();
                Array.Sort(_intervals, 0, _count);
                double p95 = ms * _intervals[(_count * 95 - 1) / 100];
                double p99 = ms * _intervals[(_count * 99 - 1) / 100];
                RenderFps = _frames / seconds;
                Rates.Add(RenderFps);
                if (Rates.Count > 10) Rates.RemoveAt(0);
                Readings = $"Present/s  OK {_accepted / seconds:F1}   Busy {_busy / seconds:F1}   Occluded {_occluded / seconds:F1}\n" +
                    $"Fresh FFT/s  RX1 {_rx1 / seconds:F1}   RX2 {_rx2 / seconds:F1}   GetPixels {_pixels * average:F3} ms\n" +
                    $"Pan {PanTicks * average:F3}   Waterfall {WaterfallTicks * average:F3}   Grid + other {(_render - PanTicks - WaterfallTicks) * average:F3} ms\n" +
                    $"EndDraw {_end_draw * average:F3}   Present {_present * average:F3} ms   {(bytes - _bytes) / seconds / 1024:F0} KiB/s allocated\n" +
                    $"Frame interval  P95 {p95:F2} ms   P99 {p99:F2} ms";
                _start = now;
                _bytes = bytes;
                resetCounters();
            }

            private void resetCounters()
            {
                _frames = _count = _accepted = _busy = _occluded = _rx1 = _rx2 = 0;
                _pixels = _render = _end_draw = _present = PanTicks = WaterfallTicks = 0;
            }

            internal void Pixels(long start, int rx, bool fresh)
            {
                _pixels += Stopwatch.GetTimestamp() - start;
                if (!fresh) return;
                if (rx == 1) _rx1++;
                else _rx2++;
            }

            internal void Presented(long render_start, long draw_end, long present_start, Result result)
            {
                _frames++;
                _render += draw_end - render_start;
                _end_draw += present_start - draw_end;
                _present += Stopwatch.GetTimestamp() - present_start;
                if (result == Result.Ok) _accepted++;
                else if (result == SharpDX.DXGI.ResultCode.WasStillDrawing) _busy++;
                else if (result == 0x087A0001) _occluded++;
            }
        }

        // Only poll visible AGC markers. Both getters share a lock with the audio thread.
        private static readonly AgcReadings[] _agc_readings = { new AgcReadings(), new AgcReadings() };
        private static int _agc_revision;
        internal static void InvalidateAgcReadings()
        {
            Interlocked.Increment(ref _agc_revision);
        }

        private sealed class AgcReadings
        {
            private (int revision, int fft, int rate, int low, int high, AGCMode mode, bool gain, bool hang) _key;
            private double _next;
            internal double Threshold, Hang;

            internal unsafe void Update(int rx, int rate, int low, int high, AGCMode mode, bool gain, bool hang)
            {
                gain &= mode != AGCMode.FIXD;
                hang &= mode != AGCMode.FIXD && mode != AGCMode.MED && mode != AGCMode.FAST;
                if (!gain && !hang)
                {
                    _next = 0;
                    return;
                }
                int fft = console.specRX.GetSpecRX(rx - 1).FFTSize;
                (int, int fft, int rate, int low, int high, AGCMode mode, bool gain, bool hang) key =
                    (Volatile.Read(ref _agc_revision), fft, rate, low, high, mode, gain, hang);
                if (m_dElapsedFrameStart < _next && key.Equals(_key)) return;

                int channel = WDSP.id(rx == 1 ? 0u : 2u, 0);
                double threshold = 0, hang_level = 0;
                if (gain) WDSP.GetRXAAGCThresh(channel, &threshold, fft, rate);
                if (hang) WDSP.GetRXAAGCHangLevel(channel, &hang_level);
                Threshold = Math.Round(threshold);
                Hang = hang_level;
                _key = key;
                _next = m_dElapsedFrameStart + 50;
            }
        }

        // MW0LGE(ai) Use the delay shown in Setup, independent of how quickly either engine draws.
        private static readonly WaterfallClock[] _waterfall_clocks = new WaterfallClock[2];

        private struct WaterfallClock
        {
            private double _next, _interval, _last;
            private bool _pending, _tx;

            internal bool Due(double now, double interval, bool fresh, bool tx)
            {
                if (_interval != interval || _tx != tx || now < _last || now - _last > Math.Max(1000, interval * 2))
                {
                    _interval = interval;
                    _next = now;
                    _tx = tx;
                    _pending = false;
                }
                _last = now;
                _pending |= fresh;
                if (!_pending || now + 0.000001 < _next) return false;

                // Keep fractional deadlines, skip missed slots and never repeat an old FFT.
                _pending = false;
                _next = now - _next >= interval ? now + interval : _next + interval;
                return true;
            }
        }

        private static double waterfallInterval(int rx)
        {
            int period = rx == 1 ? waterfall_update_period : rx2_waterfall_update_period;
            double fps = console?.DisplayFPS ?? 0;
            return 1000.0 * Math.Max(1, period) / (fps > 0 ? fps : Math.Max(1, m_nFps));
        }

        // MW0LGE(ai) One timestamp per receiver. A stopped display must not replay the pause on resume.
        private static readonly double[] _last_peak_frame = new double[2];

        private static double peakFrameMs(int rx, double now)
        {
            double last = _last_peak_frame[rx - 1];
            _last_peak_frame[rx - 1] = now;
            double elapsed = now - last;
            return last > 0 && elapsed > 0 && elapsed <= Math.Max(250, 2000 / Math.Max(1, console.DisplayFPS)) ? elapsed : 0;
        }

        private static readonly WaterfallBuffer[] _waterfall_buffers = { new WaterfallBuffer(), new WaterfallBuffer() };
        private sealed class WaterfallBuffer
        {
            private Bitmap _scratch;
            private byte[] _row;

            internal byte[] Row(int bytes)
            {
                if (_row == null || _row.Length != bytes) _row = new byte[bytes];
                else Array.Clear(_row, 0, bytes); // Preserve uncovered pixels at fractional decimation widths.
                return _row;
            }

            internal Bitmap Scratch(Bitmap source)
            {
                if (_scratch == null || _scratch.PixelSize != source.PixelSize)
                {
                    Clear();
                    _scratch = new Bitmap(_d2dRenderTarget, source.PixelSize, new BitmapProperties(source.PixelFormat));
                }
                return _scratch;
            }

            internal void Clear()
            {
                Utilities.Dispose(ref _scratch);
            }
        }

        private static int _grid_label_width;
        private static readonly int[] _frequency_steps = { 10, 20, 25, 50 };
        private static readonly GridLayer[] _frequency_grids = { new GridLayer(), new GridLayer(), new GridLayer(), new GridLayer() };
        private static readonly GridLayer[] _level_grids = { new GridLayer(), new GridLayer() };

        private static void clearGrids()
        {
            foreach (GridLayer grid in _frequency_grids) grid.Clear();
            foreach (GridLayer grid in _level_grids) grid.Clear();
        }

        // Keep the original draw order, transforms and alpha blending. Only the static
        // line positions and DirectWrite layouts are retained, never the live overlays.
        private sealed class GridLayer
        {
            internal (int w, int h, int shift, int top, int low, int high, double vfo, long edge_centre,
                int[] edges, bool tx, bool offset, bool major, bool minor, bool numbers, bool join) FrequencyKey;
            internal (int w, int h, int shift, int max, int range, int step, int centre,
                DisplayLabelAlignment alignment, DSPMode mode, bool tx, bool minor, Brush brush) LevelKey;

            private struct Item
            {
                internal Vector2 Start, End;
                internal Brush Brush;
                internal TextLayout Layout;
            }

            private readonly List<Item> _items = new List<Item>(64);

            private readonly Dictionary<string, TextLayout> _labels = new Dictionary<string, TextLayout>();

            // MW0LGE(ai) Tuning usually moves the same labels. Bound the retained set
            // and only dispose layouts between grids, never partway through a build.
            internal void Reset()
            {
                _items.Clear();
                FrequencyKey = default;
                LevelKey = default;
                if (_labels.Count > 64) clearLabels();
            }

            private void clearLabels()
            {
                foreach (TextLayout layout in _labels.Values) layout.Dispose();
                _labels.Clear();
            }

            internal void Clear()
            {
                clearLabels();
                Reset();
            }

            internal void Line(Brush brush, float x1, float y1, float x2, float y2)
            {
                _items.Add(new Item { Start = new Vector2(x1, y1), End = new Vector2(x2, y2), Brush = brush });
            }

            internal void Label(string label, Brush brush, float x, float y)
            {
                if (!_labels.TryGetValue(label, out TextLayout layout))
                {
                    layout = new TextLayout(fontFactory, label, fontDX2d_font9, float.PositiveInfinity, float.PositiveInfinity);
                    _labels.Add(label, layout);
                }
                _items.Add(new Item { Start = new Vector2(x, y), Brush = brush, Layout = layout });
            }

            internal void Draw()
            {
                foreach (Item item in _items)
                {
                    if (item.Layout == null)
                        _d2dRenderTarget.DrawLine(item.Start, item.End, item.Brush, 1f);
                    else
                        _d2dRenderTarget.DrawTextLayout(item.Start, item.Layout, item.Brush, DrawTextOptions.None);
                }
            }
        }
    }
}
