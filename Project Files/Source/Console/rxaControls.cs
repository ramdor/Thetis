/*  rxaControls.cs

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
using WeifenLuo.WinFormsUI.Docking;

namespace Thetis
{
    public partial class rxaControls : DockContent //DockDotNET.DockWindow
    {
        private int fwid;
        private int stid;
        private int chid;
       // private Console console;

        public rxaControls(int id)
        {
            InitializeComponent();
            CloseButton = false;
            CloseButtonVisible = false;

            fwid = id;
            stid = fwid - 2;                                                // ChannelMaster stream id
            chid = 2 * stid;                                                // WDSP channel id
        }

        private void comboAudioSampleRate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rxaControls_Paint(object sender, PaintEventArgs e)
        {
            this.BringToFront();
        }

        private void rxaControls_FormClosing(object sender, FormClosingEventArgs e)
        {
            cmaster.Getrxa(fwid).pDisplay.pauseDisplayThread = true;
        }

        private void rxaControls_FormClosed(object sender, FormClosedEventArgs e)
        {
            cmaster.Getrxa(fwid).pDisplay.pauseDisplayThread = false;
        }

        private void rxaControls_Activated(object sender, EventArgs e)
        {
            this.BringToFront();
            //cmaster.Getrxa(fwid).pDisplay.pauseDisplayThread = false;
        }

        private void rxaControls_Deactivate(object sender, EventArgs e)
        {
            this.BringToFront();
            //cmaster.Getrxa(fwid).pDisplay.pauseDisplayThread = false;
        }

        private void rxaControls_MdiChildActivate(object sender, EventArgs e)
        {
            this.BringToFront();
        }


    }
}
