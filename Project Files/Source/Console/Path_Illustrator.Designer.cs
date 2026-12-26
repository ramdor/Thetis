/*  Path_Illustrator.Designer.cs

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

namespace Thetis
{
    partial class Path_Illustrator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label_XVTR_VHF = new System.Windows.Forms.Label();
            this.label_DUAL_MERCURY = new System.Windows.Forms.Label();
            this.cb_DUAL_MERCURY_ALEX = new System.Windows.Forms.CheckBox();
            this.label_UNCHECK = new System.Windows.Forms.Label();
            this.label_NOTE = new System.Windows.Forms.Label();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.rb_tx = new System.Windows.Forms.RadioButton();
            this.rb_rx = new System.Windows.Forms.RadioButton();
            this.canvas = new System.Windows.Forms.Panel();
            this.label_HERMES_J1 = new System.Windows.Forms.Label();
            this.label_HERMES_J3 = new System.Windows.Forms.Label();
            this.label_HERMES_XVTR_TX = new System.Windows.Forms.Label();
            this.label_HERMES_TX_OUT = new System.Windows.Forms.Label();
            this.label_HERMES_J5 = new System.Windows.Forms.Label();
            this.label_HERMES_RX_IN = new System.Windows.Forms.Label();
            this.label_HERMES = new System.Windows.Forms.Label();
            this.label_ext_amp2 = new System.Windows.Forms.Label();
            this.label_ext_amp1 = new System.Windows.Forms.Label();
            this.label_PENELOPE_MIC = new System.Windows.Forms.Label();
            this.label_DSP_HPSDR = new System.Windows.Forms.Label();
            this.label_PENELOPE_XVTR = new System.Windows.Forms.Label();
            this.label_PENELOPE_IN = new System.Windows.Forms.Label();
            this.label_PENELOPE_LINE = new System.Windows.Forms.Label();
            this.label_PENELOPE_ANT = new System.Windows.Forms.Label();
            this.label_MERCURY_2_ANT = new System.Windows.Forms.Label();
            this.label_MERCURY_ANT = new System.Windows.Forms.Label();
            this.label_MERCURY_2_OUT = new System.Windows.Forms.Label();
            this.label_MERCURY_2_LINE = new System.Windows.Forms.Label();
            this.label_MERCURY_OUT = new System.Windows.Forms.Label();
            this.label_MERCURY_LINE = new System.Windows.Forms.Label();
            this.label_MERCURY_2_P_OUT = new System.Windows.Forms.Label();
            this.label_MERCURY_2_PHONES = new System.Windows.Forms.Label();
            this.label_MERCURY_P_OUT = new System.Windows.Forms.Label();
            this.label_MERCURY_PHONES = new System.Windows.Forms.Label();
            this.label_MERCURY_2_CODEC = new System.Windows.Forms.Label();
            this.label_MERCURY_2_Rx2 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_DDC2 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_Rx1 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_DDC1 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_Rx0 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_DDC0 = new System.Windows.Forms.Label();
            this.label_MERCURY_2_ADC = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label_MERCURY_CODEC = new System.Windows.Forms.Label();
            this.label_MERCURY_Rx2 = new System.Windows.Forms.Label();
            this.label_MERCURY_DDC2 = new System.Windows.Forms.Label();
            this.label_MERCURY_Rx1 = new System.Windows.Forms.Label();
            this.label_MERCURY_DDC1 = new System.Windows.Forms.Label();
            this.label_MERCURY_Rx0 = new System.Windows.Forms.Label();
            this.label_MERCURY_DDC0 = new System.Windows.Forms.Label();
            this.label_MERCURY_ADC = new System.Windows.Forms.Label();
            this.label_PENELOPE_CODEC = new System.Windows.Forms.Label();
            this.label_PENELOPE_FILTER = new System.Windows.Forms.Label();
            this.label_PENELOPE_AMPF = new System.Windows.Forms.Label();
            this.label_PENELOPE_PA = new System.Windows.Forms.Label();
            this.label_PENELOPE_DUC = new System.Windows.Forms.Label();
            this.label_PENELOPE_DAC = new System.Windows.Forms.Label();
            this.label_METIS_FPGA = new System.Windows.Forms.Label();
            this.label_METIS = new System.Windows.Forms.Label();
            this.label_ALEX_2_To_RX = new System.Windows.Forms.Label();
            this.label_ALEX_2_LPF = new System.Windows.Forms.Label();
            this.label_ALEX_2_HPF = new System.Windows.Forms.Label();
            this.label_ALEX_2 = new System.Windows.Forms.Label();
            this.label_PENELOPE_FPGA = new System.Windows.Forms.Label();
            this.label_PENELOPE = new System.Windows.Forms.Label();
            this.label_MERCURY_2_FPGA = new System.Windows.Forms.Label();
            this.label_MERCURY_2 = new System.Windows.Forms.Label();
            this.label_ALEX_To_RX = new System.Windows.Forms.Label();
            this.label_MERCURY_FPGA = new System.Windows.Forms.Label();
            this.label_MERCURY = new System.Windows.Forms.Label();
            this.label_ALEX_LPF = new System.Windows.Forms.Label();
            this.label_ALEX_HPF = new System.Windows.Forms.Label();
            this.label_ALEX = new System.Windows.Forms.Label();
            this.label_DDC6 = new System.Windows.Forms.Label();
            this.label_DDC5 = new System.Windows.Forms.Label();
            this.label_DDC4 = new System.Windows.Forms.Label();
            this.label_DDC3 = new System.Windows.Forms.Label();
            this.label_DDC2 = new System.Windows.Forms.Label();
            this.label_DDC1 = new System.Windows.Forms.Label();
            this.label_DDC0 = new System.Windows.Forms.Label();
            this.label_SWR = new System.Windows.Forms.Label();
            this.label_RX2_LR_audio = new System.Windows.Forms.Label();
            this.label_RX1_LR_audio = new System.Windows.Forms.Label();
            this.label_AUDIO_MIXER = new System.Windows.Forms.Label();
            this.label_AUDIO_AMP = new System.Windows.Forms.Label();
            this.label_LR_audio = new System.Windows.Forms.Label();
            this.label_L_audio_only = new System.Windows.Forms.Label();
            this.label_C25 = new System.Windows.Forms.Label();
            this.label_CODEC2 = new System.Windows.Forms.Label();
            this.label_C26 = new System.Windows.Forms.Label();
            this.label_SMA = new System.Windows.Forms.Label();
            this.label_front_panel = new System.Windows.Forms.Label();
            this.label_rear_panel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_CODEC = new System.Windows.Forms.Label();
            this.label_C24 = new System.Windows.Forms.Label();
            this.label_LPF2 = new System.Windows.Forms.Label();
            this.label_HPF2 = new System.Windows.Forms.Label();
            this.label_C20 = new System.Windows.Forms.Label();
            this.label_C19 = new System.Windows.Forms.Label();
            this.label_C18 = new System.Windows.Forms.Label();
            this.label_C17 = new System.Windows.Forms.Label();
            this.label_DUC0 = new System.Windows.Forms.Label();
            this.label_FILTER = new System.Windows.Forms.Label();
            this.label_AMP = new System.Windows.Forms.Label();
            this.label_Rx4 = new System.Windows.Forms.Label();
            this.label_DSP = new System.Windows.Forms.Label();
            this.label_PC = new System.Windows.Forms.Label();
            this.label_FPGA = new System.Windows.Forms.Label();
            this.label_SDR_Hardware = new System.Windows.Forms.Label();
            this.label_hardware_selected = new System.Windows.Forms.Label();
            this.label_ADC2_atten = new System.Windows.Forms.Label();
            this.label_ADC1_atten = new System.Windows.Forms.Label();
            this.label_ADC0_atten = new System.Windows.Forms.Label();
            this.label_C16 = new System.Windows.Forms.Label();
            this.label_C15 = new System.Windows.Forms.Label();
            this.label_C14 = new System.Windows.Forms.Label();
            this.label_C13 = new System.Windows.Forms.Label();
            this.label_C12 = new System.Windows.Forms.Label();
            this.label_C3 = new System.Windows.Forms.Label();
            this.label_C2 = new System.Windows.Forms.Label();
            this.label_C1 = new System.Windows.Forms.Label();
            this.label_HPF = new System.Windows.Forms.Label();
            this.label_C4 = new System.Windows.Forms.Label();
            this.label_C11 = new System.Windows.Forms.Label();
            this.label_C10 = new System.Windows.Forms.Label();
            this.label_C9 = new System.Windows.Forms.Label();
            this.label_C8 = new System.Windows.Forms.Label();
            this.label_PA = new System.Windows.Forms.Label();
            this.label_DAC0 = new System.Windows.Forms.Label();
            this.label_LPF = new System.Windows.Forms.Label();
            this.label_RX2_DISPLAY = new System.Windows.Forms.Label();
            this.label_RX1_DISPLAY = new System.Windows.Forms.Label();
            this.label_Rx6 = new System.Windows.Forms.Label();
            this.label_Rx5 = new System.Windows.Forms.Label();
            this.label_Rx3 = new System.Windows.Forms.Label();
            this.label_Rx2 = new System.Windows.Forms.Label();
            this.label_Rx1 = new System.Windows.Forms.Label();
            this.label_Rx0 = new System.Windows.Forms.Label();
            this.label_ADC2 = new System.Windows.Forms.Label();
            this.label_ADC1 = new System.Windows.Forms.Label();
            this.label_ADC0 = new System.Windows.Forms.Label();
            this.label_C7 = new System.Windows.Forms.Label();
            this.label_C6 = new System.Windows.Forms.Label();
            this.label_C5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.canvas.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.Controls.Add(this.label_XVTR_VHF);
            this.panel1.Controls.Add(this.label_DUAL_MERCURY);
            this.panel1.Controls.Add(this.cb_DUAL_MERCURY_ALEX);
            this.panel1.Controls.Add(this.label_UNCHECK);
            this.panel1.Controls.Add(this.label_NOTE);
            this.panel1.Controls.Add(this.groupBox10);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 671);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1166, 120);
            this.panel1.TabIndex = 0;
            // 
            // label_XVTR_VHF
            // 
            this.label_XVTR_VHF.AutoSize = true;
            this.label_XVTR_VHF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_XVTR_VHF.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label_XVTR_VHF.Location = new System.Drawing.Point(46, 83);
            this.label_XVTR_VHF.Name = "label_XVTR_VHF";
            this.label_XVTR_VHF.Size = new System.Drawing.Size(281, 13);
            this.label_XVTR_VHF.TabIndex = 224;
            this.label_XVTR_VHF.Text = "assumes VHF+ is setup and  IF is within RX band selected";
            // 
            // label_DUAL_MERCURY
            // 
            this.label_DUAL_MERCURY.AutoSize = true;
            this.label_DUAL_MERCURY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DUAL_MERCURY.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label_DUAL_MERCURY.Location = new System.Drawing.Point(779, 48);
            this.label_DUAL_MERCURY.Name = "label_DUAL_MERCURY";
            this.label_DUAL_MERCURY.Size = new System.Drawing.Size(352, 13);
            this.label_DUAL_MERCURY.TabIndex = 223;
            this.label_DUAL_MERCURY.Text = "* assumes \"Multiple Mercury\" jumpers are installed on the Mercury boards";
            // 
            // cb_DUAL_MERCURY_ALEX
            // 
            this.cb_DUAL_MERCURY_ALEX.AutoSize = true;
            this.cb_DUAL_MERCURY_ALEX.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cb_DUAL_MERCURY_ALEX.Location = new System.Drawing.Point(782, 25);
            this.cb_DUAL_MERCURY_ALEX.Name = "cb_DUAL_MERCURY_ALEX";
            this.cb_DUAL_MERCURY_ALEX.Size = new System.Drawing.Size(144, 17);
            this.cb_DUAL_MERCURY_ALEX.TabIndex = 222;
            this.cb_DUAL_MERCURY_ALEX.Text = "DUAL MERCURY/ALEX";
            this.cb_DUAL_MERCURY_ALEX.UseVisualStyleBackColor = true;
            this.cb_DUAL_MERCURY_ALEX.CheckedChanged += new System.EventHandler(this.cb_DUAL_MERCURY_ALEX_CheckedChanged);
            // 
            // label_UNCHECK
            // 
            this.label_UNCHECK.AutoSize = true;
            this.label_UNCHECK.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label_UNCHECK.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.label_UNCHECK.Location = new System.Drawing.Point(9, 35);
            this.label_UNCHECK.Name = "label_UNCHECK";
            this.label_UNCHECK.Size = new System.Drawing.Size(461, 13);
            this.label_UNCHECK.TabIndex = 221;
            this.label_UNCHECK.Text = "UNCHECK Setup > Ant/Filters > Antenna \"Disable BYPASS\" checkbox  if PA_rev15/16 p" +
    "resent";
            // 
            // label_NOTE
            // 
            this.label_NOTE.AutoSize = true;
            this.label_NOTE.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.label_NOTE.Location = new System.Drawing.Point(12, 16);
            this.label_NOTE.Name = "label_NOTE";
            this.label_NOTE.Size = new System.Drawing.Size(449, 13);
            this.label_NOTE.TabIndex = 220;
            this.label_NOTE.Text = "CHECK      Setup > Ant/Filters > Antenna  \"Disable BYPASS\" checkbox  if PA_rev24 " +
    "present,";
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.rb_tx);
            this.groupBox10.Controls.Add(this.rb_rx);
            this.groupBox10.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox10.Location = new System.Drawing.Point(495, 16);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(229, 71);
            this.groupBox10.TabIndex = 71;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Signal paths for current option settings";
            // 
            // rb_tx
            // 
            this.rb_tx.AutoSize = true;
            this.rb_tx.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rb_tx.Location = new System.Drawing.Point(70, 42);
            this.rb_tx.Name = "rb_tx";
            this.rb_tx.Size = new System.Drawing.Size(68, 17);
            this.rb_tx.TabIndex = 20;
            this.rb_tx.Text = "TX mode";
            this.rb_tx.UseVisualStyleBackColor = true;
            this.rb_tx.CheckedChanged += new System.EventHandler(this.rb_tx_CheckedChanged);
            // 
            // rb_rx
            // 
            this.rb_rx.AutoSize = true;
            this.rb_rx.Checked = true;
            this.rb_rx.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rb_rx.Location = new System.Drawing.Point(70, 19);
            this.rb_rx.Name = "rb_rx";
            this.rb_rx.Size = new System.Drawing.Size(72, 17);
            this.rb_rx.TabIndex = 19;
            this.rb_rx.TabStop = true;
            this.rb_rx.Text = "RX mode ";
            this.rb_rx.UseVisualStyleBackColor = true;
            this.rb_rx.CheckedChanged += new System.EventHandler(this.rb_rx_CheckedChanged);
            // 
            // canvas
            // 
            this.canvas.Controls.Add(this.label_HERMES_J1);
            this.canvas.Controls.Add(this.label_HERMES_J3);
            this.canvas.Controls.Add(this.label_HERMES_XVTR_TX);
            this.canvas.Controls.Add(this.label_HERMES_TX_OUT);
            this.canvas.Controls.Add(this.label_HERMES_J5);
            this.canvas.Controls.Add(this.label_HERMES_RX_IN);
            this.canvas.Controls.Add(this.label_HERMES);
            this.canvas.Controls.Add(this.label_ext_amp2);
            this.canvas.Controls.Add(this.label_ext_amp1);
            this.canvas.Controls.Add(this.label_PENELOPE_MIC);
            this.canvas.Controls.Add(this.label_DSP_HPSDR);
            this.canvas.Controls.Add(this.label_PENELOPE_XVTR);
            this.canvas.Controls.Add(this.label_PENELOPE_IN);
            this.canvas.Controls.Add(this.label_PENELOPE_LINE);
            this.canvas.Controls.Add(this.label_PENELOPE_ANT);
            this.canvas.Controls.Add(this.label_MERCURY_2_ANT);
            this.canvas.Controls.Add(this.label_MERCURY_ANT);
            this.canvas.Controls.Add(this.label_MERCURY_2_OUT);
            this.canvas.Controls.Add(this.label_MERCURY_2_LINE);
            this.canvas.Controls.Add(this.label_MERCURY_OUT);
            this.canvas.Controls.Add(this.label_MERCURY_LINE);
            this.canvas.Controls.Add(this.label_MERCURY_2_P_OUT);
            this.canvas.Controls.Add(this.label_MERCURY_2_PHONES);
            this.canvas.Controls.Add(this.label_MERCURY_P_OUT);
            this.canvas.Controls.Add(this.label_MERCURY_PHONES);
            this.canvas.Controls.Add(this.label_MERCURY_2_CODEC);
            this.canvas.Controls.Add(this.label_MERCURY_2_Rx2);
            this.canvas.Controls.Add(this.label_MERCURY_2_DDC2);
            this.canvas.Controls.Add(this.label_MERCURY_2_Rx1);
            this.canvas.Controls.Add(this.label_MERCURY_2_DDC1);
            this.canvas.Controls.Add(this.label_MERCURY_2_Rx0);
            this.canvas.Controls.Add(this.label_MERCURY_2_DDC0);
            this.canvas.Controls.Add(this.label_MERCURY_2_ADC);
            this.canvas.Controls.Add(this.label12);
            this.canvas.Controls.Add(this.label13);
            this.canvas.Controls.Add(this.label14);
            this.canvas.Controls.Add(this.label_MERCURY_CODEC);
            this.canvas.Controls.Add(this.label_MERCURY_Rx2);
            this.canvas.Controls.Add(this.label_MERCURY_DDC2);
            this.canvas.Controls.Add(this.label_MERCURY_Rx1);
            this.canvas.Controls.Add(this.label_MERCURY_DDC1);
            this.canvas.Controls.Add(this.label_MERCURY_Rx0);
            this.canvas.Controls.Add(this.label_MERCURY_DDC0);
            this.canvas.Controls.Add(this.label_MERCURY_ADC);
            this.canvas.Controls.Add(this.label_PENELOPE_CODEC);
            this.canvas.Controls.Add(this.label_PENELOPE_FILTER);
            this.canvas.Controls.Add(this.label_PENELOPE_AMPF);
            this.canvas.Controls.Add(this.label_PENELOPE_PA);
            this.canvas.Controls.Add(this.label_PENELOPE_DUC);
            this.canvas.Controls.Add(this.label_PENELOPE_DAC);
            this.canvas.Controls.Add(this.label_METIS_FPGA);
            this.canvas.Controls.Add(this.label_METIS);
            this.canvas.Controls.Add(this.label_ALEX_2_To_RX);
            this.canvas.Controls.Add(this.label_ALEX_2_LPF);
            this.canvas.Controls.Add(this.label_ALEX_2_HPF);
            this.canvas.Controls.Add(this.label_ALEX_2);
            this.canvas.Controls.Add(this.label_PENELOPE_FPGA);
            this.canvas.Controls.Add(this.label_PENELOPE);
            this.canvas.Controls.Add(this.label_MERCURY_2_FPGA);
            this.canvas.Controls.Add(this.label_MERCURY_2);
            this.canvas.Controls.Add(this.label_ALEX_To_RX);
            this.canvas.Controls.Add(this.label_MERCURY_FPGA);
            this.canvas.Controls.Add(this.label_MERCURY);
            this.canvas.Controls.Add(this.label_ALEX_LPF);
            this.canvas.Controls.Add(this.label_ALEX_HPF);
            this.canvas.Controls.Add(this.label_ALEX);
            this.canvas.Controls.Add(this.label_DDC6);
            this.canvas.Controls.Add(this.label_DDC5);
            this.canvas.Controls.Add(this.label_DDC4);
            this.canvas.Controls.Add(this.label_DDC3);
            this.canvas.Controls.Add(this.label_DDC2);
            this.canvas.Controls.Add(this.label_DDC1);
            this.canvas.Controls.Add(this.label_DDC0);
            this.canvas.Controls.Add(this.label_SWR);
            this.canvas.Controls.Add(this.label_RX2_LR_audio);
            this.canvas.Controls.Add(this.label_RX1_LR_audio);
            this.canvas.Controls.Add(this.label_AUDIO_MIXER);
            this.canvas.Controls.Add(this.label_AUDIO_AMP);
            this.canvas.Controls.Add(this.label_LR_audio);
            this.canvas.Controls.Add(this.label_L_audio_only);
            this.canvas.Controls.Add(this.label_C25);
            this.canvas.Controls.Add(this.label_CODEC2);
            this.canvas.Controls.Add(this.label_C26);
            this.canvas.Controls.Add(this.label_SMA);
            this.canvas.Controls.Add(this.label_front_panel);
            this.canvas.Controls.Add(this.label_rear_panel);
            this.canvas.Controls.Add(this.label4);
            this.canvas.Controls.Add(this.label3);
            this.canvas.Controls.Add(this.label2);
            this.canvas.Controls.Add(this.label_CODEC);
            this.canvas.Controls.Add(this.label_C24);
            this.canvas.Controls.Add(this.label_LPF2);
            this.canvas.Controls.Add(this.label_HPF2);
            this.canvas.Controls.Add(this.label_C20);
            this.canvas.Controls.Add(this.label_C19);
            this.canvas.Controls.Add(this.label_C18);
            this.canvas.Controls.Add(this.label_C17);
            this.canvas.Controls.Add(this.label_DUC0);
            this.canvas.Controls.Add(this.label_FILTER);
            this.canvas.Controls.Add(this.label_AMP);
            this.canvas.Controls.Add(this.label_Rx4);
            this.canvas.Controls.Add(this.label_DSP);
            this.canvas.Controls.Add(this.label_PC);
            this.canvas.Controls.Add(this.label_FPGA);
            this.canvas.Controls.Add(this.label_SDR_Hardware);
            this.canvas.Controls.Add(this.label_hardware_selected);
            this.canvas.Controls.Add(this.label_ADC2_atten);
            this.canvas.Controls.Add(this.label_ADC1_atten);
            this.canvas.Controls.Add(this.label_ADC0_atten);
            this.canvas.Controls.Add(this.label_C16);
            this.canvas.Controls.Add(this.label_C15);
            this.canvas.Controls.Add(this.label_C14);
            this.canvas.Controls.Add(this.label_C13);
            this.canvas.Controls.Add(this.label_C12);
            this.canvas.Controls.Add(this.label_C3);
            this.canvas.Controls.Add(this.label_C2);
            this.canvas.Controls.Add(this.label_C1);
            this.canvas.Controls.Add(this.label_HPF);
            this.canvas.Controls.Add(this.label_C4);
            this.canvas.Controls.Add(this.label_C11);
            this.canvas.Controls.Add(this.label_C10);
            this.canvas.Controls.Add(this.label_C9);
            this.canvas.Controls.Add(this.label_C8);
            this.canvas.Controls.Add(this.label_PA);
            this.canvas.Controls.Add(this.label_DAC0);
            this.canvas.Controls.Add(this.label_LPF);
            this.canvas.Controls.Add(this.label_RX2_DISPLAY);
            this.canvas.Controls.Add(this.label_RX1_DISPLAY);
            this.canvas.Controls.Add(this.label_Rx6);
            this.canvas.Controls.Add(this.label_Rx5);
            this.canvas.Controls.Add(this.label_Rx3);
            this.canvas.Controls.Add(this.label_Rx2);
            this.canvas.Controls.Add(this.label_Rx1);
            this.canvas.Controls.Add(this.label_Rx0);
            this.canvas.Controls.Add(this.label_ADC2);
            this.canvas.Controls.Add(this.label_ADC1);
            this.canvas.Controls.Add(this.label_ADC0);
            this.canvas.Controls.Add(this.label_C7);
            this.canvas.Controls.Add(this.label_C6);
            this.canvas.Controls.Add(this.label_C5);
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas.Location = new System.Drawing.Point(0, 0);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(1166, 671);
            this.canvas.TabIndex = 1;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);
            // 
            // label_HERMES_J1
            // 
            this.label_HERMES_J1.AutoSize = true;
            this.label_HERMES_J1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_J1.Location = new System.Drawing.Point(596, 39);
            this.label_HERMES_J1.Name = "label_HERMES_J1";
            this.label_HERMES_J1.Size = new System.Drawing.Size(28, 15);
            this.label_HERMES_J1.TabIndex = 430;
            this.label_HERMES_J1.Text = "(J1)";
            // 
            // label_HERMES_J3
            // 
            this.label_HERMES_J3.AutoSize = true;
            this.label_HERMES_J3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_J3.Location = new System.Drawing.Point(492, 39);
            this.label_HERMES_J3.Name = "label_HERMES_J3";
            this.label_HERMES_J3.Size = new System.Drawing.Size(28, 15);
            this.label_HERMES_J3.TabIndex = 429;
            this.label_HERMES_J3.Text = "(J3)";
            // 
            // label_HERMES_XVTR_TX
            // 
            this.label_HERMES_XVTR_TX.AutoSize = true;
            this.label_HERMES_XVTR_TX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_XVTR_TX.Location = new System.Drawing.Point(590, 24);
            this.label_HERMES_XVTR_TX.Name = "label_HERMES_XVTR_TX";
            this.label_HERMES_XVTR_TX.Size = new System.Drawing.Size(56, 15);
            this.label_HERMES_XVTR_TX.TabIndex = 428;
            this.label_HERMES_XVTR_TX.Text = "XVTR TX";
            // 
            // label_HERMES_TX_OUT
            // 
            this.label_HERMES_TX_OUT.AutoSize = true;
            this.label_HERMES_TX_OUT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_TX_OUT.Location = new System.Drawing.Point(492, 24);
            this.label_HERMES_TX_OUT.Name = "label_HERMES_TX_OUT";
            this.label_HERMES_TX_OUT.Size = new System.Drawing.Size(49, 15);
            this.label_HERMES_TX_OUT.TabIndex = 427;
            this.label_HERMES_TX_OUT.Text = "TX OUT";
            // 
            // label_HERMES_J5
            // 
            this.label_HERMES_J5.AutoSize = true;
            this.label_HERMES_J5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_J5.Location = new System.Drawing.Point(440, 39);
            this.label_HERMES_J5.Name = "label_HERMES_J5";
            this.label_HERMES_J5.Size = new System.Drawing.Size(28, 15);
            this.label_HERMES_J5.TabIndex = 426;
            this.label_HERMES_J5.Text = "(J5)";
            // 
            // label_HERMES_RX_IN
            // 
            this.label_HERMES_RX_IN.AutoSize = true;
            this.label_HERMES_RX_IN.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES_RX_IN.Location = new System.Drawing.Point(436, 24);
            this.label_HERMES_RX_IN.Name = "label_HERMES_RX_IN";
            this.label_HERMES_RX_IN.Size = new System.Drawing.Size(37, 15);
            this.label_HERMES_RX_IN.TabIndex = 425;
            this.label_HERMES_RX_IN.Text = "RX IN";
            // 
            // label_HERMES
            // 
            this.label_HERMES.AutoSize = true;
            this.label_HERMES.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HERMES.Location = new System.Drawing.Point(373, 23);
            this.label_HERMES.Name = "label_HERMES";
            this.label_HERMES.Size = new System.Drawing.Size(55, 15);
            this.label_HERMES.TabIndex = 424;
            this.label_HERMES.Text = "HERMES";
            // 
            // label_ext_amp2
            // 
            this.label_ext_amp2.AutoSize = true;
            this.label_ext_amp2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_ext_amp2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ext_amp2.Location = new System.Drawing.Point(348, 372);
            this.label_ext_amp2.Name = "label_ext_amp2";
            this.label_ext_amp2.Size = new System.Drawing.Size(117, 15);
            this.label_ext_amp2.TabIndex = 423;
            this.label_ext_amp2.Text = " insert in series here";
            // 
            // label_ext_amp1
            // 
            this.label_ext_amp1.AutoSize = true;
            this.label_ext_amp1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_ext_amp1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ext_amp1.Location = new System.Drawing.Point(348, 357);
            this.label_ext_amp1.Name = "label_ext_amp1";
            this.label_ext_amp1.Size = new System.Drawing.Size(171, 15);
            this.label_ext_amp1.TabIndex = 422;
            this.label_ext_amp1.Text = "* if ext amp used (100W max),";
            // 
            // label_PENELOPE_MIC
            // 
            this.label_PENELOPE_MIC.AutoSize = true;
            this.label_PENELOPE_MIC.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_MIC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_MIC.Location = new System.Drawing.Point(370, 340);
            this.label_PENELOPE_MIC.Name = "label_PENELOPE_MIC";
            this.label_PENELOPE_MIC.Size = new System.Drawing.Size(28, 15);
            this.label_PENELOPE_MIC.TabIndex = 421;
            this.label_PENELOPE_MIC.Text = "MIC";
            // 
            // label_DSP_HPSDR
            // 
            this.label_DSP_HPSDR.AutoSize = true;
            this.label_DSP_HPSDR.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DSP_HPSDR.Location = new System.Drawing.Point(934, 158);
            this.label_DSP_HPSDR.Name = "label_DSP_HPSDR";
            this.label_DSP_HPSDR.Size = new System.Drawing.Size(31, 15);
            this.label_DSP_HPSDR.TabIndex = 420;
            this.label_DSP_HPSDR.Text = "DSP";
            // 
            // label_PENELOPE_XVTR
            // 
            this.label_PENELOPE_XVTR.AutoSize = true;
            this.label_PENELOPE_XVTR.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_XVTR.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_XVTR.Location = new System.Drawing.Point(372, 325);
            this.label_PENELOPE_XVTR.Name = "label_PENELOPE_XVTR";
            this.label_PENELOPE_XVTR.Size = new System.Drawing.Size(38, 15);
            this.label_PENELOPE_XVTR.TabIndex = 419;
            this.label_PENELOPE_XVTR.Text = "XVTR";
            // 
            // label_PENELOPE_IN
            // 
            this.label_PENELOPE_IN.AutoSize = true;
            this.label_PENELOPE_IN.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_IN.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_IN.Location = new System.Drawing.Point(372, 310);
            this.label_PENELOPE_IN.Name = "label_PENELOPE_IN";
            this.label_PENELOPE_IN.Size = new System.Drawing.Size(18, 15);
            this.label_PENELOPE_IN.TabIndex = 418;
            this.label_PENELOPE_IN.Text = "IN";
            // 
            // label_PENELOPE_LINE
            // 
            this.label_PENELOPE_LINE.AutoSize = true;
            this.label_PENELOPE_LINE.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_LINE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_LINE.Location = new System.Drawing.Point(372, 295);
            this.label_PENELOPE_LINE.Name = "label_PENELOPE_LINE";
            this.label_PENELOPE_LINE.Size = new System.Drawing.Size(32, 15);
            this.label_PENELOPE_LINE.TabIndex = 417;
            this.label_PENELOPE_LINE.Text = "LINE";
            // 
            // label_PENELOPE_ANT
            // 
            this.label_PENELOPE_ANT.AutoSize = true;
            this.label_PENELOPE_ANT.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_ANT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_ANT.Location = new System.Drawing.Point(371, 280);
            this.label_PENELOPE_ANT.Name = "label_PENELOPE_ANT";
            this.label_PENELOPE_ANT.Size = new System.Drawing.Size(30, 15);
            this.label_PENELOPE_ANT.TabIndex = 416;
            this.label_PENELOPE_ANT.Text = "ANT";
            // 
            // label_MERCURY_2_ANT
            // 
            this.label_MERCURY_2_ANT.AutoSize = true;
            this.label_MERCURY_2_ANT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_ANT.Location = new System.Drawing.Point(651, 558);
            this.label_MERCURY_2_ANT.Name = "label_MERCURY_2_ANT";
            this.label_MERCURY_2_ANT.Size = new System.Drawing.Size(30, 15);
            this.label_MERCURY_2_ANT.TabIndex = 415;
            this.label_MERCURY_2_ANT.Text = "ANT";
            // 
            // label_MERCURY_ANT
            // 
            this.label_MERCURY_ANT.AutoSize = true;
            this.label_MERCURY_ANT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_ANT.Location = new System.Drawing.Point(580, 558);
            this.label_MERCURY_ANT.Name = "label_MERCURY_ANT";
            this.label_MERCURY_ANT.Size = new System.Drawing.Size(30, 15);
            this.label_MERCURY_ANT.TabIndex = 414;
            this.label_MERCURY_ANT.Text = "ANT";
            // 
            // label_MERCURY_2_OUT
            // 
            this.label_MERCURY_2_OUT.AutoSize = true;
            this.label_MERCURY_2_OUT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_OUT.Location = new System.Drawing.Point(650, 543);
            this.label_MERCURY_2_OUT.Name = "label_MERCURY_2_OUT";
            this.label_MERCURY_2_OUT.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_2_OUT.TabIndex = 413;
            this.label_MERCURY_2_OUT.Text = "OUT";
            // 
            // label_MERCURY_2_LINE
            // 
            this.label_MERCURY_2_LINE.AutoSize = true;
            this.label_MERCURY_2_LINE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_LINE.Location = new System.Drawing.Point(650, 528);
            this.label_MERCURY_2_LINE.Name = "label_MERCURY_2_LINE";
            this.label_MERCURY_2_LINE.Size = new System.Drawing.Size(32, 15);
            this.label_MERCURY_2_LINE.TabIndex = 412;
            this.label_MERCURY_2_LINE.Text = "LINE";
            // 
            // label_MERCURY_OUT
            // 
            this.label_MERCURY_OUT.AutoSize = true;
            this.label_MERCURY_OUT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_OUT.Location = new System.Drawing.Point(579, 543);
            this.label_MERCURY_OUT.Name = "label_MERCURY_OUT";
            this.label_MERCURY_OUT.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_OUT.TabIndex = 411;
            this.label_MERCURY_OUT.Text = "OUT";
            // 
            // label_MERCURY_LINE
            // 
            this.label_MERCURY_LINE.AutoSize = true;
            this.label_MERCURY_LINE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_LINE.Location = new System.Drawing.Point(579, 528);
            this.label_MERCURY_LINE.Name = "label_MERCURY_LINE";
            this.label_MERCURY_LINE.Size = new System.Drawing.Size(32, 15);
            this.label_MERCURY_LINE.TabIndex = 410;
            this.label_MERCURY_LINE.Text = "LINE";
            // 
            // label_MERCURY_2_P_OUT
            // 
            this.label_MERCURY_2_P_OUT.AutoSize = true;
            this.label_MERCURY_2_P_OUT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_P_OUT.Location = new System.Drawing.Point(644, 513);
            this.label_MERCURY_2_P_OUT.Name = "label_MERCURY_2_P_OUT";
            this.label_MERCURY_2_P_OUT.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_2_P_OUT.TabIndex = 409;
            this.label_MERCURY_2_P_OUT.Text = "OUT";
            // 
            // label_MERCURY_2_PHONES
            // 
            this.label_MERCURY_2_PHONES.AutoSize = true;
            this.label_MERCURY_2_PHONES.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_PHONES.Location = new System.Drawing.Point(650, 498);
            this.label_MERCURY_2_PHONES.Name = "label_MERCURY_2_PHONES";
            this.label_MERCURY_2_PHONES.Size = new System.Drawing.Size(55, 15);
            this.label_MERCURY_2_PHONES.TabIndex = 408;
            this.label_MERCURY_2_PHONES.Text = "PHONES";
            // 
            // label_MERCURY_P_OUT
            // 
            this.label_MERCURY_P_OUT.AutoSize = true;
            this.label_MERCURY_P_OUT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_P_OUT.Location = new System.Drawing.Point(579, 513);
            this.label_MERCURY_P_OUT.Name = "label_MERCURY_P_OUT";
            this.label_MERCURY_P_OUT.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_P_OUT.TabIndex = 407;
            this.label_MERCURY_P_OUT.Text = "OUT";
            // 
            // label_MERCURY_PHONES
            // 
            this.label_MERCURY_PHONES.AutoSize = true;
            this.label_MERCURY_PHONES.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_PHONES.Location = new System.Drawing.Point(579, 498);
            this.label_MERCURY_PHONES.Name = "label_MERCURY_PHONES";
            this.label_MERCURY_PHONES.Size = new System.Drawing.Size(55, 15);
            this.label_MERCURY_PHONES.TabIndex = 406;
            this.label_MERCURY_PHONES.Text = "PHONES";
            // 
            // label_MERCURY_2_CODEC
            // 
            this.label_MERCURY_2_CODEC.AutoSize = true;
            this.label_MERCURY_2_CODEC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_CODEC.Location = new System.Drawing.Point(645, 482);
            this.label_MERCURY_2_CODEC.Name = "label_MERCURY_2_CODEC";
            this.label_MERCURY_2_CODEC.Size = new System.Drawing.Size(44, 14);
            this.label_MERCURY_2_CODEC.TabIndex = 405;
            this.label_MERCURY_2_CODEC.Text = "CODEC";
            // 
            // label_MERCURY_2_Rx2
            // 
            this.label_MERCURY_2_Rx2.AutoSize = true;
            this.label_MERCURY_2_Rx2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_Rx2.Location = new System.Drawing.Point(645, 465);
            this.label_MERCURY_2_Rx2.Name = "label_MERCURY_2_Rx2";
            this.label_MERCURY_2_Rx2.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_2_Rx2.TabIndex = 404;
            this.label_MERCURY_2_Rx2.Text = "(Rx2)";
            // 
            // label_MERCURY_2_DDC2
            // 
            this.label_MERCURY_2_DDC2.AutoSize = true;
            this.label_MERCURY_2_DDC2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_DDC2.Location = new System.Drawing.Point(644, 450);
            this.label_MERCURY_2_DDC2.Name = "label_MERCURY_2_DDC2";
            this.label_MERCURY_2_DDC2.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_2_DDC2.TabIndex = 403;
            this.label_MERCURY_2_DDC2.Text = "DDC2";
            // 
            // label_MERCURY_2_Rx1
            // 
            this.label_MERCURY_2_Rx1.AutoSize = true;
            this.label_MERCURY_2_Rx1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_Rx1.Location = new System.Drawing.Point(644, 435);
            this.label_MERCURY_2_Rx1.Name = "label_MERCURY_2_Rx1";
            this.label_MERCURY_2_Rx1.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_2_Rx1.TabIndex = 402;
            this.label_MERCURY_2_Rx1.Text = "(Rx1)";
            // 
            // label_MERCURY_2_DDC1
            // 
            this.label_MERCURY_2_DDC1.AutoSize = true;
            this.label_MERCURY_2_DDC1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_DDC1.Location = new System.Drawing.Point(644, 420);
            this.label_MERCURY_2_DDC1.Name = "label_MERCURY_2_DDC1";
            this.label_MERCURY_2_DDC1.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_2_DDC1.TabIndex = 401;
            this.label_MERCURY_2_DDC1.Text = "DDC1";
            // 
            // label_MERCURY_2_Rx0
            // 
            this.label_MERCURY_2_Rx0.AutoSize = true;
            this.label_MERCURY_2_Rx0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_Rx0.Location = new System.Drawing.Point(644, 402);
            this.label_MERCURY_2_Rx0.Name = "label_MERCURY_2_Rx0";
            this.label_MERCURY_2_Rx0.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_2_Rx0.TabIndex = 400;
            this.label_MERCURY_2_Rx0.Text = "(Rx0)";
            // 
            // label_MERCURY_2_DDC0
            // 
            this.label_MERCURY_2_DDC0.AutoSize = true;
            this.label_MERCURY_2_DDC0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_DDC0.Location = new System.Drawing.Point(644, 387);
            this.label_MERCURY_2_DDC0.Name = "label_MERCURY_2_DDC0";
            this.label_MERCURY_2_DDC0.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_2_DDC0.TabIndex = 399;
            this.label_MERCURY_2_DDC0.Text = "DDC0";
            // 
            // label_MERCURY_2_ADC
            // 
            this.label_MERCURY_2_ADC.AutoSize = true;
            this.label_MERCURY_2_ADC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_ADC.Location = new System.Drawing.Point(644, 372);
            this.label_MERCURY_2_ADC.Name = "label_MERCURY_2_ADC";
            this.label_MERCURY_2_ADC.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_2_ADC.TabIndex = 398;
            this.label_MERCURY_2_ADC.Text = "ADC";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(663, 483);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 15);
            this.label12.TabIndex = 397;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(672, 483);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 15);
            this.label13.TabIndex = 396;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(661, 483);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(0, 15);
            this.label14.TabIndex = 395;
            // 
            // label_MERCURY_CODEC
            // 
            this.label_MERCURY_CODEC.AutoSize = true;
            this.label_MERCURY_CODEC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_CODEC.Location = new System.Drawing.Point(580, 482);
            this.label_MERCURY_CODEC.Name = "label_MERCURY_CODEC";
            this.label_MERCURY_CODEC.Size = new System.Drawing.Size(44, 14);
            this.label_MERCURY_CODEC.TabIndex = 394;
            this.label_MERCURY_CODEC.Text = "CODEC";
            // 
            // label_MERCURY_Rx2
            // 
            this.label_MERCURY_Rx2.AutoSize = true;
            this.label_MERCURY_Rx2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_Rx2.Location = new System.Drawing.Point(580, 465);
            this.label_MERCURY_Rx2.Name = "label_MERCURY_Rx2";
            this.label_MERCURY_Rx2.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_Rx2.TabIndex = 393;
            this.label_MERCURY_Rx2.Text = "(Rx2)";
            // 
            // label_MERCURY_DDC2
            // 
            this.label_MERCURY_DDC2.AutoSize = true;
            this.label_MERCURY_DDC2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_DDC2.Location = new System.Drawing.Point(579, 450);
            this.label_MERCURY_DDC2.Name = "label_MERCURY_DDC2";
            this.label_MERCURY_DDC2.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_DDC2.TabIndex = 392;
            this.label_MERCURY_DDC2.Text = "DDC2";
            // 
            // label_MERCURY_Rx1
            // 
            this.label_MERCURY_Rx1.AutoSize = true;
            this.label_MERCURY_Rx1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_Rx1.Location = new System.Drawing.Point(579, 435);
            this.label_MERCURY_Rx1.Name = "label_MERCURY_Rx1";
            this.label_MERCURY_Rx1.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_Rx1.TabIndex = 391;
            this.label_MERCURY_Rx1.Text = "(Rx1)";
            // 
            // label_MERCURY_DDC1
            // 
            this.label_MERCURY_DDC1.AutoSize = true;
            this.label_MERCURY_DDC1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_DDC1.Location = new System.Drawing.Point(579, 420);
            this.label_MERCURY_DDC1.Name = "label_MERCURY_DDC1";
            this.label_MERCURY_DDC1.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_DDC1.TabIndex = 390;
            this.label_MERCURY_DDC1.Text = "DDC1";
            // 
            // label_MERCURY_Rx0
            // 
            this.label_MERCURY_Rx0.AutoSize = true;
            this.label_MERCURY_Rx0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_Rx0.Location = new System.Drawing.Point(579, 402);
            this.label_MERCURY_Rx0.Name = "label_MERCURY_Rx0";
            this.label_MERCURY_Rx0.Size = new System.Drawing.Size(37, 15);
            this.label_MERCURY_Rx0.TabIndex = 389;
            this.label_MERCURY_Rx0.Text = "(Rx0)";
            // 
            // label_MERCURY_DDC0
            // 
            this.label_MERCURY_DDC0.AutoSize = true;
            this.label_MERCURY_DDC0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_DDC0.Location = new System.Drawing.Point(579, 387);
            this.label_MERCURY_DDC0.Name = "label_MERCURY_DDC0";
            this.label_MERCURY_DDC0.Size = new System.Drawing.Size(38, 15);
            this.label_MERCURY_DDC0.TabIndex = 388;
            this.label_MERCURY_DDC0.Text = "DDC0";
            // 
            // label_MERCURY_ADC
            // 
            this.label_MERCURY_ADC.AutoSize = true;
            this.label_MERCURY_ADC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_ADC.Location = new System.Drawing.Point(579, 372);
            this.label_MERCURY_ADC.Name = "label_MERCURY_ADC";
            this.label_MERCURY_ADC.Size = new System.Drawing.Size(31, 15);
            this.label_MERCURY_ADC.TabIndex = 387;
            this.label_MERCURY_ADC.Text = "ADC";
            // 
            // label_PENELOPE_CODEC
            // 
            this.label_PENELOPE_CODEC.AutoSize = true;
            this.label_PENELOPE_CODEC.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_CODEC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_CODEC.Location = new System.Drawing.Point(371, 265);
            this.label_PENELOPE_CODEC.Name = "label_PENELOPE_CODEC";
            this.label_PENELOPE_CODEC.Size = new System.Drawing.Size(44, 14);
            this.label_PENELOPE_CODEC.TabIndex = 386;
            this.label_PENELOPE_CODEC.Text = "CODEC";
            // 
            // label_PENELOPE_FILTER
            // 
            this.label_PENELOPE_FILTER.AutoSize = true;
            this.label_PENELOPE_FILTER.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_FILTER.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_FILTER.Location = new System.Drawing.Point(371, 248);
            this.label_PENELOPE_FILTER.Name = "label_PENELOPE_FILTER";
            this.label_PENELOPE_FILTER.Size = new System.Drawing.Size(42, 14);
            this.label_PENELOPE_FILTER.TabIndex = 385;
            this.label_PENELOPE_FILTER.Text = "FILTER";
            // 
            // label_PENELOPE_AMPF
            // 
            this.label_PENELOPE_AMPF.AutoSize = true;
            this.label_PENELOPE_AMPF.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_PENELOPE_AMPF.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_AMPF.Location = new System.Drawing.Point(371, 233);
            this.label_PENELOPE_AMPF.Name = "label_PENELOPE_AMPF";
            this.label_PENELOPE_AMPF.Size = new System.Drawing.Size(38, 14);
            this.label_PENELOPE_AMPF.TabIndex = 384;
            this.label_PENELOPE_AMPF.Text = "AMP+";
            // 
            // label_PENELOPE_PA
            // 
            this.label_PENELOPE_PA.AutoSize = true;
            this.label_PENELOPE_PA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_PA.Location = new System.Drawing.Point(371, 215);
            this.label_PENELOPE_PA.Name = "label_PENELOPE_PA";
            this.label_PENELOPE_PA.Size = new System.Drawing.Size(22, 15);
            this.label_PENELOPE_PA.TabIndex = 383;
            this.label_PENELOPE_PA.Text = "PA";
            // 
            // label_PENELOPE_DUC
            // 
            this.label_PENELOPE_DUC.AutoSize = true;
            this.label_PENELOPE_DUC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_DUC.Location = new System.Drawing.Point(369, 200);
            this.label_PENELOPE_DUC.Name = "label_PENELOPE_DUC";
            this.label_PENELOPE_DUC.Size = new System.Drawing.Size(31, 15);
            this.label_PENELOPE_DUC.TabIndex = 382;
            this.label_PENELOPE_DUC.Text = "DUC";
            // 
            // label_PENELOPE_DAC
            // 
            this.label_PENELOPE_DAC.AutoSize = true;
            this.label_PENELOPE_DAC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_DAC.Location = new System.Drawing.Point(371, 183);
            this.label_PENELOPE_DAC.Name = "label_PENELOPE_DAC";
            this.label_PENELOPE_DAC.Size = new System.Drawing.Size(31, 15);
            this.label_PENELOPE_DAC.TabIndex = 381;
            this.label_PENELOPE_DAC.Text = "DAC";
            // 
            // label_METIS_FPGA
            // 
            this.label_METIS_FPGA.AutoSize = true;
            this.label_METIS_FPGA.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_METIS_FPGA.Location = new System.Drawing.Point(536, 58);
            this.label_METIS_FPGA.Name = "label_METIS_FPGA";
            this.label_METIS_FPGA.Size = new System.Drawing.Size(36, 14);
            this.label_METIS_FPGA.TabIndex = 380;
            this.label_METIS_FPGA.Text = "FPGA";
            // 
            // label_METIS
            // 
            this.label_METIS.AutoSize = true;
            this.label_METIS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_METIS.Location = new System.Drawing.Point(533, 39);
            this.label_METIS.Name = "label_METIS";
            this.label_METIS.Size = new System.Drawing.Size(42, 15);
            this.label_METIS.TabIndex = 379;
            this.label_METIS.Text = "METIS";
            // 
            // label_ALEX_2_To_RX
            // 
            this.label_ALEX_2_To_RX.AutoSize = true;
            this.label_ALEX_2_To_RX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_2_To_RX.Location = new System.Drawing.Point(170, 240);
            this.label_ALEX_2_To_RX.Name = "label_ALEX_2_To_RX";
            this.label_ALEX_2_To_RX.Size = new System.Drawing.Size(39, 15);
            this.label_ALEX_2_To_RX.TabIndex = 378;
            this.label_ALEX_2_To_RX.Text = "To RX";
            // 
            // label_ALEX_2_LPF
            // 
            this.label_ALEX_2_LPF.AutoSize = true;
            this.label_ALEX_2_LPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_2_LPF.Location = new System.Drawing.Point(170, 208);
            this.label_ALEX_2_LPF.Name = "label_ALEX_2_LPF";
            this.label_ALEX_2_LPF.Size = new System.Drawing.Size(28, 15);
            this.label_ALEX_2_LPF.TabIndex = 377;
            this.label_ALEX_2_LPF.Text = "LPF";
            // 
            // label_ALEX_2_HPF
            // 
            this.label_ALEX_2_HPF.AutoSize = true;
            this.label_ALEX_2_HPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_2_HPF.Location = new System.Drawing.Point(177, 183);
            this.label_ALEX_2_HPF.Name = "label_ALEX_2_HPF";
            this.label_ALEX_2_HPF.Size = new System.Drawing.Size(29, 15);
            this.label_ALEX_2_HPF.TabIndex = 376;
            this.label_ALEX_2_HPF.Text = "HPF";
            // 
            // label_ALEX_2
            // 
            this.label_ALEX_2.AutoSize = true;
            this.label_ALEX_2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_2.Location = new System.Drawing.Point(170, 163);
            this.label_ALEX_2.Name = "label_ALEX_2";
            this.label_ALEX_2.Size = new System.Drawing.Size(47, 15);
            this.label_ALEX_2.TabIndex = 375;
            this.label_ALEX_2.Text = "ALEX 2";
            // 
            // label_PENELOPE_FPGA
            // 
            this.label_PENELOPE_FPGA.AutoSize = true;
            this.label_PENELOPE_FPGA.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE_FPGA.Location = new System.Drawing.Point(371, 163);
            this.label_PENELOPE_FPGA.Name = "label_PENELOPE_FPGA";
            this.label_PENELOPE_FPGA.Size = new System.Drawing.Size(36, 14);
            this.label_PENELOPE_FPGA.TabIndex = 374;
            this.label_PENELOPE_FPGA.Text = "FPGA";
            // 
            // label_PENELOPE
            // 
            this.label_PENELOPE.AutoSize = true;
            this.label_PENELOPE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PENELOPE.Location = new System.Drawing.Point(371, 148);
            this.label_PENELOPE.Name = "label_PENELOPE";
            this.label_PENELOPE.Size = new System.Drawing.Size(145, 15);
            this.label_PENELOPE.TabIndex = 373;
            this.label_PENELOPE.Text = "PENELOPE / PENNYLANE";
            // 
            // label_MERCURY_2_FPGA
            // 
            this.label_MERCURY_2_FPGA.AutoSize = true;
            this.label_MERCURY_2_FPGA.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2_FPGA.Location = new System.Drawing.Point(371, 100);
            this.label_MERCURY_2_FPGA.Name = "label_MERCURY_2_FPGA";
            this.label_MERCURY_2_FPGA.Size = new System.Drawing.Size(36, 14);
            this.label_MERCURY_2_FPGA.TabIndex = 372;
            this.label_MERCURY_2_FPGA.Text = "FPGA";
            // 
            // label_MERCURY_2
            // 
            this.label_MERCURY_2.AutoSize = true;
            this.label_MERCURY_2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_2.Location = new System.Drawing.Point(371, 83);
            this.label_MERCURY_2.Name = "label_MERCURY_2";
            this.label_MERCURY_2.Size = new System.Drawing.Size(73, 15);
            this.label_MERCURY_2.TabIndex = 371;
            this.label_MERCURY_2.Text = "MERCURY 2";
            // 
            // label_ALEX_To_RX
            // 
            this.label_ALEX_To_RX.AutoSize = true;
            this.label_ALEX_To_RX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_To_RX.Location = new System.Drawing.Point(258, 83);
            this.label_ALEX_To_RX.Name = "label_ALEX_To_RX";
            this.label_ALEX_To_RX.Size = new System.Drawing.Size(39, 15);
            this.label_ALEX_To_RX.TabIndex = 370;
            this.label_ALEX_To_RX.Text = "To RX";
            // 
            // label_MERCURY_FPGA
            // 
            this.label_MERCURY_FPGA.AutoSize = true;
            this.label_MERCURY_FPGA.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY_FPGA.Location = new System.Drawing.Point(371, 63);
            this.label_MERCURY_FPGA.Name = "label_MERCURY_FPGA";
            this.label_MERCURY_FPGA.Size = new System.Drawing.Size(36, 14);
            this.label_MERCURY_FPGA.TabIndex = 369;
            this.label_MERCURY_FPGA.Text = "FPGA";
            // 
            // label_MERCURY
            // 
            this.label_MERCURY.AutoSize = true;
            this.label_MERCURY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_MERCURY.Location = new System.Drawing.Point(371, 45);
            this.label_MERCURY.Name = "label_MERCURY";
            this.label_MERCURY.Size = new System.Drawing.Size(63, 15);
            this.label_MERCURY.TabIndex = 368;
            this.label_MERCURY.Text = "MERCURY";
            // 
            // label_ALEX_LPF
            // 
            this.label_ALEX_LPF.AutoSize = true;
            this.label_ALEX_LPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_LPF.Location = new System.Drawing.Point(178, 133);
            this.label_ALEX_LPF.Name = "label_ALEX_LPF";
            this.label_ALEX_LPF.Size = new System.Drawing.Size(28, 15);
            this.label_ALEX_LPF.TabIndex = 367;
            this.label_ALEX_LPF.Text = "LPF";
            // 
            // label_ALEX_HPF
            // 
            this.label_ALEX_HPF.AutoSize = true;
            this.label_ALEX_HPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX_HPF.Location = new System.Drawing.Point(178, 83);
            this.label_ALEX_HPF.Name = "label_ALEX_HPF";
            this.label_ALEX_HPF.Size = new System.Drawing.Size(29, 15);
            this.label_ALEX_HPF.TabIndex = 366;
            this.label_ALEX_HPF.Text = "HPF";
            // 
            // label_ALEX
            // 
            this.label_ALEX.AutoSize = true;
            this.label_ALEX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ALEX.Location = new System.Drawing.Point(178, 45);
            this.label_ALEX.Name = "label_ALEX";
            this.label_ALEX.Size = new System.Drawing.Size(37, 15);
            this.label_ALEX.TabIndex = 365;
            this.label_ALEX.Text = "ALEX";
            // 
            // label_DDC6
            // 
            this.label_DDC6.AutoSize = true;
            this.label_DDC6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC6.Location = new System.Drawing.Point(735, 348);
            this.label_DDC6.Name = "label_DDC6";
            this.label_DDC6.Size = new System.Drawing.Size(38, 15);
            this.label_DDC6.TabIndex = 364;
            this.label_DDC6.Text = "DDC6";
            // 
            // label_DDC5
            // 
            this.label_DDC5.AutoSize = true;
            this.label_DDC5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC5.Location = new System.Drawing.Point(735, 298);
            this.label_DDC5.Name = "label_DDC5";
            this.label_DDC5.Size = new System.Drawing.Size(38, 15);
            this.label_DDC5.TabIndex = 363;
            this.label_DDC5.Text = "DDC5";
            // 
            // label_DDC4
            // 
            this.label_DDC4.AutoSize = true;
            this.label_DDC4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC4.Location = new System.Drawing.Point(735, 243);
            this.label_DDC4.Name = "label_DDC4";
            this.label_DDC4.Size = new System.Drawing.Size(38, 15);
            this.label_DDC4.TabIndex = 362;
            this.label_DDC4.Text = "DDC4";
            // 
            // label_DDC3
            // 
            this.label_DDC3.AutoSize = true;
            this.label_DDC3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC3.Location = new System.Drawing.Point(735, 200);
            this.label_DDC3.Name = "label_DDC3";
            this.label_DDC3.Size = new System.Drawing.Size(38, 15);
            this.label_DDC3.TabIndex = 361;
            this.label_DDC3.Text = "DDC3";
            // 
            // label_DDC2
            // 
            this.label_DDC2.AutoSize = true;
            this.label_DDC2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC2.Location = new System.Drawing.Point(735, 148);
            this.label_DDC2.Name = "label_DDC2";
            this.label_DDC2.Size = new System.Drawing.Size(38, 15);
            this.label_DDC2.TabIndex = 360;
            this.label_DDC2.Text = "DDC2";
            // 
            // label_DDC1
            // 
            this.label_DDC1.AutoSize = true;
            this.label_DDC1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC1.Location = new System.Drawing.Point(735, 98);
            this.label_DDC1.Name = "label_DDC1";
            this.label_DDC1.Size = new System.Drawing.Size(38, 15);
            this.label_DDC1.TabIndex = 359;
            this.label_DDC1.Text = "DDC1";
            // 
            // label_DDC0
            // 
            this.label_DDC0.AutoSize = true;
            this.label_DDC0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DDC0.Location = new System.Drawing.Point(735, 45);
            this.label_DDC0.Name = "label_DDC0";
            this.label_DDC0.Size = new System.Drawing.Size(38, 15);
            this.label_DDC0.TabIndex = 358;
            this.label_DDC0.Text = "DDC0";
            // 
            // label_SWR
            // 
            this.label_SWR.AutoSize = true;
            this.label_SWR.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_SWR.Location = new System.Drawing.Point(131, 267);
            this.label_SWR.Name = "label_SWR";
            this.label_SWR.Size = new System.Drawing.Size(46, 15);
            this.label_SWR.TabIndex = 357;
            this.label_SWR.Text = "SWR X";
            // 
            // label_RX2_LR_audio
            // 
            this.label_RX2_LR_audio.AutoSize = true;
            this.label_RX2_LR_audio.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_RX2_LR_audio.Location = new System.Drawing.Point(880, 283);
            this.label_RX2_LR_audio.Name = "label_RX2_LR_audio";
            this.label_RX2_LR_audio.Size = new System.Drawing.Size(78, 14);
            this.label_RX2_LR_audio.TabIndex = 356;
            this.label_RX2_LR_audio.Text = "RX2 L/R audio";
            // 
            // label_RX1_LR_audio
            // 
            this.label_RX1_LR_audio.AutoSize = true;
            this.label_RX1_LR_audio.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_RX1_LR_audio.Location = new System.Drawing.Point(880, 240);
            this.label_RX1_LR_audio.Name = "label_RX1_LR_audio";
            this.label_RX1_LR_audio.Size = new System.Drawing.Size(78, 14);
            this.label_RX1_LR_audio.TabIndex = 355;
            this.label_RX1_LR_audio.Text = "RX1 L/R audio";
            // 
            // label_AUDIO_MIXER
            // 
            this.label_AUDIO_MIXER.AutoSize = true;
            this.label_AUDIO_MIXER.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AUDIO_MIXER.Location = new System.Drawing.Point(1035, 265);
            this.label_AUDIO_MIXER.Name = "label_AUDIO_MIXER";
            this.label_AUDIO_MIXER.Size = new System.Drawing.Size(82, 15);
            this.label_AUDIO_MIXER.TabIndex = 354;
            this.label_AUDIO_MIXER.Text = "AUDIO MIXER";
            this.label_AUDIO_MIXER.UseMnemonic = false;
            // 
            // label_AUDIO_AMP
            // 
            this.label_AUDIO_AMP.AutoSize = true;
            this.label_AUDIO_AMP.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AUDIO_AMP.Location = new System.Drawing.Point(207, 558);
            this.label_AUDIO_AMP.Name = "label_AUDIO_AMP";
            this.label_AUDIO_AMP.Size = new System.Drawing.Size(33, 15);
            this.label_AUDIO_AMP.TabIndex = 353;
            this.label_AUDIO_AMP.Text = "AMP";
            // 
            // label_LR_audio
            // 
            this.label_LR_audio.AutoSize = true;
            this.label_LR_audio.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_LR_audio.Location = new System.Drawing.Point(297, 543);
            this.label_LR_audio.Name = "label_LR_audio";
            this.label_LR_audio.Size = new System.Drawing.Size(60, 15);
            this.label_LR_audio.TabIndex = 352;
            this.label_LR_audio.Text = "L/R audio";
            // 
            // label_L_audio_only
            // 
            this.label_L_audio_only.AutoSize = true;
            this.label_L_audio_only.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_L_audio_only.Location = new System.Drawing.Point(110, 543);
            this.label_L_audio_only.Name = "label_L_audio_only";
            this.label_L_audio_only.Size = new System.Drawing.Size(74, 15);
            this.label_L_audio_only.TabIndex = 351;
            this.label_L_audio_only.Text = "L audio only";
            // 
            // label_C25
            // 
            this.label_C25.AutoSize = true;
            this.label_C25.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C25.Location = new System.Drawing.Point(85, 608);
            this.label_C25.Name = "label_C25";
            this.label_C25.Size = new System.Drawing.Size(29, 15);
            this.label_C25.TabIndex = 350;
            this.label_C25.Text = "C25";
            // 
            // label_CODEC2
            // 
            this.label_CODEC2.AutoSize = true;
            this.label_CODEC2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_CODEC2.Location = new System.Drawing.Point(461, 550);
            this.label_CODEC2.Name = "label_CODEC2";
            this.label_CODEC2.Size = new System.Drawing.Size(44, 14);
            this.label_CODEC2.TabIndex = 349;
            this.label_CODEC2.Text = "CODEC";
            // 
            // label_C26
            // 
            this.label_C26.AutoSize = true;
            this.label_C26.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C26.Location = new System.Drawing.Point(85, 633);
            this.label_C26.Name = "label_C26";
            this.label_C26.Size = new System.Drawing.Size(29, 15);
            this.label_C26.TabIndex = 348;
            this.label_C26.Text = "C26";
            // 
            // label_SMA
            // 
            this.label_SMA.AutoSize = true;
            this.label_SMA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_SMA.Location = new System.Drawing.Point(46, 333);
            this.label_SMA.Name = "label_SMA";
            this.label_SMA.Size = new System.Drawing.Size(39, 15);
            this.label_SMA.TabIndex = 347;
            this.label_SMA.Text = "(SMA)";
            // 
            // label_front_panel
            // 
            this.label_front_panel.AutoSize = true;
            this.label_front_panel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_front_panel.Location = new System.Drawing.Point(44, 591);
            this.label_front_panel.Name = "label_front_panel";
            this.label_front_panel.Size = new System.Drawing.Size(65, 15);
            this.label_front_panel.TabIndex = 346;
            this.label_front_panel.Text = "front panel";
            // 
            // label_rear_panel
            // 
            this.label_rear_panel.AutoSize = true;
            this.label_rear_panel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_rear_panel.Location = new System.Drawing.Point(46, 45);
            this.label_rear_panel.Name = "label_rear_panel";
            this.label_rear_panel.Size = new System.Drawing.Size(63, 15);
            this.label_rear_panel.TabIndex = 345;
            this.label_rear_panel.Text = "rear panel";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(598, 483);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 15);
            this.label4.TabIndex = 344;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(607, 483);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 15);
            this.label3.TabIndex = 343;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(596, 483);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 15);
            this.label2.TabIndex = 342;
            // 
            // label_CODEC
            // 
            this.label_CODEC.AutoSize = true;
            this.label_CODEC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_CODEC.Location = new System.Drawing.Point(460, 583);
            this.label_CODEC.Name = "label_CODEC";
            this.label_CODEC.Size = new System.Drawing.Size(44, 14);
            this.label_CODEC.TabIndex = 341;
            this.label_CODEC.Text = "CODEC";
            // 
            // label_C24
            // 
            this.label_C24.AutoSize = true;
            this.label_C24.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C24.Location = new System.Drawing.Point(166, 522);
            this.label_C24.Name = "label_C24";
            this.label_C24.Size = new System.Drawing.Size(29, 15);
            this.label_C24.TabIndex = 340;
            this.label_C24.Text = "C24";
            // 
            // label_LPF2
            // 
            this.label_LPF2.AutoSize = true;
            this.label_LPF2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_LPF2.Location = new System.Drawing.Point(335, 487);
            this.label_LPF2.Name = "label_LPF2";
            this.label_LPF2.Size = new System.Drawing.Size(35, 15);
            this.label_LPF2.TabIndex = 339;
            this.label_LPF2.Text = "LPF2";
            // 
            // label_HPF2
            // 
            this.label_HPF2.AutoSize = true;
            this.label_HPF2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HPF2.Location = new System.Drawing.Point(260, 487);
            this.label_HPF2.Name = "label_HPF2";
            this.label_HPF2.Size = new System.Drawing.Size(36, 15);
            this.label_HPF2.TabIndex = 338;
            this.label_HPF2.Text = "HPF2";
            // 
            // label_C20
            // 
            this.label_C20.AutoSize = true;
            this.label_C20.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C20.Location = new System.Drawing.Point(85, 532);
            this.label_C20.Name = "label_C20";
            this.label_C20.Size = new System.Drawing.Size(29, 15);
            this.label_C20.TabIndex = 337;
            this.label_C20.Text = "C20";
            // 
            // label_C19
            // 
            this.label_C19.AutoSize = true;
            this.label_C19.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C19.Location = new System.Drawing.Point(85, 507);
            this.label_C19.Name = "label_C19";
            this.label_C19.Size = new System.Drawing.Size(29, 15);
            this.label_C19.TabIndex = 336;
            this.label_C19.Text = "C19";
            // 
            // label_C18
            // 
            this.label_C18.AutoSize = true;
            this.label_C18.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C18.Location = new System.Drawing.Point(85, 482);
            this.label_C18.Name = "label_C18";
            this.label_C18.Size = new System.Drawing.Size(29, 15);
            this.label_C18.TabIndex = 335;
            this.label_C18.Text = "C18";
            // 
            // label_C17
            // 
            this.label_C17.AutoSize = true;
            this.label_C17.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C17.Location = new System.Drawing.Point(85, 457);
            this.label_C17.Name = "label_C17";
            this.label_C17.Size = new System.Drawing.Size(29, 15);
            this.label_C17.TabIndex = 334;
            this.label_C17.Text = "C17";
            // 
            // label_DUC0
            // 
            this.label_DUC0.AutoSize = true;
            this.label_DUC0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DUC0.Location = new System.Drawing.Point(460, 462);
            this.label_DUC0.Name = "label_DUC0";
            this.label_DUC0.Size = new System.Drawing.Size(31, 15);
            this.label_DUC0.TabIndex = 333;
            this.label_DUC0.Text = "DUC";
            // 
            // label_FILTER
            // 
            this.label_FILTER.AutoSize = true;
            this.label_FILTER.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_FILTER.Location = new System.Drawing.Point(348, 420);
            this.label_FILTER.Name = "label_FILTER";
            this.label_FILTER.Size = new System.Drawing.Size(42, 14);
            this.label_FILTER.TabIndex = 332;
            this.label_FILTER.Text = "FILTER";
            // 
            // label_AMP
            // 
            this.label_AMP.AutoSize = true;
            this.label_AMP.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AMP.Location = new System.Drawing.Point(348, 405);
            this.label_AMP.Name = "label_AMP";
            this.label_AMP.Size = new System.Drawing.Size(41, 14);
            this.label_AMP.TabIndex = 331;
            this.label_AMP.Text = "AMP +";
            // 
            // label_Rx4
            // 
            this.label_Rx4.AutoSize = true;
            this.label_Rx4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx4.Location = new System.Drawing.Point(735, 258);
            this.label_Rx4.Name = "label_Rx4";
            this.label_Rx4.Size = new System.Drawing.Size(37, 15);
            this.label_Rx4.TabIndex = 330;
            this.label_Rx4.Text = "(Rx4)";
            // 
            // label_DSP
            // 
            this.label_DSP.AutoSize = true;
            this.label_DSP.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DSP.Location = new System.Drawing.Point(934, 208);
            this.label_DSP.Name = "label_DSP";
            this.label_DSP.Size = new System.Drawing.Size(31, 15);
            this.label_DSP.TabIndex = 329;
            this.label_DSP.Text = "DSP";
            // 
            // label_PC
            // 
            this.label_PC.AutoSize = true;
            this.label_PC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PC.Location = new System.Drawing.Point(973, 58);
            this.label_PC.Name = "label_PC";
            this.label_PC.Size = new System.Drawing.Size(23, 15);
            this.label_PC.TabIndex = 328;
            this.label_PC.Text = "PC";
            // 
            // label_FPGA
            // 
            this.label_FPGA.AutoSize = true;
            this.label_FPGA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_FPGA.Location = new System.Drawing.Point(492, 58);
            this.label_FPGA.Name = "label_FPGA";
            this.label_FPGA.Size = new System.Drawing.Size(37, 15);
            this.label_FPGA.TabIndex = 327;
            this.label_FPGA.Text = "FPGA";
            // 
            // label_SDR_Hardware
            // 
            this.label_SDR_Hardware.AutoSize = true;
            this.label_SDR_Hardware.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_SDR_Hardware.Location = new System.Drawing.Point(260, 39);
            this.label_SDR_Hardware.Name = "label_SDR_Hardware";
            this.label_SDR_Hardware.Size = new System.Drawing.Size(31, 15);
            this.label_SDR_Hardware.TabIndex = 326;
            this.label_SDR_Hardware.Text = "SDR";
            // 
            // label_hardware_selected
            // 
            this.label_hardware_selected.AutoSize = true;
            this.label_hardware_selected.Cursor = System.Windows.Forms.Cursors.Default;
            this.label_hardware_selected.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_hardware_selected.Location = new System.Drawing.Point(13, 8);
            this.label_hardware_selected.Name = "label_hardware_selected";
            this.label_hardware_selected.Size = new System.Drawing.Size(227, 16);
            this.label_hardware_selected.TabIndex = 325;
            this.label_hardware_selected.Text = "Routing for HARDWARE SELECTED";
            // 
            // label_ADC2_atten
            // 
            this.label_ADC2_atten.AutoSize = true;
            this.label_ADC2_atten.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC2_atten.Location = new System.Drawing.Point(535, 300);
            this.label_ADC2_atten.Name = "label_ADC2_atten";
            this.label_ADC2_atten.Size = new System.Drawing.Size(46, 14);
            this.label_ADC2_atten.TabIndex = 324;
            this.label_ADC2_atten.Text = " ATN2 +";
            // 
            // label_ADC1_atten
            // 
            this.label_ADC1_atten.AutoSize = true;
            this.label_ADC1_atten.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC1_atten.Location = new System.Drawing.Point(534, 200);
            this.label_ADC1_atten.Name = "label_ADC1_atten";
            this.label_ADC1_atten.Size = new System.Drawing.Size(46, 14);
            this.label_ADC1_atten.TabIndex = 323;
            this.label_ADC1_atten.Text = " ATN1 +";
            // 
            // label_ADC0_atten
            // 
            this.label_ADC0_atten.AutoSize = true;
            this.label_ADC0_atten.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC0_atten.Location = new System.Drawing.Point(535, 100);
            this.label_ADC0_atten.Name = "label_ADC0_atten";
            this.label_ADC0_atten.Size = new System.Drawing.Size(46, 14);
            this.label_ADC0_atten.TabIndex = 322;
            this.label_ADC0_atten.Text = " ATN0 +";
            // 
            // label_C16
            // 
            this.label_C16.AutoSize = true;
            this.label_C16.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C16.Location = new System.Drawing.Point(85, 433);
            this.label_C16.Name = "label_C16";
            this.label_C16.Size = new System.Drawing.Size(29, 15);
            this.label_C16.TabIndex = 321;
            this.label_C16.Text = "C16";
            // 
            // label_C15
            // 
            this.label_C15.AutoSize = true;
            this.label_C15.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C15.Location = new System.Drawing.Point(85, 408);
            this.label_C15.Name = "label_C15";
            this.label_C15.Size = new System.Drawing.Size(29, 15);
            this.label_C15.TabIndex = 320;
            this.label_C15.Text = "C15";
            // 
            // label_C14
            // 
            this.label_C14.AutoSize = true;
            this.label_C14.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C14.Location = new System.Drawing.Point(85, 383);
            this.label_C14.Name = "label_C14";
            this.label_C14.Size = new System.Drawing.Size(29, 15);
            this.label_C14.TabIndex = 319;
            this.label_C14.Text = "C14";
            // 
            // label_C13
            // 
            this.label_C13.AutoSize = true;
            this.label_C13.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C13.Location = new System.Drawing.Point(85, 358);
            this.label_C13.Name = "label_C13";
            this.label_C13.Size = new System.Drawing.Size(29, 15);
            this.label_C13.TabIndex = 318;
            this.label_C13.Text = "C13";
            // 
            // label_C12
            // 
            this.label_C12.AutoSize = true;
            this.label_C12.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C12.Location = new System.Drawing.Point(85, 333);
            this.label_C12.Name = "label_C12";
            this.label_C12.Size = new System.Drawing.Size(29, 15);
            this.label_C12.TabIndex = 317;
            this.label_C12.Text = "C12";
            // 
            // label_C3
            // 
            this.label_C3.AutoSize = true;
            this.label_C3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C3.Location = new System.Drawing.Point(85, 108);
            this.label_C3.Name = "label_C3";
            this.label_C3.Size = new System.Drawing.Size(22, 15);
            this.label_C3.TabIndex = 316;
            this.label_C3.Text = "C3";
            // 
            // label_C2
            // 
            this.label_C2.AutoSize = true;
            this.label_C2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C2.Location = new System.Drawing.Point(85, 83);
            this.label_C2.Name = "label_C2";
            this.label_C2.Size = new System.Drawing.Size(22, 15);
            this.label_C2.TabIndex = 315;
            this.label_C2.Text = "C2";
            // 
            // label_C1
            // 
            this.label_C1.AutoSize = true;
            this.label_C1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C1.Location = new System.Drawing.Point(85, 58);
            this.label_C1.Name = "label_C1";
            this.label_C1.Size = new System.Drawing.Size(22, 15);
            this.label_C1.TabIndex = 314;
            this.label_C1.Text = "C1";
            // 
            // label_HPF
            // 
            this.label_HPF.AutoSize = true;
            this.label_HPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_HPF.Location = new System.Drawing.Point(260, 213);
            this.label_HPF.Name = "label_HPF";
            this.label_HPF.Size = new System.Drawing.Size(29, 15);
            this.label_HPF.TabIndex = 313;
            this.label_HPF.Text = "HPF";
            // 
            // label_C4
            // 
            this.label_C4.AutoSize = true;
            this.label_C4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C4.Location = new System.Drawing.Point(85, 133);
            this.label_C4.Name = "label_C4";
            this.label_C4.Size = new System.Drawing.Size(22, 15);
            this.label_C4.TabIndex = 312;
            this.label_C4.Text = "C4";
            // 
            // label_C11
            // 
            this.label_C11.AutoSize = true;
            this.label_C11.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C11.Location = new System.Drawing.Point(85, 308);
            this.label_C11.Name = "label_C11";
            this.label_C11.Size = new System.Drawing.Size(28, 15);
            this.label_C11.TabIndex = 311;
            this.label_C11.Text = "C11";
            // 
            // label_C10
            // 
            this.label_C10.AutoSize = true;
            this.label_C10.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C10.Location = new System.Drawing.Point(85, 283);
            this.label_C10.Name = "label_C10";
            this.label_C10.Size = new System.Drawing.Size(29, 15);
            this.label_C10.TabIndex = 310;
            this.label_C10.Text = "C10";
            // 
            // label_C9
            // 
            this.label_C9.AutoSize = true;
            this.label_C9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C9.Location = new System.Drawing.Point(85, 258);
            this.label_C9.Name = "label_C9";
            this.label_C9.Size = new System.Drawing.Size(22, 15);
            this.label_C9.TabIndex = 309;
            this.label_C9.Text = "C9";
            // 
            // label_C8
            // 
            this.label_C8.AutoSize = true;
            this.label_C8.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C8.Location = new System.Drawing.Point(85, 233);
            this.label_C8.Name = "label_C8";
            this.label_C8.Size = new System.Drawing.Size(22, 15);
            this.label_C8.TabIndex = 308;
            this.label_C8.Text = "C8";
            // 
            // label_PA
            // 
            this.label_PA.AutoSize = true;
            this.label_PA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_PA.Location = new System.Drawing.Point(335, 313);
            this.label_PA.Name = "label_PA";
            this.label_PA.Size = new System.Drawing.Size(22, 15);
            this.label_PA.TabIndex = 307;
            this.label_PA.Text = "PA";
            // 
            // label_DAC0
            // 
            this.label_DAC0.AutoSize = true;
            this.label_DAC0.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DAC0.Location = new System.Drawing.Point(460, 413);
            this.label_DAC0.Name = "label_DAC0";
            this.label_DAC0.Size = new System.Drawing.Size(32, 13);
            this.label_DAC0.TabIndex = 306;
            this.label_DAC0.Text = "DAC";
            // 
            // label_LPF
            // 
            this.label_LPF.AutoSize = true;
            this.label_LPF.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_LPF.Location = new System.Drawing.Point(335, 213);
            this.label_LPF.Name = "label_LPF";
            this.label_LPF.Size = new System.Drawing.Size(28, 15);
            this.label_LPF.TabIndex = 305;
            this.label_LPF.Text = "LPF";
            // 
            // label_RX2_DISPLAY
            // 
            this.label_RX2_DISPLAY.AutoSize = true;
            this.label_RX2_DISPLAY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_RX2_DISPLAY.Location = new System.Drawing.Point(1035, 213);
            this.label_RX2_DISPLAY.Name = "label_RX2_DISPLAY";
            this.label_RX2_DISPLAY.Size = new System.Drawing.Size(81, 15);
            this.label_RX2_DISPLAY.TabIndex = 304;
            this.label_RX2_DISPLAY.Text = "RX2 DISPLAY";
            this.label_RX2_DISPLAY.UseMnemonic = false;
            // 
            // label_RX1_DISPLAY
            // 
            this.label_RX1_DISPLAY.AutoSize = true;
            this.label_RX1_DISPLAY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_RX1_DISPLAY.Location = new System.Drawing.Point(1035, 113);
            this.label_RX1_DISPLAY.Name = "label_RX1_DISPLAY";
            this.label_RX1_DISPLAY.Size = new System.Drawing.Size(87, 13);
            this.label_RX1_DISPLAY.TabIndex = 303;
            this.label_RX1_DISPLAY.Text = "RX1 DISPLAY";
            this.label_RX1_DISPLAY.UseMnemonic = false;
            // 
            // label_Rx6
            // 
            this.label_Rx6.AutoSize = true;
            this.label_Rx6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx6.Location = new System.Drawing.Point(735, 363);
            this.label_Rx6.Name = "label_Rx6";
            this.label_Rx6.Size = new System.Drawing.Size(37, 15);
            this.label_Rx6.TabIndex = 302;
            this.label_Rx6.Text = "(Rx6)";
            // 
            // label_Rx5
            // 
            this.label_Rx5.AutoSize = true;
            this.label_Rx5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx5.Location = new System.Drawing.Point(735, 313);
            this.label_Rx5.Name = "label_Rx5";
            this.label_Rx5.Size = new System.Drawing.Size(37, 15);
            this.label_Rx5.TabIndex = 301;
            this.label_Rx5.Text = "(Rx5)";
            // 
            // label_Rx3
            // 
            this.label_Rx3.AutoSize = true;
            this.label_Rx3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx3.Location = new System.Drawing.Point(735, 213);
            this.label_Rx3.Name = "label_Rx3";
            this.label_Rx3.Size = new System.Drawing.Size(37, 15);
            this.label_Rx3.TabIndex = 300;
            this.label_Rx3.Text = "(Rx3)";
            // 
            // label_Rx2
            // 
            this.label_Rx2.AutoSize = true;
            this.label_Rx2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx2.Location = new System.Drawing.Point(735, 163);
            this.label_Rx2.Name = "label_Rx2";
            this.label_Rx2.Size = new System.Drawing.Size(37, 15);
            this.label_Rx2.TabIndex = 299;
            this.label_Rx2.Text = "(Rx2)";
            // 
            // label_Rx1
            // 
            this.label_Rx1.AutoSize = true;
            this.label_Rx1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx1.Location = new System.Drawing.Point(735, 113);
            this.label_Rx1.Name = "label_Rx1";
            this.label_Rx1.Size = new System.Drawing.Size(37, 15);
            this.label_Rx1.TabIndex = 298;
            this.label_Rx1.Text = "(Rx1)";
            // 
            // label_Rx0
            // 
            this.label_Rx0.AutoSize = true;
            this.label_Rx0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Rx0.Location = new System.Drawing.Point(735, 63);
            this.label_Rx0.Name = "label_Rx0";
            this.label_Rx0.Size = new System.Drawing.Size(37, 15);
            this.label_Rx0.TabIndex = 297;
            this.label_Rx0.Text = "(Rx0)";
            // 
            // label_ADC2
            // 
            this.label_ADC2.AutoSize = true;
            this.label_ADC2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC2.Location = new System.Drawing.Point(535, 313);
            this.label_ADC2.Name = "label_ADC2";
            this.label_ADC2.Size = new System.Drawing.Size(36, 14);
            this.label_ADC2.TabIndex = 296;
            this.label_ADC2.Text = "ADC2";
            // 
            // label_ADC1
            // 
            this.label_ADC1.AutoSize = true;
            this.label_ADC1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC1.Location = new System.Drawing.Point(535, 213);
            this.label_ADC1.Name = "label_ADC1";
            this.label_ADC1.Size = new System.Drawing.Size(36, 14);
            this.label_ADC1.TabIndex = 295;
            this.label_ADC1.Text = "ADC1";
            // 
            // label_ADC0
            // 
            this.label_ADC0.AutoSize = true;
            this.label_ADC0.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ADC0.Location = new System.Drawing.Point(539, 113);
            this.label_ADC0.Name = "label_ADC0";
            this.label_ADC0.Size = new System.Drawing.Size(36, 14);
            this.label_ADC0.TabIndex = 294;
            this.label_ADC0.Text = "ADC0";
            // 
            // label_C7
            // 
            this.label_C7.AutoSize = true;
            this.label_C7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C7.Location = new System.Drawing.Point(85, 208);
            this.label_C7.Name = "label_C7";
            this.label_C7.Size = new System.Drawing.Size(22, 15);
            this.label_C7.TabIndex = 293;
            this.label_C7.Text = "C7";
            // 
            // label_C6
            // 
            this.label_C6.AutoSize = true;
            this.label_C6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C6.Location = new System.Drawing.Point(85, 183);
            this.label_C6.Name = "label_C6";
            this.label_C6.Size = new System.Drawing.Size(22, 15);
            this.label_C6.TabIndex = 292;
            this.label_C6.Text = "C6";
            // 
            // label_C5
            // 
            this.label_C5.AutoSize = true;
            this.label_C5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_C5.Location = new System.Drawing.Point(85, 158);
            this.label_C5.Name = "label_C5";
            this.label_C5.Size = new System.Drawing.Size(22, 15);
            this.label_C5.TabIndex = 291;
            this.label_C5.Text = "C5";
            // 
            // Path_Illustrator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1166, 791);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.panel1);
            this.Name = "Path_Illustrator";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Path_Illustrator v1.2.4 (19 Dec 2015)";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.canvas.ResumeLayout(false);
            this.canvas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel canvas;
        private System.Windows.Forms.Label label_XVTR_VHF;
        private System.Windows.Forms.Label label_DUAL_MERCURY;
        private System.Windows.Forms.CheckBox cb_DUAL_MERCURY_ALEX;
        private System.Windows.Forms.Label label_UNCHECK;
        private System.Windows.Forms.Label label_NOTE;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.RadioButton rb_tx;
        private System.Windows.Forms.RadioButton rb_rx;
        private System.Windows.Forms.Label label_HERMES_J1;
        private System.Windows.Forms.Label label_HERMES_J3;
        private System.Windows.Forms.Label label_HERMES_XVTR_TX;
        private System.Windows.Forms.Label label_HERMES_TX_OUT;
        private System.Windows.Forms.Label label_HERMES_J5;
        private System.Windows.Forms.Label label_HERMES_RX_IN;
        private System.Windows.Forms.Label label_HERMES;
        private System.Windows.Forms.Label label_ext_amp2;
        private System.Windows.Forms.Label label_ext_amp1;
        private System.Windows.Forms.Label label_PENELOPE_MIC;
        private System.Windows.Forms.Label label_DSP_HPSDR;
        private System.Windows.Forms.Label label_PENELOPE_XVTR;
        private System.Windows.Forms.Label label_PENELOPE_IN;
        private System.Windows.Forms.Label label_PENELOPE_LINE;
        private System.Windows.Forms.Label label_PENELOPE_ANT;
        private System.Windows.Forms.Label label_MERCURY_2_ANT;
        private System.Windows.Forms.Label label_MERCURY_ANT;
        private System.Windows.Forms.Label label_MERCURY_2_OUT;
        private System.Windows.Forms.Label label_MERCURY_2_LINE;
        private System.Windows.Forms.Label label_MERCURY_OUT;
        private System.Windows.Forms.Label label_MERCURY_LINE;
        private System.Windows.Forms.Label label_MERCURY_2_P_OUT;
        private System.Windows.Forms.Label label_MERCURY_2_PHONES;
        private System.Windows.Forms.Label label_MERCURY_P_OUT;
        private System.Windows.Forms.Label label_MERCURY_PHONES;
        private System.Windows.Forms.Label label_MERCURY_2_CODEC;
        private System.Windows.Forms.Label label_MERCURY_2_Rx2;
        private System.Windows.Forms.Label label_MERCURY_2_DDC2;
        private System.Windows.Forms.Label label_MERCURY_2_Rx1;
        private System.Windows.Forms.Label label_MERCURY_2_DDC1;
        private System.Windows.Forms.Label label_MERCURY_2_Rx0;
        private System.Windows.Forms.Label label_MERCURY_2_DDC0;
        private System.Windows.Forms.Label label_MERCURY_2_ADC;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label_MERCURY_CODEC;
        private System.Windows.Forms.Label label_MERCURY_Rx2;
        private System.Windows.Forms.Label label_MERCURY_DDC2;
        private System.Windows.Forms.Label label_MERCURY_Rx1;
        private System.Windows.Forms.Label label_MERCURY_DDC1;
        private System.Windows.Forms.Label label_MERCURY_Rx0;
        private System.Windows.Forms.Label label_MERCURY_DDC0;
        private System.Windows.Forms.Label label_MERCURY_ADC;
        private System.Windows.Forms.Label label_PENELOPE_CODEC;
        private System.Windows.Forms.Label label_PENELOPE_FILTER;
        private System.Windows.Forms.Label label_PENELOPE_AMPF;
        private System.Windows.Forms.Label label_PENELOPE_PA;
        private System.Windows.Forms.Label label_PENELOPE_DUC;
        private System.Windows.Forms.Label label_PENELOPE_DAC;
        private System.Windows.Forms.Label label_METIS_FPGA;
        private System.Windows.Forms.Label label_METIS;
        private System.Windows.Forms.Label label_ALEX_2_To_RX;
        private System.Windows.Forms.Label label_ALEX_2_LPF;
        private System.Windows.Forms.Label label_ALEX_2_HPF;
        private System.Windows.Forms.Label label_ALEX_2;
        private System.Windows.Forms.Label label_PENELOPE_FPGA;
        private System.Windows.Forms.Label label_PENELOPE;
        private System.Windows.Forms.Label label_MERCURY_2_FPGA;
        private System.Windows.Forms.Label label_MERCURY_2;
        private System.Windows.Forms.Label label_ALEX_To_RX;
        private System.Windows.Forms.Label label_MERCURY_FPGA;
        private System.Windows.Forms.Label label_MERCURY;
        private System.Windows.Forms.Label label_ALEX_LPF;
        private System.Windows.Forms.Label label_ALEX_HPF;
        private System.Windows.Forms.Label label_ALEX;
        private System.Windows.Forms.Label label_DDC6;
        private System.Windows.Forms.Label label_DDC5;
        private System.Windows.Forms.Label label_DDC4;
        private System.Windows.Forms.Label label_DDC3;
        private System.Windows.Forms.Label label_DDC2;
        private System.Windows.Forms.Label label_DDC1;
        private System.Windows.Forms.Label label_DDC0;
        private System.Windows.Forms.Label label_SWR;
        private System.Windows.Forms.Label label_RX2_LR_audio;
        private System.Windows.Forms.Label label_RX1_LR_audio;
        private System.Windows.Forms.Label label_AUDIO_MIXER;
        private System.Windows.Forms.Label label_AUDIO_AMP;
        private System.Windows.Forms.Label label_LR_audio;
        private System.Windows.Forms.Label label_L_audio_only;
        private System.Windows.Forms.Label label_C25;
        private System.Windows.Forms.Label label_CODEC2;
        private System.Windows.Forms.Label label_C26;
        private System.Windows.Forms.Label label_SMA;
        private System.Windows.Forms.Label label_front_panel;
        private System.Windows.Forms.Label label_rear_panel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_CODEC;
        private System.Windows.Forms.Label label_C24;
        private System.Windows.Forms.Label label_LPF2;
        private System.Windows.Forms.Label label_HPF2;
        private System.Windows.Forms.Label label_C20;
        private System.Windows.Forms.Label label_C19;
        private System.Windows.Forms.Label label_C18;
        private System.Windows.Forms.Label label_C17;
        private System.Windows.Forms.Label label_DUC0;
        private System.Windows.Forms.Label label_FILTER;
        private System.Windows.Forms.Label label_AMP;
        private System.Windows.Forms.Label label_Rx4;
        private System.Windows.Forms.Label label_DSP;
        private System.Windows.Forms.Label label_PC;
        private System.Windows.Forms.Label label_FPGA;
        private System.Windows.Forms.Label label_SDR_Hardware;
        private System.Windows.Forms.Label label_hardware_selected;
        private System.Windows.Forms.Label label_ADC2_atten;
        private System.Windows.Forms.Label label_ADC1_atten;
        private System.Windows.Forms.Label label_ADC0_atten;
        private System.Windows.Forms.Label label_C16;
        private System.Windows.Forms.Label label_C15;
        private System.Windows.Forms.Label label_C14;
        private System.Windows.Forms.Label label_C13;
        private System.Windows.Forms.Label label_C12;
        private System.Windows.Forms.Label label_C3;
        private System.Windows.Forms.Label label_C2;
        private System.Windows.Forms.Label label_C1;
        private System.Windows.Forms.Label label_HPF;
        private System.Windows.Forms.Label label_C4;
        private System.Windows.Forms.Label label_C11;
        private System.Windows.Forms.Label label_C10;
        private System.Windows.Forms.Label label_C9;
        private System.Windows.Forms.Label label_C8;
        private System.Windows.Forms.Label label_PA;
        private System.Windows.Forms.Label label_DAC0;
        private System.Windows.Forms.Label label_LPF;
        private System.Windows.Forms.Label label_RX2_DISPLAY;
        private System.Windows.Forms.Label label_RX1_DISPLAY;
        private System.Windows.Forms.Label label_Rx6;
        private System.Windows.Forms.Label label_Rx5;
        private System.Windows.Forms.Label label_Rx3;
        private System.Windows.Forms.Label label_Rx2;
        private System.Windows.Forms.Label label_Rx1;
        private System.Windows.Forms.Label label_Rx0;
        private System.Windows.Forms.Label label_ADC2;
        private System.Windows.Forms.Label label_ADC1;
        private System.Windows.Forms.Label label_ADC0;
        private System.Windows.Forms.Label label_C7;
        private System.Windows.Forms.Label label_C6;
        private System.Windows.Forms.Label label_C5;
    }
}