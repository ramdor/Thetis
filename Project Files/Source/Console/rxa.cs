/*  rxa.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) Original authors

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

The Thetis maintainer can be reached by email at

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
// MW0LGE(ai) Licence header

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
//using WeifenLuo.WinFormsUI.Docking;

namespace Thetis
{

    unsafe public partial class rxa : Form
    {
        private int fwid;
        private int stid;
        private int chid;
        public bool update = false;
        private Size console_basis_size = new Size(100, 100);
        private Size gr_display_size_basis = new Size(100, 100);
        private Size pic_display_size_basis = new Size(100, 100);
       // rxaControls rxControls;

        public rxa(int i)
        {
            InitializeComponent();
            fwid = i;                                                       // firmware id
            stid = i - 2;                                                   // ChannelMaster stream id
            chid = 2 * stid;                                                // WDSP channel id
            panDisplay.init = true;
            panDisplay.DisplayID = stid;
            this.Text = "Using Rx" + fwid.ToString();
            this.Name = "rxa" + fwid.ToString();
            create_rxa();
            Common.RestoreForm(this, this.Name, false);
            ForceRxa();
            console_basis_size = this.Size;
            gr_display_size_basis = this.panelPanDisplay.Size;
            pic_display_size_basis = this.panDisplay.Size;

          //  rxControls = new rxaControls(fwid);
            //dockPanel.ShowDocumentIcon = false;
            //dockPanel.Theme = vS2012LightTheme1;
          //  rxControls.Show(dockPanel, DockState.DockRightAutoHide);
            //int width = dockPanel.GetDockWindowSize(DockState.DockRight);
         }

        private void create_rxa()
        {
            // JanusAudio setup
            NetworkIO.SetDDCRate(fwid, 48000);                       // set receivers samplerate to 48K
            NetworkIO.EnableRx(fwid, 1);                                   // enable the receiver

            // ChannelMaster setup
            cmaster.SetXcmInrate(stid, 48000);                              // tell ChannelMaster the sample rate is 48K
            cmaster.SetRunPanadapter(stid, true);                          // turn off the panadapter computation
            cmaster.SetAAudioMixState((void*)0, 0, chid, true);             // add main-rcvr to mixer state
            cmaster.SetAAudioMixWhat((void*)0, 0, chid, true);             // add main-rcvr to mixer what

            // WDSP setup
            WDSP.SetChannelState(chid + 0, 1, 0);                           // main rcvr ON
            WDSP.SetChannelState(chid + 1, 0, 0);                           // sub-rcvr OFF
        }

        private void ForceRxa()
        {
            EventArgs e = EventArgs.Empty;
            udRXAAGCGain_ValueChanged(this, e);
            udRXAVolume_ValueChanged(this, e);
            udRXAMode_ValueChanged(this, e);
            panDisplay.initAnalyzer();
            udRXAFreq_ValueChanged(this, e);
       }

        public long RXFreq
        {
            get { return (long)((double)udRXAFreq.Value * 1e6); }
            set 
            {
                udRXAFreq.Value = (decimal)(value * 1e-6);
            }
        }

        private void udRXAFreq_ValueChanged(object sender, EventArgs e)
        {
            NetworkIO.SetVFOfreq(fwid, NetworkIO.Freq2PhaseWord((int)(1000000.0 * (double)udRXAFreq.Value)), 0); // sending phaseword to firmware         
            panDisplay.VFOHz = RXFreq; 
        }

        private void udRXAAGCGain_ValueChanged(object sender, EventArgs e)
        {
            WDSP.SetRXAAGCTop(chid, (double)udRXAAGCGain.Value);
            Display.InvalidateAgcReadings(); // MW0LGE(ai)
        }

        private void udRXAVolume_ValueChanged(object sender, EventArgs e)
        {
            WDSP.SetRXAPanelGain1(chid, 0.01 * (double)udRXAVolume.Value);
        }

        private void udRXAMode_ValueChanged(object sender, EventArgs e)
        {
            int v = (int)udRXAMode.Value;
            DSPMode mode = DSPMode.LSB;
            switch (v)
            {
                case 0:
                    mode = DSPMode.LSB;
                    WDSP.SetRXABandpassFreqs(chid, -3100.0, -200.0);
                    WDSP.RXANBPSetFreqs(chid, -3100.0, -200.0);
                    WDSP.SetRXASNBAOutputBandwidth(chid, -3100.0, -200.0);
                    break;
                case 1:
                    mode = DSPMode.USB;
                    WDSP.SetRXABandpassFreqs(chid, +200.0, +3100.0);
                    WDSP.RXANBPSetFreqs(chid, +200.0, +3100.0);
                    WDSP.SetRXASNBAOutputBandwidth(chid, +200.0, +3100.0);
                    break;
                case 10:
                    mode = DSPMode.SAM;
                    WDSP.SetRXABandpassFreqs(chid, -10000.0, +10000.0);
                    WDSP.RXANBPSetFreqs(chid, -10000.0, +10000.0);
                    WDSP.SetRXASNBAOutputBandwidth(chid, -10000.0, +10000.0);
                    break;
            }
            WDSP.SetRXAMode(chid, (DSPMode)mode);
        }

        private void rxa_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, this.Name);
        }

        public PanDisplay pDisplay
        {
            get { return this.panDisplay; }
            set { this.panDisplay = value; }
        }

        private void panDisplay_Resize(object sender, EventArgs e)
        {
            //if (this.Width < console_basis_size.Width)
            //{
            //    this.Width = console_basis_size.Width;
            //    return;
            //}
            //if (this.Height < console_basis_size.Height)
            //{
            //    this.Height = console_basis_size.Height;
            //    return;
            //}

            //int h_delta = this.Width - console_basis_size.Width;
            //int v_delta = Math.Max(this.Height - console_basis_size.Height, 0);

            //panDisplay.pauseDisplayThread = true;
            //panelPanDisplay.Size = new Size(gr_display_size_basis.Width + h_delta, gr_display_size_basis.Height + v_delta);

            //panDisplay.Init();
            //panDisplay.UpdateGraphicsBuffer();
            //panDisplay.pauseDisplayThread = false;
        }

        private void rxa_Resize(object sender, EventArgs e)
        {
            if (this.Width < console_basis_size.Width)
            {
                this.Width = console_basis_size.Width;
                return;
            }
            if (this.Height < console_basis_size.Height)
            {
                this.Height = console_basis_size.Height;
                return;
            }

            int h_delta = this.Width - console_basis_size.Width;
            int v_delta = Math.Max(this.Height - console_basis_size.Height, 0);

            panDisplay.pauseDisplayThread = true;
            panelPanDisplay.Size = new Size(gr_display_size_basis.Width + h_delta, gr_display_size_basis.Height + v_delta);
            panDisplay.Size = new Size(pic_display_size_basis.Width + h_delta, pic_display_size_basis.Height + v_delta);

            panDisplay.Init();
            panDisplay.UpdateGraphicsBuffer();
            panDisplay.pauseDisplayThread = false;

        }

        //private void dockPanel_ActiveAutoHideContentChanged(object sender, EventArgs e)
        //{
        //    if (dockPanel.ActiveAutoHideContent != null)
        //    panDisplay.pauseDisplayThread = true;
        //    else panDisplay.pauseDisplayThread = false;
        //}

    }
}
