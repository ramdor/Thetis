/*  frmCFCConfig.cs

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
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// MW0LGE(ai) WDSP 2.2.0
namespace Thetis
{
    public partial class frmCFCConfig : Form
    {
        private bool loadingProfile;
        private string originalProfile, baselineProfile;
        private bool _pending_profile_warning; // MW0LGE(ai) Only warn if the graphical profile is used.

        private double[] _CFCCompValues;
        private double[] _cfc_data;

        private bool _ignore_udpates;

        private bool _active;

        public frmCFCConfig()
        {
            _CFCCompValues = new double[1025];
            _cfc_data = null;

            _ignore_udpates = false;

            _active = false;

            InitializeComponent();
            InitCFCToolTips(); // MW0LGE(ai)

            Common.RestoreForm(this, "CFCConfig", false);
            Common.ForceFormOnScreen(this);

            ucCFC_comp.GetDefaults(out double[] f, out double[] g, out double[] q, out double pa, out double minHz, out double maxHz, out _, out _, 10);

            ucCFC_comp.SetPointsData(f, g, q);
            ucCFC_comp.FrequencyMinHz = minHz;
            ucCFC_comp.FrequencyMaxHz = maxHz;
            ucCFC_comp.GlobalGainDb = pa;

            ucCFC_eq.SetPointsData(f, g, q);
            ucCFC_eq.FrequencyMinHz = minHz;
            ucCFC_eq.FrequencyMaxHz = maxHz;
            ucCFC_eq.GlobalGainDb = pa;

            udCFC_low.Value = (decimal)minHz;
            udCFC_high.Value = (decimal)maxHz;

            updateSelected();
            setTimer();
        }

        // MW0LGE(ai) Both graphs share frequencies, but each has its own levels and weights.
        internal ToolTip ToolTip => toolTip1;

        private void InitCFCToolTips()
        {
            void Tip(string text, params Control[] controls)
            {
                foreach (Control control in controls) ToolTip.SetToolTip(control, text);
            }

            Tip("Select a point by number, counting from the left, or click a dot on either graph.", nudCFC_selected_band, labelTS667);
            Tip("Set the selected frequency in Hz on both graphs. Use Low and High for the end points.", nudCFC_f, labelTS664);
            Tip("Increase or reduce compression across all frequencies. Higher settings even out more of your voice.", nudCFC_precomp, labelTS662, labelTS661);
            Tip("Set how much compression to apply at the selected frequency.", nudCFC_c, labelTS672, labelTS673);
            Tip("With NURBS on, a larger weight pulls the compression curve closer to this point.", nudCFC_cq, labelTS1);
            Tip("Raise or lower the whole signal after compression when Post-CFC EQ is enabled.", nudCFC_posteqgain, labelTS671, labelTS670);
            Tip("Boost or reduce the selected frequency after compression. 0 dB leaves it unchanged.", nudCFC_gain, labelTS666, labelTS663);
            Tip("With NURBS on, a larger weight pulls the post-EQ curve closer to this point.", nudCFC_q, labelTS665);
            Tip("Choose the number of points on both graphs. Changing it resets the points on both curves.", radCFC_5, radCFC_10, radCFC_18);
            Tip("Set the lowest frequency in Hz. Both graphs move their points to fit the new range.", udCFC_low, labelTS668);
            Tip("Set the highest frequency in Hz. Both graphs move their points to fit the new range.", udCFC_high, labelTS669);
            Tip("Give low frequencies more space on both graphs without changing the sound.", chkLogScale);
            Tip("Draw smooth curves using the weight (W) of each point. Untick for straight lines between points.", chkCFC_UseQFactors);
            Tip("Apply changes while dragging. Untick to apply on release if the controls feel slow.", chkCFC_PanaEQ_live);
            Tip("Reset compression, Pre-Comp and compression weights. Keep the frequencies and post-EQ settings.", btnResetComp);
            Tip("Reset post-EQ levels and weights. Keep the frequencies and compression settings.", btnResetEQ);
            Tip("Open W1AEX's guide to the original CFC controls in your web browser.", lblOGGuide);
            const string drag = "Drag sideways or use Ctrl+wheel to change the frequency on both graphs.\r\n" +
                "Use the wheel for level. With NURBS on, use the wheel for weight and Shift+wheel for level.";
            Tip("Drag up for more compression. The triangle sets Pre-Comp.\r\nThe bars show compression as you speak.\r\n" + drag, ucCFC_comp);
            Tip("Drag up to boost a frequency after compression. The triangle sets the overall post-EQ level.\r\n" + drag, ucCFC_eq);
        }

        private void radCFC_bands_CheckedChanged(object sender, EventArgs e)
        {
            if (loadingProfile || !(sender is RadioButton button) || !button.Checked) return;
            ucCFC_comp.SelectedIndex = -1;
            int bands = 10;
            if (radCFC_5.Checked) bands = 5;
            else if (radCFC_18.Checked) bands = 18;

            ucCFC_comp.BandCount = bands;
            ucCFC_eq.BandCount = bands;
            nudCFC_selected_band.Maximum = bands;
            ucCFC_comp.SelectedIndex = (int)nudCFC_selected_band.Value - 1; // MW0LGE(ai)
        }

        private void udCFC_low_ValueChanged(object sender, EventArgs e)
        {
            if (loadingProfile) return;
            if (udCFC_low.Value > udCFC_high.Value - 1000)
            {
                udCFC_low.Value = udCFC_high.Value - 1000;
                return;
            }
            ucCFC_comp.FrequencyMinHz = (int)udCFC_low.Value;
            ucCFC_eq.FrequencyMinHz = ucCFC_comp.FrequencyMinHz;
        }

        private void udCFC_high_ValueChanged(object sender, EventArgs e)
        {
            if (loadingProfile) return;
            if (udCFC_high.Value < udCFC_low.Value + 1000)
            {
                udCFC_high.Value = udCFC_low.Value + 1000;
                return;
            }
            ucCFC_comp.FrequencyMaxHz = (int)udCFC_high.Value;
            ucCFC_eq.FrequencyMaxHz = ucCFC_comp.FrequencyMaxHz;
        }

        private void nudCFC_f_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            int index = ucCFC_comp.SelectedIndex;
            ucCFC_comp.GetPointData(index, out double f, out double g, out double q);
            f = (double)nudCFC_f.Value;
            ucCFC_comp.SetPointData(index, f, g, q);
        }

        private void nudCFC_precomp_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            ucCFC_comp.GlobalGainDb = (double)nudCFC_precomp.Value;
        }

        private void nudCFC_c_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            int index = ucCFC_comp.SelectedIndex;
            ucCFC_comp.GetPointData(index, out double f, out double g, out double q);
            g = (double)nudCFC_c.Value;
            ucCFC_comp.SetPointData(index, f, g, q);
        }

        private void nudCFC_posteqgain_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            ucCFC_eq.GlobalGainDb = (double)nudCFC_posteqgain.Value;
        }

        private void nudCFC_gain_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            int index = ucCFC_eq.SelectedIndex;
            ucCFC_eq.GetPointData(index, out double f, out double g, out double q);
            g = (double)nudCFC_gain.Value;
            ucCFC_eq.SetPointData(index, f, g, q);
        }

        private void nudCFC_q_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            int index = ucCFC_eq.SelectedIndex;
            ucCFC_eq.GetPointData(index, out double f, out double g, out double q);
            q = (double)nudCFC_q.Value;
            ucCFC_eq.SetPointData(index, f, g, q);
        }

        private void nudCFC_cq_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            int index = ucCFC_comp.SelectedIndex;
            ucCFC_comp.GetPointData(index, out double f, out double g, out double q);
            q = (double)nudCFC_cq.Value;
            ucCFC_comp.SetPointData(index, f, g, q);
        }

        private void ucCFC_comp_GlobalGainChanged(object sender, ucParametricEq.EqDraggingEventArgs e)
        {
            if (!e.IsDragging || chkCFC_PanaEQ_live.Checked)
            {
                setCFCProfile();
            }
            else
            {
                setCFCProfile(-1, true);
            }
        }

        private void ucCFC_comp_PointDataChanged(object sender, ucParametricEq.EqPointDataChangedEventArgs e)
        {
            if (loadingProfile) return;
            ucCFC_eq.SyncFrequencies(ucCFC_comp);
            int i = ucCFC_eq.GetIndexFromBandId(e.BandId);
            ucCFC_eq.SelectedIndex = i;

            if (!e.IsDragging || chkCFC_PanaEQ_live.Checked)
            {
                setCFCProfile(e.Index);
            }
            else
            {
                setCFCProfile(e.Index, true);
            }
        }

        private void ucCFC_comp_PointsChanged(object sender, ucParametricEq.EqDraggingEventArgs e)
        {
            if (e.IsDragging) return;
            setCFCProfile();
        }

        private void ucCFC_comp_PointSelected(object sender, ucParametricEq.EqPointSelectionChangedEventArgs e)
        {
            int i = ucCFC_eq.GetIndexFromBandId(e.BandId);
            ucCFC_eq.SelectedIndex = i;
            updateSelected();
        }

        private void ucCFC_comp_PointUnselected(object sender, ucParametricEq.EqPointSelectionChangedEventArgs e)
        {
            if (ucCFC_comp.SelectedIndex >= 0) return;

            ucCFC_eq.SelectedIndex = -1;
            updateSelected();
        }

        private void ucCFC_eq_GlobalGainChanged(object sender, ucParametricEq.EqDraggingEventArgs e)
        {
            if (!e.IsDragging || chkCFC_PanaEQ_live.Checked)
            {
                setCFCProfile();
            }
            else
            {
                setCFCProfile(-1, true);
            }
        }

        private void ucCFC_eq_PointDataChanged(object sender, ucParametricEq.EqPointDataChangedEventArgs e)
        {
            if (loadingProfile) return;
            ucCFC_comp.SyncFrequencies(ucCFC_eq);
            int i = ucCFC_comp.GetIndexFromBandId(e.BandId);
            ucCFC_comp.SelectedIndex = i;

            if (!e.IsDragging || chkCFC_PanaEQ_live.Checked)
            {
                setCFCProfile(e.Index);
            }
            else
            {
                setCFCProfile(e.Index, true);
            }
        }

        private void ucCFC_eq_PointsChanged(object sender, ucParametricEq.EqDraggingEventArgs e)
        {
            if (e.IsDragging) return;
            setCFCProfile();
        }

        private void ucCFC_eq_PointSelected(object sender, ucParametricEq.EqPointSelectionChangedEventArgs e)
        {
            int i = ucCFC_comp.GetIndexFromBandId(e.BandId);
            ucCFC_comp.SelectedIndex = i;
            updateSelected();
        }

        private void ucCFC_eq_PointUnselected(object sender, ucParametricEq.EqPointSelectionChangedEventArgs e)
        {
            if (ucCFC_eq.SelectedIndex >= 0) return;

            ucCFC_comp.SelectedIndex = -1;
            updateSelected();
        }

        private void updateSelected()
        {
            //enable/disable controls
            // MW0LGE(ai) Refresh both readouts without writing rounded values back to the points.
            int index = ucCFC_comp.SelectedIndex;
            bool enable = index >= 0;
            nudCFC_f.Enabled = nudCFC_c.Enabled = nudCFC_gain.Enabled = enable;
            nudCFC_cq.Enabled = nudCFC_q.Enabled = enable && ucCFC_comp.ParametricEQ;
            if (enable) setCFCProfile(index, true);
        }

        private void setCFCProfile(int index = -1, bool just_text = false)
        {
            if (loadingProfile) return;
            double[] cf;
            double[] cg;
            double[] cq;

            double[] ef;
            double[] eg;
            double[] eq;

            ucCFC_comp.GetPointsData(out cf, out cg, out cq);
            ucCFC_eq.GetPointsData(out ef, out eg, out eq);
            if (cf.Length < 2 || cf.Length != cg.Length || cf.Length != eg.Length ||
                cf.Length != cq.Length || cf.Length != eq.Length || !cf.SequenceEqual(ef)) return;

            double pre_comp = (double)ucCFC_comp.GlobalGainDb;
            double post_eq_gain = (double)ucCFC_eq.GlobalGainDb;

            _ignore_udpates = true;
            nudCFC_precomp.Value = (decimal)pre_comp;
            nudCFC_posteqgain.Value = (decimal)post_eq_gain;
            if (index < 0) index = ucCFC_comp.SelectedIndex;
            if (index >= 0 && index < cf.Length)
            {
                nudCFC_selected_band.Value = (decimal)(index + 1);
                nudCFC_f.Value = (decimal)cf[index];
                nudCFC_c.Value = (decimal)cg[index];
                nudCFC_cq.Value = (decimal)cq[index];

                nudCFC_gain.Value = (decimal)eg[index];
                nudCFC_q.Value = (decimal)eq[index];
            }
            _ignore_udpates = false;

            if (just_text) return;
            if (!_active) return;
            if (_pending_profile_warning)
            {
                _pending_profile_warning = false;
                Audio.console?.DspWarning("Invalid CFC profile. Using defaults.", false);
            }

            //pre comp
            WDSP.SetTXACFCOMPPrecomp(WDSP.id(1, 0), pre_comp);

            //pre eq gain
            WDSP.SetTXACFCOMPPrePeq(WDSP.id(1, 0), post_eq_gain);

            int nfreqs = cf.Length;

            bool use_q = ucCFC_comp.ParametricEQ && ucCFC_eq.ParametricEQ;

            //profile
            unsafe
            {
                fixed (double* Fptr = &cf[0], Gptr = &cg[0], Eptr = &eg[0], GQptr = &cq[0], EQptr = &eq[0])
                {
                    int channel = WDSP.id(1, 0);
                    int degree = use_q ? Math.Min(3, nfreqs - 1) : 1;
                    WDSP.SetTXACFCOMPCompCurve(channel, degree, use_q ? 1 : 0, 0);
                    WDSP.SetTXACFCOMPPeqCurve(channel, degree, use_q ? 1 : 0, 0);
                    WDSP.SetTXACFCOMPprofile(channel, nfreqs, Fptr, Gptr, Eptr);
                    if (use_q)
                    {
                        WDSP.SetTXACFCOMPCompWeights(channel, nfreqs, GQptr);
                        WDSP.SetTXACFCOMPPeqWeights(channel, nfreqs, EQptr);
                    }
                    ucCFC_comp.ReadCurve(channel, WDSP.GetTXACFCOMPCompDraw, false);
                    ucCFC_eq.ReadCurve(channel, WDSP.GetTXACFCOMPPeqDraw, false);
                }
            }
        }

        private void timerTick(object sender, EventArgs e)
        {
            if (!_active || loadingProfile || !Visible || Disposing || IsDisposed) return;

            int ready = 0;
            unsafe
            {
                fixed (double* ptrCompValues = &_CFCCompValues[0])
                    WDSP.GetTXACFCOMPDisplayCompression(WDSP.id(1, 0), ptrCompValues, &ready);
            }

            if (ready == 1)
            {
                double start = ucCFC_comp.FrequencyMinHz;
                double stop = ucCFC_comp.FrequencyMaxHz;
                float binsPerHz = (_CFCCompValues.Length - 1) / 48000f;
                int endIndex = (int)(stop * binsPerHz);
                int startIndex = (int)(start * binsPerHz);
                int len = endIndex - startIndex + 1;
                if (_cfc_data == null || _cfc_data.Length != len)
                {
                    _cfc_data = new double[len];
                }

                int i = 0;
                for (int n = startIndex; n <= endIndex; n++)
                {
                    _cfc_data[i] = _CFCCompValues[n];
                    i++;
                }

                ucCFC_comp.DrawBarChart(_cfc_data);
            }

        }

        private void frmCFCConfig_VisibleChanged(object sender, EventArgs e)
        {
            setTimer();
        }
        private void setTimer()
        {
            _timer.Enabled = Visible; // MW0LGE(ai) The designer container disposes the timer.
        }

        // MW0LGE(ai) The two CFC curves share the same frequencies and band IDs.
        private void ResetCurve(ucParametricEq curve)
        {
            curve.GetPointsData(out double[] frequencies, out _, out _);
            loadingProfile = true;
            try
            {
                curve.GlobalGainDb = 0;
                curve.SetPointsData(frequencies, new double[frequencies.Length],
                    Enumerable.Repeat(1.0, frequencies.Length).ToArray());
            }
            finally { loadingProfile = false; }
            if (curve.SelectedIndex < 0) curve.SelectedIndex = 0;
            setCFCProfile(curve.SelectedIndex);
        }

        private void btnResetComp_Click(object sender, EventArgs e) => ResetCurve(ucCFC_comp);

        private void btnResetEQ_Click(object sender, EventArgs e) => ResetCurve(ucCFC_eq);

        private void nudCFC_selected_band_ValueChanged(object sender, EventArgs e)
        {
            if (_ignore_udpates) return;

            ucCFC_comp.SelectedIndex = (int)nudCFC_selected_band.Value - 1;
        }

        private void frmCFCConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "CFCConfig");
        }

        private void chkCFC_UseQFactors_CheckedChanged(object sender, EventArgs e)
        {
            if (loadingProfile) return;
            ucCFC_comp.ParametricEQ = chkCFC_UseQFactors.Checked;
            ucCFC_eq.ParametricEQ = ucCFC_comp.ParametricEQ;
            updateSelected();

            setCFCProfile(-1, false);
        }

        // MW0LGE(ai) Validate both curves and their shared frequency grid before applying either.
        // MW0LGE(ai) Both graphs share frequency positions, but have separate gains and weights.
        internal TCIAudioCurve GetTCICurve(bool post)
        {
            ucParametricEq graph = post ? ucCFC_eq : ucCFC_comp;
            graph.GetPointsData(out double[] frequency, out double[] gain, out double[] weight);
            return new TCIAudioCurve(frequency, gain, weight, graph.GlobalGainDb, graph.ParametricEQ);
        }

        internal void SetTCICurve(bool post, TCIAudioCurve curve)
        {
            ucParametricEq graph = post ? ucCFC_eq : ucCFC_comp;
            ucParametricEq other = post ? ucCFC_comp : ucCFC_eq;
            other.GetPointsData(out _, out double[] gain, out double[] weight);
            loadingProfile = _ignore_udpates = true;
            try
            {
                graph.GlobalGainDb = curve.Global;
                graph.SetPointsData(curve.Frequency, curve.Gain, curve.Weight);
                other.SetPointsData(curve.Frequency, gain, weight);
            }
            finally { loadingProfile = _ignore_udpates = false; }
            // MW0LGE(ai) The desktop NURBS switch updates both graphs and applies the profile.
            if (chkCFC_UseQFactors.Checked != curve.Weighted)
                chkCFC_UseQFactors.Checked = curve.Weighted;
            else setCFCProfile();
        }

        // MW0LGE(ai) Read and validate the pair before replacing either curve.
        private bool readPair(string[] pair, out ucParametricEq.EqJsonState comp, out ucParametricEq.EqJsonState post)
        {
            comp = post = null;
            if (pair?.Length != 2) return false;
            comp = ucCFC_comp.ReadProfile(pair[0]);
            post = ucCFC_eq.ReadProfile(pair[1]);
            if (comp == null || post == null || comp.ParametricEQ != post.ParametricEQ ||
                comp.BandCount != post.BandCount || (comp.BandCount != 5 && comp.BandCount != 10 && comp.BandCount != 18) ||
                comp.FrequencyMaxHz - comp.FrequencyMinHz < 1000 || post.FrequencyMaxHz - post.FrequencyMinHz < 1000)
                return false;

            // MW0LGE(ai) The old CFC passed compression frequencies and both sets of gains/Q by index.
            // Reconcile only complete Q pairs in the decoded copy, before fitting either curve.
            IEnumerable<ucParametricEq.EqJsonPoint> points = comp.Points.Concat(post.Points);
            if (points.All(p => !p.Weight.HasValue && p.LegacyQ > 0 && p.LegacyQ <= double.MaxValue))
            {
                post.FrequencyMinHz = comp.FrequencyMinHz;
                post.FrequencyMaxHz = comp.FrequencyMaxHz;
                for (int i = 0; i < comp.BandCount; i++)
                    post.Points[i].FrequencyHz = comp.Points[i].FrequencyHz;
                return true;
            }

            return points.All(p => p.Weight.HasValue && !p.LegacyQ.HasValue) &&
                comp.Points.Select(p => p.FrequencyHz).SequenceEqual(post.Points.Select(p => p.FrequencyHz));
        }

        // MW0LGE(ai) Only a complete, valid weighted pair can be replaced without an original backup.
        internal bool IsWeightedProfile(string json)
        {
            return readPair(json?.Split(new[] { "<SEP>" }, StringSplitOptions.None), out ucParametricEq.EqJsonState comp, out _) &&
                comp.Points[0].Weight.HasValue;
        }

        private string SerializePair() => ucCFC_comp.SaveToJson() + "<SEP>" + ucCFC_eq.SaveToJson();

        public string ConfigData
        {
            get
            {
                string json = SerializePair();
                if (originalProfile != null && json == baselineProfile) return originalProfile;
                if (!readPair(json.Split(new[] { "<SEP>" }, StringSplitOptions.None), out _, out _)) return null;
                return Common.Compress_gzip(json);
            }
            set
            {
                string[] pair = ucParametricEq.DecodeProfile(value)?.Split(new[] { "<SEP>" }, StringSplitOptions.None);
                loadingProfile = _ignore_udpates = true;
                try
                {
                    ucCFC_comp.SelectedIndex = ucCFC_eq.SelectedIndex = -1;
                    _pending_profile_warning = false;
                    if (readPair(pair, out ucParametricEq.EqJsonState comp, out ucParametricEq.EqJsonState post))
                    {
                        LegacyCurveFit.Convert(96000.0 / 2048, comp, post); // MW0LGE(ai) Original CFC FFT bin width.
                        ucCFC_comp.LoadProfile(comp);
                        ucCFC_eq.LoadProfile(post);
                    }
                    else
                    {
                        // Never leave compression from one TX profile paired with EQ from another.
                        _pending_profile_warning = !string.IsNullOrEmpty(value);
                        foreach (ucParametricEq curve in new[] { ucCFC_comp, ucCFC_eq })
                        {
                            // MW0LGE(ai) Reset the range too, even when the preceding profile started above 4 kHz.
                            curve.FrequencyMinHz = 0;
                            curve.FrequencyMaxHz = 4000;
                            curve.BandCount = 10;
                            curve.GlobalGainDb = 0;
                            curve.ParametricEQ = false;
                            curve.ResetPoints();
                        }
                    }
                    int bands = ucCFC_comp.BandCount;
                    radCFC_5.Checked = bands == 5;
                    radCFC_10.Checked = bands == 10;
                    radCFC_18.Checked = bands == 18;
                    nudCFC_selected_band.Maximum = bands;
                    chkCFC_UseQFactors.Checked = ucCFC_comp.ParametricEQ;
                    udCFC_low.Value = (decimal)ucCFC_comp.FrequencyMinHz;
                    udCFC_high.Value = (decimal)ucCFC_comp.FrequencyMaxHz;
                    ucCFC_comp.SelectedIndex = (int)nudCFC_selected_band.Value - 1;
                    baselineProfile = SerializePair();
                    originalProfile = value;
                }
                finally { loadingProfile = _ignore_udpates = false; }
                setCFCProfile();
            }
        }

        public bool Active
        {
            get
            {
                return _active;
            }
            set
            {
                _active = value;
                if (_active)
                {
                    setCFCProfile(-1, false);
                }
            }
        }
        public void HighlightTXProfileSaveItems(bool bHighlight)
        {
            Common.HightlightControl(this, bHighlight);
        }

        private void lblOGGuide_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Common.OpenUri("https://www.w1aex.com/anan/CFC_Audio_Tools/CFC_Audio_Tools.html");
        }

        private void chkLogScale_CheckedChanged(object sender, EventArgs e)
        {
            ucCFC_comp.LogScale = chkLogScale.Checked;
            ucCFC_eq.LogScale = ucCFC_comp.LogScale;
        }
    }
}
