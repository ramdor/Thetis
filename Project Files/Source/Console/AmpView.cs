/*  AmpView.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2000-2025 Original authors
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
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Xml;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;
using System.Diagnostics;

namespace Thetis
{
    public unsafe partial class AmpView : Form
    {
        private PSForm _psform;
        public AmpView(PSForm ps)
        {
            InitializeComponent();
            Common.DoubleBufferAll(this, true);
            _psform = ps;
        }

        const int max_samps = 4096;
        const int np = 512;
        double[] x  = new double[max_samps];
        double[] ym = new double[max_samps];
        double[] yc = new double[max_samps];
        double[] ys = new double[max_samps];
        private readonly double[] xm = new double[np], mag = new double[np], xa = new double[np], angle = new double[np];
        private int curveCount;
        private double phaseReference;
        int skip = 1;
        bool showgain = false;
        private static Object intslock = new Object();

        private void AmpView_Load(object sender, EventArgs e)
        {
            Common.FadeIn(this);

            /*PSForm.ampv.*/this.ClientSize = new System.Drawing.Size(560, 445); //
            Common.RestoreForm(this, "AmpView", true); //[2.10.3.5]MW0LGE  #292
            EventArgs ex = EventArgs.Empty;
            chkAVShowGain_CheckedChanged(this, ex);
            chkAVLowRes_CheckedChanged(this, ex);
            chkAVPhaseZoom_CheckedChanged(this, ex);
            chkStayOnTop_CheckedChanged(this, ex);
        }
        private void disp_setup()
        {
            chart1.ChartAreas[0].AxisX.Minimum = 0.0;
            chart1.ChartAreas[0].AxisX.Maximum = 1.0;
            chart1.ChartAreas[0].AxisY.Minimum = 0.0;
            chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.LightSalmon;
            chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.LightSalmon;
            chart1.ChartAreas[0].AxisY2.LabelStyle.ForeColor = Color.LightSalmon;
            chart1.ChartAreas[0].AxisX.Title = "Input Magnitude";
            chart1.ChartAreas[0].AxisX.TitleForeColor = Color.LightSalmon;
            chart1.ChartAreas[0].AxisY.TitleForeColor = Color.LightSalmon;
            chart1.ChartAreas[0].AxisY2.Title = "Phase";
            chart1.ChartAreas[0].AxisY2.TitleForeColor = Color.LightSalmon;
        }

        // MW0LGE [2.9.0.8] re-factored to use fixed set of chart points, which get adjusted, these poins are re-init under certain conditions
        private void init_data(int samples)
        {
            chart1.Series["Ref"].Points.Clear();
            chart1.Series["MagCorr"].Points.Clear();
            chart1.Series["PhsCorr"].Points.Clear();
            chart1.Series["MagAmp"].Points.Clear();
            chart1.Series["PhsAmp"].Points.Clear();
            if (!showgain)
            {
                chart1.Series["Ref"].Points.AddXY(0.0, 0.0);
                chart1.Series["Ref"].Points.AddXY(1.0, 1.0);
                chart1.Series["Ref"].Points.AddXY(1.0, 0.5);
                chart1.Series["Ref"].Points.AddXY(0.0, 0.5);
            }
            else
            {
                chart1.Series["Ref"].Points.AddXY(0.0, 1.0);
                chart1.Series["Ref"].Points.AddXY(1.0, 1.0);
            }
            for (int i = 0; i < curveCount; i++)
            {
                chart1.Series["MagCorr"].Points.AddXY(0.0, 0.0);                
                chart1.Series["PhsCorr"].Points.AddXY(0.0, 0.0); // note: not always np number of entries, disp_data_Update handles this
            }

            for (int i = 0; i < samples; i++) // += skip)
            {
                chart1.Series["MagAmp"].Points.AddXY(0.0, 0.0);
                chart1.Series["PhsAmp"].Points.AddXY(0.0, 0.0); // note: low res will skip every 4
            }
        }

        // MW0LGE(ai) WDSP 2.2.0
        private void UpdatePlots(int samples)
        {
            for (int i = 0; i < curveCount; i++)
            {
                chart1.Series["MagCorr"].Points[i].SetValueXY(xm[i], showgain ? mag[i] : xm[i] * mag[i]);
                chart1.Series["PhsCorr"].Points[i].SetValueXY(xa[i], angle[i]);
            }

            for (int i = 0; i < samples; i++)
            {
                int j = i - i % skip;
                double gain = ym[j] == 0 ? 0 : 1.0 / ym[j];
                chart1.Series["MagAmp"].Points[i].SetValueXY(ym[j] * x[j], showgain ? gain : x[j]);
                double phase = phaseReference - Math.Atan2(ys[j], yc[j]) * 180.0 / Math.PI;
                chart1.Series["PhsAmp"].Points[i].SetValueXY(ym[j] * x[j], Math.IEEERemainder(phase, 360.0));
            }
        }

        private bool _init = true;
        private bool _is_closing = false;

        private void chkStayOnTop_CheckedChanged(object sender, EventArgs e)
        {
            //this.TopMost = chkStayOnTop.Checked;
            FixOnTop();
        }

        public void CloseDown()
        {
            _is_closing = true;
            timer1.Stop();
            this.Close();
            Application.ExitThread();
        }

        //private void AmpView_FormClosed(object sender, FormClosedEventArgs e)
        //{
        //    if (hx.IsAllocated) hx.Free();
        //    if (hym.IsAllocated) hym.Free();
        //    if (hyc.IsAllocated) hyc.Free();
        //    if (hys.IsAllocated) hys.Free();
        //    if (hcm.IsAllocated) hcm.Free();
        //    if (hcc.IsAllocated) hcc.Free();
        //    if (hcs.IsAllocated) hcs.Free();
        //}

        private int _oldSamples = -1;
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            if (_is_closing) return;

            disp_setup();

            puresignal.GetPSDisp(WDSP.id(1, 0), x, ym, yc, ys, xm, mag, xa, angle,
                out int samples, out int points, out phaseReference);
            if (samples < 0 || samples > max_samps || points < 0 || points > np) return;
            if (curveCount != points || _oldSamples != samples) _init = true;
            curveCount = points;
            _oldSamples = samples;

            lock (intslock)
            {
                //disp_data(); // MW0LGE [2.9.0.8] changed to an add once, update points method.
                               // Prevents the chart from having 1000's of points added and removed
                               // 10 times a second.
                chart1.Series.SuspendUpdates();
                chart1.Series["Ref"].Points.SuspendUpdates();
                chart1.Series["MagCorr"].Points.SuspendUpdates();
                chart1.Series["PhsCorr"].Points.SuspendUpdates();
                chart1.Series["MagAmp"].Points.SuspendUpdates();
                chart1.Series["PhsAmp"].Points.SuspendUpdates();

                if (_init)
                {
                    init_data(samples);
                    _init = false;
                }
                UpdatePlots(samples);

                chart1.Series["PhsAmp"].Points.ResumeUpdates();
                chart1.Series["MagAmp"].Points.ResumeUpdates();
                chart1.Series["PhsCorr"].Points.ResumeUpdates();
                chart1.Series["MagCorr"].Points.ResumeUpdates();
                chart1.Series["Ref"].Points.ResumeUpdates();
                chart1.Series.ResumeUpdates();

                chart1.Invalidate();
            }

            if(!_is_closing) timer1.Start();
        }

        private void chkAVShowGain_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAVShowGain.Checked)
            {
                chart1.ChartAreas[0].AxisY.Title = "Gain";
                chart1.ChartAreas[0].AxisY.Maximum = 2.0;
                chart1.Series["MagCorr"].LegendText = "Gain Corr";
                chart1.Series["_magamp"].LegendText = "Gain Amp";
                showgain = true;
            }
            else
            {
                chart1.ChartAreas[0].AxisY.Title = "Magnitude";
                chart1.ChartAreas[0].AxisY.Maximum = 1.0;
                chart1.Series["MagCorr"].LegendText = "Mag Corr";
                chart1.Series["_magamp"].LegendText = "Mag Amp";
                showgain = false;
            }

            _init = true;
        }

        private void chkAVLowRes_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAVLowRes.Checked)
                skip = 4;
            else
                skip = 1;
        }

        private void AmpView_FormClosing(object sender, FormClosingEventArgs e)
        {
            Common.SaveForm(this, "AmpView");
        }

        private void chkAVPhaseZoom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAVPhaseZoom.Checked)
            {
                chart1.ChartAreas[0].AxisY2.Minimum = -45.0;
                chart1.ChartAreas[0].AxisY2.Maximum = +45.0;
            }
            else
            {
                chart1.ChartAreas[0].AxisY2.Minimum = -180.0;
                chart1.ChartAreas[0].AxisY2.Maximum = +180.0;
            }
        }

        private void AmpView_FormClosed(object sender, FormClosedEventArgs e)
        {
            PSForm.ampv = null;
        }

        //
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;

        public void FixOnTop()
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)FixOnTop);
                return;
            }

            if (!IsHandleCreated) return;

            bool want_top = chkStayOnTop.Checked;

            TopMost = want_top;

            IntPtr insert_after = want_top ? HWND_TOPMOST : HWND_NOTOPMOST;
            SetWindowPos(Handle, insert_after, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FixOnTop();
        }
        //
    }
}
