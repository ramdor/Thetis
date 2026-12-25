/*  ucParametricEq.cs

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

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Thetis
{
    public sealed class ucParametricEq : UserControl
    {
        public sealed class EqPoint
        {
            private readonly int _band_id;
            private Color _band_color;

            private double _frequency_hz;
            private double _gain_db;
            private double _q;

            public int BandId
            {
                get { return _band_id; }
            }

            public Color BandColor
            {
                get { return _band_color; }
                set { _band_color = value; }
            }

            public double FrequencyHz
            {
                get { return _frequency_hz; }
                set { _frequency_hz = value; }
            }

            public double GainDb
            {
                get { return _gain_db; }
                set { _gain_db = value; }
            }

            public double Q
            {
                get { return _q; }
                set { _q = value; }
            }

            public EqPoint(double frequency_hz, double gain_db, double q)
                : this(0, Color.Empty, frequency_hz, gain_db, q)
            {
            }

            public EqPoint(int band_id, Color band_color, double frequency_hz, double gain_db, double q)
            {
                _band_id = band_id;
                _band_color = band_color;
                _frequency_hz = frequency_hz;
                _gain_db = gain_db;
                _q = q;
            }
        }

        public sealed class EqDraggingEventArgs : EventArgs
        {
            private readonly bool _is_dragging;

            public bool IsDragging
            {
                get { return _is_dragging; }
            }

            public EqDraggingEventArgs(bool is_dragging)
            {
                _is_dragging = is_dragging;
            }
        }

        public sealed class EqPointDataChangedEventArgs : EventArgs
        {
            private readonly int _index;
            private readonly int _band_id;
            private readonly double _frequency_hz;
            private readonly double _gain_db;
            private readonly double _q;
            private readonly bool _is_dragging;

            public int Index
            {
                get { return _index; }
            }

            public int BandId
            {
                get { return _band_id; }
            }

            public double FrequencyHz
            {
                get { return _frequency_hz; }
            }

            public double GainDb
            {
                get { return _gain_db; }
            }

            public double Q
            {
                get { return _q; }
            }

            public bool IsDragging
            {
                get { return _is_dragging; }
            }

            public EqPointDataChangedEventArgs(int index, int band_id, double frequency_hz, double gain_db, double q)
                : this(index, band_id, frequency_hz, gain_db, q, false)
            {
            }

            public EqPointDataChangedEventArgs(int index, int band_id, double frequency_hz, double gain_db, double q, bool is_dragging)
            {
                _index = index;
                _band_id = band_id;
                _frequency_hz = frequency_hz;
                _gain_db = gain_db;
                _q = q;
                _is_dragging = is_dragging;
            }
        }

        public sealed class EqPointSelectionChangedEventArgs : EventArgs
        {
            private readonly int _index;
            private readonly int _band_id;
            private readonly double _frequency_hz;
            private readonly double _gain_db;
            private readonly double _q;

            public int Index
            {
                get { return _index; }
            }

            public int BandId
            {
                get { return _band_id; }
            }

            public double FrequencyHz
            {
                get { return _frequency_hz; }
            }

            public double GainDb
            {
                get { return _gain_db; }
            }

            public double Q
            {
                get { return _q; }
            }

            public EqPointSelectionChangedEventArgs(int index, int band_id, double frequency_hz, double gain_db, double q)
            {
                _index = index;
                _band_id = band_id;
                _frequency_hz = frequency_hz;
                _gain_db = gain_db;
                _q = q;
            }
        }

        internal sealed class EqJsonState
        {
            [JsonProperty("band_count", Required = Required.Always)]
            public int BandCount { get; set; }

            [JsonProperty("parametric_eq", Required = Required.Always)]
            public bool ParametricEQ { get; set; }

            // MW0LGE(ai) Omit the default so old EQ profiles and CFC data stay unchanged.
            [JsonProperty("hold_end_gains", DefaultValueHandling = DefaultValueHandling.Ignore)]
            public bool HoldEndGains { get; set; }

            [JsonProperty("global_gain_db", Required = Required.Always)]
            public double GlobalGainDb { get; set; }

            [JsonProperty("frequency_min_hz", Required = Required.Always)]
            public double FrequencyMinHz { get; set; }

            [JsonProperty("frequency_max_hz", Required = Required.Always)]
            public double FrequencyMaxHz { get; set; }

            [JsonProperty("points")]
            public List<EqJsonPoint> Points { get; set; }
        }

        internal sealed class EqJsonPoint
        {
            [JsonProperty("frequency_hz", Required = Required.Always)]
            public double FrequencyHz { get; set; }

            [JsonProperty("gain_db", Required = Required.Always)]
            public double GainDb { get; set; }

            // MW0LGE(ai) Old Q is a bandwidth. Never serialize it as a spline weight.
            [JsonProperty("q", NullValueHandling = NullValueHandling.Ignore)]
            public double? LegacyQ { get; set; }

            [JsonProperty("weight")]
            public double? Weight { get; set; }
        }

        private static readonly Color[] _default_band_palette = new Color[]
        {
            Color.FromArgb(0, 190, 255),
            Color.FromArgb(0, 220, 130),
            Color.FromArgb(255, 210, 0),
            Color.FromArgb(255, 140, 0),
            Color.FromArgb(255, 80, 80),
            Color.FromArgb(255, 0, 180),
            Color.FromArgb(170, 90, 255),
            Color.FromArgb(70, 120, 255),
            Color.FromArgb(0, 200, 200),
            Color.FromArgb(180, 255, 90),
            Color.FromArgb(255, 105, 180),
            Color.FromArgb(255, 215, 120),
            Color.FromArgb(120, 255, 255),
            Color.FromArgb(140, 200, 255),
            Color.FromArgb(220, 160, 255),
            Color.FromArgb(255, 120, 40),
            Color.FromArgb(120, 255, 160),
            Color.FromArgb(255, 60, 120)
        };

        private readonly List<EqPoint> _points;
        private readonly ReadOnlyCollection<EqPoint> _points_readonly;

        private int _band_count;

        private double _frequency_min_hz;
        private double _frequency_max_hz;

        private double _db_min;
        private double _db_max;

        private double _global_gain_db;
        private bool _global_gain_is_horiz_line;

        private int _selected_index;
        private int _drag_index;

        private bool _dragging_global_gain;
        private bool _dragging_point;

        private EqPoint _drag_point_ref;
        private bool _drag_dirty_point;
        private bool _drag_dirty_global_gain;
        private bool _drag_dirty_selected_index;

        private int _plot_margin_left;
        private int _plot_margin_right;
        private int _plot_margin_top;
        private int _plot_margin_bottom;

        private double _y_axis_step_db;

        private int _point_radius;
        private int _hit_radius;

        private double _q_min;
        private double _q_max;

        private double _min_point_spacing_hz;

        private bool _allow_point_reorder;

        private bool _parametric_eq;

        private bool _show_readout;
        private bool _show_dot_readings;
        private bool _show_dot_readings_as_comp;

        private int _global_handle_x_offset;
        private int _global_handle_size;
        private int _global_hit_extra;

        private bool _show_band_shading;
        private bool _use_per_band_colours;
        private Color _band_shade_color;
        private int _band_shade_alpha;
        private double _band_shade_weight_cutoff;

        private bool _show_axis_scales;
        private Color _axis_text_color;
        private Color _axis_tick_color;
        private int _axis_tick_length;
        private bool _log_scale;

        private double[] _bar_chart_data;
        private double[] _bar_chart_peak_data;
        private long[] _bar_chart_peak_hold_until_ticks;
        private DateTime _bar_chart_peak_last_update_utc;
        private readonly Timer _bar_chart_peak_timer;
        private Color _bar_chart_fill_color;
        private int _bar_chart_fill_alpha;
        private Color _bar_chart_peak_color;
        private int _bar_chart_peak_alpha;
        private bool _bar_chart_peak_hold_enabled;
        private int _bar_chart_peak_hold_ms;
        private double _bar_chart_peak_decay_db_per_second;

        public event EventHandler<EqDraggingEventArgs> PointsChanged;
        public event EventHandler<EqDraggingEventArgs> GlobalGainChanged;
        public event EventHandler<EqDraggingEventArgs> SelectedIndexChanged;
        public event EventHandler<EqPointDataChangedEventArgs> PointDataChanged;
        public event EventHandler<EqPointSelectionChangedEventArgs> PointSelected;
        public event EventHandler<EqPointSelectionChangedEventArgs> PointUnselected;

        public ucParametricEq()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);

            _band_count = 10;

            _frequency_min_hz = 0.0;
            _frequency_max_hz = 4000.0;

            _db_min = -24.0;
            _db_max = 24.0;

            _global_gain_db = 0.0;
            _global_gain_is_horiz_line = false;

            _plot_margin_left = 30;
            _plot_margin_right = 28;
            _plot_margin_top = 14;
            _plot_margin_bottom = 62;

            _y_axis_step_db = 0.0;

            _point_radius = 5;
            _hit_radius = 11;

            _q_min = 0.2;
            _q_max = 30.0;

            _min_point_spacing_hz = 5.0;

            _allow_point_reorder = true;

            _parametric_eq = true;

            _show_readout = true;
            _show_dot_readings = false;
            _show_dot_readings_as_comp = false;

            _global_handle_x_offset = 6;
            _global_handle_size = 10;
            _global_hit_extra = 6;

            _show_band_shading = true;
            _use_per_band_colours = true;
            _band_shade_color = Color.FromArgb(200, 200, 200);
            _band_shade_alpha = 70;
            _band_shade_weight_cutoff = 0.002;

            _show_axis_scales = true;
            _axis_text_color = Color.FromArgb(170, 170, 170);
            _axis_tick_color = Color.FromArgb(80, 80, 80);
            _axis_tick_length = 6;
            _log_scale = false;

            _bar_chart_data = null;
            _bar_chart_peak_data = null;
            _bar_chart_peak_hold_until_ticks = null;
            _bar_chart_peak_last_update_utc = DateTime.UtcNow;
            _bar_chart_fill_color = Color.FromArgb(0, 120, 255);
            _bar_chart_fill_alpha = 120;
            _bar_chart_peak_color = Color.FromArgb(160, 210, 255);
            _bar_chart_peak_alpha = 230;
            _bar_chart_peak_hold_enabled = true;
            _bar_chart_peak_hold_ms = 1000;
            _bar_chart_peak_decay_db_per_second = 20.0;
            _bar_chart_peak_timer = new Timer();
            _bar_chart_peak_timer.Interval = 33;
            _bar_chart_peak_timer.Tick += barChartPeakTimer_Tick;

            _points = new List<EqPoint>();
            _points_readonly = new ReadOnlyCollection<EqPoint>(_points);

            _selected_index = -1;
            _drag_index = -1;

            _drag_point_ref = null;
            _drag_dirty_point = false;
            _drag_dirty_global_gain = false;
            _drag_dirty_selected_index = false;

            BackColor = Color.FromArgb(25, 25, 25);
            ForeColor = Color.Gainsboro;

            resetPointsDefault();
        }

        [Category("Bar Chart")]
        [DefaultValue(true)]
        public bool BarChartPeakHoldEnabled
        {
            get { return _bar_chart_peak_hold_enabled; }
            set
            {
                bool v = value;
                if (v == _bar_chart_peak_hold_enabled) return;

                _bar_chart_peak_hold_enabled = v;
                _bar_chart_peak_last_update_utc = DateTime.UtcNow;

                if (!_bar_chart_peak_hold_enabled && _bar_chart_data != null)
                {
                    syncBarChartPeaksToData();
                }

                updateBarChartPeakTimerState();
                Invalidate();
            }
        }

        [Category("Bar Chart")]
        [DefaultValue(1000)]
        public int BarChartPeakHoldMs
        {
            get { return _bar_chart_peak_hold_ms; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v == _bar_chart_peak_hold_ms) return;

                _bar_chart_peak_hold_ms = v;
            }
        }

        [Category("Bar Chart")]
        [DefaultValue(20.0)]
        public double BarChartPeakDecayDbPerSecond
        {
            get { return _bar_chart_peak_decay_db_per_second; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v < 0.0) v = 0.0;
                if (Math.Abs(v - _bar_chart_peak_decay_db_per_second) < 0.000001) return;

                _bar_chart_peak_decay_db_per_second = v;
            }
        }

        [Category("Bar Chart")]
        public Color BarChartFillColor
        {
            get { return _bar_chart_fill_color; }
            set
            {
                _bar_chart_fill_color = value;
                Invalidate();
            }
        }

        [Category("Bar Chart")]
        [DefaultValue(120)]
        public int BarChartFillAlpha
        {
            get { return _bar_chart_fill_alpha; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v > 255) v = 255;
                if (v == _bar_chart_fill_alpha) return;

                _bar_chart_fill_alpha = v;
                Invalidate();
            }
        }

        [Category("Bar Chart")]
        public Color BarChartPeakColor
        {
            get { return _bar_chart_peak_color; }
            set
            {
                _bar_chart_peak_color = value;
                Invalidate();
            }
        }

        [Category("Bar Chart")]
        [DefaultValue(230)]
        public int BarChartPeakAlpha
        {
            get { return _bar_chart_peak_alpha; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v > 255) v = 255;
                if (v == _bar_chart_peak_alpha) return;

                _bar_chart_peak_alpha = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(0.0)]
        public double YAxisStepDb
        {
            get { return _y_axis_step_db; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v < 0.0) v = 0.0;
                if (v > 0.0 && v < 0.1) v = 0.1;
                if (Math.Abs(v - _y_axis_step_db) < 0.000001) return;

                _y_axis_step_db = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(10)]
        public int BandCount
        {
            get { return _band_count; }
            set
            {
                int v = value;
                if (v < 2) v = 2;
                if (v > 256) v = 256;
                if (v == _band_count) return;

                _band_count = v;

                bool had_selection = _selected_index != -1;
                resetPointsDefault();

                if (had_selection)
                {
                    _selected_index = -1;
                    raiseSelectedIndexChanged(false);
                }

                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public double FrequencyMinHz
        {
            get { return _frequency_min_hz; }
            set
            {
                double new_min = value;
                if (double.IsNaN(new_min) || double.IsInfinity(new_min)) return;
                if (new_min >= _frequency_max_hz) return;

                double old_min = _frequency_min_hz;
                double old_max = _frequency_max_hz;

                _frequency_min_hz = new_min;
                rescaleFrequencies(old_min, old_max, _frequency_min_hz, _frequency_max_hz);
                enforceOrdering(true);
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public double FrequencyMaxHz
        {
            get { return _frequency_max_hz; }
            set
            {
                double new_max = value;
                if (double.IsNaN(new_max) || double.IsInfinity(new_max)) return;
                if (new_max <= _frequency_min_hz) return;

                double old_min = _frequency_min_hz;
                double old_max = _frequency_max_hz;

                _frequency_max_hz = new_max;
                rescaleFrequencies(old_min, old_max, _frequency_min_hz, _frequency_max_hz);
                enforceOrdering(true);
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(false)]
        public bool LogScale
        {
            get { return _log_scale; }
            set
            {
                bool v = value;
                if (v == _log_scale) return;

                _log_scale = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public double DbMin
        {
            get { return _db_min; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v >= _db_max) return;
                _db_min = v;
                clampAllGains();
                if (_bar_chart_data != null)
                {
                    syncBarChartPeaksToData();
                }
                raisePointsChanged(false);
                raiseGlobalGainChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public double DbMax
        {
            get { return _db_max; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v <= _db_min) return;
                _db_max = v;
                clampAllGains();
                if (_bar_chart_data != null)
                {
                    syncBarChartPeaksToData();
                }
                raisePointsChanged(false);
                raiseGlobalGainChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public double GlobalGainDb
        {
            get { return _global_gain_db; }
            set
            {
                double v = clamp(value, _db_min, _db_max);
                if (Math.Abs(v - _global_gain_db) < 0.000001) return;

                _global_gain_db = v;

                if (_dragging_global_gain) _drag_dirty_global_gain = true;

                raiseGlobalGainChanged(isDraggingNow());
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(false)]
        public bool GlobalGainIsHorizLine
        {
            get { return _global_gain_is_horiz_line; }
            set
            {
                bool v = value;
                if (v == _global_gain_is_horiz_line) return;

                _global_gain_is_horiz_line = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool ShowReadout
        {
            get { return _show_readout; }
            set
            {
                _show_readout = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(false)]
        public bool ShowDotReadings
        {
            get { return _show_dot_readings; }
            set
            {
                bool v = value;
                if (v == _show_dot_readings) return;

                _show_dot_readings = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        [DefaultValue(false)]
        public bool ShowDotReadingsAsComp
        {
            get { return _show_dot_readings_as_comp; }
            set
            {
                bool v = value;
                if (v == _show_dot_readings_as_comp) return;

                _show_dot_readings_as_comp = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public double MinPointSpacingHz
        {
            get { return _min_point_spacing_hz; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v < 0.0) v = 0.0;
                _min_point_spacing_hz = v;
                enforceOrdering(true);
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool AllowPointReorder
        {
            get { return _allow_point_reorder; }
            set
            {
                bool v = value;
                if (v == _allow_point_reorder) return;
                _allow_point_reorder = v;
                enforceOrdering(true);
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool ParametricEQ
        {
            get { return _parametric_eq; }
            set
            {
                bool v = value;
                if (v == _parametric_eq) return;
                _parametric_eq = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public double QMin
        {
            get { return _q_min; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v <= 0.0) return;
                _q_min = v;
                if (_q_max < _q_min) _q_max = _q_min;
                clampAllQ();
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public double QMax
        {
            get { return _q_max; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v <= 0.0) return;
                _q_max = v;
                if (_q_min > _q_max) _q_min = _q_max;
                clampAllQ();
                raisePointsChanged(false);
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool ShowBandShading
        {
            get { return _show_band_shading; }
            set
            {
                _show_band_shading = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool UsePerBandColours
        {
            get { return _use_per_band_colours; }
            set
            {
                _use_per_band_colours = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        public Color BandShadeColor
        {
            get { return _band_shade_color; }
            set
            {
                _band_shade_color = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        public int BandShadeAlpha
        {
            get { return _band_shade_alpha; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v > 255) v = 255;
                _band_shade_alpha = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public double BandShadeWeightCutoff
        {
            get { return _band_shade_weight_cutoff; }
            set
            {
                double v = value;
                if (double.IsNaN(v) || double.IsInfinity(v)) return;
                if (v < 0.0) v = 0.0;
                _band_shade_weight_cutoff = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public bool ShowAxisScales
        {
            get { return _show_axis_scales; }
            set
            {
                _show_axis_scales = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        public int AxisTickLength
        {
            get { return _axis_tick_length; }
            set
            {
                int v = value;
                if (v < 2) v = 2;
                if (v > 20) v = 20;
                _axis_tick_length = v;
                Invalidate();
            }
        }

        [Category("EQ")]
        public Color AxisTextColor
        {
            get { return _axis_text_color; }
            set
            {
                _axis_text_color = value;
                Invalidate();
            }
        }

        [Category("EQ")]
        public Color AxisTickColor
        {
            get { return _axis_tick_color; }
            set
            {
                _axis_tick_color = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        public IReadOnlyList<EqPoint> Points
        {
            get { return _points_readonly; }
        }

        [Browsable(false)]
        public int SelectedIndex
        {
            get { return _selected_index; }
            set
            {
                int v = value;
                if (v < -1) v = -1;
                if (v >= _points.Count) v = _points.Count - 1;
                if (v == _selected_index) return;

                EqPoint old_point = null;
                int old_index = _selected_index;

                if (old_index >= 0 && old_index < _points.Count)
                {
                    old_point = _points[old_index];
                }

                _selected_index = v;

                if (old_point != null)
                {
                    raisePointUnselected(old_index, old_point);
                }

                if (_selected_index >= 0 && _selected_index < _points.Count)
                {
                    EqPoint new_point = _points[_selected_index];
                    raisePointSelected(_selected_index, new_point);
                }

                raiseSelectedIndexChanged(isDraggingNow());
                Invalidate();
            }
        }

        private double getYAxisStepDb()
        {
            if (_y_axis_step_db > 0.0) return _y_axis_step_db;
            return chooseDbStep(_db_max - _db_min);
        }

        private double chooseDbStep(double span)
        {
            double s = span;
            if (s <= 3.0) return 0.5;
            if (s <= 6.0) return 1.0;
            if (s <= 12.0) return 2.0;
            if (s <= 24.0) return 3.0;
            if (s <= 48.0) return 6.0;
            if (s <= 96.0) return 12.0;
            return 24.0;
        }

        private void raisePointSelected(int index, EqPoint p)
        {
            if (p == null) return;

            EventHandler<EqPointSelectionChangedEventArgs> h = PointSelected;
            if (h != null) h(this, new EqPointSelectionChangedEventArgs(index, p.BandId, p.FrequencyHz, p.GainDb, p.Q));
        }

        private void raisePointUnselected(int index, EqPoint p)
        {
            if (p == null) return;

            EventHandler<EqPointSelectionChangedEventArgs> h = PointUnselected;
            if (h != null) h(this, new EqPointSelectionChangedEventArgs(index, p.BandId, p.FrequencyHz, p.GainDb, p.Q));
        }

        public void ResetPoints()
        {
            resetPointsDefault();
            raisePointsChanged(false);
            Invalidate();
        }

        public void DrawBarChart(double[] data)
        {
            if (data == null || data.Length == 0)
            {
                _bar_chart_data = null;
                _bar_chart_peak_data = null;
                _bar_chart_peak_hold_until_ticks = null;
                updateBarChartPeakTimerState();
                Invalidate();
                return;
            }

            DateTime now_utc = DateTime.UtcNow;
            applyBarChartPeakDecay(now_utc);

            bool reset_peaks = _bar_chart_data == null ||
                               _bar_chart_peak_data == null ||
                               _bar_chart_peak_hold_until_ticks == null ||
                               _bar_chart_data.Length != data.Length ||
                               _bar_chart_peak_data.Length != data.Length ||
                               _bar_chart_peak_hold_until_ticks.Length != data.Length;

            _bar_chart_data = new double[data.Length];
            Array.Copy(data, _bar_chart_data, data.Length);

            if (reset_peaks)
            {
                _bar_chart_peak_data = new double[data.Length];
                _bar_chart_peak_hold_until_ticks = new long[data.Length];
            }

            long hold_until_ticks = now_utc.AddMilliseconds(_bar_chart_peak_hold_ms).Ticks;

            for (int i = 0; i < _bar_chart_data.Length; i++)
            {
                double v = clamp(_bar_chart_data[i], _db_min, _db_max);
                _bar_chart_data[i] = v;

                if (reset_peaks || !_bar_chart_peak_hold_enabled)
                {
                    _bar_chart_peak_data[i] = v;
                    _bar_chart_peak_hold_until_ticks[i] = hold_until_ticks;
                }
                else if (v >= _bar_chart_peak_data[i])
                {
                    _bar_chart_peak_data[i] = v;
                    _bar_chart_peak_hold_until_ticks[i] = hold_until_ticks;
                }
                else if (_bar_chart_peak_data[i] < v)
                {
                    _bar_chart_peak_data[i] = v;
                }
            }

            _bar_chart_peak_last_update_utc = now_utc;
            updateBarChartPeakTimerState();
            Invalidate();
        }

        public void GetDefaults(out double[] F, out double[] G, out double[] Q, out double global_preamp_db, out double min_hz, out double max_hz, out bool parametric_eq, out int band_count, int default_band_count = 10, double default_min_hz = 0.0, double default_max_hz = 4000.0)
        {
            band_count = default_band_count;
            global_preamp_db = 0.0;
            min_hz = default_min_hz;
            max_hz = default_max_hz;
            parametric_eq = true;

            int count = band_count;
            if (count < 2) count = 2;

            F = new double[count];
            G = new double[count];
            Q = new double[count];

            double span = max_hz - min_hz;
            if (span <= 0.0) span = 1.0;

            for (int i = 0; i < count; i++)
            {
                double t = (double)i / (double)(count - 1);
                F[i] = min_hz + (t * span);
                G[i] = 0.0;
                Q[i] = 1.0;
            }
        }

        // MW0LGE(ai) A move can reorder bands or adjust neighbours to maintain spacing.
        internal void SyncFrequencies(ucParametricEq source)
        {
            if (_points.Count != source._points.Count) return;
            foreach (EqPoint point in _points)
                point.FrequencyHz = source.findPointByBandId(point.BandId).FrequencyHz;
            enforceOrdering(false);
            Invalidate();
        }

        public bool SetPointHz(int band_id, double frequency_hz, bool is_dragging = false)
        {
            EqPoint p = findPointByBandId(band_id);
            if (p == null) return false;

            return setPointHzInternal(p, frequency_hz, is_dragging);
        }

        public int GetIndexFromBandId(int band_id)
        {
            for (int i = 0; i < _points.Count; i++)
            {
                if (_points[i].BandId == band_id) return i;
            }

            return -1;
        }

        private EqPoint findPointByBandId(int band_id)
        {
            for (int i = 0; i < _points.Count; i++)
            {
                if (_points[i].BandId == band_id) return _points[i];
            }

            return null;
        }

        private bool setPointHzInternal(EqPoint p, double frequency_hz, bool is_dragging)
        {
            if (p == null) return false;

            int index = _points.IndexOf(p);
            if (index < 0) return false;

            double old_f = p.FrequencyHz;
            double old_g = p.GainDb;
            double old_q = p.Q;

            double freq;

            if (isFrequencyLockedIndex(index))
            {
                freq = getLockedFrequencyForIndex(index);
            }
            else
            {
                freq = clamp(frequency_hz, _frequency_min_hz, _frequency_max_hz);

                if (!_allow_point_reorder)
                {
                    double min_f;
                    double max_f;

                    if (index == 0)
                    {
                        min_f = _frequency_min_hz;
                        max_f = _points[1].FrequencyHz - _min_point_spacing_hz;
                    }
                    else if (index == _points.Count - 1)
                    {
                        min_f = _points[_points.Count - 2].FrequencyHz + _min_point_spacing_hz;
                        max_f = _frequency_max_hz;
                    }
                    else
                    {
                        min_f = _points[index - 1].FrequencyHz + _min_point_spacing_hz;
                        max_f = _points[index + 1].FrequencyHz - _min_point_spacing_hz;
                    }

                    if (max_f < min_f) max_f = min_f;
                    freq = clamp(freq, min_f, max_f);
                }
            }

            if (Math.Abs(p.FrequencyHz - freq) <= 0.000001) return true;

            p.FrequencyHz = freq;

            if (_allow_point_reorder && !isFrequencyLockedIndex(index))
            {
                enforceOrdering(false);

                index = _points.IndexOf(p);

                double min_f = _frequency_min_hz;
                double max_f = _frequency_max_hz;

                if (_points.Count > 1)
                {
                    if (index > 0) min_f = _points[index - 1].FrequencyHz + _min_point_spacing_hz;
                    if (index < _points.Count - 1) max_f = _points[index + 1].FrequencyHz - _min_point_spacing_hz;
                    if (max_f < min_f) max_f = min_f;
                }

                double clamped_freq = clamp(p.FrequencyHz, min_f, max_f);
                if (Math.Abs(clamped_freq - p.FrequencyHz) > 0.000001) p.FrequencyHz = clamped_freq;

                enforceOrdering(false);
            }

            raisePointsChanged(is_dragging);

            if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
            {
                raisePointDataChangedForPoint(p, is_dragging);
            }

            Invalidate();
            return true;
        }

        public void GetPointData(int index, out double frequency_hz, out double gain_db, out double q)
        {
            frequency_hz = 0.0;
            gain_db = 0.0;
            q = 0.0;

            if (index < 0 || index >= _points.Count) return;

            EqPoint p = _points[index];
            frequency_hz = Math.Round(p.FrequencyHz, 3);
            gain_db = Math.Round(p.GainDb, 1);
            q = Math.Round(p.Q, 2); // MW0LGE(ai) Keep the weight while editing linear curves.
        }

        public bool SetPointData(int index, double frequency_hz, double gain_db, double q)
        {
            if (index < 0 || index >= _points.Count) return false;

            EqPoint p = _points[index];

            double old_f = p.FrequencyHz;
            double old_g = p.GainDb;
            double old_q = p.Q;

            if (isFrequencyLockedIndex(index))
                p.FrequencyHz = getLockedFrequencyForIndex(index);
            else
                p.FrequencyHz = clamp(frequency_hz, _frequency_min_hz, _frequency_max_hz);

            p.GainDb = clamp(gain_db, _db_min, _db_max);
            p.Q = clamp(q, _q_min, _q_max);

            enforceOrdering(true);

            if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
            {
                raisePointsChanged(false);
                raisePointDataChangedForPoint(p, false);
                Invalidate();
            }

            return true;
        }

        public void GetPointsData(out double[] frequency_hz, out double[] gain_db, out double[] q)
        {
            int n = _points.Count;

            double[] f = new double[n];
            double[] g = new double[n];
            double[] qq = new double[n];

            for (int i = 0; i < n; i++)
            {
                EqPoint p = _points[i];
                f[i] = p.FrequencyHz;
                g[i] = p.GainDb;
                qq[i] = p.Q;
            }

            frequency_hz = f;
            gain_db = g;
            q = qq;
        }

        public bool SetPointsData(double[] frequency_hz, double[] gain_db, double[] q)
        {
            if (frequency_hz == null || gain_db == null || q == null) return false;
            if (frequency_hz.Length != _points.Count) return false;
            if (gain_db.Length != _points.Count) return false;
            if (q.Length != _points.Count) return false;

            bool any_changed = false;

            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];

                double old_f = p.FrequencyHz;
                double old_g = p.GainDb;
                double old_q = p.Q;

                if (isFrequencyLockedIndex(i))
                    p.FrequencyHz = getLockedFrequencyForIndex(i);
                else
                    p.FrequencyHz = clamp(frequency_hz[i], _frequency_min_hz, _frequency_max_hz);

                p.GainDb = clamp(gain_db[i], _db_min, _db_max);
                p.Q = clamp(q[i], _q_min, _q_max);

                if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                {
                    any_changed = true;
                }
            }

            enforceOrdering(true);

            if (any_changed)
            {
                raisePointsChanged(false);
                Invalidate();
            }

            return true;
        }

        public string SaveToJsonFromPoints(double[] F, double[] G, double[] Q, double global_gain_db, double frequency_min_hz, double frequency_max_hz, bool parametric_eq, bool holdEndGains = false) // MW0LGE(ai)
        {
            if (F == null || G == null || Q == null) return null;
            if (F.Length < 2) return null;
            if (G.Length != F.Length) return null;
            if (Q.Length != F.Length) return null;
            if (double.IsNaN(frequency_min_hz) || double.IsInfinity(frequency_min_hz)) return null;
            if (double.IsNaN(frequency_max_hz) || double.IsInfinity(frequency_max_hz)) return null;
            if (frequency_max_hz <= frequency_min_hz) return null;

            EqJsonState state = new EqJsonState();
            state.ParametricEQ = parametric_eq;
            state.HoldEndGains = holdEndGains; // MW0LGE(ai)
            state.GlobalGainDb = Math.Round(clamp(global_gain_db, _db_min, _db_max), 1);
            state.FrequencyMinHz = Math.Round(frequency_min_hz, 3);
            state.FrequencyMaxHz = Math.Round(frequency_max_hz, 3);
            state.BandCount = F.Length;

            List<EqJsonPoint> pts = new List<EqJsonPoint>(F.Length);

            for (int i = 0; i < F.Length; i++)
            {
                EqJsonPoint jp = new EqJsonPoint();
                jp.FrequencyHz = Math.Round(clamp(F[i], frequency_min_hz, frequency_max_hz), 3);
                jp.GainDb = Math.Round(clamp(G[i], _db_min, _db_max), 1);
                jp.Weight = Math.Round(clamp(Q[i], _q_min, _q_max), 2);
                pts.Add(jp);
            }

            pts[0].FrequencyHz = Math.Round(frequency_min_hz, 3);
            pts[pts.Count - 1].FrequencyHz = Math.Round(frequency_max_hz, 3);

            state.Points = pts;

            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.Formatting = Formatting.Indented;

            return JsonConvert.SerializeObject(state, settings);
        }

        internal static string DecodeProfile(string value)
        {
            try { return Common.Decompress_gzip(value); }
            catch (FormatException) { return null; }
            catch (System.IO.InvalidDataException) { return null; }
            catch (System.IO.IOException) { return null; }
        }

        // MW0LGE(ai) Reject incomplete, unordered or non-finite data before changing any controls.
        private bool ValidProfile(EqJsonState state)
        {
            if (state?.Points == null || state.Points.Count < 2 || state.Points.Count > 256) return false;
            if (state.BandCount != state.Points.Count ||
                !(state.GlobalGainDb >= _db_min && state.GlobalGainDb <= _db_max) ||
                !(state.FrequencyMinHz >= 0 && state.FrequencyMaxHz <= 20000 &&
                  state.FrequencyMaxHz > state.FrequencyMinHz)) return false;
            double previous = -1;
            foreach (EqJsonPoint p in state.Points)
            {
                if (p == null || !(p.FrequencyHz >= state.FrequencyMinHz && p.FrequencyHz <= state.FrequencyMaxHz &&
                    Math.Round(p.FrequencyHz, 3) > previous && p.GainDb >= _db_min && p.GainDb <= _db_max &&
                    (p.Weight ?? 1.0) >= _q_min && (p.Weight ?? 1.0) <= _q_max)) return false;
                if (state.ParametricEQ && !p.Weight.HasValue && p.LegacyQ.HasValue &&
                    !(p.LegacyQ.Value > 0 && p.LegacyQ.Value <= Double.MaxValue)) return false;
                previous = Math.Round(p.FrequencyHz, 3);
            }
            return state.Points[0].FrequencyHz == state.FrequencyMinHz &&
                   state.Points[state.BandCount - 1].FrequencyHz == state.FrequencyMaxHz;
        }

        public bool PointsFromJson(string json, out double[] F, out double[] G, out double[] Q, out double global_gain_db, out double frequency_min_hz, out double frequency_max_hz, out bool parametric_eq, out int band_count)
        {
            return PointsFromJson(json, out F, out G, out Q, out global_gain_db, out frequency_min_hz,
                out frequency_max_hz, out parametric_eq, out band_count, out _);
        }

        // MW0LGE(ai)
        public bool PointsFromJson(string json, out double[] F, out double[] G, out double[] Q, out double global_gain_db, out double frequency_min_hz, out double frequency_max_hz, out bool parametric_eq, out int band_count, out bool holdEndGains)
        {
            return ReadEQ(json, 0, out F, out G, out Q, out global_gain_db, out frequency_min_hz,
                out frequency_max_hz, out parametric_eq, out band_count, out holdEndGains);
        }

        // MW0LGE(ai) Validate the original before fitting. CFC needs both curves on one frequency grid.
        internal EqJsonState ReadProfile(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                EqJsonState state = JsonConvert.DeserializeObject<EqJsonState>(json);
                return ValidProfile(state) ? state : null;
            }
            catch (JsonException) { return null; }
        }

        internal bool ReadEQ(string json, double bin_hz, out double[] F, out double[] G, out double[] Q,
            out double global_gain_db, out double frequency_min_hz, out double frequency_max_hz,
            out bool parametric_eq, out int band_count, out bool holdEndGains)
        {
            F = null;
            G = null;
            Q = null;
            global_gain_db = 0.0;
            frequency_min_hz = 0.0;
            frequency_max_hz = 0.0;
            parametric_eq = false;
            band_count = 0;
            holdEndGains = false; // MW0LGE(ai)

            EqJsonState state = ReadProfile(json);
            if (state == null) return false;
            if (bin_hz > 0) LegacyCurveFit.Convert(bin_hz, state);

            int point_count = state.Points.Count;

            F = new double[point_count];
            G = new double[point_count];
            Q = new double[point_count];
            holdEndGains = state.HoldEndGains; // MW0LGE(ai)

            parametric_eq = state.ParametricEQ;
            global_gain_db = Math.Round(clamp(state.GlobalGainDb, _db_min, _db_max), 1);
            frequency_min_hz = Math.Round(state.FrequencyMinHz, 3);
            frequency_max_hz = Math.Round(state.FrequencyMaxHz, 3);
            band_count = state.BandCount;

            for (int i = 0; i < point_count; i++)
            {
                EqJsonPoint jp = state.Points[i];

                double point_frequency_hz = clamp(jp.FrequencyHz, state.FrequencyMinHz, state.FrequencyMaxHz);
                double gain_db = clamp(jp.GainDb, _db_min, _db_max);
                double q = clamp(jp.Weight ?? 1.0, _q_min, _q_max);

                if (i == 0) point_frequency_hz = state.FrequencyMinHz;
                if (i == point_count - 1) point_frequency_hz = state.FrequencyMaxHz;

                F[i] = Math.Round(point_frequency_hz, 3);
                G[i] = Math.Round(gain_db, 1);
                Q[i] = Math.Round(q, 2);
            }

            return true;
        }

        public string SaveToJson()
        {
            EqJsonState state = new EqJsonState();
            state.BandCount = _points.Count;
            state.ParametricEQ = _parametric_eq;
            state.GlobalGainDb = Math.Round(_global_gain_db, 1);
            state.FrequencyMinHz = Math.Round(_frequency_min_hz, 3);
            state.FrequencyMaxHz = Math.Round(_frequency_max_hz, 3);

            List<EqJsonPoint> pts = new List<EqJsonPoint>(_points.Count);
            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                EqJsonPoint jp = new EqJsonPoint();
                jp.FrequencyHz = Math.Round(p.FrequencyHz, 3);
                jp.GainDb = Math.Round(p.GainDb, 1);
                jp.Weight = Math.Round(p.Q, 2);
                pts.Add(jp);
            }

            state.Points = pts;

            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.Formatting = Formatting.Indented;

            return JsonConvert.SerializeObject(state, settings);
        }

        public bool LoadFromJson(string json)
        {
            EqJsonState state = ReadProfile(json);
            if (state == null) return false;
            LoadProfile(state);
            return true;
        }

        internal void LoadProfile(EqJsonState state)
        {
            bool any_changed = false;

            if (state.BandCount != _points.Count)
            {
                any_changed = true;
                _band_count = state.BandCount;
                resetPointsDefault();
            }

            bool old_param = _parametric_eq;
            double old_global = _global_gain_db;
            double old_frequency_min_hz = _frequency_min_hz;
            double old_frequency_max_hz = _frequency_max_hz;

            _parametric_eq = state.ParametricEQ;
            _global_gain_db = clamp(state.GlobalGainDb, _db_min, _db_max);
            _frequency_min_hz = state.FrequencyMinHz;
            _frequency_max_hz = state.FrequencyMaxHz;

            if (old_param != _parametric_eq) any_changed = true;
            if (Math.Abs(old_global - _global_gain_db) > 0.000001) any_changed = true;
            if (Math.Abs(old_frequency_min_hz - _frequency_min_hz) > 0.000001) any_changed = true;
            if (Math.Abs(old_frequency_max_hz - _frequency_max_hz) > 0.000001) any_changed = true;

            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                EqJsonPoint jp = state.Points[i];

                double old_f = p.FrequencyHz;
                double old_g = p.GainDb;
                double old_q = p.Q;

                if (isFrequencyLockedIndex(i))
                    p.FrequencyHz = getLockedFrequencyForIndex(i);
                else
                    p.FrequencyHz = clamp(jp.FrequencyHz, _frequency_min_hz, _frequency_max_hz);

                p.GainDb = clamp(jp.GainDb, _db_min, _db_max);
                p.Q = clamp(jp.Weight ?? 1.0, _q_min, _q_max);

                if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                {
                    any_changed = true;
                }
            }

            enforceOrdering(true);

            if (any_changed)
            {
                raisePointsChanged(false);
                raiseGlobalGainChanged(false);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle client = ClientRectangle;
            if (client.Width < 2 || client.Height < 2) return;

            using (SolidBrush back = new SolidBrush(BackColor))
            {
                g.FillRectangle(back, client);
            }

            Rectangle plot = getPlotRect();
            if (plot.Width < 2 || plot.Height < 2) return;

            drawGrid(g, plot);

            drawCurve(g, plot);
            if (_show_axis_scales) drawAxisScales(g, plot);
            drawBorder(g, plot);
            drawPoints(g, plot); // MW0LGE(ai) Leave the end handles visible across the plot border.
            drawGlobalGainHandle(g, plot);
            if (_show_readout) drawReadout(g, plot);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _curveLayer?.Dispose(); // MW0LGE(ai)
                _shadePixels = null;
                if (_bar_chart_peak_timer != null)
                {
                    _bar_chart_peak_timer.Stop();
                    _bar_chart_peak_timer.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            Focus();

            Rectangle plot = getPlotRect();

            if (e.Button != MouseButtons.Left) return;

            if (hitTestGlobalGainHandle(plot, e.Location))
            {
                _dragging_global_gain = true;
                _dragging_point = false;
                _drag_index = -1;

                _drag_point_ref = null;
                _drag_dirty_point = false;
                _drag_dirty_global_gain = false;
                _drag_dirty_selected_index = false;

                Capture = true;
                Invalidate();
                return;
            }

            if (plot.Contains(e.Location))
            {
                int idx = hitTestPoint(plot, e.Location);
                if (idx >= 0)
                {
                    SelectedIndex = idx;

                    _dragging_point = true;
                    _dragging_global_gain = false;
                    _drag_index = idx;

                    _drag_point_ref = _points[idx];
                    _drag_dirty_point = false;
                    _drag_dirty_global_gain = false;
                    _drag_dirty_selected_index = false;

                    Capture = true;
                    Invalidate();
                    return;
                }
            }

            SelectedIndex = -1;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            Rectangle plot = getPlotRect();

            if (_dragging_global_gain)
            {
                if (!Capture) return;
                double db = dbFromY(plot, e.Location.Y);
                GlobalGainDb = db;
                return;
            }

            if (_dragging_point)
            {
                if (!Capture) return;
                if (_drag_index < 0 || _drag_index >= _points.Count) return;

                EqPoint p = _points[_drag_index];

                double old_f = p.FrequencyHz;
                double old_g = p.GainDb;
                double old_q = p.Q;

                double freq = p.FrequencyHz;
                double gain = dbFromY(plot, e.Location.Y);

                gain = clamp(gain, _db_min, _db_max);

                if (!isFrequencyLockedIndex(_drag_index))
                {
                    freq = freqFromX(plot, e.Location.X);
                    freq = clamp(freq, _frequency_min_hz, _frequency_max_hz);

                    if (!_allow_point_reorder)
                    {
                        double min_f;
                        double max_f;

                        if (_drag_index == 0)
                        {
                            min_f = _frequency_min_hz;
                            max_f = _points[1].FrequencyHz - _min_point_spacing_hz;
                        }
                        else if (_drag_index == _points.Count - 1)
                        {
                            min_f = _points[_points.Count - 2].FrequencyHz + _min_point_spacing_hz;
                            max_f = _frequency_max_hz;
                        }
                        else
                        {
                            min_f = _points[_drag_index - 1].FrequencyHz + _min_point_spacing_hz;
                            max_f = _points[_drag_index + 1].FrequencyHz - _min_point_spacing_hz;
                        }

                        if (max_f < min_f) max_f = min_f;
                        freq = clamp(freq, min_f, max_f);
                    }
                }

                bool changed = false;

                if (Math.Abs(p.FrequencyHz - freq) > 0.000001)
                {
                    p.FrequencyHz = freq;
                    changed = true;
                }

                if (Math.Abs(p.GainDb - gain) > 0.000001)
                {
                    p.GainDb = gain;
                    changed = true;
                }

                if (changed)
                {
                    if (_allow_point_reorder && !isFrequencyLockedIndex(_drag_index))
                    {
                        enforceOrdering(false);

                        int idx = _drag_index;
                        double min_f = _frequency_min_hz;
                        double max_f = _frequency_max_hz;

                        if (_points.Count > 1)
                        {
                            if (idx > 0) min_f = _points[idx - 1].FrequencyHz + _min_point_spacing_hz;
                            if (idx < _points.Count - 1) max_f = _points[idx + 1].FrequencyHz - _min_point_spacing_hz;
                            if (max_f < min_f) max_f = min_f;
                        }

                        double clamped_freq = clamp(p.FrequencyHz, min_f, max_f);
                        if (Math.Abs(clamped_freq - p.FrequencyHz) > 0.000001) p.FrequencyHz = clamped_freq;

                        enforceOrdering(false);
                    }

                    _drag_dirty_point = true;

                    raisePointsChanged(true);
                    if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                    {
                        raisePointDataChangedForPoint(p, true);
                    }
                    Invalidate();
                }

                return;
            }

            bool want_hand = false;

            if (hitTestGlobalGainHandle(plot, e.Location))
            {
                want_hand = true;
            }
            else if (plot.Contains(e.Location))
            {
                int idx = hitTestPoint(plot, e.Location);
                if (idx >= 0) want_hand = true;
            }

            Cursor = want_hand ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            bool was_dragging_point = _dragging_point;
            bool was_dragging_global_gain = _dragging_global_gain;

            EqPoint drag_point_ref = _drag_point_ref;

            bool point_dirty = _drag_dirty_point;
            bool global_dirty = _drag_dirty_global_gain;
            bool selected_dirty = _drag_dirty_selected_index;

            if (Capture) Capture = false;

            _dragging_global_gain = false;
            _dragging_point = false;
            _drag_index = -1;

            _drag_point_ref = null;
            _drag_dirty_point = false;
            _drag_dirty_global_gain = false;
            _drag_dirty_selected_index = false;

            if (was_dragging_point && point_dirty)
            {
                raisePointsChanged(false);
                if (drag_point_ref != null) raisePointDataChangedForPoint(drag_point_ref, false);
            }

            if (was_dragging_global_gain && global_dirty)
            {
                raiseGlobalGainChanged(false);
            }

            if (selected_dirty)
            {
                raiseSelectedIndexChanged(false);
            }

            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            bool dragging = isDraggingNow();

            Rectangle plot = getPlotRect();

            double steps = (double)e.Delta / 120.0;
            if (steps == 0.0) return;

            if (_selected_index < 0 || _selected_index >= _points.Count)
            {
                if (hitTestGlobalGainHandle(plot, e.Location))
                {
                    GlobalGainDb = clamp(_global_gain_db + (steps * 0.5), _db_min, _db_max);
                }

                return;
            }

            if (!plot.Contains(e.Location)) return;

            EqPoint p = _points[_selected_index];

            double old_f = p.FrequencyHz;
            double old_g = p.GainDb;
            double old_q = p.Q;

            bool ctrl = (ModifierKeys & Keys.Control) == Keys.Control;
            bool shift = (ModifierKeys & Keys.Shift) == Keys.Shift;

            if (ctrl)
            {
                if (isFrequencyLockedIndex(_selected_index)) return;

                double step_hz = chooseFrequencyStep((_frequency_max_hz - _frequency_min_hz)) / 5.0;
                if (step_hz < 1.0) step_hz = 1.0;

                double freq = p.FrequencyHz + (steps * step_hz);
                freq = clamp(freq, _frequency_min_hz, _frequency_max_hz);

                if (!_allow_point_reorder)
                {
                    double min_f;
                    double max_f;

                    if (_selected_index == 0)
                    {
                        min_f = _frequency_min_hz;
                        max_f = _points[1].FrequencyHz - _min_point_spacing_hz;
                    }
                    else if (_selected_index == _points.Count - 1)
                    {
                        min_f = _points[_points.Count - 2].FrequencyHz + _min_point_spacing_hz;
                        max_f = _frequency_max_hz;
                    }
                    else
                    {
                        min_f = _points[_selected_index - 1].FrequencyHz + _min_point_spacing_hz;
                        max_f = _points[_selected_index + 1].FrequencyHz - _min_point_spacing_hz;
                    }

                    if (max_f < min_f) max_f = min_f;

                    freq = clamp(freq, min_f, max_f);
                }

                if (Math.Abs(freq - p.FrequencyHz) > 0.000001)
                {
                    p.FrequencyHz = freq;

                    if (_allow_point_reorder)
                    {
                        enforceOrdering(false);

                        int idx = _selected_index;
                        double min_f = _frequency_min_hz;
                        double max_f = _frequency_max_hz;

                        if (_points.Count > 1)
                        {
                            if (idx > 0) min_f = _points[idx - 1].FrequencyHz + _min_point_spacing_hz;
                            if (idx < _points.Count - 1) max_f = _points[idx + 1].FrequencyHz - _min_point_spacing_hz;
                            if (max_f < min_f) max_f = min_f;
                        }

                        double clamped_freq = clamp(p.FrequencyHz, min_f, max_f);
                        if (Math.Abs(clamped_freq - p.FrequencyHz) > 0.000001) p.FrequencyHz = clamped_freq;

                        enforceOrdering(false);
                    }

                    raisePointsChanged(false);
                    if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                    {
                        raisePointDataChangedForPoint(p, dragging);
                    }
                    Invalidate();
                }

                return;
            }

            if (!_parametric_eq)
            {
                double gain = clamp(p.GainDb + (steps * 0.5), _db_min, _db_max);
                if (Math.Abs(gain - p.GainDb) > 0.000001)
                {
                    p.GainDb = gain;
                    raisePointsChanged(false);
                    if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                    {
                        raisePointDataChangedForPoint(p, dragging);
                    }
                    Invalidate();
                }
                return;
            }

            if (shift)
            {
                double gain = clamp(p.GainDb + (steps * 0.5), _db_min, _db_max);
                if (Math.Abs(gain - p.GainDb) > 0.000001)
                {
                    p.GainDb = gain;
                    raisePointsChanged(false);
                    if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                    {
                        raisePointDataChangedForPoint(p, dragging);
                    }
                    Invalidate();
                }
                return;
            }

            double factor = Math.Pow(1.12, steps);
            double qv = clamp(p.Q * factor, _q_min, _q_max);

            if (Math.Abs(qv - p.Q) > 0.000001)
            {
                p.Q = qv;
                raisePointsChanged(dragging);
                if (Math.Abs(p.FrequencyHz - old_f) > 0.000001 || Math.Abs(p.GainDb - old_g) > 0.000001 || Math.Abs(p.Q - old_q) > 0.000001)
                {
                    raisePointDataChangedForPoint(p, dragging);
                }
                Invalidate();
            }
        }

        private bool isDraggingNow()
        {
            return _dragging_global_gain || _dragging_point;
        }

        private int getAxisLabelMaxWidth()
        {
            double step_db = getYAxisStepDb();

            string s1 = formatDbTick(_db_min, step_db);
            string s2 = formatDbTick(_db_max, step_db);

            Size sz1 = TextRenderer.MeasureText(s1, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Size sz2 = TextRenderer.MeasureText(s2, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

            return Math.Max(sz1.Width, sz2.Width);
        }

        private int getComputedPlotMarginLeft()
        {
            int m = _plot_margin_left;

            if (_show_axis_scales)
            {
                int label_w = getAxisLabelMaxWidth();
                int need = _axis_tick_length + 4 + label_w + 8;
                if (need > m) m = need;
            }

            if (m < 10) m = 10;
            return m;
        }

        private int getComputedPlotMarginRight()
        {
            int m = _plot_margin_right;

            int gain_need = _global_handle_x_offset + (_global_handle_size * 2) + _global_hit_extra + 6;

            if (gain_need > m) m = gain_need;

            if (m < 10) m = 10;
            return m;
        }

        private Rectangle getPlotRect()
        {
            Rectangle r = ClientRectangle;

            int left = getComputedPlotMarginLeft();
            int right = getComputedPlotMarginRight();
            int bottom = getComputedPlotMarginBottom();

            int x = r.X + left;
            int y = r.Y + _plot_margin_top;
            int w = r.Width - left - right;
            int h = r.Height - _plot_margin_top - bottom;

            if (w < 1) w = 1;
            if (h < 1) h = 1;

            return new Rectangle(x, y, w, h);
        }

        private void drawGrid(Graphics g, Rectangle plot)
        {
            using (SolidBrush plot_back = new SolidBrush(Color.FromArgb(18, 18, 18)))
            {
                g.FillRectangle(plot_back, plot);
            }

            drawBarChart(g, plot);

            using (Pen grid_pen = new Pen(Color.FromArgb(45, 45, 45), 1f))
            {
                if (_log_scale)
                {
                    List<double> ticks = getLogFrequencyTicks(plot);
                    for (int i = 0; i < ticks.Count; i++)
                    {
                        float x = xFromFreq(plot, ticks[i]);
                        g.DrawLine(grid_pen, x, plot.Top, x, plot.Bottom);
                    }
                }
                else
                {
                    int v_lines = 10;
                    for (int i = 0; i <= v_lines; i++)
                    {
                        float t = (float)i / (float)v_lines;
                        int x = plot.Left + (int)Math.Round(t * plot.Width);
                        g.DrawLine(grid_pen, x, plot.Top, x, plot.Bottom);
                    }
                }

                double step_db = getYAxisStepDb();
                double start = Math.Ceiling(_db_min / step_db) * step_db;

                for (double db = start; db <= _db_max + 0.000001; db += step_db)
                {
                    float y = yFromDb(plot, db);
                    g.DrawLine(grid_pen, plot.Left, y, plot.Right, y);
                }
            }

            using (Pen zero_pen = new Pen(Color.FromArgb(75, 75, 75), 1.5f))
            {
                float y0 = yFromDb(plot, 0.0);
                g.DrawLine(zero_pen, plot.Left, y0, plot.Right, y0);
            }

            if (_global_gain_is_horiz_line)
            {
                using (Pen global_gain_pen = new Pen(Color.FromArgb(180, Color.White), 1.5f))
                {
                    global_gain_pen.DashStyle = DashStyle.Dash;
                    float y = yFromDb(plot, _global_gain_db);
                    g.DrawLine(global_gain_pen, plot.Left, y, plot.Right, y);
                }
            }
        }

        private void drawBarChart(Graphics g, Rectangle plot)
        {
            if (_bar_chart_data == null) return;
            if (_bar_chart_data.Length == 0) return;

            applyBarChartPeakDecay(DateTime.UtcNow);

            using (SolidBrush bar_brush = new SolidBrush(Color.FromArgb(_bar_chart_fill_alpha, _bar_chart_fill_color.R, _bar_chart_fill_color.G, _bar_chart_fill_color.B)))
            using (Pen peak_pen = new Pen(Color.FromArgb(_bar_chart_peak_alpha, _bar_chart_peak_color.R, _bar_chart_peak_color.G, _bar_chart_peak_color.B), 1f))
            {
                int count = _bar_chart_data.Length;

                for (int i = 0; i < count; i++)
                {
                    int seg_left;
                    int seg_right;

                    if (_log_scale)
                    {
                        double edge_left_f = frequencyFromNormalizedPosition((double)i / (double)count);
                        double edge_right_f = frequencyFromNormalizedPosition((double)(i + 1) / (double)count);

                        seg_left = (int)Math.Round(xFromFreq(plot, edge_left_f));
                        seg_right = (int)Math.Round(xFromFreq(plot, edge_right_f));
                    }
                    else
                    {
                        seg_left = plot.Left + (int)Math.Round(((double)i * (double)plot.Width) / (double)count);
                        seg_right = plot.Left + (int)Math.Round(((double)(i + 1) * (double)plot.Width) / (double)count);
                    }

                    int seg_width = seg_right - seg_left;

                    if (seg_width <= 0) continue;

                    int bar_width = seg_width > 1 ? seg_width - 1 : seg_width;
                    if (bar_width < 1) bar_width = 1;

                    double db = clamp(_bar_chart_data[i], _db_min, _db_max);
                    int top = (int)Math.Round(yFromDb(plot, db));
                    int height = plot.Bottom - top;
                    if (height < 1) height = 1;
                    if (top < plot.Top)
                    {
                        height -= (plot.Top - top);
                        top = plot.Top;
                    }
                    if (top + height > plot.Bottom)
                    {
                        height = plot.Bottom - top;
                    }

                    if (height > 0)
                    {
                        g.FillRectangle(bar_brush, seg_left, top, bar_width, height);
                    }

                    if (_bar_chart_peak_hold_enabled && _bar_chart_peak_data != null && i < _bar_chart_peak_data.Length)
                    {
                        double peak_db = clamp(_bar_chart_peak_data[i], _db_min, _db_max);
                        int peak_y = (int)Math.Round(yFromDb(plot, peak_db));
                        if (peak_y < plot.Top) peak_y = plot.Top;
                        if (peak_y > plot.Bottom - 1) peak_y = plot.Bottom - 1;

                        int peak_x2 = seg_left + bar_width - 1;
                        if (peak_x2 < seg_left) peak_x2 = seg_left;

                        g.DrawLine(peak_pen, seg_left, peak_y, peak_x2, peak_y);
                    }
                }
            }
        }

        // MW0LGE(ai) WDSP 2.2.0
        private volatile PointF[] appliedCurve;
        internal void ReadCurve(int channel, Action<int, double[], double[]> read, bool normalized)
        {
            double[] x = new double[1024];
            double[] y = new double[1024];
            read(channel, x, y);
            if (!(x[1023] > x[0])) return;
            PointF[] curve = new PointF[1024];
            for (int i = 0; i < curve.Length; i++)
            {
                // Normalised EQ coordinates are scaled by the two fixed editor edges at draw time.
                double frequency = normalized ? (x[i] - x[0]) / (x[1023] - x[0]) : x[i];
                curve[i] = new PointF((float)frequency, (float)y[i]);
            }
            normalizedCurve = normalized;
            appliedCurve = curve;
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke((Action)Invalidate); }
                catch (InvalidOperationException) { } // The form closed between checks.
            }
            else Invalidate();
        }

        private bool normalizedCurve;
        // MW0LGE(ai) Cache the response separately from the live CFC bars and peak markers.
        private Bitmap _curveLayer;
        private int[] _shadePixels;
        private (PointF[] curve, Size size, bool normalized, bool log, double low, double high,
            double minDb, double maxDb, double gain, bool preComp, bool weighted, int selected,
            bool shade, int alpha, double cutoff) _curveKey;
        private (double hz, double db, double weight, Color color)[] _bandState;

        private void drawCurve(Graphics g, Rectangle plot)
        {
            if (_points.Count < 2) return;
            PointF[] curve = appliedCurve;
            (PointF[] curve, Size Size, bool normalized, bool _log_scale, double _frequency_min_hz,
                double _frequency_max_hz, double _db_min, double _db_max, double _global_gain_db,
                bool _global_gain_is_horiz_line, bool _parametric_eq, int _selected_index, bool _show_band_shading,
                int _band_shade_alpha, double _band_shade_weight_cutoff) key =
                (curve, plot.Size, normalized: normalizedCurve, _log_scale, _frequency_min_hz, _frequency_max_hz,
                _db_min, _db_max, _global_gain_db, _global_gain_is_horiz_line, _parametric_eq, _selected_index,
                _show_band_shading, _band_shade_alpha, _band_shade_weight_cutoff);

            bool changed = !_curveKey.Equals(key);
            if (_bandState == null || _bandState.Length != _points.Count)
            {
                _bandState = new (double, double, double, Color)[_points.Count];
                changed = true;
            }
            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                (double FrequencyHz, double GainDb, double Q, Color) band =
                    (p.FrequencyHz, p.GainDb, p.Q, _use_per_band_colours ? getPointDisplayColor(i) : _band_shade_color);
                if (!_bandState[i].Equals(band)) changed = true;
                _bandState[i] = band;
            }

            if (changed || _curveLayer == null)
            {
                if (_curveLayer == null || _curveLayer.Size != plot.Size)
                {
                    _curveLayer?.Dispose();
                    _curveLayer = new Bitmap(plot.Width, plot.Height);
                    _shadePixels = new int[plot.Width * plot.Height];
                }
                Rectangle bounds = new Rectangle(Point.Empty, plot.Size);
                PointF[] pts = new PointF[curve == null ? _points.Count : curve.Length];
                for (int i = 0; i < pts.Length; i++)
                {
                    double f = curve == null ? _points[i].FrequencyHz : curve[i].X;
                    if (curve != null && key.normalized)
                        f = _frequency_min_hz + f * (_frequency_max_hz - _frequency_min_hz);
                    double db = curve == null ? _points[i].GainDb : curve[i].Y;
                    if (!_global_gain_is_horiz_line) db += _global_gain_db;
                    pts[i] = new PointF(xFromFreq(bounds, f), yFromDb(bounds, db));
                }

                Array.Clear(_shadePixels, 0, _shadePixels.Length);
                if (_show_band_shading && _band_shade_alpha > 0)
                    drawBandShading(bounds, pts, curve != null && _parametric_eq);

                System.Drawing.Imaging.BitmapData data = _curveLayer.LockBits(bounds, System.Drawing.Imaging.ImageLockMode.WriteOnly, _curveLayer.PixelFormat);
                try { System.Runtime.InteropServices.Marshal.Copy(_shadePixels, 0, data.Scan0, _shadePixels.Length); }
                finally { _curveLayer.UnlockBits(data); }

                using (Graphics layer = Graphics.FromImage(_curveLayer))
                using (Pen pen = new Pen(Color.White, 2f) { LineJoin = LineJoin.Round })
                {
                    layer.SmoothingMode = SmoothingMode.AntiAlias;
                    layer.DrawLines(pen, pts);
                }
                _curveKey = key;
            }
            g.DrawImageUnscaled(_curveLayer, plot.Location);
        }

        // MW0LGE(ai) Share the WDSP spline basis between profile conversion and band shading.
        internal static void SplineBasis(double[] knots, int span, int degree, double u, double[] values)
        {
            values[0] = 1;
            for (int d = 1; d <= degree; d++)
            {
                double carry = 0;
                for (int j = 0; j < d; j++)
                {
                    double lo = knots[span + 1 + j - d], hi = knots[span + 1 + j];
                    double scale = hi > lo ? values[j] / (hi - lo) : 0;
                    values[j] = carry + (hi - u) * scale;
                    carry = (u - lo) * scale;
                }
                values[d] = carry;
            }
        }

        private void drawBandShading(Rectangle plot, PointF[] pts, bool weighted)
        {
            int count = _bandState.Length;
            int degree = weighted ? Math.Min(3, count - 1) : 1;
            int spans = count - degree;
            double[] knots = new double[count + degree + 1];
            for (int i = 0; i < knots.Length; i++)
            {
                double pos = clamp((double)(i - degree) / spans, 0, 1) * (count - 1);
                int j = Math.Min((int)pos, count - 2);
                knots[i] = _bandState[j].hz + (pos - j) * (_bandState[j + 1].hz - _bandState[j].hz);
            }

            double[] basis = new double[degree + 1];
            double zero = yFromDb(plot, 0);
            double opacity = _band_shade_alpha * (_global_gain_is_horiz_line ? 0.52 : 1.0);
            int segment = 0, span = 0, last = pts.Length - 1;
            for (int x = 0; x < plot.Width; x++)
            {
                if (x < pts[0].X || x > pts[last].X) continue;
                while (segment < last - 1 && pts[segment + 1].X <= x) segment++;
                PointF a = pts[segment], b = pts[segment + 1];
                double dx = b.X - a.X;
                double t = dx > 0 ? (x - a.X) / dx : 0;
                double edge = a.Y + t * (b.Y - a.Y);
                double sample = segment + t;
                while (span < spans - 1 && sample >= (span + 1) * last / spans) span++;
                int start = span * last / spans, end = (span + 1) * last / spans;
                int k = span + degree;
                double u = knots[k] + (sample - start) / (end - start) * (knots[k + 1] - knots[k]);

                // Cox-de Boor basis for the two or four points influencing this part of the curve.
                SplineBasis(knots, k, degree, u, basis); // MW0LGE(ai) Shared with profile conversion.

                double r = 0, g = 0, bMix = 0, total = 0, selected = 0;
                for (int j = 0; j <= degree; j++)
                {
                    (double hz, double db, double weight, Color color) band = _bandState[span + j];
                    double w = basis[j] * (weighted ? band.weight : 1);
                    total += w;
                    if (span + j == _selected_index) selected = w;
                    r += w * band.color.R * band.color.R;
                    g += w * band.color.G * band.color.G;
                    bMix += w * band.color.B * band.color.B;
                }
                if (total <= 0) continue;
                int rgb = ((int)Math.Sqrt(r / total) << 16) | ((int)Math.Sqrt(g / total) << 8) | (int)Math.Sqrt(bMix / total);
                double focus = selected / total;
                double alpha = opacity * (focus > _band_shade_weight_cutoff ? 1 + 0.55 * focus : 1);

                // Fade boosts and cuts towards zero, with a narrow glow either side of the line.
                double slope = Math.Abs(b.Y - a.Y) / Math.Max(0.01, dx);
                double radius = Math.Min(18, 8 * Math.Sqrt(1 + slope * slope));
                int top = Math.Max(0, (int)Math.Min(zero, edge - radius));
                int bottom = Math.Min(plot.Height - 1, (int)Math.Max(zero, edge + radius));
                for (int y = top; y <= bottom; y++)
                {
                    double fill = edge == zero ? 0 : (y - zero) / (edge - zero);
                    if (fill < 0 || fill > 1) fill = 0;
                    double glow = Math.Max(0, 1 - Math.Abs(y - edge) / radius);
                    int intensity = (int)Math.Min(255, alpha * (fill * (1.20 + 0.55 * fill) + glow * glow));
                    _shadePixels[y * plot.Width + x] = (intensity << 24) | rgb;
                }
            }
        }

        private void drawGlobalGainHandle(Graphics g, Rectangle plot)
        {
            float y = yFromDb(plot, _global_gain_db);

            int hx = plot.Right + _global_handle_x_offset;
            int s = _global_handle_size;

            Point[] tri = new Point[3];
            tri[0] = new Point(hx, (int)Math.Round(y));
            tri[1] = new Point(hx + s, (int)Math.Round(y) - s);
            tri[2] = new Point(hx + s, (int)Math.Round(y) + s);

            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillPolygon(b, tri);
            }

            using (Pen p = new Pen(Color.FromArgb(40, 40, 40), 1f))
            {
                g.DrawPolygon(p, tri);
            }
        }

        private void drawPoints(Graphics g, Rectangle plot)
        {
            // MW0LGE(ai) Draw the selection and its readout last when points overlap.
            for (int pass = 0; pass <= _points.Count; pass++)
            {
                if (pass == _selected_index) continue;
                int i = pass == _points.Count ? _selected_index : pass;
                if (i < 0 || i >= _points.Count) break;
                EqPoint p = _points[i];

                float x = xFromFreq(plot, p.FrequencyHz);
                float y = yFromDb(plot, p.GainDb);

                bool selected = (i == _selected_index);

                Color dot_col = getPointDisplayColor(i);

                float r = _point_radius;
                if (selected) r = r + 1f;

                // MW0LGE(ai) Keep the band's colour when selected and mark it with a soft halo.
                if (selected)
                {
                    float outer = r + 10f;
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(x - outer, y - outer, outer * 2, outer * 2);
                        using (PathGradientBrush halo = new PathGradientBrush(path))
                        {
                            halo.CenterColor = Color.FromArgb(190, dot_col);
                            halo.SurroundColors = new[] { Color.FromArgb(0, dot_col) };
                            g.FillPath(halo, path);
                        }
                    }
                    using (Pen ring = new Pen(Color.FromArgb(230, Color.White), 1.4f))
                        g.DrawEllipse(ring, x - r - 1f, y - r - 1f, r * 2 + 2f, r * 2 + 2f);
                }

                using (SolidBrush b = new SolidBrush(dot_col))
                {
                    g.FillEllipse(b, x - r, y - r, r * 2f, r * 2f);
                }

                using (Pen outline = new Pen(Color.FromArgb(16, 18, 22), 1.5f))
                {
                    g.DrawEllipse(outline, x - r, y - r, r * 2f, r * 2f);
                }

                if (_show_dot_readings && _dragging_point && i == _drag_index)
                {
                    drawDotReading(g, plot, p, x, y, r);
                }
            }
        }

        private void drawDotReading(Graphics g, Rectangle plot, EqPoint p, float dot_x, float dot_y, float dot_radius)
        {
            string text = "F " + formatDotReadingHz(p.FrequencyHz) + "   " + (_show_dot_readings_as_comp ? "C" : "G") + " " + formatDotReadingDb(p.GainDb);
            if (_parametric_eq) text += "   W " + p.Q.ToString("0.00");

            Size text_size = TextRenderer.MeasureText(text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

            int pad_x = 8;
            int pad_y = 5;
            int radius = 8;
            float gap = 8f;
            float side_gap = 14f;
            float edge_pad = 2f;
            float plot_center_x = plot.Left + (plot.Width * 0.5f);
            bool prefer_left = dot_x >= plot_center_x;

            RectangleF panel = new RectangleF(0f, 0f,
                                              text_size.Width + (pad_x * 2),
                                              text_size.Height + (pad_y * 2));

            panel.X = dot_x - (panel.Width * 0.5f);
            panel.Y = dot_y - dot_radius - gap - panel.Height;

            bool flip_below = panel.Y < plot.Top + edge_pad;
            if (flip_below)
            {
                panel.Y = dot_y + dot_radius + gap;
                panel.X = prefer_left ? (dot_x - side_gap - panel.Width) : (dot_x + side_gap);
            }

            if (panel.Bottom > plot.Bottom - edge_pad)
            {
                panel.Y = dot_y - dot_radius - gap - panel.Height;
                panel.X = dot_x - (panel.Width * 0.5f);
            }

            if (panel.X < plot.Left + edge_pad) panel.X = plot.Left + edge_pad;
            if (panel.Right > plot.Right - edge_pad) panel.X = plot.Right - edge_pad - panel.Width;
            if (panel.Y < plot.Top + edge_pad) panel.Y = plot.Top + edge_pad;
            if (panel.Bottom > plot.Bottom - edge_pad) panel.Y = plot.Bottom - edge_pad - panel.Height;

            using (GraphicsPath path = createRoundedRectPath(panel, radius))
            using (SolidBrush panel_brush = new SolidBrush(Color.FromArgb(150, 18, 18, 18)))
            using (Pen panel_pen = new Pen(Color.FromArgb(90, 255, 220, 120), 1f))
            using (SolidBrush text_brush = new SolidBrush(Color.FromArgb(255, 235, 90)))
            {
                g.FillPath(panel_brush, path);
                g.DrawPath(panel_pen, path);
                g.DrawString(text, Font, text_brush, panel.X + pad_x, panel.Y + pad_y);
            }
        }

        private GraphicsPath createRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;

            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d < 2f)
            {
                path.AddRectangle(rect);
                return path;
            }

            RectangleF arc = new RectangleF(rect.X, rect.Y, d, d);
            path.AddArc(arc, 180f, 90f);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270f, 90f);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0f, 90f);
            arc.X = rect.X;
            path.AddArc(arc, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        private void drawAxisScales(Graphics g, Rectangle plot)
        {
            using (Pen tick_pen = new Pen(_axis_tick_color, 1f))
            using (SolidBrush text_brush = new SolidBrush(_axis_text_color))
            {
                double step_db = getYAxisStepDb();
                double start_db = Math.Ceiling(_db_min / step_db) * step_db;

                bool drew_min = false;
                bool drew_max = false;

                for (double db = start_db; db <= _db_max + 0.000001; db += step_db)
                {
                    if (Math.Abs(db - _db_min) < 0.000001) drew_min = true;
                    if (Math.Abs(db - _db_max) < 0.000001) drew_max = true;

                    float y = yFromDb(plot, db);
                    g.DrawLine(tick_pen, plot.Left - _axis_tick_length, y, plot.Left, y);

                    string s = formatDbTick(db, step_db);
                    SizeF sz = g.MeasureString(s, Font);
                    float tx = plot.Left - _axis_tick_length - 4f - sz.Width;
                    float ty = y - (sz.Height * 0.5f);
                    g.DrawString(s, Font, text_brush, tx, ty);
                }

                if (!drew_min)
                {
                    double db = _db_min;
                    float y = yFromDb(plot, db);
                    g.DrawLine(tick_pen, plot.Left - _axis_tick_length, y, plot.Left, y);

                    string s = formatDbTick(db, step_db);
                    SizeF sz = g.MeasureString(s, Font);
                    float tx = plot.Left - _axis_tick_length - 4f - sz.Width;
                    float ty = y - (sz.Height * 0.5f);
                    g.DrawString(s, Font, text_brush, tx, ty);
                }

                if (!drew_max)
                {
                    double db = _db_max;
                    float y = yFromDb(plot, db);
                    g.DrawLine(tick_pen, plot.Left - _axis_tick_length, y, plot.Left, y);

                    string s = formatDbTick(db, step_db);
                    SizeF sz = g.MeasureString(s, Font);
                    float tx = plot.Left - _axis_tick_length - 4f - sz.Width;
                    float ty = y - (sz.Height * 0.5f);
                    g.DrawString(s, Font, text_brush, tx, ty);
                }

                double span = _frequency_max_hz - _frequency_min_hz;
                if (span <= 0.0) span = 1.0;

                float tick_top = plot.Bottom;
                float tick_bottom = plot.Bottom + _axis_tick_length;

                float labels_y = plot.Bottom + _axis_tick_length + 2f;

                if (_log_scale)
                {
                    List<double> ticks = getLogFrequencyTicks(plot);
                    for (int i = 0; i < ticks.Count; i++)
                    {
                        double f = ticks[i];
                        float x = xFromFreq(plot, f);
                        g.DrawLine(tick_pen, x, tick_top, x, tick_bottom);

                        string s = formatHzTick(f);
                        SizeF sz = g.MeasureString(s, Font);
                        float tx = x - (sz.Width * 0.5f);
                        float ty = labels_y;
                        g.DrawString(s, Font, text_brush, tx, ty);
                    }
                }
                else
                {
                    double step_f = chooseFrequencyStep(span);
                    double first = Math.Ceiling(_frequency_min_hz / step_f) * step_f;

                    for (double f = first; f <= _frequency_max_hz + 0.000001; f += step_f)
                    {
                        float x = xFromFreq(plot, f);
                        g.DrawLine(tick_pen, x, tick_top, x, tick_bottom);

                        string s = formatHzTick(f);
                        SizeF sz = g.MeasureString(s, Font);
                        float tx = x - (sz.Width * 0.5f);
                        float ty = labels_y;
                        g.DrawString(s, Font, text_brush, tx, ty);
                    }
                }
            }
        }

        private string formatDbTick(double db, double step_db)
        {
            string fmt = "0";
            double abs_step = Math.Abs(step_db);

            if (abs_step < 1.0)
                fmt = "0.##";
            else if (Math.Abs(abs_step - Math.Round(abs_step)) > 0.000001)
                fmt = "0.#";

            if (Math.Abs(db) < 0.000001) return "0";
            if (db > 0.0) return "+" + db.ToString(fmt);
            return db.ToString(fmt);
        }

        private string formatHzTick(double hz)
        {
            double abs_hz = Math.Abs(hz);

            if (abs_hz >= 1000.0)
            {
                double khz = hz / 1000.0;
                if (Math.Abs(khz) >= 10.0) return khz.ToString("0.#") + "k";
                return khz.ToString("0.##") + "k";
            }

            if (abs_hz >= 100.0) return hz.ToString("0");
            if (abs_hz >= 10.0) return hz.ToString("0.#");
            return hz.ToString("0.##");
        }

        private double chooseFrequencyStep(double span)
        {
            double s = span;
            if (s <= 300.0) return 25.0;
            if (s <= 600.0) return 50.0;
            if (s <= 1200.0) return 100.0;
            if (s <= 2500.0) return 250.0;
            if (s <= 6000.0) return 500.0;
            if (s <= 12000.0) return 1000.0;
            if (s <= 24000.0) return 2000.0;
            return 5000.0;
        }

        private void drawBorder(Graphics g, Rectangle plot)
        {
            using (Pen border = new Pen(Color.FromArgb(70, 70, 70), 1f))
            {
                g.DrawRectangle(border, plot);
            }
        }

        private void drawReadout(Graphics g, Rectangle plot)
        {
            int readout_y = ClientRectangle.Bottom - (Font.Height + 4);
            int x = plot.Left;

            string s;

            if (_selected_index >= 0 && _selected_index < _points.Count)
            {
                EqPoint p = _points[_selected_index];
                int band_id = p.BandId;

                if (_parametric_eq)
                {
                    s = "P" + band_id.ToString() +
                        "  F " + formatHz(p.FrequencyHz) +
                        "  G " + formatDb(p.GainDb) +
                        "  W " + p.Q.ToString("0.00");

                    s += "     Global " + formatDb(_global_gain_db);
                }
                else
                {
                    s = "P" + band_id.ToString() +
                        "  F " + formatHz(p.FrequencyHz) +
                        "  G " + formatDb(p.GainDb);

                    s += "     Global " + formatDb(_global_gain_db);
                }
            }
            else
            {
                s = "Global " + formatDb(_global_gain_db);
            }

            using (SolidBrush tb = new SolidBrush(ForeColor))
            {
                g.DrawString(s, Font, tb, x, readout_y);
            }
        }

        private void barChartPeakTimer_Tick(object sender, EventArgs e)
        {
            if (_bar_chart_data == null || _bar_chart_data.Length == 0)
            {
                updateBarChartPeakTimerState();
                return;
            }

            if (!_bar_chart_peak_hold_enabled)
            {
                updateBarChartPeakTimerState();
                return;
            }

            applyBarChartPeakDecay(DateTime.UtcNow);
            Invalidate();
        }

        private void applyBarChartPeakDecay(DateTime now_utc)
        {
            if (_bar_chart_data == null || _bar_chart_peak_data == null || _bar_chart_peak_hold_until_ticks == null)
            {
                _bar_chart_peak_last_update_utc = now_utc;
                return;
            }

            if (_bar_chart_peak_data.Length != _bar_chart_data.Length || _bar_chart_peak_hold_until_ticks.Length != _bar_chart_data.Length)
            {
                syncBarChartPeaksToData();
                _bar_chart_peak_last_update_utc = now_utc;
                return;
            }

            double elapsed_seconds = (now_utc - _bar_chart_peak_last_update_utc).TotalSeconds;
            if (elapsed_seconds < 0.0) elapsed_seconds = 0.0;
            _bar_chart_peak_last_update_utc = now_utc;

            if (!_bar_chart_peak_hold_enabled)
            {
                syncBarChartPeaksToData();
                return;
            }

            if (elapsed_seconds <= 0.0) return;

            double decay_db = _bar_chart_peak_decay_db_per_second * elapsed_seconds;
            long now_ticks = now_utc.Ticks;

            for (int i = 0; i < _bar_chart_data.Length; i++)
            {
                double floor_db = clamp(_bar_chart_data[i], _db_min, _db_max);

                if (_bar_chart_peak_data[i] < floor_db)
                {
                    _bar_chart_peak_data[i] = floor_db;
                    continue;
                }

                if (now_ticks <= _bar_chart_peak_hold_until_ticks[i]) continue;

                double new_peak = _bar_chart_peak_data[i] - decay_db;
                if (new_peak < floor_db) new_peak = floor_db;
                _bar_chart_peak_data[i] = new_peak;
            }
        }

        private void syncBarChartPeaksToData()
        {
            if (_bar_chart_data == null)
            {
                _bar_chart_peak_data = null;
                _bar_chart_peak_hold_until_ticks = null;
                return;
            }

            if (_bar_chart_peak_data == null || _bar_chart_peak_data.Length != _bar_chart_data.Length)
            {
                _bar_chart_peak_data = new double[_bar_chart_data.Length];
            }

            if (_bar_chart_peak_hold_until_ticks == null || _bar_chart_peak_hold_until_ticks.Length != _bar_chart_data.Length)
            {
                _bar_chart_peak_hold_until_ticks = new long[_bar_chart_data.Length];
            }

            long hold_until_ticks = DateTime.UtcNow.AddMilliseconds(_bar_chart_peak_hold_ms).Ticks;

            for (int i = 0; i < _bar_chart_data.Length; i++)
            {
                _bar_chart_peak_data[i] = clamp(_bar_chart_data[i], _db_min, _db_max);
                _bar_chart_peak_hold_until_ticks[i] = hold_until_ticks;
            }
        }

        private void updateBarChartPeakTimerState()
        {
            if (_bar_chart_data != null && _bar_chart_data.Length > 0 && _bar_chart_peak_hold_enabled)
            {
                if (!_bar_chart_peak_timer.Enabled)
                {
                    _bar_chart_peak_last_update_utc = DateTime.UtcNow;
                    _bar_chart_peak_timer.Start();
                }
            }
            else
            {
                if (_bar_chart_peak_timer.Enabled)
                {
                    _bar_chart_peak_timer.Stop();
                }
            }
        }

        private Color getBandBaseColor(int index)
        {
            int n = _default_band_palette.Length;
            if (n <= 0) return Color.FromArgb(200, 200, 200);
            int idx = index % n;
            if (idx < 0) idx = 0;
            return _default_band_palette[idx];
        }

        private Color getPointDisplayColor(int index)
        {
            EqPoint p = _points[index];

            Color base_col = p.BandColor;
            if (base_col == Color.Empty) base_col = getBandBaseColor(p.BandId - 1);

            return _use_per_band_colours ? base_col : Color.FromArgb(90, 200, 255);
        }

        private string formatHz(double hz)
        {
            if (hz >= 1000.0) return (hz / 1000.0).ToString("0.###") + " kHz";
            return hz.ToString("0") + " Hz";
        }

        private string formatDotReadingHz(double hz)
        {
            return hz.ToString("0") + " Hz";
        }

        private string formatDb(double db)
        {
            string sign = db >= 0.0 ? "+" : "";
            return sign + db.ToString("0.0") + " dB";
        }

        private string formatDotReadingDb(double db)
        {
            string sign = db >= 0.0 ? "+" : "";
            return sign + db.ToString("0.0") + " dB";
        }

        private int hitTestPoint(Rectangle plot, Point pt)
        {
            int best = -1;
            double best_d2 = double.MaxValue;

            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                float x = xFromFreq(plot, p.FrequencyHz);
                float y = yFromDb(plot, p.GainDb);

                double dx = (double)pt.X - (double)x;
                double dy = (double)pt.Y - (double)y;
                double d2 = dx * dx + dy * dy;

                double r = (double)_hit_radius;
                if (d2 <= r * r && d2 < best_d2)
                {
                    best_d2 = d2;
                    best = i;
                }
            }

            return best;
        }

        private bool hitTestGlobalGainHandle(Rectangle plot, Point pt)
        {
            float y = yFromDb(plot, _global_gain_db);

            int hx = plot.Right + _global_handle_x_offset;
            int s = _global_handle_size;

            Rectangle r = new Rectangle(hx - _global_hit_extra,
                                        (int)Math.Round(y) - (s + _global_hit_extra),
                                        (s + _global_hit_extra) * 2,
                                        (s + _global_hit_extra) * 2);

            return r.Contains(pt);
        }

        private float xFromFreq(Rectangle plot, double frequency_hz)
        {
            double t = getNormalizedFrequencyPosition(frequency_hz);
            return plot.Left + (float)(t * plot.Width);
        }

        private double freqFromX(Rectangle plot, int x)
        {
            double t = ((double)x - (double)plot.Left) / (double)plot.Width;
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;
            return frequencyFromNormalizedPosition(t);
        }

        private float yFromDb(Rectangle plot, double db)
        {
            double span = _db_max - _db_min;
            if (span <= 0.0) span = 1.0;
            double t = (db - _db_min) / span;
            return plot.Bottom - (float)(t * plot.Height);
        }

        private double dbFromY(Rectangle plot, int y)
        {
            double span = _db_max - _db_min;
            if (span <= 0.0) span = 1.0;
            double t = ((double)plot.Bottom - (double)y) / (double)plot.Height;
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;
            return _db_min + t * span;
        }

        private double clamp(double v, double min, double max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private double getLogFrequencyCentreHz()
        {
            return getLogFrequencyCentreHz(_frequency_min_hz, _frequency_max_hz);
        }

        private double getLogFrequencyCentreHz(double min_hz, double max_hz)
        {
            double span = max_hz - min_hz;
            if (span <= 0.0) return min_hz;
            return min_hz + (span * 0.125);
        }

        private double getNormalizedFrequencyPosition(double frequency_hz)
        {
            return getNormalizedFrequencyPosition(frequency_hz, _frequency_min_hz, _frequency_max_hz, _log_scale);
        }

        private double getNormalizedFrequencyPosition(double frequency_hz, double min_hz, double max_hz)
        {
            return getNormalizedFrequencyPosition(frequency_hz, min_hz, max_hz, _log_scale);
        }

        private double getNormalizedFrequencyPosition(double frequency_hz, double min_hz, double max_hz, bool use_log_scale)
        {
            double span = max_hz - min_hz;
            if (span <= 0.0) return 0.0;

            double f = clamp(frequency_hz, min_hz, max_hz);
            double u = (f - min_hz) / span;

            if (!use_log_scale)
            {
                return u;
            }

            double centre_ratio = (getLogFrequencyCentreHz(min_hz, max_hz) - min_hz) / span;
            double shape = getLogFrequencyShape(centre_ratio);
            if (shape <= 0.0)
            {
                return u;
            }

            return Math.Log(1.0 + (shape * u)) / Math.Log(1.0 + shape);
        }

        private double frequencyFromNormalizedPosition(double t)
        {
            return frequencyFromNormalizedPosition(t, _frequency_min_hz, _frequency_max_hz, _log_scale);
        }

        private double frequencyFromNormalizedPosition(double t, double min_hz, double max_hz)
        {
            return frequencyFromNormalizedPosition(t, min_hz, max_hz, _log_scale);
        }

        private double frequencyFromNormalizedPosition(double t, double min_hz, double max_hz, bool use_log_scale)
        {
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;

            double span = max_hz - min_hz;
            if (span <= 0.0) return min_hz;

            if (!use_log_scale)
            {
                return min_hz + (t * span);
            }

            double centre_ratio = (getLogFrequencyCentreHz(min_hz, max_hz) - min_hz) / span;
            double shape = getLogFrequencyShape(centre_ratio);
            if (shape <= 0.0)
            {
                return min_hz + (t * span);
            }

            double u = (Math.Exp(t * Math.Log(1.0 + shape)) - 1.0) / shape;
            return min_hz + (u * span);
        }

        private double getLogFrequencyShape(double centre_ratio)
        {
            double r = centre_ratio;
            if (r <= 0.0 || r >= 1.0) return 0.0;
            if (Math.Abs(r - 0.5) < 0.0000001) return 0.0;

            double shape = (1.0 - (2.0 * r)) / (r * r);
            if (shape < 0.0) return 0.0;
            return shape;
        }

        private List<double> getLogFrequencyTicks(Rectangle plot)
        {
            List<double> candidates = new List<double>();

            addLogFrequencyTickCandidate(candidates, _frequency_min_hz);
            addLogFrequencyTickCandidate(candidates, getLogFrequencyCentreHz());
            addLogFrequencyTickCandidate(candidates, _frequency_max_hz);

            if (_frequency_min_hz <= 0.0 && _frequency_max_hz >= 0.0)
            {
                addLogFrequencyTickCandidate(candidates, 0.0);
            }

            double positive_min = _frequency_min_hz > 0.0 ? _frequency_min_hz : 1.0;
            double positive_max = _frequency_max_hz;

            if (positive_max > 0.0)
            {
                int exp_min = (int)Math.Floor(Math.Log10(positive_min));
                int exp_max = (int)Math.Ceiling(Math.Log10(positive_max));
                double[] multipliers = new double[] { 1.0, 2.0, 5.0 };

                for (int exp = exp_min; exp <= exp_max; exp++)
                {
                    double decade = Math.Pow(10.0, exp);
                    for (int i = 0; i < multipliers.Length; i++)
                    {
                        addLogFrequencyTickCandidate(candidates, multipliers[i] * decade);
                    }
                }
            }

            candidates.Sort();

            List<double> unique = new List<double>();
            for (int i = 0; i < candidates.Count; i++)
            {
                double f = candidates[i];
                if (unique.Count > 0 && Math.Abs(unique[unique.Count - 1] - f) < 0.000001) continue;
                unique.Add(f);
            }

            if (unique.Count <= 2) return unique;

            List<double> filtered = new List<double>();
            double min_spacing_px = 28.0;

            for (int i = 0; i < unique.Count; i++)
            {
                double f = unique[i];
                bool keep = (i == 0) || (i == unique.Count - 1);

                if (!keep)
                {
                    float x = xFromFreq(plot, f);
                    bool far_enough = true;

                    for (int j = 0; j < filtered.Count; j++)
                    {
                        float kept_x = xFromFreq(plot, filtered[j]);
                        if (Math.Abs(x - kept_x) < min_spacing_px)
                        {
                            far_enough = false;
                            break;
                        }
                    }

                    keep = far_enough;
                }

                if (keep) filtered.Add(f);
            }

            return filtered;
        }

        private void addLogFrequencyTickCandidate(List<double> ticks, double frequency_hz)
        {
            if (double.IsNaN(frequency_hz) || double.IsInfinity(frequency_hz)) return;
            if (frequency_hz < _frequency_min_hz || frequency_hz > _frequency_max_hz) return;
            ticks.Add(frequency_hz);
        }

        private void resetPointsDefault()
        {
            _points.Clear();

            int count = _band_count;
            if (count < 2) count = 2;

            _selected_index = -1;
            _drag_index = -1;
            _dragging_point = false;
            _dragging_global_gain = false;

            _drag_point_ref = null;
            _drag_dirty_point = false;
            _drag_dirty_global_gain = false;
            _drag_dirty_selected_index = false;

            double span = _frequency_max_hz - _frequency_min_hz;
            if (span <= 0.0) span = 1.0;

            for (int i = 0; i < count; i++)
            {
                double t = (double)i / (double)(count - 1);
                double f = _frequency_min_hz + t * span;
                double g = 0.0;
                double q = 1.0;
                int band_id = i + 1;
                Color band_col = getBandBaseColor(i);
                _points.Add(new EqPoint(band_id, band_col, f, g, q));
            }

            enforceOrdering(true);
            clampAllGains();
            clampAllQ();
        }

        private void rescaleFrequencies(double old_min, double old_max, double new_min, double new_max)
        {
            double old_span = old_max - old_min;
            double new_span = new_max - new_min;

            if (old_span <= 0.0) old_span = 1.0;
            if (new_span <= 0.0) new_span = 1.0;

            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];

                double t = (p.FrequencyHz - old_min) / old_span;
                if (t < 0.0) t = 0.0;
                if (t > 1.0) t = 1.0;

                double f = new_min + t * new_span;
                p.FrequencyHz = f;
            }

            if (_points.Count > 0) _points[0].FrequencyHz = _frequency_min_hz;
            if (_points.Count > 1) _points[_points.Count - 1].FrequencyHz = _frequency_max_hz;
        }

        private void enforceOrdering(bool enforce_spacing_all)
        {
            if (_points.Count == 0) return;

            EqPoint selected_point = null;
            if (_selected_index >= 0 && _selected_index < _points.Count) selected_point = _points[_selected_index];

            EqPoint drag_point = null;
            if (_drag_index >= 0 && _drag_index < _points.Count) drag_point = _points[_drag_index];

            if (_allow_point_reorder && _points.Count > 1)
            {
                _points.Sort((EqPoint a, EqPoint b) =>
                {
                    int c = a.FrequencyHz.CompareTo(b.FrequencyHz);
                    if (c != 0) return c;
                    return a.BandId.CompareTo(b.BandId);
                });
            }

            if (selected_point != null)
            {
                int new_selected_index = _points.IndexOf(selected_point);
                if (new_selected_index != _selected_index)
                {
                    _selected_index = new_selected_index;
                    raiseSelectedIndexChanged(isDraggingNow());
                }
            }
            else
            {
                if (_selected_index != -1)
                {
                    _selected_index = -1;
                    raiseSelectedIndexChanged(isDraggingNow());
                }
            }

            if (drag_point != null)
            {
                _drag_index = _points.IndexOf(drag_point);
            }
            else
            {
                _drag_index = -1;
            }

            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                p.FrequencyHz = clamp(p.FrequencyHz, _frequency_min_hz, _frequency_max_hz);
            }

            if (_points.Count > 0) _points[0].FrequencyHz = _frequency_min_hz;
            if (_points.Count > 1) _points[_points.Count - 1].FrequencyHz = _frequency_max_hz;

            if (!enforce_spacing_all) return;
            if (_points.Count < 3) return;

            double spacing = _min_point_spacing_hz;
            double max_spacing = (_frequency_max_hz - _frequency_min_hz) / (_points.Count - 1);
            if (spacing > max_spacing) spacing = max_spacing;
            if (spacing < 0.0) spacing = 0.0;

            for (int i = 1; i < _points.Count - 1; i++)
            {
                double min_f = _frequency_min_hz + (spacing * i);
                double max_f = _frequency_max_hz - (spacing * (_points.Count - 1 - i));

                if (max_f < min_f) max_f = min_f;

                EqPoint p = _points[i];
                p.FrequencyHz = clamp(p.FrequencyHz, min_f, max_f);
            }

            for (int i = 1; i < _points.Count - 1; i++)
            {
                double want_min = _points[i - 1].FrequencyHz + spacing;
                if (_points[i].FrequencyHz < want_min) _points[i].FrequencyHz = want_min;
            }

            for (int i = _points.Count - 2; i >= 1; i--)
            {
                double want_max = _points[i + 1].FrequencyHz - spacing;
                if (_points[i].FrequencyHz > want_max) _points[i].FrequencyHz = want_max;
            }

            _points[0].FrequencyHz = _frequency_min_hz;
            _points[_points.Count - 1].FrequencyHz = _frequency_max_hz;
        }

        private void clampAllGains()
        {
            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                p.GainDb = clamp(p.GainDb, _db_min, _db_max);
            }

            _global_gain_db = clamp(_global_gain_db, _db_min, _db_max);
        }

        private void clampAllQ()
        {
            for (int i = 0; i < _points.Count; i++)
            {
                EqPoint p = _points[i];
                p.Q = clamp(p.Q, _q_min, _q_max);
            }
        }

        private void raisePointsChanged(bool is_dragging)
        {
            EventHandler<EqDraggingEventArgs> h = PointsChanged;
            if (h != null) h(this, new EqDraggingEventArgs(is_dragging));
        }

        private void raiseGlobalGainChanged(bool is_dragging)
        {
            EventHandler<EqDraggingEventArgs> h = GlobalGainChanged;
            if (h != null) h(this, new EqDraggingEventArgs(is_dragging));
        }

        private void raiseSelectedIndexChanged(bool is_dragging)
        {
            if (is_dragging) _drag_dirty_selected_index = true;

            EventHandler<EqDraggingEventArgs> h = SelectedIndexChanged;
            if (h != null) h(this, new EqDraggingEventArgs(is_dragging));
        }

        private void raisePointDataChangedForPoint(EqPoint p, bool is_dragging)
        {
            if (p == null) return;

            int idx = _points.IndexOf(p);
            if (idx < 0) return;

            EventHandler<EqPointDataChangedEventArgs> h = PointDataChanged;
            if (h != null) h(this, new EqPointDataChangedEventArgs(idx, p.BandId, p.FrequencyHz, p.GainDb, p.Q, is_dragging));
        }

        private int getComputedPlotMarginBottom()
        {
            if (_show_readout) return _plot_margin_bottom;

            int m = 8;

            if (_show_axis_scales)
            {
                m += _axis_tick_length + 2 + Font.Height + 4;
            }
            else
            {
                m += 8;
            }

            if (m < 10) m = 10;
            return m;
        }

        private bool isFrequencyLockedIndex(int index)
        {
            return _points.Count > 0 && (index == 0 || index == _points.Count - 1);
        }

        private double getLockedFrequencyForIndex(int index)
        {
            if (index <= 0) return _frequency_min_hz;
            if (index >= _points.Count - 1) return _frequency_max_hz;
            return _points[index].FrequencyHz;
        }
    }
}
