/*  rxaControls.Designer.cs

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
    partial class rxaControls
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
            this.tcSetup = new System.Windows.Forms.TabControl();
            this.tpGeneral = new System.Windows.Forms.TabPage();
            this.tcGeneral = new System.Windows.Forms.TabControl();
            this.tpGeneralOptions = new System.Windows.Forms.TabPage();
            this.grpGenCustomTitleText = new System.Windows.Forms.GroupBoxTS();
            this.txtGenCustomTitle = new System.Windows.Forms.TextBoxTS();
            this.grpOptMisc = new System.Windows.Forms.GroupBoxTS();
            this.chkClickTuneDrag = new System.Windows.Forms.CheckBoxTS();
            this.chkShowCTHLine = new System.Windows.Forms.CheckBoxTS();
            this.chkClickTuneFilter = new System.Windows.Forms.CheckBoxTS();
            this.chkMouseTuneStep = new System.Windows.Forms.CheckBoxTS();
            this.chkZeroBeatRIT = new System.Windows.Forms.CheckBoxTS();
            this.chkSnapClickTune = new System.Windows.Forms.CheckBoxTS();
            this.chkOptAlwaysOnTop = new System.Windows.Forms.CheckBoxTS();
            this.tpFilters = new System.Windows.Forms.TabPage();
            this.grpOptFilterControls = new System.Windows.Forms.GroupBoxTS();
            this.udFilterDefaultLowCut = new System.Windows.Forms.NumericUpDownTS();
            this.lblDefaultLowCut = new System.Windows.Forms.LabelTS();
            this.udOptMaxFilterShift = new System.Windows.Forms.NumericUpDownTS();
            this.lblOptMaxFilterShift = new System.Windows.Forms.LabelTS();
            this.comboOptFilterWidthMode = new System.Windows.Forms.ComboBoxTS();
            this.lblOptWidthSliderMode = new System.Windows.Forms.LabelTS();
            this.udOptMaxFilterWidth = new System.Windows.Forms.NumericUpDownTS();
            this.lblOptMaxFilter = new System.Windows.Forms.LabelTS();
            this.chkOptFilterSaveChanges = new System.Windows.Forms.CheckBoxTS();
            this.tpADC = new System.Windows.Forms.TabPage();
            this.grpRX7ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX7ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX7ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX7ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX6ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX6ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX6ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX6ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX5ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX5ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX5ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX5ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX4ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX4ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX4ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX4ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX3ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX3ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX3ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX3ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX2ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX2ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX2ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX2ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.grpRX1ADC = new System.Windows.Forms.GroupBoxTS();
            this.radRX1ADC3 = new System.Windows.Forms.RadioButtonTS();
            this.radRX1ADC2 = new System.Windows.Forms.RadioButtonTS();
            this.radRX1ADC1 = new System.Windows.Forms.RadioButtonTS();
            this.tpAudio = new System.Windows.Forms.TabPage();
            this.tcAudio = new System.Windows.Forms.TabControl();
            this.tpAudioCard1 = new System.Windows.Forms.TabPage();
            this.grpAudioSampleRate1 = new System.Windows.Forms.GroupBoxTS();
            this.comboAudioSampleRate = new System.Windows.Forms.ComboBoxTS();
            this.tpDisplay = new System.Windows.Forms.TabPage();
            this.tcDisplay = new System.Windows.Forms.TabControl();
            this.tpDisplayGeneral = new System.Windows.Forms.TabPage();
            this.grpDisplayMultimeter = new System.Windows.Forms.GroupBoxTS();
            this.chkSMeter = new System.Windows.Forms.CheckBoxTS();
            this.grpDisplayDriverEngine = new System.Windows.Forms.GroupBoxTS();
            this.comboDisplayDriver = new System.Windows.Forms.ComboBoxTS();
            this.chkDisplayMeterShowDecimal = new System.Windows.Forms.CheckBoxTS();
            this.udMeterDigitalDelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblMultimeterDigitalDelay = new System.Windows.Forms.LabelTS();
            this.udDisplayMeterAvg = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMeterAvg = new System.Windows.Forms.LabelTS();
            this.udDisplayMultiTextHoldTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMeterTextHoldTime = new System.Windows.Forms.LabelTS();
            this.udDisplayMultiPeakHoldTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMultiPeakHoldTime = new System.Windows.Forms.LabelTS();
            this.udDisplayMeterDelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMeterDelay = new System.Windows.Forms.LabelTS();
            this.grpDisplayRefreshRates = new System.Windows.Forms.GroupBoxTS();
            this.chkDisplayPanFill = new System.Windows.Forms.CheckBoxTS();
            this.udDisplayPeakText = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayPeakText = new System.Windows.Forms.LabelTS();
            this.udDisplayFPS = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayFPS = new System.Windows.Forms.LabelTS();
            this.tpDisplayTop = new System.Windows.Forms.TabPage();
            this.grpDisplaySpectrumGrid = new System.Windows.Forms.GroupBoxTS();
            this.label15 = new System.Windows.Forms.Label();
            this.txtDisplayGridBandLevel = new System.Windows.Forms.TextBox();
            this.comboDisplayLabelAlign = new System.Windows.Forms.ComboBoxTS();
            this.lblDisplayAlign = new System.Windows.Forms.LabelTS();
            this.udDisplayGridStep = new System.Windows.Forms.NumericUpDownTS();
            this.udDisplayGridMin = new System.Windows.Forms.NumericUpDownTS();
            this.udDisplayGridMax = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayGridStep = new System.Windows.Forms.LabelTS();
            this.lblDisplayGridMin = new System.Windows.Forms.LabelTS();
            this.lblDisplayGridMax = new System.Windows.Forms.LabelTS();
            this.grpDisplayAverage = new System.Windows.Forms.GroupBoxTS();
            this.radDispLowNoiseFloor = new System.Windows.Forms.RadioButtonTS();
            this.radDispWindowLinear = new System.Windows.Forms.RadioButtonTS();
            this.radDispWeightedLinear = new System.Windows.Forms.RadioButtonTS();
            this.radDispWindowLog = new System.Windows.Forms.RadioButtonTS();
            this.radDispWeightedLog = new System.Windows.Forms.RadioButtonTS();
            this.udDisplayAVGTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayAVGTime = new System.Windows.Forms.LabelTS();
            this.clrbtnWaterfallMid = new Thetis.ColorButton();
            this.grpDisplayRX1Pan = new System.Windows.Forms.GroupBoxTS();
            this.comboDispWinType = new System.Windows.Forms.ComboBoxTS();
            this.labelTS147 = new System.Windows.Forms.LabelTS();
            this.labelTS146 = new System.Windows.Forms.LabelTS();
            this.labelTS145 = new System.Windows.Forms.LabelTS();
            this.lblDisplayBinWidth = new System.Windows.Forms.LabelTS();
            this.labelTS142 = new System.Windows.Forms.LabelTS();
            this.labelTS139 = new System.Windows.Forms.LabelTS();
            this.tbDisplayFFTSize = new System.Windows.Forms.TrackBarTS();
            this.clrbtnWaterfallHigh = new Thetis.ColorButton();
            this.grpDisplayWaterfall = new System.Windows.Forms.GroupBoxTS();
            this.chkRX1WaterfallAGC = new System.Windows.Forms.CheckBoxTS();
            this.lblWaterfallLevels = new System.Windows.Forms.Label();
            this.txtWaterFallBandLevel = new System.Windows.Forms.TextBox();
            this.comboColorPalette = new System.Windows.Forms.ComboBoxTS();
            this.label11 = new System.Windows.Forms.Label();
            this.udDisplayWaterfallUpdatePeriod = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallUpdatePeriod = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallAvgTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallAverageTime = new System.Windows.Forms.LabelTS();
            this.clrbtnWaterfallLow = new Thetis.ColorButton();
            this.lblDisplayWaterfallLowColor = new System.Windows.Forms.LabelTS();
            this.lblDisplayWaterfallLowLevel = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallLowLevel = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallHighLevel = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallHighLevel = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallMidColor = new System.Windows.Forms.LabelTS();
            this.lblDisplayWaterfallHighColor = new System.Windows.Forms.LabelTS();
            this.tpDisplayBottom = new System.Windows.Forms.TabPage();
            this.grpRX2DisplayWaterfall = new System.Windows.Forms.GroupBoxTS();
            this.chkRX2WaterfallAGC = new System.Windows.Forms.CheckBoxTS();
            this.lblRX2WaterfallLevels = new System.Windows.Forms.Label();
            this.txtRX2WaterFallBandLevel = new System.Windows.Forms.TextBox();
            this.comboRX2ColorPalette = new System.Windows.Forms.ComboBoxTS();
            this.label21 = new System.Windows.Forms.Label();
            this.udRX2DisplayWaterfallUpdatePeriod = new System.Windows.Forms.NumericUpDownTS();
            this.lblRX2DisplayWaterfallUpdatePeriod = new System.Windows.Forms.LabelTS();
            this.udRX2DisplayWaterfallAvgTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblRX2DisplayWaterfallAverageTime = new System.Windows.Forms.LabelTS();
            this.clrbtnRX2WaterfallLow = new Thetis.ColorButton();
            this.lblRX2DisplayWaterfallLowColor = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayWaterfallLowLevel = new System.Windows.Forms.LabelTS();
            this.udRX2DisplayWaterfallLowLevel = new System.Windows.Forms.NumericUpDownTS();
            this.lblRX2DisplayWaterfallHighLevel = new System.Windows.Forms.LabelTS();
            this.udRX2DisplayWaterfallHighLevel = new System.Windows.Forms.NumericUpDownTS();
            this.grpRX2DisplaySpectrumGrid = new System.Windows.Forms.GroupBoxTS();
            this.label16 = new System.Windows.Forms.Label();
            this.txtRX2DisplayGridBandLevel = new System.Windows.Forms.TextBox();
            this.comboBoxTS1 = new System.Windows.Forms.ComboBoxTS();
            this.labelTS133 = new System.Windows.Forms.LabelTS();
            this.udRX2DisplayGridStep = new System.Windows.Forms.NumericUpDownTS();
            this.udRX2DisplayGridMin = new System.Windows.Forms.NumericUpDownTS();
            this.udRX2DisplayGridMax = new System.Windows.Forms.NumericUpDownTS();
            this.lblRX2DisplayGridStep = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayGridMin = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayGridMax = new System.Windows.Forms.LabelTS();
            this.clrbtnRX2WaterfallMid = new Thetis.ColorButton();
            this.grpRX2DisplayPolyPhase = new System.Windows.Forms.GroupBoxTS();
            this.chkRX2SpectrumPolyphase = new System.Windows.Forms.CheckBoxTS();
            this.clrbtnRX2WaterfallHigh = new Thetis.ColorButton();
            this.grpRX2DisplayAverage = new System.Windows.Forms.GroupBoxTS();
            this.radRX2DispLowNoiseFloor = new System.Windows.Forms.RadioButtonTS();
            this.radRX2DispWindowLinear = new System.Windows.Forms.RadioButtonTS();
            this.radRX2DispWeightedLinear = new System.Windows.Forms.RadioButtonTS();
            this.radRX2DispWindowLog = new System.Windows.Forms.RadioButtonTS();
            this.radRX2DispWeightedLog = new System.Windows.Forms.RadioButtonTS();
            this.udRX2DisplayAVGTime = new System.Windows.Forms.NumericUpDownTS();
            this.labelTS143 = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayWaterfallMidColor = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayWaterfallHighColor = new System.Windows.Forms.LabelTS();
            this.grpDisplayRX2Pan = new System.Windows.Forms.GroupBoxTS();
            this.comboRX2DispWinType = new System.Windows.Forms.ComboBoxTS();
            this.labelTS150 = new System.Windows.Forms.LabelTS();
            this.labelTS149 = new System.Windows.Forms.LabelTS();
            this.labelTS148 = new System.Windows.Forms.LabelTS();
            this.lblRX2DisplayBinWidth = new System.Windows.Forms.LabelTS();
            this.labelTS140 = new System.Windows.Forms.LabelTS();
            this.labelTS141 = new System.Windows.Forms.LabelTS();
            this.tbRX2DisplayFFTSize = new System.Windows.Forms.TrackBarTS();
            this.tpDisplayTransmit = new System.Windows.Forms.TabPage();
            this.grpTXSpectrumGrid = new System.Windows.Forms.GroupBoxTS();
            this.chkTXGridControl = new System.Windows.Forms.CheckBoxTS();
            this.chkTXPanFill = new System.Windows.Forms.CheckBoxTS();
            this.comboTXLabelAlign = new System.Windows.Forms.ComboBoxTS();
            this.lblTXAlign = new System.Windows.Forms.LabelTS();
            this.udTXGridStep = new System.Windows.Forms.NumericUpDownTS();
            this.udTXGridMin = new System.Windows.Forms.NumericUpDownTS();
            this.udTXGridMax = new System.Windows.Forms.NumericUpDownTS();
            this.lblTXGridStep = new System.Windows.Forms.LabelTS();
            this.lblTXGridMin = new System.Windows.Forms.LabelTS();
            this.lblTXGridMax = new System.Windows.Forms.LabelTS();
            this.tpDSP = new System.Windows.Forms.TabPage();
            this.tcDSP = new System.Windows.Forms.TabControl();
            this.tpDSPOptions = new System.Windows.Forms.TabPage();
            this.grpDSPBufferSize = new System.Windows.Forms.GroupBoxTS();
            this.grpDSPBufDig = new System.Windows.Forms.GroupBoxTS();
            this.comboDSPDigTXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPDigBufferRX = new System.Windows.Forms.LabelTS();
            this.comboDSPDigRXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPDigBufferTX = new System.Windows.Forms.LabelTS();
            this.grpDSPBufCW = new System.Windows.Forms.GroupBoxTS();
            this.comboDSPCWTXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPCWBufferRX = new System.Windows.Forms.LabelTS();
            this.comboDSPCWRXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPCWBufferTX = new System.Windows.Forms.LabelTS();
            this.grpDSPBufPhone = new System.Windows.Forms.GroupBoxTS();
            this.comboDSPPhoneTXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPPhoneBufferRX = new System.Windows.Forms.LabelTS();
            this.comboDSPPhoneRXBuf = new System.Windows.Forms.ComboBoxTS();
            this.lblDSPPhoneBufferTX = new System.Windows.Forms.LabelTS();
            this.grpDSPNB = new System.Windows.Forms.GroupBoxTS();
            this.labelTS326 = new System.Windows.Forms.LabelTS();
            this.comboDSPNOBmode = new System.Windows.Forms.ComboBoxTS();
            this.labelTS154 = new System.Windows.Forms.LabelTS();
            this.udDSPNBLag = new System.Windows.Forms.NumericUpDownTS();
            this.labelTS153 = new System.Windows.Forms.LabelTS();
            this.udDSPNBLead = new System.Windows.Forms.NumericUpDownTS();
            this.labelTS152 = new System.Windows.Forms.LabelTS();
            this.udDSPNBTransition = new System.Windows.Forms.NumericUpDownTS();
            this.labelTS151 = new System.Windows.Forms.LabelTS();
            this.udDSPNB = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPNBThreshold = new System.Windows.Forms.LabelTS();
            this.grpDSPWintype = new System.Windows.Forms.GroupBoxTS();
            this.labelTS144 = new System.Windows.Forms.LabelTS();
            this.labelTS302 = new System.Windows.Forms.LabelTS();
            this.comboDSPTxWindow = new System.Windows.Forms.ComboBoxTS();
            this.comboDSPRxWindow = new System.Windows.Forms.ComboBoxTS();
            this.tpDSPKeyer = new System.Windows.Forms.TabPage();
            this.chkCWDisableUI = new System.Windows.Forms.CheckBoxTS();
            this.grpKeyerConnections = new System.Windows.Forms.GroupBoxTS();
            this.comboKeyerConnKeyLine = new System.Windows.Forms.ComboBoxTS();
            this.comboKeyerConnSecondary = new System.Windows.Forms.ComboBoxTS();
            this.lblKeyerConnSecondary = new System.Windows.Forms.LabelTS();
            this.lblKeyerConnKeyLine = new System.Windows.Forms.LabelTS();
            this.comboKeyerConnPTTLine = new System.Windows.Forms.ComboBoxTS();
            this.lblKeyerConnPrimary = new System.Windows.Forms.LabelTS();
            this.lblKeyerConnPTTLine = new System.Windows.Forms.LabelTS();
            this.comboKeyerConnPrimary = new System.Windows.Forms.ComboBoxTS();
            this.grpDSPCWPitch = new System.Windows.Forms.GroupBoxTS();
            this.lblDSPCWPitchFreq = new System.Windows.Forms.LabelTS();
            this.udDSPCWPitch = new System.Windows.Forms.NumericUpDownTS();
            this.grpDSPKeyerOptions = new System.Windows.Forms.GroupBoxTS();
            this.udCWKeyerWeight = new System.Windows.Forms.NumericUpDownTS();
            this.chkDSPKeyerSidetone = new System.Windows.Forms.CheckBoxTS();
            this.chkStrictCharSpacing = new System.Windows.Forms.CheckBoxTS();
            this.chkCWKeyerMode = new System.Windows.Forms.CheckBoxTS();
            this.chkCWKeyerRevPdl = new System.Windows.Forms.CheckBoxTS();
            this.lblCWWeight = new System.Windows.Forms.LabelTS();
            this.chkCWKeyerIambic = new System.Windows.Forms.CheckBoxTS();
            this.chkCWAutoSwitchMode = new System.Windows.Forms.CheckBoxTS();
            this.grpDSPKeyerSemiBreakIn = new System.Windows.Forms.GroupBoxTS();
            this.chkCWBreakInEnabled = new System.Windows.Forms.CheckBoxTS();
            this.lblCWBreakInDelay = new System.Windows.Forms.LabelTS();
            this.udCWBreakInDelay = new System.Windows.Forms.NumericUpDownTS();
            this.tpDSPAGCALC = new System.Windows.Forms.TabPage();
            this.grpDSPLeveler = new System.Windows.Forms.GroupBoxTS();
            this.chkDSPLevelerEnabled = new System.Windows.Forms.CheckBoxTS();
            this.lblDSPLevelerHangThreshold = new System.Windows.Forms.LabelTS();
            this.udDSPLevelerHangTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPLevelerHangTime = new System.Windows.Forms.LabelTS();
            this.udDSPLevelerThreshold = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPLevelerSlope = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPLevelerDecay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPLevelerSlope = new System.Windows.Forms.LabelTS();
            this.udDSPLevelerAttack = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPLevelerDecay = new System.Windows.Forms.LabelTS();
            this.lblDSPLevelerAttack = new System.Windows.Forms.LabelTS();
            this.lblDSPLevelerThreshold = new System.Windows.Forms.LabelTS();
            this.tbDSPLevelerHangThreshold = new System.Windows.Forms.TrackBarTS();
            this.grpDSPALC = new System.Windows.Forms.GroupBoxTS();
            this.lblDSPALCHangThreshold = new System.Windows.Forms.LabelTS();
            this.tbDSPALCHangThreshold = new System.Windows.Forms.TrackBarTS();
            this.udDSPALCHangTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPALCHangTime = new System.Windows.Forms.LabelTS();
            this.udDSPALCThreshold = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPALCSlope = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPALCDecay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPALCSlope = new System.Windows.Forms.LabelTS();
            this.udDSPALCAttack = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPALCDecay = new System.Windows.Forms.LabelTS();
            this.lblDSPALCAttack = new System.Windows.Forms.LabelTS();
            this.lblDSPALCThreshold = new System.Windows.Forms.LabelTS();
            this.grpDSPAGC = new System.Windows.Forms.GroupBoxTS();
            this.chkAGCHangSpectrumLine = new System.Windows.Forms.CheckBoxTS();
            this.chkAGCDisplayHangLine = new System.Windows.Forms.CheckBoxTS();
            this.chkSpectrumLine = new System.Windows.Forms.CheckBoxTS();
            this.chkShowAGC = new System.Windows.Forms.CheckBoxTS();
            this.label13 = new System.Windows.Forms.Label();
            this.lblRX1Vol = new System.Windows.Forms.Label();
            this.labelTS137 = new System.Windows.Forms.LabelTS();
            this.udDSPAGCRX2HangTime = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCRX2Decay = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCRX2Attack = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCRX2Slope = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCRX2MaxGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCRX2FixedGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.tbDSPAGCHangThreshold = new System.Windows.Forms.TrackBarTS();
            this.lblDSPAGCHangThreshold = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCHangTime = new System.Windows.Forms.LabelTS();
            this.udDSPAGCHangTime = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCMaxGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCSlope = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCDecay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCSlope = new System.Windows.Forms.LabelTS();
            this.udDSPAGCAttack = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCDecay = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCAttack = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCMaxGain = new System.Windows.Forms.LabelTS();
            this.udDSPAGCFixedGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCFixed = new System.Windows.Forms.LabelTS();
            this.tpDSPAMSAM = new System.Windows.Forms.TabPage();
            this.grpAMSQMaxTail = new System.Windows.Forms.GroupBoxTS();
            this.labelTS355 = new System.Windows.Forms.LabelTS();
            this.udRXAMSQMaxTail = new System.Windows.Forms.NumericUpDownTS();
            this.grpAMSAM = new System.Windows.Forms.GroupBoxTS();
            this.chkCBlock = new System.Windows.Forms.CheckBoxTS();
            this.chkLevelFades = new System.Windows.Forms.CheckBoxTS();
            this.grpAMSBSEL = new System.Windows.Forms.GroupBoxTS();
            this.radUSB = new System.Windows.Forms.RadioButtonTS();
            this.radLSB = new System.Windows.Forms.RadioButtonTS();
            this.radLSBUSB = new System.Windows.Forms.RadioButtonTS();
            this.tpDSPFM = new System.Windows.Forms.TabPage();
            this.grpFMRX = new System.Windows.Forms.GroupBoxTS();
            this.chkRemoveTone = new System.Windows.Forms.CheckBoxTS();
            this.tpDSPAudio = new System.Windows.Forms.TabPage();
            this.grpDSPAudRX1Dolly = new System.Windows.Forms.GroupBoxTS();
            this.labelDSPRX1DollyF1 = new System.Windows.Forms.LabelTS();
            this.labelDSPRX1DollyF0 = new System.Windows.Forms.LabelTS();
            this.udDSPRX1DollyF1 = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPRX1DollyF0 = new System.Windows.Forms.NumericUpDownTS();
            this.chkDSPRX1DollyEnable = new System.Windows.Forms.CheckBoxTS();
            this.grpDSPAudAPFControls = new System.Windows.Forms.GroupBoxTS();
            this.radDSPRX1APFControls = new System.Windows.Forms.RadioButtonTS();
            this.radDSPRX2APFControls = new System.Windows.Forms.RadioButtonTS();
            this.radDSPRX1subAPFControls = new System.Windows.Forms.RadioButtonTS();
            this.grpDSPAudRX1APF = new System.Windows.Forms.GroupBoxTS();
            this.tbDSPAudRX1APFGain = new System.Windows.Forms.TrackBarTS();
            this.labelRX1APFBWR = new System.Windows.Forms.LabelTS();
            this.labelRX1APFBWL = new System.Windows.Forms.LabelTS();
            this.labelRX1APFTuneR = new System.Windows.Forms.LabelTS();
            this.labelRX1APFtuneL = new System.Windows.Forms.LabelTS();
            this.labelRX1APFTuneC = new System.Windows.Forms.LabelTS();
            this.labelRX1APFBW = new System.Windows.Forms.LabelTS();
            this.labelRX1APFTune = new System.Windows.Forms.LabelTS();
            this.tbRX1APFBW = new System.Windows.Forms.TrackBarTS();
            this.tbRX1APFTune = new System.Windows.Forms.TrackBarTS();
            this.labelRX1APFGain = new System.Windows.Forms.LabelTS();
            this.chkDSPRX1APFEnable = new System.Windows.Forms.CheckBoxTS();
            this.tpDSPNR = new System.Windows.Forms.TabPage();
            this.grpDSPNR2 = new System.Windows.Forms.GroupBoxTS();
            this.grpDSPNR2NPEMethod = new System.Windows.Forms.GroupBoxTS();
            this.radDSPNR2MMSE = new System.Windows.Forms.RadioButtonTS();
            this.radDSPNR2OSMS = new System.Windows.Forms.RadioButtonTS();
            this.chkDSPNR2AE = new System.Windows.Forms.CheckBoxTS();
            this.grpDSPGainMethod = new System.Windows.Forms.GroupBoxTS();
            this.radDSPNR2Gamma = new System.Windows.Forms.RadioButtonTS();
            this.radDSPNR2Log = new System.Windows.Forms.RadioButtonTS();
            this.radDSPNR2Linear = new System.Windows.Forms.RadioButtonTS();
            this.grpDSPLMSNR = new System.Windows.Forms.GroupBoxTS();
            this.lblLMSNRLeak = new System.Windows.Forms.LabelTS();
            this.udLMSNRLeak = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRgain = new System.Windows.Forms.LabelTS();
            this.udLMSNRgain = new System.Windows.Forms.NumericUpDownTS();
            this.udLMSNRdelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRdelay = new System.Windows.Forms.LabelTS();
            this.udLMSNRtaps = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRtaps = new System.Windows.Forms.LabelTS();
            this.groupBoxTS4 = new System.Windows.Forms.GroupBoxTS();
            this.radANFPreAGC = new System.Windows.Forms.RadioButtonTS();
            this.radANFPostAGC = new System.Windows.Forms.RadioButtonTS();
            this.grpDSPLMSANF = new System.Windows.Forms.GroupBoxTS();
            this.lblLMSANFLeak = new System.Windows.Forms.LabelTS();
            this.udLMSANFLeak = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFgain = new System.Windows.Forms.LabelTS();
            this.udLMSANFgain = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFdelay = new System.Windows.Forms.LabelTS();
            this.udLMSANFdelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFTaps = new System.Windows.Forms.LabelTS();
            this.udLMSANFtaps = new System.Windows.Forms.NumericUpDownTS();
            this.tpAppearance = new System.Windows.Forms.TabPage();
            this.tcAppearance = new System.Windows.Forms.TabControl();
            this.tpAppearanceGeneral = new System.Windows.Forms.TabPage();
            this.chkEnableLEDFont = new System.Windows.Forms.CheckBoxTS();
            this.btnSkinExport = new System.Windows.Forms.ButtonTS();
            this.lblGenBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnGenBackground = new Thetis.ColorButton();
            this.grpAppearanceBand = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnBandBackground = new Thetis.ColorButton();
            this.lblBandBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnBandLight = new Thetis.ColorButton();
            this.clrbtnBandDark = new Thetis.ColorButton();
            this.lblBandLight = new System.Windows.Forms.LabelTS();
            this.lblBandDark = new System.Windows.Forms.LabelTS();
            this.clrbtnOutOfBand = new Thetis.ColorButton();
            this.lblOutOfBand = new System.Windows.Forms.LabelTS();
            this.grpAppearanceVFO = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnInfoButtonsColor = new Thetis.ColorButton();
            this.labelTS58 = new System.Windows.Forms.LabelTS();
            this.clrbtnVFOBackground = new Thetis.ColorButton();
            this.lblVFOBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnVFOSmallColor = new Thetis.ColorButton();
            this.lblVFOSmallColor = new System.Windows.Forms.LabelTS();
            this.chkVFOSmallLSD = new System.Windows.Forms.CheckBoxTS();
            this.clrbtnVFOLight = new Thetis.ColorButton();
            this.clrbtnVFODark = new Thetis.ColorButton();
            this.lblVFOPowerOn = new System.Windows.Forms.LabelTS();
            this.lblVFOPowerOff = new System.Windows.Forms.LabelTS();
            this.clrbtnBtnSel = new Thetis.ColorButton();
            this.lblAppearanceGenBtnSel = new System.Windows.Forms.LabelTS();
            this.tpAppearanceDisplay = new System.Windows.Forms.TabPage();
            this.lblMultiRXFilterAlpha = new System.Windows.Forms.LabelTS();
            this.grpAppGrid = new System.Windows.Forms.GroupBoxTS();
            this.tbHGridColorAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnHGridColor = new Thetis.ColorButton();
            this.lblHGrid = new System.Windows.Forms.LabelTS();
            this.tbGridFineAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbGridCourseAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbBackgroundAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnGridFine = new Thetis.ColorButton();
            this.lblGridFine = new System.Windows.Forms.LabelTS();
            this.lblDisplayGridColor = new System.Windows.Forms.LabelTS();
            this.clrbtnBackground = new Thetis.ColorButton();
            this.udDisplayLineWidth = new System.Windows.Forms.NumericUpDownTS();
            this.clrbtnGrid = new Thetis.ColorButton();
            this.lblDisplayLineWidth = new System.Windows.Forms.LabelTS();
            this.lblDisplayBackgroundColor = new System.Windows.Forms.LabelTS();
            this.clrbtnDataLine = new Thetis.ColorButton();
            this.clrbtnZeroLine = new Thetis.ColorButton();
            this.lblDisplayDataLineColor = new System.Windows.Forms.LabelTS();
            this.lblDisplayZeroLineColor = new System.Windows.Forms.LabelTS();
            this.clrbtnText = new Thetis.ColorButton();
            this.lblDisplayTextColor = new System.Windows.Forms.LabelTS();
            this.grpAppPanadapter = new System.Windows.Forms.GroupBoxTS();
            this.chkGridControl = new System.Windows.Forms.CheckBoxTS();
            this.tbMultiRXFilterAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnSubRXZero = new Thetis.ColorButton();
            this.chkShowFreqOffset = new System.Windows.Forms.CheckBoxTS();
            this.tbRX1FilterAlpha = new System.Windows.Forms.TrackBarTS();
            this.lblSubRXZeroLine = new System.Windows.Forms.LabelTS();
            this.clrbtnSubRXFilter = new Thetis.ColorButton();
            this.lblSubRXFilterColor = new System.Windows.Forms.LabelTS();
            this.clrbtnBandEdge = new Thetis.ColorButton();
            this.lblBandEdge = new System.Windows.Forms.LabelTS();
            this.clrbtnTXFilter = new Thetis.ColorButton();
            this.lblTXFilterColor = new System.Windows.Forms.LabelTS();
            this.lblDisplayFilterColor = new System.Windows.Forms.LabelTS();
            this.clrbtnFilter = new Thetis.ColorButton();
            this.lblRX1FilterAlpha = new System.Windows.Forms.LabelTS();
            this.grpDisplayPeakCursor = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnPeakBackground = new Thetis.ColorButton();
            this.lblPeakBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnPeakText = new Thetis.ColorButton();
            this.lblPeakText = new System.Windows.Forms.LabelTS();
            this.lblGridFineAlpha = new System.Windows.Forms.LabelTS();
            this.lblBackgroundAlpha = new System.Windows.Forms.LabelTS();
            this.lblGridCourseAlpha = new System.Windows.Forms.LabelTS();
            this.tpAppearanceMeter = new System.Windows.Forms.TabPage();
            this.labelTS2 = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterDigBackground = new Thetis.ColorButton();
            this.lblMeterDigitalText = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterDigText = new Thetis.ColorButton();
            this.grpMeterEdge = new System.Windows.Forms.GroupBoxTS();
            this.tbMeterEdgeBackgroundAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnEdgeIndicator = new Thetis.ColorButton();
            this.labelTS1 = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeBackground = new Thetis.ColorButton();
            this.lblMeterEdgeBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeHigh = new Thetis.ColorButton();
            this.lblMeterEdgeHigh = new System.Windows.Forms.LabelTS();
            this.lblMeterEdgeLow = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeLow = new Thetis.ColorButton();
            this.grpAppearanceMeter = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnMeterBackground = new Thetis.ColorButton();
            this.lblMeterBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterRight = new Thetis.ColorButton();
            this.lblAppearanceMeterRight = new System.Windows.Forms.LabelTS();
            this.lblAppearanceMeterLeft = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterLeft = new Thetis.ColorButton();
            this.lblMeterType = new System.Windows.Forms.LabelTS();
            this.comboMeterType = new System.Windows.Forms.ComboBoxTS();
            this.tcSetup.SuspendLayout();
            this.tpGeneral.SuspendLayout();
            this.tcGeneral.SuspendLayout();
            this.tpGeneralOptions.SuspendLayout();
            this.grpGenCustomTitleText.SuspendLayout();
            this.grpOptMisc.SuspendLayout();
            this.tpFilters.SuspendLayout();
            this.grpOptFilterControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udFilterDefaultLowCut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptMaxFilterShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptMaxFilterWidth)).BeginInit();
            this.tpADC.SuspendLayout();
            this.grpRX7ADC.SuspendLayout();
            this.grpRX6ADC.SuspendLayout();
            this.grpRX5ADC.SuspendLayout();
            this.grpRX4ADC.SuspendLayout();
            this.grpRX3ADC.SuspendLayout();
            this.grpRX2ADC.SuspendLayout();
            this.grpRX1ADC.SuspendLayout();
            this.tpAudio.SuspendLayout();
            this.tcAudio.SuspendLayout();
            this.tpAudioCard1.SuspendLayout();
            this.grpAudioSampleRate1.SuspendLayout();
            this.tpDisplay.SuspendLayout();
            this.tcDisplay.SuspendLayout();
            this.tpDisplayGeneral.SuspendLayout();
            this.grpDisplayMultimeter.SuspendLayout();
            this.grpDisplayDriverEngine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udMeterDigitalDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterAvg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiTextHoldTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiPeakHoldTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterDelay)).BeginInit();
            this.grpDisplayRefreshRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayPeakText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayFPS)).BeginInit();
            this.tpDisplayTop.SuspendLayout();
            this.grpDisplaySpectrumGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMax)).BeginInit();
            this.grpDisplayAverage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayAVGTime)).BeginInit();
            this.grpDisplayRX1Pan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDisplayFFTSize)).BeginInit();
            this.grpDisplayWaterfall.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallUpdatePeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallAvgTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallLowLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallHighLevel)).BeginInit();
            this.tpDisplayBottom.SuspendLayout();
            this.grpRX2DisplayWaterfall.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallUpdatePeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallAvgTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallLowLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallHighLevel)).BeginInit();
            this.grpRX2DisplaySpectrumGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridMax)).BeginInit();
            this.grpRX2DisplayPolyPhase.SuspendLayout();
            this.grpRX2DisplayAverage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayAVGTime)).BeginInit();
            this.grpDisplayRX2Pan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX2DisplayFFTSize)).BeginInit();
            this.tpDisplayTransmit.SuspendLayout();
            this.grpTXSpectrumGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridMax)).BeginInit();
            this.tpDSP.SuspendLayout();
            this.tcDSP.SuspendLayout();
            this.tpDSPOptions.SuspendLayout();
            this.grpDSPBufferSize.SuspendLayout();
            this.grpDSPBufDig.SuspendLayout();
            this.grpDSPBufCW.SuspendLayout();
            this.grpDSPBufPhone.SuspendLayout();
            this.grpDSPNB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBLag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBLead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBTransition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB)).BeginInit();
            this.grpDSPWintype.SuspendLayout();
            this.tpDSPKeyer.SuspendLayout();
            this.grpKeyerConnections.SuspendLayout();
            this.grpDSPCWPitch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPCWPitch)).BeginInit();
            this.grpDSPKeyerOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udCWKeyerWeight)).BeginInit();
            this.grpDSPKeyerSemiBreakIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udCWBreakInDelay)).BeginInit();
            this.tpDSPAGCALC.SuspendLayout();
            this.grpDSPLeveler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerHangTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerDecay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerAttack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPLevelerHangThreshold)).BeginInit();
            this.grpDSPALC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPALCHangThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCHangTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCDecay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCAttack)).BeginInit();
            this.grpDSPAGC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2HangTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Decay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Attack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Slope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2MaxGaindB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2FixedGaindB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAGCHangThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCHangTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCMaxGaindB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCDecay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCAttack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCFixedGaindB)).BeginInit();
            this.tpDSPAMSAM.SuspendLayout();
            this.grpAMSQMaxTail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRXAMSQMaxTail)).BeginInit();
            this.grpAMSAM.SuspendLayout();
            this.grpAMSBSEL.SuspendLayout();
            this.tpDSPFM.SuspendLayout();
            this.grpFMRX.SuspendLayout();
            this.tpDSPAudio.SuspendLayout();
            this.grpDSPAudRX1Dolly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPRX1DollyF1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPRX1DollyF0)).BeginInit();
            this.grpDSPAudAPFControls.SuspendLayout();
            this.grpDSPAudRX1APF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAudRX1APFGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1APFBW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1APFTune)).BeginInit();
            this.tpDSPNR.SuspendLayout();
            this.grpDSPNR2.SuspendLayout();
            this.grpDSPNR2NPEMethod.SuspendLayout();
            this.grpDSPGainMethod.SuspendLayout();
            this.grpDSPLMSNR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRLeak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRdelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRtaps)).BeginInit();
            this.groupBoxTS4.SuspendLayout();
            this.grpDSPLMSANF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFLeak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFdelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFtaps)).BeginInit();
            this.tpAppearance.SuspendLayout();
            this.tcAppearance.SuspendLayout();
            this.tpAppearanceGeneral.SuspendLayout();
            this.grpAppearanceBand.SuspendLayout();
            this.grpAppearanceVFO.SuspendLayout();
            this.tpAppearanceDisplay.SuspendLayout();
            this.grpAppGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbHGridColorAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridFineAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridCourseAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBackgroundAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayLineWidth)).BeginInit();
            this.grpAppPanadapter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbMultiRXFilterAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1FilterAlpha)).BeginInit();
            this.grpDisplayPeakCursor.SuspendLayout();
            this.tpAppearanceMeter.SuspendLayout();
            this.grpMeterEdge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbMeterEdgeBackgroundAlpha)).BeginInit();
            this.grpAppearanceMeter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcSetup
            // 
            this.tcSetup.Controls.Add(this.tpGeneral);
            this.tcSetup.Controls.Add(this.tpAudio);
            this.tcSetup.Controls.Add(this.tpDisplay);
            this.tcSetup.Controls.Add(this.tpDSP);
            this.tcSetup.Controls.Add(this.tpAppearance);
            this.tcSetup.Location = new System.Drawing.Point(0, 1);
            this.tcSetup.Name = "tcSetup";
            this.tcSetup.SelectedIndex = 0;
            this.tcSetup.Size = new System.Drawing.Size(592, 390);
            this.tcSetup.TabIndex = 17;
            // 
            // tpGeneral
            // 
            this.tpGeneral.Controls.Add(this.tcGeneral);
            this.tpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpGeneral.Name = "tpGeneral";
            this.tpGeneral.Size = new System.Drawing.Size(584, 364);
            this.tpGeneral.TabIndex = 3;
            this.tpGeneral.Text = "General";
            // 
            // tcGeneral
            // 
            this.tcGeneral.Controls.Add(this.tpGeneralOptions);
            this.tcGeneral.Controls.Add(this.tpFilters);
            this.tcGeneral.Controls.Add(this.tpADC);
            this.tcGeneral.Location = new System.Drawing.Point(0, 0);
            this.tcGeneral.Name = "tcGeneral";
            this.tcGeneral.SelectedIndex = 0;
            this.tcGeneral.Size = new System.Drawing.Size(588, 344);
            this.tcGeneral.TabIndex = 26;
            // 
            // tpGeneralOptions
            // 
            this.tpGeneralOptions.BackColor = System.Drawing.SystemColors.Control;
            this.tpGeneralOptions.Controls.Add(this.grpGenCustomTitleText);
            this.tpGeneralOptions.Controls.Add(this.grpOptMisc);
            this.tpGeneralOptions.Location = new System.Drawing.Point(4, 22);
            this.tpGeneralOptions.Name = "tpGeneralOptions";
            this.tpGeneralOptions.Size = new System.Drawing.Size(580, 318);
            this.tpGeneralOptions.TabIndex = 1;
            this.tpGeneralOptions.Text = "Options";
            // 
            // grpGenCustomTitleText
            // 
            this.grpGenCustomTitleText.Controls.Add(this.txtGenCustomTitle);
            this.grpGenCustomTitleText.Location = new System.Drawing.Point(416, 8);
            this.grpGenCustomTitleText.Name = "grpGenCustomTitleText";
            this.grpGenCustomTitleText.Size = new System.Drawing.Size(144, 56);
            this.grpGenCustomTitleText.TabIndex = 29;
            this.grpGenCustomTitleText.TabStop = false;
            this.grpGenCustomTitleText.Text = "Custom Title Text";
            // 
            // txtGenCustomTitle
            // 
            this.txtGenCustomTitle.Location = new System.Drawing.Point(16, 24);
            this.txtGenCustomTitle.MaxLength = 50;
            this.txtGenCustomTitle.Name = "txtGenCustomTitle";
            this.txtGenCustomTitle.Size = new System.Drawing.Size(112, 20);
            this.txtGenCustomTitle.TabIndex = 0;
            // 
            // grpOptMisc
            // 
            this.grpOptMisc.Controls.Add(this.chkClickTuneDrag);
            this.grpOptMisc.Controls.Add(this.chkShowCTHLine);
            this.grpOptMisc.Controls.Add(this.chkClickTuneFilter);
            this.grpOptMisc.Controls.Add(this.chkMouseTuneStep);
            this.grpOptMisc.Controls.Add(this.chkZeroBeatRIT);
            this.grpOptMisc.Controls.Add(this.chkSnapClickTune);
            this.grpOptMisc.Controls.Add(this.chkOptAlwaysOnTop);
            this.grpOptMisc.Location = new System.Drawing.Point(4, 8);
            this.grpOptMisc.Name = "grpOptMisc";
            this.grpOptMisc.Size = new System.Drawing.Size(144, 164);
            this.grpOptMisc.TabIndex = 28;
            this.grpOptMisc.TabStop = false;
            this.grpOptMisc.Text = "Miscellaneous";
            // 
            // chkClickTuneDrag
            // 
            this.chkClickTuneDrag.Image = null;
            this.chkClickTuneDrag.Location = new System.Drawing.Point(16, 136);
            this.chkClickTuneDrag.Name = "chkClickTuneDrag";
            this.chkClickTuneDrag.Size = new System.Drawing.Size(120, 16);
            this.chkClickTuneDrag.TabIndex = 8;
            this.chkClickTuneDrag.Text = "ClickTune Drag";
            // 
            // chkShowCTHLine
            // 
            this.chkShowCTHLine.Image = null;
            this.chkShowCTHLine.Location = new System.Drawing.Point(16, 116);
            this.chkShowCTHLine.Name = "chkShowCTHLine";
            this.chkShowCTHLine.Size = new System.Drawing.Size(120, 16);
            this.chkShowCTHLine.TabIndex = 7;
            this.chkShowCTHLine.Text = "Show CT H Line";
            // 
            // chkClickTuneFilter
            // 
            this.chkClickTuneFilter.Checked = true;
            this.chkClickTuneFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkClickTuneFilter.Image = null;
            this.chkClickTuneFilter.Location = new System.Drawing.Point(16, 97);
            this.chkClickTuneFilter.Name = "chkClickTuneFilter";
            this.chkClickTuneFilter.Size = new System.Drawing.Size(112, 16);
            this.chkClickTuneFilter.TabIndex = 6;
            this.chkClickTuneFilter.Text = "Show CT Filter";
            // 
            // chkMouseTuneStep
            // 
            this.chkMouseTuneStep.Image = null;
            this.chkMouseTuneStep.Location = new System.Drawing.Point(16, 80);
            this.chkMouseTuneStep.Name = "chkMouseTuneStep";
            this.chkMouseTuneStep.Size = new System.Drawing.Size(112, 16);
            this.chkMouseTuneStep.TabIndex = 4;
            this.chkMouseTuneStep.Text = "Mouse Tune Step";
            // 
            // chkZeroBeatRIT
            // 
            this.chkZeroBeatRIT.Image = null;
            this.chkZeroBeatRIT.Location = new System.Drawing.Point(16, 60);
            this.chkZeroBeatRIT.Name = "chkZeroBeatRIT";
            this.chkZeroBeatRIT.Size = new System.Drawing.Size(112, 16);
            this.chkZeroBeatRIT.TabIndex = 3;
            this.chkZeroBeatRIT.Text = "Zero Beat -  RIT";
            // 
            // chkSnapClickTune
            // 
            this.chkSnapClickTune.Checked = true;
            this.chkSnapClickTune.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSnapClickTune.Image = null;
            this.chkSnapClickTune.Location = new System.Drawing.Point(16, 40);
            this.chkSnapClickTune.Name = "chkSnapClickTune";
            this.chkSnapClickTune.Size = new System.Drawing.Size(112, 16);
            this.chkSnapClickTune.TabIndex = 2;
            this.chkSnapClickTune.Text = "Snap Click Tune";
            // 
            // chkOptAlwaysOnTop
            // 
            this.chkOptAlwaysOnTop.Image = null;
            this.chkOptAlwaysOnTop.Location = new System.Drawing.Point(16, 20);
            this.chkOptAlwaysOnTop.Name = "chkOptAlwaysOnTop";
            this.chkOptAlwaysOnTop.Size = new System.Drawing.Size(104, 16);
            this.chkOptAlwaysOnTop.TabIndex = 0;
            this.chkOptAlwaysOnTop.Text = "Always On Top";
            // 
            // tpFilters
            // 
            this.tpFilters.BackColor = System.Drawing.SystemColors.Control;
            this.tpFilters.Controls.Add(this.grpOptFilterControls);
            this.tpFilters.Location = new System.Drawing.Point(4, 22);
            this.tpFilters.Name = "tpFilters";
            this.tpFilters.Size = new System.Drawing.Size(580, 318);
            this.tpFilters.TabIndex = 3;
            this.tpFilters.Text = "Filters";
            // 
            // grpOptFilterControls
            // 
            this.grpOptFilterControls.Controls.Add(this.udFilterDefaultLowCut);
            this.grpOptFilterControls.Controls.Add(this.lblDefaultLowCut);
            this.grpOptFilterControls.Controls.Add(this.udOptMaxFilterShift);
            this.grpOptFilterControls.Controls.Add(this.lblOptMaxFilterShift);
            this.grpOptFilterControls.Controls.Add(this.comboOptFilterWidthMode);
            this.grpOptFilterControls.Controls.Add(this.lblOptWidthSliderMode);
            this.grpOptFilterControls.Controls.Add(this.udOptMaxFilterWidth);
            this.grpOptFilterControls.Controls.Add(this.lblOptMaxFilter);
            this.grpOptFilterControls.Controls.Add(this.chkOptFilterSaveChanges);
            this.grpOptFilterControls.Location = new System.Drawing.Point(8, 8);
            this.grpOptFilterControls.Name = "grpOptFilterControls";
            this.grpOptFilterControls.Size = new System.Drawing.Size(200, 152);
            this.grpOptFilterControls.TabIndex = 29;
            this.grpOptFilterControls.TabStop = false;
            this.grpOptFilterControls.Text = "RX1 Filter Controls";
            // 
            // udFilterDefaultLowCut
            // 
            this.udFilterDefaultLowCut.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFilterDefaultLowCut.Location = new System.Drawing.Point(128, 120);
            this.udFilterDefaultLowCut.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udFilterDefaultLowCut.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFilterDefaultLowCut.Name = "udFilterDefaultLowCut";
            this.udFilterDefaultLowCut.Size = new System.Drawing.Size(48, 20);
            this.udFilterDefaultLowCut.TabIndex = 17;
            this.udFilterDefaultLowCut.Value = new decimal(new int[] {
            150,
            0,
            0,
            0});
            // 
            // lblDefaultLowCut
            // 
            this.lblDefaultLowCut.Image = null;
            this.lblDefaultLowCut.Location = new System.Drawing.Point(16, 120);
            this.lblDefaultLowCut.Name = "lblDefaultLowCut";
            this.lblDefaultLowCut.Size = new System.Drawing.Size(120, 23);
            this.lblDefaultLowCut.TabIndex = 16;
            this.lblDefaultLowCut.Text = "Default Low Cut (Hz):";
            // 
            // udOptMaxFilterShift
            // 
            this.udOptMaxFilterShift.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udOptMaxFilterShift.Location = new System.Drawing.Point(128, 72);
            this.udOptMaxFilterShift.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udOptMaxFilterShift.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udOptMaxFilterShift.Name = "udOptMaxFilterShift";
            this.udOptMaxFilterShift.Size = new System.Drawing.Size(48, 20);
            this.udOptMaxFilterShift.TabIndex = 13;
            this.udOptMaxFilterShift.Value = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            // 
            // lblOptMaxFilterShift
            // 
            this.lblOptMaxFilterShift.Image = null;
            this.lblOptMaxFilterShift.Location = new System.Drawing.Point(16, 72);
            this.lblOptMaxFilterShift.Name = "lblOptMaxFilterShift";
            this.lblOptMaxFilterShift.Size = new System.Drawing.Size(120, 23);
            this.lblOptMaxFilterShift.TabIndex = 14;
            this.lblOptMaxFilterShift.Text = "Max Filter Shift (Hz):";
            // 
            // comboOptFilterWidthMode
            // 
            this.comboOptFilterWidthMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOptFilterWidthMode.DropDownWidth = 112;
            this.comboOptFilterWidthMode.Items.AddRange(new object[] {
            "Linear",
            "Log",
            "Log10"});
            this.comboOptFilterWidthMode.Location = new System.Drawing.Point(120, 48);
            this.comboOptFilterWidthMode.Name = "comboOptFilterWidthMode";
            this.comboOptFilterWidthMode.Size = new System.Drawing.Size(56, 21);
            this.comboOptFilterWidthMode.TabIndex = 12;
            // 
            // lblOptWidthSliderMode
            // 
            this.lblOptWidthSliderMode.Image = null;
            this.lblOptWidthSliderMode.Location = new System.Drawing.Point(16, 48);
            this.lblOptWidthSliderMode.Name = "lblOptWidthSliderMode";
            this.lblOptWidthSliderMode.Size = new System.Drawing.Size(104, 16);
            this.lblOptWidthSliderMode.TabIndex = 11;
            this.lblOptWidthSliderMode.Text = "Width Slider Mode:";
            // 
            // udOptMaxFilterWidth
            // 
            this.udOptMaxFilterWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udOptMaxFilterWidth.Location = new System.Drawing.Point(128, 24);
            this.udOptMaxFilterWidth.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udOptMaxFilterWidth.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udOptMaxFilterWidth.Name = "udOptMaxFilterWidth";
            this.udOptMaxFilterWidth.Size = new System.Drawing.Size(48, 20);
            this.udOptMaxFilterWidth.TabIndex = 0;
            this.udOptMaxFilterWidth.Value = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            // 
            // lblOptMaxFilter
            // 
            this.lblOptMaxFilter.Image = null;
            this.lblOptMaxFilter.Location = new System.Drawing.Point(16, 24);
            this.lblOptMaxFilter.Name = "lblOptMaxFilter";
            this.lblOptMaxFilter.Size = new System.Drawing.Size(120, 23);
            this.lblOptMaxFilter.TabIndex = 10;
            this.lblOptMaxFilter.Text = "Max Filter Width (Hz):";
            // 
            // chkOptFilterSaveChanges
            // 
            this.chkOptFilterSaveChanges.Checked = true;
            this.chkOptFilterSaveChanges.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOptFilterSaveChanges.Image = null;
            this.chkOptFilterSaveChanges.Location = new System.Drawing.Point(16, 96);
            this.chkOptFilterSaveChanges.Name = "chkOptFilterSaveChanges";
            this.chkOptFilterSaveChanges.Size = new System.Drawing.Size(176, 16);
            this.chkOptFilterSaveChanges.TabIndex = 15;
            this.chkOptFilterSaveChanges.Text = "Save Slider/Display Changes";
            // 
            // tpADC
            // 
            this.tpADC.BackColor = System.Drawing.SystemColors.Control;
            this.tpADC.Controls.Add(this.grpRX7ADC);
            this.tpADC.Controls.Add(this.grpRX6ADC);
            this.tpADC.Controls.Add(this.grpRX5ADC);
            this.tpADC.Controls.Add(this.grpRX4ADC);
            this.tpADC.Controls.Add(this.grpRX3ADC);
            this.tpADC.Controls.Add(this.grpRX2ADC);
            this.tpADC.Controls.Add(this.grpRX1ADC);
            this.tpADC.Location = new System.Drawing.Point(4, 22);
            this.tpADC.Name = "tpADC";
            this.tpADC.Padding = new System.Windows.Forms.Padding(3);
            this.tpADC.Size = new System.Drawing.Size(580, 318);
            this.tpADC.TabIndex = 11;
            this.tpADC.Text = "ADC";
            // 
            // grpDDC6ADC
            // 
            this.grpRX7ADC.Controls.Add(this.radRX7ADC3);
            this.grpRX7ADC.Controls.Add(this.radRX7ADC2);
            this.grpRX7ADC.Controls.Add(this.radRX7ADC1);
            this.grpRX7ADC.Location = new System.Drawing.Point(491, 26);
            this.grpRX7ADC.Name = "grpDDC6ADC";
            this.grpRX7ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX7ADC.TabIndex = 13;
            this.grpRX7ADC.TabStop = false;
            this.grpRX7ADC.Text = "    RX7";
            // 
            // radRX7ADC3
            // 
            this.radRX7ADC3.AutoSize = true;
            this.radRX7ADC3.Image = null;
            this.radRX7ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX7ADC3.Name = "radRX7ADC3";
            this.radRX7ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX7ADC3.TabIndex = 3;
            this.radRX7ADC3.Text = "ADC3";
            this.radRX7ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX7ADC2
            // 
            this.radRX7ADC2.AutoSize = true;
            this.radRX7ADC2.Image = null;
            this.radRX7ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX7ADC2.Name = "radRX7ADC2";
            this.radRX7ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX7ADC2.TabIndex = 2;
            this.radRX7ADC2.Text = "ADC2";
            this.radRX7ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX7ADC1
            // 
            this.radRX7ADC1.AutoSize = true;
            this.radRX7ADC1.Checked = true;
            this.radRX7ADC1.Image = null;
            this.radRX7ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX7ADC1.Name = "radRX7ADC1";
            this.radRX7ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX7ADC1.TabIndex = 1;
            this.radRX7ADC1.TabStop = true;
            this.radRX7ADC1.Text = "ADC1";
            this.radRX7ADC1.UseVisualStyleBackColor = true;
            // 
            // grpDDC5ADC
            // 
            this.grpRX6ADC.Controls.Add(this.radRX6ADC3);
            this.grpRX6ADC.Controls.Add(this.radRX6ADC2);
            this.grpRX6ADC.Controls.Add(this.radRX6ADC1);
            this.grpRX6ADC.Location = new System.Drawing.Point(412, 26);
            this.grpRX6ADC.Name = "grpDDC5ADC";
            this.grpRX6ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX6ADC.TabIndex = 12;
            this.grpRX6ADC.TabStop = false;
            this.grpRX6ADC.Text = "    RX6";
            // 
            // radRX6ADC3
            // 
            this.radRX6ADC3.AutoSize = true;
            this.radRX6ADC3.Image = null;
            this.radRX6ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX6ADC3.Name = "radRX6ADC3";
            this.radRX6ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX6ADC3.TabIndex = 3;
            this.radRX6ADC3.Text = "ADC3";
            this.radRX6ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX6ADC2
            // 
            this.radRX6ADC2.AutoSize = true;
            this.radRX6ADC2.Image = null;
            this.radRX6ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX6ADC2.Name = "radRX6ADC2";
            this.radRX6ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX6ADC2.TabIndex = 2;
            this.radRX6ADC2.Text = "ADC2";
            this.radRX6ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX6ADC1
            // 
            this.radRX6ADC1.AutoSize = true;
            this.radRX6ADC1.Checked = true;
            this.radRX6ADC1.Image = null;
            this.radRX6ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX6ADC1.Name = "radRX6ADC1";
            this.radRX6ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX6ADC1.TabIndex = 1;
            this.radRX6ADC1.TabStop = true;
            this.radRX6ADC1.Text = "ADC1";
            this.radRX6ADC1.UseVisualStyleBackColor = true;
            // 
            // grpDDC4ADC
            // 
            this.grpRX5ADC.Controls.Add(this.radRX5ADC3);
            this.grpRX5ADC.Controls.Add(this.radRX5ADC2);
            this.grpRX5ADC.Controls.Add(this.radRX5ADC1);
            this.grpRX5ADC.Location = new System.Drawing.Point(333, 26);
            this.grpRX5ADC.Name = "grpDDC4ADC";
            this.grpRX5ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX5ADC.TabIndex = 11;
            this.grpRX5ADC.TabStop = false;
            this.grpRX5ADC.Text = "    RX5";
            // 
            // radRX5ADC3
            // 
            this.radRX5ADC3.AutoSize = true;
            this.radRX5ADC3.Image = null;
            this.radRX5ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX5ADC3.Name = "radRX5ADC3";
            this.radRX5ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX5ADC3.TabIndex = 3;
            this.radRX5ADC3.Text = "ADC3";
            this.radRX5ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX5ADC2
            // 
            this.radRX5ADC2.AutoSize = true;
            this.radRX5ADC2.Image = null;
            this.radRX5ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX5ADC2.Name = "radRX5ADC2";
            this.radRX5ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX5ADC2.TabIndex = 2;
            this.radRX5ADC2.Text = "ADC2";
            this.radRX5ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX5ADC1
            // 
            this.radRX5ADC1.AutoSize = true;
            this.radRX5ADC1.Checked = true;
            this.radRX5ADC1.Image = null;
            this.radRX5ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX5ADC1.Name = "radRX5ADC1";
            this.radRX5ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX5ADC1.TabIndex = 1;
            this.radRX5ADC1.TabStop = true;
            this.radRX5ADC1.Text = "ADC1";
            this.radRX5ADC1.UseVisualStyleBackColor = true;
            // 
            // grpDDC3ADC
            // 
            this.grpRX4ADC.Controls.Add(this.radRX4ADC3);
            this.grpRX4ADC.Controls.Add(this.radRX4ADC2);
            this.grpRX4ADC.Controls.Add(this.radRX4ADC1);
            this.grpRX4ADC.Location = new System.Drawing.Point(254, 26);
            this.grpRX4ADC.Name = "grpDDC3ADC";
            this.grpRX4ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX4ADC.TabIndex = 10;
            this.grpRX4ADC.TabStop = false;
            this.grpRX4ADC.Text = "    RX4";
            // 
            // radRX4ADC3
            // 
            this.radRX4ADC3.AutoSize = true;
            this.radRX4ADC3.Image = null;
            this.radRX4ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX4ADC3.Name = "radRX4ADC3";
            this.radRX4ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX4ADC3.TabIndex = 3;
            this.radRX4ADC3.Text = "ADC3";
            this.radRX4ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX4ADC2
            // 
            this.radRX4ADC2.AutoSize = true;
            this.radRX4ADC2.Checked = true;
            this.radRX4ADC2.Image = null;
            this.radRX4ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX4ADC2.Name = "radRX4ADC2";
            this.radRX4ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX4ADC2.TabIndex = 2;
            this.radRX4ADC2.TabStop = true;
            this.radRX4ADC2.Text = "ADC2";
            this.radRX4ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX4ADC1
            // 
            this.radRX4ADC1.AutoSize = true;
            this.radRX4ADC1.Image = null;
            this.radRX4ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX4ADC1.Name = "radRX4ADC1";
            this.radRX4ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX4ADC1.TabIndex = 1;
            this.radRX4ADC1.Text = "ADC1";
            this.radRX4ADC1.UseVisualStyleBackColor = true;
            // 
            // grpDDC2ADC
            // 
            this.grpRX3ADC.AutoSize = true;
            this.grpRX3ADC.Controls.Add(this.radRX3ADC3);
            this.grpRX3ADC.Controls.Add(this.radRX3ADC2);
            this.grpRX3ADC.Controls.Add(this.radRX3ADC1);
            this.grpRX3ADC.Location = new System.Drawing.Point(175, 26);
            this.grpRX3ADC.Name = "grpDDC2ADC";
            this.grpRX3ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX3ADC.TabIndex = 9;
            this.grpRX3ADC.TabStop = false;
            this.grpRX3ADC.Text = "    RX3";
            // 
            // radRX3ADC3
            // 
            this.radRX3ADC3.AutoSize = true;
            this.radRX3ADC3.Image = null;
            this.radRX3ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX3ADC3.Name = "radRX3ADC3";
            this.radRX3ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX3ADC3.TabIndex = 3;
            this.radRX3ADC3.Text = "ADC3";
            this.radRX3ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX3ADC2
            // 
            this.radRX3ADC2.AutoSize = true;
            this.radRX3ADC2.Image = null;
            this.radRX3ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX3ADC2.Name = "radRX3ADC2";
            this.radRX3ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX3ADC2.TabIndex = 2;
            this.radRX3ADC2.Text = "ADC2";
            this.radRX3ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX3ADC1
            // 
            this.radRX3ADC1.AutoSize = true;
            this.radRX3ADC1.Checked = true;
            this.radRX3ADC1.Image = null;
            this.radRX3ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX3ADC1.Name = "radRX3ADC1";
            this.radRX3ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX3ADC1.TabIndex = 1;
            this.radRX3ADC1.TabStop = true;
            this.radRX3ADC1.Text = "ADC1";
            this.radRX3ADC1.UseVisualStyleBackColor = true;
            // 
            // grpDDC1ADC
            // 
            this.grpRX2ADC.Controls.Add(this.radRX2ADC3);
            this.grpRX2ADC.Controls.Add(this.radRX2ADC2);
            this.grpRX2ADC.Controls.Add(this.radRX2ADC1);
            this.grpRX2ADC.Location = new System.Drawing.Point(96, 26);
            this.grpRX2ADC.Name = "grpDDC1ADC";
            this.grpRX2ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX2ADC.TabIndex = 8;
            this.grpRX2ADC.TabStop = false;
            this.grpRX2ADC.Text = "    RX2";
            // 
            // radRX2ADC3
            // 
            this.radRX2ADC3.AutoSize = true;
            this.radRX2ADC3.Image = null;
            this.radRX2ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX2ADC3.Name = "radRX2ADC3";
            this.radRX2ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX2ADC3.TabIndex = 3;
            this.radRX2ADC3.Text = "ADC3";
            this.radRX2ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX2ADC2
            // 
            this.radRX2ADC2.AutoSize = true;
            this.radRX2ADC2.Checked = true;
            this.radRX2ADC2.Image = null;
            this.radRX2ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX2ADC2.Name = "radRX2ADC2";
            this.radRX2ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX2ADC2.TabIndex = 2;
            this.radRX2ADC2.TabStop = true;
            this.radRX2ADC2.Text = "ADC2";
            this.radRX2ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX2ADC1
            // 
            this.radRX2ADC1.AutoSize = true;
            this.radRX2ADC1.Image = null;
            this.radRX2ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX2ADC1.Name = "radRX2ADC1";
            this.radRX2ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX2ADC1.TabIndex = 1;
            this.radRX2ADC1.Text = "ADC1";
            this.radRX2ADC1.UseVisualStyleBackColor = true;
            // 
            // grpRX1ADC
            // 
            this.grpRX1ADC.Controls.Add(this.radRX1ADC3);
            this.grpRX1ADC.Controls.Add(this.radRX1ADC2);
            this.grpRX1ADC.Controls.Add(this.radRX1ADC1);
            this.grpRX1ADC.Location = new System.Drawing.Point(15, 26);
            this.grpRX1ADC.Name = "grpDDC0ADC";
            this.grpRX1ADC.Size = new System.Drawing.Size(73, 149);
            this.grpRX1ADC.TabIndex = 7;
            this.grpRX1ADC.TabStop = false;
            this.grpRX1ADC.Text = "    RX1";
            // 
            // radRX1ADC3
            // 
            this.radRX1ADC3.AutoSize = true;
            this.radRX1ADC3.Image = null;
            this.radRX1ADC3.Location = new System.Drawing.Point(6, 100);
            this.radRX1ADC3.Name = "radRX1ADC3";
            this.radRX1ADC3.Size = new System.Drawing.Size(53, 17);
            this.radRX1ADC3.TabIndex = 3;
            this.radRX1ADC3.Text = "ADC3";
            this.radRX1ADC3.UseVisualStyleBackColor = true;
            // 
            // radRX1ADC2
            // 
            this.radRX1ADC2.AutoSize = true;
            this.radRX1ADC2.Image = null;
            this.radRX1ADC2.Location = new System.Drawing.Point(6, 67);
            this.radRX1ADC2.Name = "radRX1ADC2";
            this.radRX1ADC2.Size = new System.Drawing.Size(53, 17);
            this.radRX1ADC2.TabIndex = 2;
            this.radRX1ADC2.Text = "ADC2";
            this.radRX1ADC2.UseVisualStyleBackColor = true;
            // 
            // radRX1ADC1
            // 
            this.radRX1ADC1.AutoSize = true;
            this.radRX1ADC1.Checked = true;
            this.radRX1ADC1.Image = null;
            this.radRX1ADC1.Location = new System.Drawing.Point(6, 37);
            this.radRX1ADC1.Name = "radRX1ADC1";
            this.radRX1ADC1.Size = new System.Drawing.Size(53, 17);
            this.radRX1ADC1.TabIndex = 1;
            this.radRX1ADC1.TabStop = true;
            this.radRX1ADC1.Text = "ADC1";
            this.radRX1ADC1.UseVisualStyleBackColor = true;
            // 
            // tpAudio
            // 
            this.tpAudio.Controls.Add(this.tcAudio);
            this.tpAudio.Location = new System.Drawing.Point(4, 22);
            this.tpAudio.Name = "tpAudio";
            this.tpAudio.Size = new System.Drawing.Size(584, 364);
            this.tpAudio.TabIndex = 0;
            this.tpAudio.Text = "Audio";
            // 
            // tcAudio
            // 
            this.tcAudio.Controls.Add(this.tpAudioCard1);
            this.tcAudio.Location = new System.Drawing.Point(0, 0);
            this.tcAudio.Name = "tcAudio";
            this.tcAudio.SelectedIndex = 0;
            this.tcAudio.Size = new System.Drawing.Size(592, 344);
            this.tcAudio.TabIndex = 35;
            // 
            // tpAudioCard1
            // 
            this.tpAudioCard1.Controls.Add(this.grpAudioSampleRate1);
            this.tpAudioCard1.Location = new System.Drawing.Point(4, 22);
            this.tpAudioCard1.Name = "tpAudioCard1";
            this.tpAudioCard1.Size = new System.Drawing.Size(584, 318);
            this.tpAudioCard1.TabIndex = 0;
            this.tpAudioCard1.Text = "Primary";
            // 
            // grpAudioSampleRate1
            // 
            this.grpAudioSampleRate1.Controls.Add(this.comboAudioSampleRate);
            this.grpAudioSampleRate1.Location = new System.Drawing.Point(4, 13);
            this.grpAudioSampleRate1.Name = "grpAudioSampleRate1";
            this.grpAudioSampleRate1.Size = new System.Drawing.Size(111, 56);
            this.grpAudioSampleRate1.TabIndex = 35;
            this.grpAudioSampleRate1.TabStop = false;
            this.grpAudioSampleRate1.Text = "Sample Rate";
            // 
            // comboAudioSampleRate
            // 
            this.comboAudioSampleRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioSampleRate.DropDownWidth = 64;
            this.comboAudioSampleRate.Items.AddRange(new object[] {
            "48000"});
            this.comboAudioSampleRate.Location = new System.Drawing.Point(16, 24);
            this.comboAudioSampleRate.Name = "comboAudioSampleRate";
            this.comboAudioSampleRate.Size = new System.Drawing.Size(64, 21);
            this.comboAudioSampleRate.TabIndex = 4;
            this.comboAudioSampleRate.SelectedIndexChanged += new System.EventHandler(this.comboAudioSampleRate_SelectedIndexChanged);
            // 
            // tpDisplay
            // 
            this.tpDisplay.Controls.Add(this.tcDisplay);
            this.tpDisplay.Location = new System.Drawing.Point(4, 22);
            this.tpDisplay.Name = "tpDisplay";
            this.tpDisplay.Size = new System.Drawing.Size(584, 364);
            this.tpDisplay.TabIndex = 2;
            this.tpDisplay.Text = "Display";
            // 
            // tcDisplay
            // 
            this.tcDisplay.Controls.Add(this.tpDisplayGeneral);
            this.tcDisplay.Controls.Add(this.tpDisplayTop);
            this.tcDisplay.Controls.Add(this.tpDisplayBottom);
            this.tcDisplay.Controls.Add(this.tpDisplayTransmit);
            this.tcDisplay.Location = new System.Drawing.Point(3, 4);
            this.tcDisplay.Name = "tcDisplay";
            this.tcDisplay.SelectedIndex = 0;
            this.tcDisplay.Size = new System.Drawing.Size(584, 313);
            this.tcDisplay.TabIndex = 0;
            // 
            // tpDisplayGeneral
            // 
            this.tpDisplayGeneral.BackColor = System.Drawing.SystemColors.Control;
            this.tpDisplayGeneral.Controls.Add(this.grpDisplayMultimeter);
            this.tpDisplayGeneral.Controls.Add(this.grpDisplayRefreshRates);
            this.tpDisplayGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpDisplayGeneral.Name = "tpDisplayGeneral";
            this.tpDisplayGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tpDisplayGeneral.Size = new System.Drawing.Size(576, 287);
            this.tpDisplayGeneral.TabIndex = 0;
            this.tpDisplayGeneral.Text = "General";
            // 
            // grpDisplayMultimeter
            // 
            this.grpDisplayMultimeter.Controls.Add(this.chkSMeter);
            this.grpDisplayMultimeter.Controls.Add(this.grpDisplayDriverEngine);
            this.grpDisplayMultimeter.Controls.Add(this.chkDisplayMeterShowDecimal);
            this.grpDisplayMultimeter.Controls.Add(this.udMeterDigitalDelay);
            this.grpDisplayMultimeter.Controls.Add(this.lblMultimeterDigitalDelay);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMeterAvg);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMeterAvg);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMultiTextHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMeterTextHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMultiPeakHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMultiPeakHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMeterDelay);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMeterDelay);
            this.grpDisplayMultimeter.Location = new System.Drawing.Point(188, 6);
            this.grpDisplayMultimeter.Name = "grpDisplayMultimeter";
            this.grpDisplayMultimeter.Size = new System.Drawing.Size(301, 136);
            this.grpDisplayMultimeter.TabIndex = 41;
            this.grpDisplayMultimeter.TabStop = false;
            this.grpDisplayMultimeter.Text = "Multimeter";
            // 
            // chkSMeter
            // 
            this.chkSMeter.Image = null;
            this.chkSMeter.Location = new System.Drawing.Point(200, 44);
            this.chkSMeter.Name = "chkSMeter";
            this.chkSMeter.Size = new System.Drawing.Size(96, 16);
            this.chkSMeter.TabIndex = 41;
            this.chkSMeter.Text = "S-Reading";
            // 
            // grpDisplayDriverEngine
            // 
            this.grpDisplayDriverEngine.Controls.Add(this.comboDisplayDriver);
            this.grpDisplayDriverEngine.Location = new System.Drawing.Point(198, 72);
            this.grpDisplayDriverEngine.Name = "grpDisplayDriverEngine";
            this.grpDisplayDriverEngine.Size = new System.Drawing.Size(96, 56);
            this.grpDisplayDriverEngine.TabIndex = 46;
            this.grpDisplayDriverEngine.TabStop = false;
            this.grpDisplayDriverEngine.Text = "Driver Engine";
            this.grpDisplayDriverEngine.Visible = false;
            // 
            // comboDisplayDriver
            // 
            this.comboDisplayDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDisplayDriver.DropDownWidth = 48;
            this.comboDisplayDriver.Items.AddRange(new object[] {
            "GDI+",
            "DirectX"});
            this.comboDisplayDriver.Location = new System.Drawing.Point(8, 24);
            this.comboDisplayDriver.Name = "comboDisplayDriver";
            this.comboDisplayDriver.Size = new System.Drawing.Size(80, 21);
            this.comboDisplayDriver.TabIndex = 45;
            // 
            // chkDisplayMeterShowDecimal
            // 
            this.chkDisplayMeterShowDecimal.Image = null;
            this.chkDisplayMeterShowDecimal.Location = new System.Drawing.Point(200, 16);
            this.chkDisplayMeterShowDecimal.Name = "chkDisplayMeterShowDecimal";
            this.chkDisplayMeterShowDecimal.Size = new System.Drawing.Size(96, 16);
            this.chkDisplayMeterShowDecimal.TabIndex = 40;
            this.chkDisplayMeterShowDecimal.Text = "Show Decimal";
            // 
            // udMeterDigitalDelay
            // 
            this.udMeterDigitalDelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Location = new System.Drawing.Point(136, 112);
            this.udMeterDigitalDelay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Name = "udMeterDigitalDelay";
            this.udMeterDigitalDelay.Size = new System.Drawing.Size(56, 20);
            this.udMeterDigitalDelay.TabIndex = 36;
            this.udMeterDigitalDelay.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // lblMultimeterDigitalDelay
            // 
            this.lblMultimeterDigitalDelay.Image = null;
            this.lblMultimeterDigitalDelay.Location = new System.Drawing.Point(16, 112);
            this.lblMultimeterDigitalDelay.Name = "lblMultimeterDigitalDelay";
            this.lblMultimeterDigitalDelay.Size = new System.Drawing.Size(120, 16);
            this.lblMultimeterDigitalDelay.TabIndex = 35;
            this.lblMultimeterDigitalDelay.Text = "Digital Refresh (ms):";
            // 
            // udDisplayMeterAvg
            // 
            this.udDisplayMeterAvg.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Location = new System.Drawing.Point(136, 64);
            this.udDisplayMeterAvg.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Name = "udDisplayMeterAvg";
            this.udDisplayMeterAvg.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMeterAvg.TabIndex = 8;
            this.udDisplayMeterAvg.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblDisplayMeterAvg
            // 
            this.lblDisplayMeterAvg.Image = null;
            this.lblDisplayMeterAvg.Location = new System.Drawing.Point(16, 64);
            this.lblDisplayMeterAvg.Name = "lblDisplayMeterAvg";
            this.lblDisplayMeterAvg.Size = new System.Drawing.Size(112, 16);
            this.lblDisplayMeterAvg.TabIndex = 7;
            this.lblDisplayMeterAvg.Text = "Average Time (ms):";
            // 
            // udDisplayMultiTextHoldTime
            // 
            this.udDisplayMultiTextHoldTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMultiTextHoldTime.Location = new System.Drawing.Point(136, 40);
            this.udDisplayMultiTextHoldTime.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.udDisplayMultiTextHoldTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMultiTextHoldTime.Name = "udDisplayMultiTextHoldTime";
            this.udDisplayMultiTextHoldTime.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMultiTextHoldTime.TabIndex = 4;
            this.udDisplayMultiTextHoldTime.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // lblDisplayMeterTextHoldTime
            // 
            this.lblDisplayMeterTextHoldTime.Image = null;
            this.lblDisplayMeterTextHoldTime.Location = new System.Drawing.Point(16, 40);
            this.lblDisplayMeterTextHoldTime.Name = "lblDisplayMeterTextHoldTime";
            this.lblDisplayMeterTextHoldTime.Size = new System.Drawing.Size(120, 16);
            this.lblDisplayMeterTextHoldTime.TabIndex = 3;
            this.lblDisplayMeterTextHoldTime.Text = "Digital Peak Hold (ms):";
            // 
            // udDisplayMultiPeakHoldTime
            // 
            this.udDisplayMultiPeakHoldTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Location = new System.Drawing.Point(136, 16);
            this.udDisplayMultiPeakHoldTime.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Name = "udDisplayMultiPeakHoldTime";
            this.udDisplayMultiPeakHoldTime.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMultiPeakHoldTime.TabIndex = 1;
            this.udDisplayMultiPeakHoldTime.Value = new decimal(new int[] {
            2500,
            0,
            0,
            0});
            // 
            // lblDisplayMultiPeakHoldTime
            // 
            this.lblDisplayMultiPeakHoldTime.Image = null;
            this.lblDisplayMultiPeakHoldTime.Location = new System.Drawing.Point(16, 16);
            this.lblDisplayMultiPeakHoldTime.Name = "lblDisplayMultiPeakHoldTime";
            this.lblDisplayMultiPeakHoldTime.Size = new System.Drawing.Size(128, 16);
            this.lblDisplayMultiPeakHoldTime.TabIndex = 0;
            this.lblDisplayMultiPeakHoldTime.Text = "Analog Peak Hold (ms):";
            // 
            // udDisplayMeterDelay
            // 
            this.udDisplayMeterDelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Location = new System.Drawing.Point(136, 88);
            this.udDisplayMeterDelay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Name = "udDisplayMeterDelay";
            this.udDisplayMeterDelay.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMeterDelay.TabIndex = 34;
            this.udDisplayMeterDelay.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblDisplayMeterDelay
            // 
            this.lblDisplayMeterDelay.Image = null;
            this.lblDisplayMeterDelay.Location = new System.Drawing.Point(16, 88);
            this.lblDisplayMeterDelay.Name = "lblDisplayMeterDelay";
            this.lblDisplayMeterDelay.Size = new System.Drawing.Size(128, 16);
            this.lblDisplayMeterDelay.TabIndex = 33;
            this.lblDisplayMeterDelay.Text = "Analog Refresh (ms):";
            // 
            // grpDisplayRefreshRates
            // 
            this.grpDisplayRefreshRates.Controls.Add(this.chkDisplayPanFill);
            this.grpDisplayRefreshRates.Controls.Add(this.udDisplayPeakText);
            this.grpDisplayRefreshRates.Controls.Add(this.lblDisplayPeakText);
            this.grpDisplayRefreshRates.Controls.Add(this.udDisplayFPS);
            this.grpDisplayRefreshRates.Controls.Add(this.lblDisplayFPS);
            this.grpDisplayRefreshRates.Location = new System.Drawing.Point(6, 6);
            this.grpDisplayRefreshRates.Name = "grpDisplayRefreshRates";
            this.grpDisplayRefreshRates.Size = new System.Drawing.Size(176, 108);
            this.grpDisplayRefreshRates.TabIndex = 39;
            this.grpDisplayRefreshRates.TabStop = false;
            this.grpDisplayRefreshRates.Text = "Refresh Rates";
            // 
            // chkDisplayPanFill
            // 
            this.chkDisplayPanFill.Checked = true;
            this.chkDisplayPanFill.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDisplayPanFill.Image = null;
            this.chkDisplayPanFill.Location = new System.Drawing.Point(19, 47);
            this.chkDisplayPanFill.Name = "chkDisplayPanFill";
            this.chkDisplayPanFill.Size = new System.Drawing.Size(101, 16);
            this.chkDisplayPanFill.TabIndex = 40;
            this.chkDisplayPanFill.Text = "Fill Panadapter";
            // 
            // udDisplayPeakText
            // 
            this.udDisplayPeakText.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayPeakText.Location = new System.Drawing.Point(120, 72);
            this.udDisplayPeakText.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udDisplayPeakText.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDisplayPeakText.Name = "udDisplayPeakText";
            this.udDisplayPeakText.Size = new System.Drawing.Size(48, 20);
            this.udDisplayPeakText.TabIndex = 36;
            this.udDisplayPeakText.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // lblDisplayPeakText
            // 
            this.lblDisplayPeakText.Image = null;
            this.lblDisplayPeakText.Location = new System.Drawing.Point(16, 72);
            this.lblDisplayPeakText.Name = "lblDisplayPeakText";
            this.lblDisplayPeakText.Size = new System.Drawing.Size(100, 23);
            this.lblDisplayPeakText.TabIndex = 35;
            this.lblDisplayPeakText.Text = "Peak Text (ms)";
            // 
            // udDisplayFPS
            // 
            this.udDisplayFPS.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayFPS.Location = new System.Drawing.Point(120, 24);
            this.udDisplayFPS.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.udDisplayFPS.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayFPS.Name = "udDisplayFPS";
            this.udDisplayFPS.Size = new System.Drawing.Size(48, 20);
            this.udDisplayFPS.TabIndex = 32;
            this.udDisplayFPS.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblDisplayFPS
            // 
            this.lblDisplayFPS.Image = null;
            this.lblDisplayFPS.Location = new System.Drawing.Point(16, 24);
            this.lblDisplayFPS.Name = "lblDisplayFPS";
            this.lblDisplayFPS.Size = new System.Drawing.Size(104, 16);
            this.lblDisplayFPS.TabIndex = 31;
            this.lblDisplayFPS.Text = "Main Display FPS:";
            // 
            // tpDisplayTop
            // 
            this.tpDisplayTop.BackColor = System.Drawing.SystemColors.Control;
            this.tpDisplayTop.Controls.Add(this.grpDisplaySpectrumGrid);
            this.tpDisplayTop.Controls.Add(this.grpDisplayAverage);
            this.tpDisplayTop.Controls.Add(this.clrbtnWaterfallMid);
            this.tpDisplayTop.Controls.Add(this.grpDisplayRX1Pan);
            this.tpDisplayTop.Controls.Add(this.clrbtnWaterfallHigh);
            this.tpDisplayTop.Controls.Add(this.grpDisplayWaterfall);
            this.tpDisplayTop.Controls.Add(this.lblDisplayWaterfallMidColor);
            this.tpDisplayTop.Controls.Add(this.lblDisplayWaterfallHighColor);
            this.tpDisplayTop.Location = new System.Drawing.Point(4, 22);
            this.tpDisplayTop.Name = "tpDisplayTop";
            this.tpDisplayTop.Padding = new System.Windows.Forms.Padding(3);
            this.tpDisplayTop.Size = new System.Drawing.Size(576, 287);
            this.tpDisplayTop.TabIndex = 1;
            this.tpDisplayTop.Text = " RX 1";
            // 
            // grpDisplaySpectrumGrid
            // 
            this.grpDisplaySpectrumGrid.Controls.Add(this.label15);
            this.grpDisplaySpectrumGrid.Controls.Add(this.txtDisplayGridBandLevel);
            this.grpDisplaySpectrumGrid.Controls.Add(this.comboDisplayLabelAlign);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayAlign);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridStep);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridMin);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridMax);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridStep);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridMin);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridMax);
            this.grpDisplaySpectrumGrid.Location = new System.Drawing.Point(132, 171);
            this.grpDisplaySpectrumGrid.Name = "grpDisplaySpectrumGrid";
            this.grpDisplaySpectrumGrid.Size = new System.Drawing.Size(255, 110);
            this.grpDisplaySpectrumGrid.TabIndex = 47;
            this.grpDisplaySpectrumGrid.TabStop = false;
            this.grpDisplaySpectrumGrid.Text = "Spectrum Grid";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 84);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(129, 13);
            this.label15.TabIndex = 82;
            this.label15.Text = "Band for Max/Min Levels:";
            // 
            // txtDisplayGridBandLevel
            // 
            this.txtDisplayGridBandLevel.Location = new System.Drawing.Point(146, 80);
            this.txtDisplayGridBandLevel.Name = "txtDisplayGridBandLevel";
            this.txtDisplayGridBandLevel.ReadOnly = true;
            this.txtDisplayGridBandLevel.Size = new System.Drawing.Size(94, 20);
            this.txtDisplayGridBandLevel.TabIndex = 81;
            this.txtDisplayGridBandLevel.Text = "Current Band";
            // 
            // comboDisplayLabelAlign
            // 
            this.comboDisplayLabelAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDisplayLabelAlign.DropDownWidth = 48;
            this.comboDisplayLabelAlign.Items.AddRange(new object[] {
            "Left",
            "Cntr",
            "Right",
            "Auto",
            "Off"});
            this.comboDisplayLabelAlign.Location = new System.Drawing.Point(148, 47);
            this.comboDisplayLabelAlign.Name = "comboDisplayLabelAlign";
            this.comboDisplayLabelAlign.Size = new System.Drawing.Size(56, 21);
            this.comboDisplayLabelAlign.TabIndex = 30;
            // 
            // lblDisplayAlign
            // 
            this.lblDisplayAlign.Image = null;
            this.lblDisplayAlign.Location = new System.Drawing.Point(110, 50);
            this.lblDisplayAlign.Name = "lblDisplayAlign";
            this.lblDisplayAlign.Size = new System.Drawing.Size(40, 16);
            this.lblDisplayAlign.TabIndex = 29;
            this.lblDisplayAlign.Text = "Align:";
            // 
            // udDisplayGridStep
            // 
            this.udDisplayGridStep.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayGridStep.Location = new System.Drawing.Point(48, 46);
            this.udDisplayGridStep.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udDisplayGridStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayGridStep.Name = "udDisplayGridStep";
            this.udDisplayGridStep.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridStep.TabIndex = 25;
            this.udDisplayGridStep.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // udDisplayGridMin
            // 
            this.udDisplayGridMin.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayGridMin.Location = new System.Drawing.Point(148, 18);
            this.udDisplayGridMin.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayGridMin.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayGridMin.Name = "udDisplayGridMin";
            this.udDisplayGridMin.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridMin.TabIndex = 24;
            this.udDisplayGridMin.Value = new decimal(new int[] {
            150,
            0,
            0,
            -2147483648});
            // 
            // udDisplayGridMax
            // 
            this.udDisplayGridMax.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayGridMax.Location = new System.Drawing.Point(48, 18);
            this.udDisplayGridMax.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayGridMax.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayGridMax.Name = "udDisplayGridMax";
            this.udDisplayGridMax.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridMax.TabIndex = 23;
            this.udDisplayGridMax.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDisplayGridStep
            // 
            this.lblDisplayGridStep.Image = null;
            this.lblDisplayGridStep.Location = new System.Drawing.Point(10, 48);
            this.lblDisplayGridStep.Name = "lblDisplayGridStep";
            this.lblDisplayGridStep.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridStep.TabIndex = 28;
            this.lblDisplayGridStep.Text = "Step:";
            // 
            // lblDisplayGridMin
            // 
            this.lblDisplayGridMin.Image = null;
            this.lblDisplayGridMin.Location = new System.Drawing.Point(110, 20);
            this.lblDisplayGridMin.Name = "lblDisplayGridMin";
            this.lblDisplayGridMin.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridMin.TabIndex = 27;
            this.lblDisplayGridMin.Text = "Min:";
            // 
            // lblDisplayGridMax
            // 
            this.lblDisplayGridMax.Image = null;
            this.lblDisplayGridMax.Location = new System.Drawing.Point(10, 20);
            this.lblDisplayGridMax.Name = "lblDisplayGridMax";
            this.lblDisplayGridMax.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridMax.TabIndex = 26;
            this.lblDisplayGridMax.Text = "Max:";
            // 
            // grpDisplayAverage
            // 
            this.grpDisplayAverage.Controls.Add(this.radDispLowNoiseFloor);
            this.grpDisplayAverage.Controls.Add(this.radDispWindowLinear);
            this.grpDisplayAverage.Controls.Add(this.radDispWeightedLinear);
            this.grpDisplayAverage.Controls.Add(this.radDispWindowLog);
            this.grpDisplayAverage.Controls.Add(this.radDispWeightedLog);
            this.grpDisplayAverage.Controls.Add(this.udDisplayAVGTime);
            this.grpDisplayAverage.Controls.Add(this.lblDisplayAVGTime);
            this.grpDisplayAverage.Location = new System.Drawing.Point(6, 140);
            this.grpDisplayAverage.Name = "grpDisplayAverage";
            this.grpDisplayAverage.Size = new System.Drawing.Size(120, 141);
            this.grpDisplayAverage.TabIndex = 38;
            this.grpDisplayAverage.TabStop = false;
            this.grpDisplayAverage.Text = "Averaging";
            // 
            // radDispLowNoiseFloor
            // 
            this.radDispLowNoiseFloor.AutoSize = true;
            this.radDispLowNoiseFloor.Image = null;
            this.radDispLowNoiseFloor.Location = new System.Drawing.Point(6, 120);
            this.radDispLowNoiseFloor.Name = "radDispLowNoiseFloor";
            this.radDispLowNoiseFloor.Size = new System.Drawing.Size(101, 17);
            this.radDispLowNoiseFloor.TabIndex = 8;
            this.radDispLowNoiseFloor.Text = "Low Noise Floor";
            this.radDispLowNoiseFloor.UseVisualStyleBackColor = true;
            // 
            // radDispWindowLinear
            // 
            this.radDispWindowLinear.AutoSize = true;
            this.radDispWindowLinear.Image = null;
            this.radDispWindowLinear.Location = new System.Drawing.Point(6, 100);
            this.radDispWindowLinear.Name = "radDispWindowLinear";
            this.radDispWindowLinear.Size = new System.Drawing.Size(102, 17);
            this.radDispWindowLinear.TabIndex = 7;
            this.radDispWindowLinear.Text = "Window - Linear";
            this.radDispWindowLinear.UseVisualStyleBackColor = true;
            // 
            // radDispWeightedLinear
            // 
            this.radDispWeightedLinear.AutoSize = true;
            this.radDispWeightedLinear.Image = null;
            this.radDispWeightedLinear.Location = new System.Drawing.Point(6, 80);
            this.radDispWeightedLinear.Name = "radDispWeightedLinear";
            this.radDispWeightedLinear.Size = new System.Drawing.Size(109, 17);
            this.radDispWeightedLinear.TabIndex = 6;
            this.radDispWeightedLinear.Text = "Weighted - Linear";
            this.radDispWeightedLinear.UseVisualStyleBackColor = true;
            // 
            // radDispWindowLog
            // 
            this.radDispWindowLog.AutoSize = true;
            this.radDispWindowLog.Image = null;
            this.radDispWindowLog.Location = new System.Drawing.Point(6, 60);
            this.radDispWindowLog.Name = "radDispWindowLog";
            this.radDispWindowLog.Size = new System.Drawing.Size(91, 17);
            this.radDispWindowLog.TabIndex = 5;
            this.radDispWindowLog.Text = "Window - Log";
            this.radDispWindowLog.UseVisualStyleBackColor = true;
            // 
            // radDispWeightedLog
            // 
            this.radDispWeightedLog.AutoSize = true;
            this.radDispWeightedLog.Checked = true;
            this.radDispWeightedLog.Image = null;
            this.radDispWeightedLog.Location = new System.Drawing.Point(6, 40);
            this.radDispWeightedLog.Name = "radDispWeightedLog";
            this.radDispWeightedLog.Size = new System.Drawing.Size(98, 17);
            this.radDispWeightedLog.TabIndex = 4;
            this.radDispWeightedLog.TabStop = true;
            this.radDispWeightedLog.Text = "Weighted - Log";
            this.radDispWeightedLog.UseVisualStyleBackColor = true;
            // 
            // udDisplayAVGTime
            // 
            this.udDisplayAVGTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayAVGTime.Location = new System.Drawing.Point(64, 18);
            this.udDisplayAVGTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayAVGTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayAVGTime.Name = "udDisplayAVGTime";
            this.udDisplayAVGTime.Size = new System.Drawing.Size(48, 20);
            this.udDisplayAVGTime.TabIndex = 2;
            this.udDisplayAVGTime.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // lblDisplayAVGTime
            // 
            this.lblDisplayAVGTime.Image = null;
            this.lblDisplayAVGTime.Location = new System.Drawing.Point(8, 18);
            this.lblDisplayAVGTime.Name = "lblDisplayAVGTime";
            this.lblDisplayAVGTime.Size = new System.Drawing.Size(64, 20);
            this.lblDisplayAVGTime.TabIndex = 3;
            this.lblDisplayAVGTime.Text = "Time (ms):";
            // 
            // clrbtnWaterfallMid
            // 
            this.clrbtnWaterfallMid.Automatic = "Automatic";
            this.clrbtnWaterfallMid.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallMid.Image = null;
            this.clrbtnWaterfallMid.Location = new System.Drawing.Point(505, 206);
            this.clrbtnWaterfallMid.MoreColors = "More Colors...";
            this.clrbtnWaterfallMid.Name = "clrbtnWaterfallMid";
            this.clrbtnWaterfallMid.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallMid.TabIndex = 78;
            // 
            // grpDisplayRX1Pan
            // 
            this.grpDisplayRX1Pan.Controls.Add(this.comboDispWinType);
            this.grpDisplayRX1Pan.Controls.Add(this.labelTS147);
            this.grpDisplayRX1Pan.Controls.Add(this.labelTS146);
            this.grpDisplayRX1Pan.Controls.Add(this.labelTS145);
            this.grpDisplayRX1Pan.Controls.Add(this.lblDisplayBinWidth);
            this.grpDisplayRX1Pan.Controls.Add(this.labelTS142);
            this.grpDisplayRX1Pan.Controls.Add(this.labelTS139);
            this.grpDisplayRX1Pan.Controls.Add(this.tbDisplayFFTSize);
            this.grpDisplayRX1Pan.Location = new System.Drawing.Point(6, 6);
            this.grpDisplayRX1Pan.Name = "grpDisplayRX1Pan";
            this.grpDisplayRX1Pan.Size = new System.Drawing.Size(260, 128);
            this.grpDisplayRX1Pan.TabIndex = 45;
            this.grpDisplayRX1Pan.TabStop = false;
            this.grpDisplayRX1Pan.Text = "Fast Fourier Transform";
            // 
            // comboDispWinType
            // 
            this.comboDispWinType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDispWinType.FormattingEnabled = true;
            this.comboDispWinType.Items.AddRange(new object[] {
            "Rectangular",
            "Blackman-Harris",
            "Hann",
            "Flat-Top",
            "Hamming",
            "Kaiser"});
            this.comboDispWinType.Location = new System.Drawing.Point(83, 101);
            this.comboDispWinType.Name = "comboDispWinType";
            this.comboDispWinType.Size = new System.Drawing.Size(121, 21);
            this.comboDispWinType.TabIndex = 55;
            // 
            // labelTS147
            // 
            this.labelTS147.AutoSize = true;
            this.labelTS147.Image = null;
            this.labelTS147.Location = new System.Drawing.Point(6, 101);
            this.labelTS147.Name = "labelTS147";
            this.labelTS147.Size = new System.Drawing.Size(46, 13);
            this.labelTS147.TabIndex = 54;
            this.labelTS147.Text = "Window";
            // 
            // labelTS146
            // 
            this.labelTS146.AutoSize = true;
            this.labelTS146.Image = null;
            this.labelTS146.Location = new System.Drawing.Point(227, 41);
            this.labelTS146.Name = "labelTS146";
            this.labelTS146.Size = new System.Drawing.Size(27, 13);
            this.labelTS146.TabIndex = 53;
            this.labelTS146.Text = "Max";
            // 
            // labelTS145
            // 
            this.labelTS145.AutoSize = true;
            this.labelTS145.Image = null;
            this.labelTS145.Location = new System.Drawing.Point(6, 41);
            this.labelTS145.Name = "labelTS145";
            this.labelTS145.Size = new System.Drawing.Size(24, 13);
            this.labelTS145.TabIndex = 52;
            this.labelTS145.Text = "Min";
            // 
            // lblDisplayBinWidth
            // 
            this.lblDisplayBinWidth.AutoSize = true;
            this.lblDisplayBinWidth.BackColor = System.Drawing.Color.Bisque;
            this.lblDisplayBinWidth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDisplayBinWidth.Image = null;
            this.lblDisplayBinWidth.Location = new System.Drawing.Point(87, 79);
            this.lblDisplayBinWidth.MinimumSize = new System.Drawing.Size(35, 0);
            this.lblDisplayBinWidth.Name = "lblDisplayBinWidth";
            this.lblDisplayBinWidth.Size = new System.Drawing.Size(36, 15);
            this.lblDisplayBinWidth.TabIndex = 51;
            this.lblDisplayBinWidth.Text = "0.000";
            // 
            // labelTS142
            // 
            this.labelTS142.AutoSize = true;
            this.labelTS142.Image = null;
            this.labelTS142.Location = new System.Drawing.Point(6, 79);
            this.labelTS142.Name = "labelTS142";
            this.labelTS142.Size = new System.Drawing.Size(75, 13);
            this.labelTS142.TabIndex = 50;
            this.labelTS142.Text = "Bin Width (Hz)";
            // 
            // labelTS139
            // 
            this.labelTS139.AutoSize = true;
            this.labelTS139.Image = null;
            this.labelTS139.Location = new System.Drawing.Point(118, 13);
            this.labelTS139.Name = "labelTS139";
            this.labelTS139.Size = new System.Drawing.Size(27, 13);
            this.labelTS139.TabIndex = 49;
            this.labelTS139.Text = "Size";
            // 
            // tbDisplayFFTSize
            // 
            this.tbDisplayFFTSize.AutoSize = false;
            this.tbDisplayFFTSize.BackColor = System.Drawing.Color.Black;
            this.tbDisplayFFTSize.LargeChange = 1;
            this.tbDisplayFFTSize.Location = new System.Drawing.Point(36, 32);
            this.tbDisplayFFTSize.Maximum = 6;
            this.tbDisplayFFTSize.Name = "tbDisplayFFTSize";
            this.tbDisplayFFTSize.Size = new System.Drawing.Size(185, 32);
            this.tbDisplayFFTSize.TabIndex = 48;
            // 
            // clrbtnWaterfallHigh
            // 
            this.clrbtnWaterfallHigh.Automatic = "Automatic";
            this.clrbtnWaterfallHigh.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallHigh.Image = null;
            this.clrbtnWaterfallHigh.Location = new System.Drawing.Point(505, 234);
            this.clrbtnWaterfallHigh.MoreColors = "More Colors...";
            this.clrbtnWaterfallHigh.Name = "clrbtnWaterfallHigh";
            this.clrbtnWaterfallHigh.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallHigh.TabIndex = 77;
            // 
            // grpDisplayWaterfall
            // 
            this.grpDisplayWaterfall.Controls.Add(this.chkRX1WaterfallAGC);
            this.grpDisplayWaterfall.Controls.Add(this.lblWaterfallLevels);
            this.grpDisplayWaterfall.Controls.Add(this.txtWaterFallBandLevel);
            this.grpDisplayWaterfall.Controls.Add(this.comboColorPalette);
            this.grpDisplayWaterfall.Controls.Add(this.label11);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallUpdatePeriod);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallUpdatePeriod);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallAvgTime);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallAverageTime);
            this.grpDisplayWaterfall.Controls.Add(this.clrbtnWaterfallLow);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallLowColor);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallLowLevel);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallLowLevel);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallHighLevel);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallHighLevel);
            this.grpDisplayWaterfall.Location = new System.Drawing.Point(296, 6);
            this.grpDisplayWaterfall.Name = "grpDisplayWaterfall";
            this.grpDisplayWaterfall.Size = new System.Drawing.Size(256, 163);
            this.grpDisplayWaterfall.TabIndex = 40;
            this.grpDisplayWaterfall.TabStop = false;
            this.grpDisplayWaterfall.Text = "Waterfall";
            // 
            // chkRX1WaterfallAGC
            // 
            this.chkRX1WaterfallAGC.AutoSize = true;
            this.chkRX1WaterfallAGC.Checked = true;
            this.chkRX1WaterfallAGC.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRX1WaterfallAGC.Image = null;
            this.chkRX1WaterfallAGC.Location = new System.Drawing.Point(139, 47);
            this.chkRX1WaterfallAGC.Name = "chkRX1WaterfallAGC";
            this.chkRX1WaterfallAGC.Size = new System.Drawing.Size(93, 17);
            this.chkRX1WaterfallAGC.TabIndex = 81;
            this.chkRX1WaterfallAGC.Text = "Waterfall AGC";
            this.chkRX1WaterfallAGC.UseVisualStyleBackColor = true;
            // 
            // lblWaterfallLevels
            // 
            this.lblWaterfallLevels.AutoSize = true;
            this.lblWaterfallLevels.Location = new System.Drawing.Point(8, 139);
            this.lblWaterfallLevels.Name = "lblWaterfallLevels";
            this.lblWaterfallLevels.Size = new System.Drawing.Size(134, 13);
            this.lblWaterfallLevels.TabIndex = 80;
            this.lblWaterfallLevels.Text = "Band for Low/High Levels:";
            // 
            // txtWaterFallBandLevel
            // 
            this.txtWaterFallBandLevel.Location = new System.Drawing.Point(148, 135);
            this.txtWaterFallBandLevel.Name = "txtWaterFallBandLevel";
            this.txtWaterFallBandLevel.ReadOnly = true;
            this.txtWaterFallBandLevel.Size = new System.Drawing.Size(94, 20);
            this.txtWaterFallBandLevel.TabIndex = 79;
            this.txtWaterFallBandLevel.Text = "Current Band";
            // 
            // comboColorPalette
            // 
            this.comboColorPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboColorPalette.DropDownWidth = 48;
            this.comboColorPalette.Items.AddRange(new object[] {
            "enhanced",
            "Spectran",
            "BlackWhite",
            "LinLog",
            "LinRad",
            "LinAuto"});
            this.comboColorPalette.Location = new System.Drawing.Point(54, 75);
            this.comboColorPalette.Name = "comboColorPalette";
            this.comboColorPalette.Size = new System.Drawing.Size(72, 21);
            this.comboColorPalette.TabIndex = 74;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 78);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(40, 13);
            this.label11.TabIndex = 73;
            this.label11.Text = "Palette";
            // 
            // udDisplayWaterfallUpdatePeriod
            // 
            this.udDisplayWaterfallUpdatePeriod.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(72, 102);
            this.udDisplayWaterfallUpdatePeriod.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Name = "udDisplayWaterfallUpdatePeriod";
            this.udDisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallUpdatePeriod.TabIndex = 71;
            this.udDisplayWaterfallUpdatePeriod.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblDisplayWaterfallUpdatePeriod
            // 
            this.lblDisplayWaterfallUpdatePeriod.Image = null;
            this.lblDisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(8, 102);
            this.lblDisplayWaterfallUpdatePeriod.Name = "lblDisplayWaterfallUpdatePeriod";
            this.lblDisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(72, 32);
            this.lblDisplayWaterfallUpdatePeriod.TabIndex = 72;
            this.lblDisplayWaterfallUpdatePeriod.Text = "Update Period (ms):";
            // 
            // udDisplayWaterfallAvgTime
            // 
            this.udDisplayWaterfallAvgTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Location = new System.Drawing.Point(200, 102);
            this.udDisplayWaterfallAvgTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Name = "udDisplayWaterfallAvgTime";
            this.udDisplayWaterfallAvgTime.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallAvgTime.TabIndex = 69;
            this.udDisplayWaterfallAvgTime.Value = new decimal(new int[] {
            750,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Visible = false;
            // 
            // lblDisplayWaterfallAverageTime
            // 
            this.lblDisplayWaterfallAverageTime.Image = null;
            this.lblDisplayWaterfallAverageTime.Location = new System.Drawing.Point(136, 102);
            this.lblDisplayWaterfallAverageTime.Name = "lblDisplayWaterfallAverageTime";
            this.lblDisplayWaterfallAverageTime.Size = new System.Drawing.Size(72, 32);
            this.lblDisplayWaterfallAverageTime.TabIndex = 70;
            this.lblDisplayWaterfallAverageTime.Text = "Averaging Time (ms):";
            this.lblDisplayWaterfallAverageTime.Visible = false;
            // 
            // clrbtnWaterfallLow
            // 
            this.clrbtnWaterfallLow.Automatic = "Automatic";
            this.clrbtnWaterfallLow.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallLow.Image = null;
            this.clrbtnWaterfallLow.Location = new System.Drawing.Point(200, 16);
            this.clrbtnWaterfallLow.MoreColors = "More Colors...";
            this.clrbtnWaterfallLow.Name = "clrbtnWaterfallLow";
            this.clrbtnWaterfallLow.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallLow.TabIndex = 68;
            // 
            // lblDisplayWaterfallLowColor
            // 
            this.lblDisplayWaterfallLowColor.Image = null;
            this.lblDisplayWaterfallLowColor.Location = new System.Drawing.Point(136, 20);
            this.lblDisplayWaterfallLowColor.Name = "lblDisplayWaterfallLowColor";
            this.lblDisplayWaterfallLowColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallLowColor.TabIndex = 57;
            this.lblDisplayWaterfallLowColor.Text = "Low Color:";
            // 
            // lblDisplayWaterfallLowLevel
            // 
            this.lblDisplayWaterfallLowLevel.Image = null;
            this.lblDisplayWaterfallLowLevel.Location = new System.Drawing.Point(8, 20);
            this.lblDisplayWaterfallLowLevel.Name = "lblDisplayWaterfallLowLevel";
            this.lblDisplayWaterfallLowLevel.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallLowLevel.TabIndex = 3;
            this.lblDisplayWaterfallLowLevel.Text = "Low Level";
            // 
            // udDisplayWaterfallLowLevel
            // 
            this.udDisplayWaterfallLowLevel.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDisplayWaterfallLowLevel.Location = new System.Drawing.Point(72, 16);
            this.udDisplayWaterfallLowLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayWaterfallLowLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallLowLevel.Name = "udDisplayWaterfallLowLevel";
            this.udDisplayWaterfallLowLevel.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallLowLevel.TabIndex = 2;
            this.udDisplayWaterfallLowLevel.Value = new decimal(new int[] {
            110,
            0,
            0,
            -2147483648});
            // 
            // lblDisplayWaterfallHighLevel
            // 
            this.lblDisplayWaterfallHighLevel.Image = null;
            this.lblDisplayWaterfallHighLevel.Location = new System.Drawing.Point(8, 43);
            this.lblDisplayWaterfallHighLevel.Name = "lblDisplayWaterfallHighLevel";
            this.lblDisplayWaterfallHighLevel.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallHighLevel.TabIndex = 1;
            this.lblDisplayWaterfallHighLevel.Text = "High Level";
            // 
            // udDisplayWaterfallHighLevel
            // 
            this.udDisplayWaterfallHighLevel.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDisplayWaterfallHighLevel.Location = new System.Drawing.Point(72, 42);
            this.udDisplayWaterfallHighLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayWaterfallHighLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallHighLevel.Name = "udDisplayWaterfallHighLevel";
            this.udDisplayWaterfallHighLevel.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallHighLevel.TabIndex = 0;
            this.udDisplayWaterfallHighLevel.Value = new decimal(new int[] {
            70,
            0,
            0,
            -2147483648});
            // 
            // lblDisplayWaterfallMidColor
            // 
            this.lblDisplayWaterfallMidColor.Image = null;
            this.lblDisplayWaterfallMidColor.Location = new System.Drawing.Point(441, 209);
            this.lblDisplayWaterfallMidColor.Name = "lblDisplayWaterfallMidColor";
            this.lblDisplayWaterfallMidColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallMidColor.TabIndex = 76;
            this.lblDisplayWaterfallMidColor.Text = "Mid Color:";
            // 
            // lblDisplayWaterfallHighColor
            // 
            this.lblDisplayWaterfallHighColor.Image = null;
            this.lblDisplayWaterfallHighColor.Location = new System.Drawing.Point(441, 235);
            this.lblDisplayWaterfallHighColor.Name = "lblDisplayWaterfallHighColor";
            this.lblDisplayWaterfallHighColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallHighColor.TabIndex = 75;
            this.lblDisplayWaterfallHighColor.Text = "High Color:";
            // 
            // tpDisplayBottom
            // 
            this.tpDisplayBottom.BackColor = System.Drawing.SystemColors.Control;
            this.tpDisplayBottom.Controls.Add(this.grpRX2DisplayWaterfall);
            this.tpDisplayBottom.Controls.Add(this.grpRX2DisplaySpectrumGrid);
            this.tpDisplayBottom.Controls.Add(this.clrbtnRX2WaterfallMid);
            this.tpDisplayBottom.Controls.Add(this.grpRX2DisplayPolyPhase);
            this.tpDisplayBottom.Controls.Add(this.clrbtnRX2WaterfallHigh);
            this.tpDisplayBottom.Controls.Add(this.grpRX2DisplayAverage);
            this.tpDisplayBottom.Controls.Add(this.lblRX2DisplayWaterfallMidColor);
            this.tpDisplayBottom.Controls.Add(this.lblRX2DisplayWaterfallHighColor);
            this.tpDisplayBottom.Controls.Add(this.grpDisplayRX2Pan);
            this.tpDisplayBottom.Location = new System.Drawing.Point(4, 22);
            this.tpDisplayBottom.Name = "tpDisplayBottom";
            this.tpDisplayBottom.Padding = new System.Windows.Forms.Padding(3);
            this.tpDisplayBottom.Size = new System.Drawing.Size(576, 287);
            this.tpDisplayBottom.TabIndex = 2;
            this.tpDisplayBottom.Text = " RX 2";
            // 
            // grpRX2DisplayWaterfall
            // 
            this.grpRX2DisplayWaterfall.Controls.Add(this.chkRX2WaterfallAGC);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2WaterfallLevels);
            this.grpRX2DisplayWaterfall.Controls.Add(this.txtRX2WaterFallBandLevel);
            this.grpRX2DisplayWaterfall.Controls.Add(this.comboRX2ColorPalette);
            this.grpRX2DisplayWaterfall.Controls.Add(this.label21);
            this.grpRX2DisplayWaterfall.Controls.Add(this.udRX2DisplayWaterfallUpdatePeriod);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2DisplayWaterfallUpdatePeriod);
            this.grpRX2DisplayWaterfall.Controls.Add(this.udRX2DisplayWaterfallAvgTime);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2DisplayWaterfallAverageTime);
            this.grpRX2DisplayWaterfall.Controls.Add(this.clrbtnRX2WaterfallLow);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2DisplayWaterfallLowColor);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2DisplayWaterfallLowLevel);
            this.grpRX2DisplayWaterfall.Controls.Add(this.udRX2DisplayWaterfallLowLevel);
            this.grpRX2DisplayWaterfall.Controls.Add(this.lblRX2DisplayWaterfallHighLevel);
            this.grpRX2DisplayWaterfall.Controls.Add(this.udRX2DisplayWaterfallHighLevel);
            this.grpRX2DisplayWaterfall.Location = new System.Drawing.Point(296, 6);
            this.grpRX2DisplayWaterfall.Name = "grpRX2DisplayWaterfall";
            this.grpRX2DisplayWaterfall.Size = new System.Drawing.Size(256, 163);
            this.grpRX2DisplayWaterfall.TabIndex = 50;
            this.grpRX2DisplayWaterfall.TabStop = false;
            this.grpRX2DisplayWaterfall.Text = "Waterfall";
            // 
            // chkRX2WaterfallAGC
            // 
            this.chkRX2WaterfallAGC.AutoSize = true;
            this.chkRX2WaterfallAGC.Checked = true;
            this.chkRX2WaterfallAGC.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRX2WaterfallAGC.Image = null;
            this.chkRX2WaterfallAGC.Location = new System.Drawing.Point(139, 47);
            this.chkRX2WaterfallAGC.Name = "chkRX2WaterfallAGC";
            this.chkRX2WaterfallAGC.Size = new System.Drawing.Size(93, 17);
            this.chkRX2WaterfallAGC.TabIndex = 82;
            this.chkRX2WaterfallAGC.Text = "Waterfall AGC";
            this.chkRX2WaterfallAGC.UseVisualStyleBackColor = true;
            // 
            // lblRX2WaterfallLevels
            // 
            this.lblRX2WaterfallLevels.AutoSize = true;
            this.lblRX2WaterfallLevels.Location = new System.Drawing.Point(8, 139);
            this.lblRX2WaterfallLevels.Name = "lblRX2WaterfallLevels";
            this.lblRX2WaterfallLevels.Size = new System.Drawing.Size(134, 13);
            this.lblRX2WaterfallLevels.TabIndex = 80;
            this.lblRX2WaterfallLevels.Text = "Band for Low/High Levels:";
            // 
            // txtRX2WaterFallBandLevel
            // 
            this.txtRX2WaterFallBandLevel.Location = new System.Drawing.Point(148, 135);
            this.txtRX2WaterFallBandLevel.Name = "txtRX2WaterFallBandLevel";
            this.txtRX2WaterFallBandLevel.ReadOnly = true;
            this.txtRX2WaterFallBandLevel.Size = new System.Drawing.Size(94, 20);
            this.txtRX2WaterFallBandLevel.TabIndex = 79;
            this.txtRX2WaterFallBandLevel.Text = "Current Band";
            // 
            // comboRX2ColorPalette
            // 
            this.comboRX2ColorPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRX2ColorPalette.DropDownWidth = 48;
            this.comboRX2ColorPalette.Items.AddRange(new object[] {
            "enhanced",
            "Spectran",
            "BlackWhite",
            "LinLog",
            "LinRad",
            "LinAuto"});
            this.comboRX2ColorPalette.Location = new System.Drawing.Point(54, 75);
            this.comboRX2ColorPalette.Name = "comboRX2ColorPalette";
            this.comboRX2ColorPalette.Size = new System.Drawing.Size(72, 21);
            this.comboRX2ColorPalette.TabIndex = 74;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(8, 78);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(40, 13);
            this.label21.TabIndex = 73;
            this.label21.Text = "Palette";
            // 
            // udRX2DisplayWaterfallUpdatePeriod
            // 
            this.udRX2DisplayWaterfallUpdatePeriod.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(72, 102);
            this.udRX2DisplayWaterfallUpdatePeriod.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallUpdatePeriod.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallUpdatePeriod.Name = "udRX2DisplayWaterfallUpdatePeriod";
            this.udRX2DisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(48, 20);
            this.udRX2DisplayWaterfallUpdatePeriod.TabIndex = 71;
            this.udRX2DisplayWaterfallUpdatePeriod.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblRX2DisplayWaterfallUpdatePeriod
            // 
            this.lblRX2DisplayWaterfallUpdatePeriod.Image = null;
            this.lblRX2DisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(8, 102);
            this.lblRX2DisplayWaterfallUpdatePeriod.Name = "lblRX2DisplayWaterfallUpdatePeriod";
            this.lblRX2DisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(72, 32);
            this.lblRX2DisplayWaterfallUpdatePeriod.TabIndex = 72;
            this.lblRX2DisplayWaterfallUpdatePeriod.Text = "Update Period (ms):";
            // 
            // udRX2DisplayWaterfallAvgTime
            // 
            this.udRX2DisplayWaterfallAvgTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallAvgTime.Location = new System.Drawing.Point(200, 102);
            this.udRX2DisplayWaterfallAvgTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallAvgTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallAvgTime.Name = "udRX2DisplayWaterfallAvgTime";
            this.udRX2DisplayWaterfallAvgTime.Size = new System.Drawing.Size(48, 20);
            this.udRX2DisplayWaterfallAvgTime.TabIndex = 69;
            this.udRX2DisplayWaterfallAvgTime.Value = new decimal(new int[] {
            750,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallAvgTime.Visible = false;
            // 
            // lblRX2DisplayWaterfallAverageTime
            // 
            this.lblRX2DisplayWaterfallAverageTime.Image = null;
            this.lblRX2DisplayWaterfallAverageTime.Location = new System.Drawing.Point(136, 102);
            this.lblRX2DisplayWaterfallAverageTime.Name = "lblRX2DisplayWaterfallAverageTime";
            this.lblRX2DisplayWaterfallAverageTime.Size = new System.Drawing.Size(72, 32);
            this.lblRX2DisplayWaterfallAverageTime.TabIndex = 70;
            this.lblRX2DisplayWaterfallAverageTime.Text = "Averaging Time (ms):";
            this.lblRX2DisplayWaterfallAverageTime.Visible = false;
            // 
            // clrbtnRX2WaterfallLow
            // 
            this.clrbtnRX2WaterfallLow.Automatic = "Automatic";
            this.clrbtnRX2WaterfallLow.Color = System.Drawing.Color.Transparent;
            this.clrbtnRX2WaterfallLow.Image = null;
            this.clrbtnRX2WaterfallLow.Location = new System.Drawing.Point(200, 16);
            this.clrbtnRX2WaterfallLow.MoreColors = "More Colors...";
            this.clrbtnRX2WaterfallLow.Name = "clrbtnRX2WaterfallLow";
            this.clrbtnRX2WaterfallLow.Size = new System.Drawing.Size(40, 23);
            this.clrbtnRX2WaterfallLow.TabIndex = 68;
            // 
            // lblRX2DisplayWaterfallLowColor
            // 
            this.lblRX2DisplayWaterfallLowColor.Image = null;
            this.lblRX2DisplayWaterfallLowColor.Location = new System.Drawing.Point(136, 20);
            this.lblRX2DisplayWaterfallLowColor.Name = "lblRX2DisplayWaterfallLowColor";
            this.lblRX2DisplayWaterfallLowColor.Size = new System.Drawing.Size(64, 16);
            this.lblRX2DisplayWaterfallLowColor.TabIndex = 57;
            this.lblRX2DisplayWaterfallLowColor.Text = "Low Color:";
            // 
            // lblRX2DisplayWaterfallLowLevel
            // 
            this.lblRX2DisplayWaterfallLowLevel.Image = null;
            this.lblRX2DisplayWaterfallLowLevel.Location = new System.Drawing.Point(8, 20);
            this.lblRX2DisplayWaterfallLowLevel.Name = "lblRX2DisplayWaterfallLowLevel";
            this.lblRX2DisplayWaterfallLowLevel.Size = new System.Drawing.Size(64, 16);
            this.lblRX2DisplayWaterfallLowLevel.TabIndex = 3;
            this.lblRX2DisplayWaterfallLowLevel.Text = "Low Level";
            // 
            // udRX2DisplayWaterfallLowLevel
            // 
            this.udRX2DisplayWaterfallLowLevel.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallLowLevel.Location = new System.Drawing.Point(72, 16);
            this.udRX2DisplayWaterfallLowLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallLowLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udRX2DisplayWaterfallLowLevel.Name = "udRX2DisplayWaterfallLowLevel";
            this.udRX2DisplayWaterfallLowLevel.Size = new System.Drawing.Size(48, 20);
            this.udRX2DisplayWaterfallLowLevel.TabIndex = 2;
            this.udRX2DisplayWaterfallLowLevel.Value = new decimal(new int[] {
            110,
            0,
            0,
            -2147483648});
            // 
            // lblRX2DisplayWaterfallHighLevel
            // 
            this.lblRX2DisplayWaterfallHighLevel.Image = null;
            this.lblRX2DisplayWaterfallHighLevel.Location = new System.Drawing.Point(8, 43);
            this.lblRX2DisplayWaterfallHighLevel.Name = "lblRX2DisplayWaterfallHighLevel";
            this.lblRX2DisplayWaterfallHighLevel.Size = new System.Drawing.Size(64, 16);
            this.lblRX2DisplayWaterfallHighLevel.TabIndex = 1;
            this.lblRX2DisplayWaterfallHighLevel.Text = "High Level";
            // 
            // udRX2DisplayWaterfallHighLevel
            // 
            this.udRX2DisplayWaterfallHighLevel.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallHighLevel.Location = new System.Drawing.Point(72, 42);
            this.udRX2DisplayWaterfallHighLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udRX2DisplayWaterfallHighLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udRX2DisplayWaterfallHighLevel.Name = "udRX2DisplayWaterfallHighLevel";
            this.udRX2DisplayWaterfallHighLevel.Size = new System.Drawing.Size(48, 20);
            this.udRX2DisplayWaterfallHighLevel.TabIndex = 0;
            this.udRX2DisplayWaterfallHighLevel.Value = new decimal(new int[] {
            70,
            0,
            0,
            -2147483648});
            // 
            // grpRX2DisplaySpectrumGrid
            // 
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.label16);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.txtRX2DisplayGridBandLevel);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.comboBoxTS1);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.labelTS133);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.udRX2DisplayGridStep);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.udRX2DisplayGridMin);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.udRX2DisplayGridMax);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.lblRX2DisplayGridStep);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.lblRX2DisplayGridMin);
            this.grpRX2DisplaySpectrumGrid.Controls.Add(this.lblRX2DisplayGridMax);
            this.grpRX2DisplaySpectrumGrid.Location = new System.Drawing.Point(132, 171);
            this.grpRX2DisplaySpectrumGrid.Name = "grpRX2DisplaySpectrumGrid";
            this.grpRX2DisplaySpectrumGrid.Size = new System.Drawing.Size(255, 110);
            this.grpRX2DisplaySpectrumGrid.TabIndex = 49;
            this.grpRX2DisplaySpectrumGrid.TabStop = false;
            this.grpRX2DisplaySpectrumGrid.Text = "Spectrum Grid";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(6, 84);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(129, 13);
            this.label16.TabIndex = 84;
            this.label16.Text = "Band for Max/Min Levels:";
            // 
            // txtRX2DisplayGridBandLevel
            // 
            this.txtRX2DisplayGridBandLevel.Location = new System.Drawing.Point(146, 80);
            this.txtRX2DisplayGridBandLevel.Name = "txtRX2DisplayGridBandLevel";
            this.txtRX2DisplayGridBandLevel.ReadOnly = true;
            this.txtRX2DisplayGridBandLevel.Size = new System.Drawing.Size(94, 20);
            this.txtRX2DisplayGridBandLevel.TabIndex = 83;
            this.txtRX2DisplayGridBandLevel.Text = "Current Band";
            // 
            // comboBoxTS1
            // 
            this.comboBoxTS1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTS1.DropDownWidth = 48;
            this.comboBoxTS1.Items.AddRange(new object[] {
            "Left",
            "Cntr",
            "Right",
            "Auto",
            "Off"});
            this.comboBoxTS1.Location = new System.Drawing.Point(148, 47);
            this.comboBoxTS1.Name = "comboBoxTS1";
            this.comboBoxTS1.Size = new System.Drawing.Size(56, 21);
            this.comboBoxTS1.TabIndex = 30;
            this.comboBoxTS1.Visible = false;
            // 
            // labelTS133
            // 
            this.labelTS133.Image = null;
            this.labelTS133.Location = new System.Drawing.Point(110, 50);
            this.labelTS133.Name = "labelTS133";
            this.labelTS133.Size = new System.Drawing.Size(40, 16);
            this.labelTS133.TabIndex = 29;
            this.labelTS133.Text = "Align:";
            this.labelTS133.Visible = false;
            // 
            // udRX2DisplayGridStep
            // 
            this.udRX2DisplayGridStep.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayGridStep.Location = new System.Drawing.Point(48, 46);
            this.udRX2DisplayGridStep.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udRX2DisplayGridStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayGridStep.Name = "udRX2DisplayGridStep";
            this.udRX2DisplayGridStep.Size = new System.Drawing.Size(56, 20);
            this.udRX2DisplayGridStep.TabIndex = 25;
            this.udRX2DisplayGridStep.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // udRX2DisplayGridMin
            // 
            this.udRX2DisplayGridMin.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udRX2DisplayGridMin.Location = new System.Drawing.Point(148, 18);
            this.udRX2DisplayGridMin.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udRX2DisplayGridMin.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udRX2DisplayGridMin.Name = "udRX2DisplayGridMin";
            this.udRX2DisplayGridMin.Size = new System.Drawing.Size(56, 20);
            this.udRX2DisplayGridMin.TabIndex = 24;
            this.udRX2DisplayGridMin.Value = new decimal(new int[] {
            150,
            0,
            0,
            -2147483648});
            // 
            // udRX2DisplayGridMax
            // 
            this.udRX2DisplayGridMax.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udRX2DisplayGridMax.Location = new System.Drawing.Point(48, 18);
            this.udRX2DisplayGridMax.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udRX2DisplayGridMax.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udRX2DisplayGridMax.Name = "udRX2DisplayGridMax";
            this.udRX2DisplayGridMax.Size = new System.Drawing.Size(56, 20);
            this.udRX2DisplayGridMax.TabIndex = 23;
            this.udRX2DisplayGridMax.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRX2DisplayGridStep
            // 
            this.lblRX2DisplayGridStep.Image = null;
            this.lblRX2DisplayGridStep.Location = new System.Drawing.Point(10, 48);
            this.lblRX2DisplayGridStep.Name = "lblRX2DisplayGridStep";
            this.lblRX2DisplayGridStep.Size = new System.Drawing.Size(32, 16);
            this.lblRX2DisplayGridStep.TabIndex = 28;
            this.lblRX2DisplayGridStep.Text = "Step:";
            // 
            // lblRX2DisplayGridMin
            // 
            this.lblRX2DisplayGridMin.Image = null;
            this.lblRX2DisplayGridMin.Location = new System.Drawing.Point(110, 20);
            this.lblRX2DisplayGridMin.Name = "lblRX2DisplayGridMin";
            this.lblRX2DisplayGridMin.Size = new System.Drawing.Size(32, 16);
            this.lblRX2DisplayGridMin.TabIndex = 27;
            this.lblRX2DisplayGridMin.Text = "Min:";
            // 
            // lblRX2DisplayGridMax
            // 
            this.lblRX2DisplayGridMax.Image = null;
            this.lblRX2DisplayGridMax.Location = new System.Drawing.Point(10, 20);
            this.lblRX2DisplayGridMax.Name = "lblRX2DisplayGridMax";
            this.lblRX2DisplayGridMax.Size = new System.Drawing.Size(32, 16);
            this.lblRX2DisplayGridMax.TabIndex = 26;
            this.lblRX2DisplayGridMax.Text = "Max:";
            // 
            // clrbtnRX2WaterfallMid
            // 
            this.clrbtnRX2WaterfallMid.Automatic = "Automatic";
            this.clrbtnRX2WaterfallMid.Color = System.Drawing.Color.Transparent;
            this.clrbtnRX2WaterfallMid.Image = null;
            this.clrbtnRX2WaterfallMid.Location = new System.Drawing.Point(527, 183);
            this.clrbtnRX2WaterfallMid.MoreColors = "More Colors...";
            this.clrbtnRX2WaterfallMid.Name = "clrbtnRX2WaterfallMid";
            this.clrbtnRX2WaterfallMid.Size = new System.Drawing.Size(40, 23);
            this.clrbtnRX2WaterfallMid.TabIndex = 78;
            // 
            // grpRX2DisplayPolyPhase
            // 
            this.grpRX2DisplayPolyPhase.Controls.Add(this.chkRX2SpectrumPolyphase);
            this.grpRX2DisplayPolyPhase.Location = new System.Drawing.Point(450, 237);
            this.grpRX2DisplayPolyPhase.Name = "grpRX2DisplayPolyPhase";
            this.grpRX2DisplayPolyPhase.Size = new System.Drawing.Size(120, 44);
            this.grpRX2DisplayPolyPhase.TabIndex = 48;
            this.grpRX2DisplayPolyPhase.TabStop = false;
            this.grpRX2DisplayPolyPhase.Text = "Polyphase FFT";
            this.grpRX2DisplayPolyPhase.Visible = false;
            // 
            // chkRX2SpectrumPolyphase
            // 
            this.chkRX2SpectrumPolyphase.Image = null;
            this.chkRX2SpectrumPolyphase.Location = new System.Drawing.Point(16, 18);
            this.chkRX2SpectrumPolyphase.Name = "chkRX2SpectrumPolyphase";
            this.chkRX2SpectrumPolyphase.Size = new System.Drawing.Size(64, 16);
            this.chkRX2SpectrumPolyphase.TabIndex = 39;
            this.chkRX2SpectrumPolyphase.Text = "Enable";
            // 
            // clrbtnRX2WaterfallHigh
            // 
            this.clrbtnRX2WaterfallHigh.Automatic = "Automatic";
            this.clrbtnRX2WaterfallHigh.Color = System.Drawing.Color.Transparent;
            this.clrbtnRX2WaterfallHigh.Image = null;
            this.clrbtnRX2WaterfallHigh.Location = new System.Drawing.Point(527, 211);
            this.clrbtnRX2WaterfallHigh.MoreColors = "More Colors...";
            this.clrbtnRX2WaterfallHigh.Name = "clrbtnRX2WaterfallHigh";
            this.clrbtnRX2WaterfallHigh.Size = new System.Drawing.Size(40, 23);
            this.clrbtnRX2WaterfallHigh.TabIndex = 77;
            // 
            // grpRX2DisplayAverage
            // 
            this.grpRX2DisplayAverage.Controls.Add(this.radRX2DispLowNoiseFloor);
            this.grpRX2DisplayAverage.Controls.Add(this.radRX2DispWindowLinear);
            this.grpRX2DisplayAverage.Controls.Add(this.radRX2DispWeightedLinear);
            this.grpRX2DisplayAverage.Controls.Add(this.radRX2DispWindowLog);
            this.grpRX2DisplayAverage.Controls.Add(this.radRX2DispWeightedLog);
            this.grpRX2DisplayAverage.Controls.Add(this.udRX2DisplayAVGTime);
            this.grpRX2DisplayAverage.Controls.Add(this.labelTS143);
            this.grpRX2DisplayAverage.Location = new System.Drawing.Point(6, 140);
            this.grpRX2DisplayAverage.Name = "grpRX2DisplayAverage";
            this.grpRX2DisplayAverage.Size = new System.Drawing.Size(120, 141);
            this.grpRX2DisplayAverage.TabIndex = 47;
            this.grpRX2DisplayAverage.TabStop = false;
            this.grpRX2DisplayAverage.Text = "Averaging";
            // 
            // radRX2DispLowNoiseFloor
            // 
            this.radRX2DispLowNoiseFloor.AutoSize = true;
            this.radRX2DispLowNoiseFloor.Image = null;
            this.radRX2DispLowNoiseFloor.Location = new System.Drawing.Point(6, 120);
            this.radRX2DispLowNoiseFloor.Name = "radRX2DispLowNoiseFloor";
            this.radRX2DispLowNoiseFloor.Size = new System.Drawing.Size(101, 17);
            this.radRX2DispLowNoiseFloor.TabIndex = 12;
            this.radRX2DispLowNoiseFloor.Text = "Low Noise Floor";
            this.radRX2DispLowNoiseFloor.UseVisualStyleBackColor = true;
            // 
            // radRX2DispWindowLinear
            // 
            this.radRX2DispWindowLinear.AutoSize = true;
            this.radRX2DispWindowLinear.Image = null;
            this.radRX2DispWindowLinear.Location = new System.Drawing.Point(6, 100);
            this.radRX2DispWindowLinear.Name = "radRX2DispWindowLinear";
            this.radRX2DispWindowLinear.Size = new System.Drawing.Size(102, 17);
            this.radRX2DispWindowLinear.TabIndex = 11;
            this.radRX2DispWindowLinear.Text = "Window - Linear";
            this.radRX2DispWindowLinear.UseVisualStyleBackColor = true;
            // 
            // radRX2DispWeightedLinear
            // 
            this.radRX2DispWeightedLinear.AutoSize = true;
            this.radRX2DispWeightedLinear.Image = null;
            this.radRX2DispWeightedLinear.Location = new System.Drawing.Point(6, 80);
            this.radRX2DispWeightedLinear.Name = "radRX2DispWeightedLinear";
            this.radRX2DispWeightedLinear.Size = new System.Drawing.Size(109, 17);
            this.radRX2DispWeightedLinear.TabIndex = 10;
            this.radRX2DispWeightedLinear.Text = "Weighted - Linear";
            this.radRX2DispWeightedLinear.UseVisualStyleBackColor = true;
            // 
            // radRX2DispWindowLog
            // 
            this.radRX2DispWindowLog.AutoSize = true;
            this.radRX2DispWindowLog.Image = null;
            this.radRX2DispWindowLog.Location = new System.Drawing.Point(6, 60);
            this.radRX2DispWindowLog.Name = "radRX2DispWindowLog";
            this.radRX2DispWindowLog.Size = new System.Drawing.Size(91, 17);
            this.radRX2DispWindowLog.TabIndex = 9;
            this.radRX2DispWindowLog.Text = "Window - Log";
            this.radRX2DispWindowLog.UseVisualStyleBackColor = true;
            // 
            // radRX2DispWeightedLog
            // 
            this.radRX2DispWeightedLog.AutoSize = true;
            this.radRX2DispWeightedLog.Checked = true;
            this.radRX2DispWeightedLog.Image = null;
            this.radRX2DispWeightedLog.Location = new System.Drawing.Point(6, 40);
            this.radRX2DispWeightedLog.Name = "radRX2DispWeightedLog";
            this.radRX2DispWeightedLog.Size = new System.Drawing.Size(98, 17);
            this.radRX2DispWeightedLog.TabIndex = 8;
            this.radRX2DispWeightedLog.TabStop = true;
            this.radRX2DispWeightedLog.Text = "Weighted - Log";
            this.radRX2DispWeightedLog.UseVisualStyleBackColor = true;
            // 
            // udRX2DisplayAVGTime
            // 
            this.udRX2DisplayAVGTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayAVGTime.Location = new System.Drawing.Point(64, 18);
            this.udRX2DisplayAVGTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udRX2DisplayAVGTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRX2DisplayAVGTime.Name = "udRX2DisplayAVGTime";
            this.udRX2DisplayAVGTime.Size = new System.Drawing.Size(48, 20);
            this.udRX2DisplayAVGTime.TabIndex = 2;
            this.udRX2DisplayAVGTime.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // labelTS143
            // 
            this.labelTS143.Image = null;
            this.labelTS143.Location = new System.Drawing.Point(8, 18);
            this.labelTS143.Name = "labelTS143";
            this.labelTS143.Size = new System.Drawing.Size(64, 23);
            this.labelTS143.TabIndex = 3;
            this.labelTS143.Text = "Time (ms):";
            // 
            // lblRX2DisplayWaterfallMidColor
            // 
            this.lblRX2DisplayWaterfallMidColor.Image = null;
            this.lblRX2DisplayWaterfallMidColor.Location = new System.Drawing.Point(463, 186);
            this.lblRX2DisplayWaterfallMidColor.Name = "lblRX2DisplayWaterfallMidColor";
            this.lblRX2DisplayWaterfallMidColor.Size = new System.Drawing.Size(64, 16);
            this.lblRX2DisplayWaterfallMidColor.TabIndex = 76;
            this.lblRX2DisplayWaterfallMidColor.Text = "Mid Color:";
            // 
            // lblRX2DisplayWaterfallHighColor
            // 
            this.lblRX2DisplayWaterfallHighColor.Image = null;
            this.lblRX2DisplayWaterfallHighColor.Location = new System.Drawing.Point(463, 212);
            this.lblRX2DisplayWaterfallHighColor.Name = "lblRX2DisplayWaterfallHighColor";
            this.lblRX2DisplayWaterfallHighColor.Size = new System.Drawing.Size(64, 16);
            this.lblRX2DisplayWaterfallHighColor.TabIndex = 75;
            this.lblRX2DisplayWaterfallHighColor.Text = "High Color:";
            // 
            // grpDisplayRX2Pan
            // 
            this.grpDisplayRX2Pan.Controls.Add(this.comboRX2DispWinType);
            this.grpDisplayRX2Pan.Controls.Add(this.labelTS150);
            this.grpDisplayRX2Pan.Controls.Add(this.labelTS149);
            this.grpDisplayRX2Pan.Controls.Add(this.labelTS148);
            this.grpDisplayRX2Pan.Controls.Add(this.lblRX2DisplayBinWidth);
            this.grpDisplayRX2Pan.Controls.Add(this.labelTS140);
            this.grpDisplayRX2Pan.Controls.Add(this.labelTS141);
            this.grpDisplayRX2Pan.Controls.Add(this.tbRX2DisplayFFTSize);
            this.grpDisplayRX2Pan.Location = new System.Drawing.Point(6, 6);
            this.grpDisplayRX2Pan.Name = "grpDisplayRX2Pan";
            this.grpDisplayRX2Pan.Size = new System.Drawing.Size(260, 128);
            this.grpDisplayRX2Pan.TabIndex = 46;
            this.grpDisplayRX2Pan.TabStop = false;
            this.grpDisplayRX2Pan.Text = "Fast Fourier Transform";
            // 
            // comboRX2DispWinType
            // 
            this.comboRX2DispWinType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRX2DispWinType.FormattingEnabled = true;
            this.comboRX2DispWinType.Items.AddRange(new object[] {
            "Rectangular",
            "Blackman-Harris",
            "Hann",
            "Flat-Top",
            "Hamming",
            "Kaiser"});
            this.comboRX2DispWinType.Location = new System.Drawing.Point(83, 101);
            this.comboRX2DispWinType.Name = "comboRX2DispWinType";
            this.comboRX2DispWinType.Size = new System.Drawing.Size(121, 21);
            this.comboRX2DispWinType.TabIndex = 57;
            // 
            // labelTS150
            // 
            this.labelTS150.AutoSize = true;
            this.labelTS150.Image = null;
            this.labelTS150.Location = new System.Drawing.Point(6, 101);
            this.labelTS150.Name = "labelTS150";
            this.labelTS150.Size = new System.Drawing.Size(46, 13);
            this.labelTS150.TabIndex = 56;
            this.labelTS150.Text = "Window";
            // 
            // labelTS149
            // 
            this.labelTS149.AutoSize = true;
            this.labelTS149.Image = null;
            this.labelTS149.Location = new System.Drawing.Point(227, 41);
            this.labelTS149.Name = "labelTS149";
            this.labelTS149.Size = new System.Drawing.Size(27, 13);
            this.labelTS149.TabIndex = 53;
            this.labelTS149.Text = "Max";
            // 
            // labelTS148
            // 
            this.labelTS148.AutoSize = true;
            this.labelTS148.Image = null;
            this.labelTS148.Location = new System.Drawing.Point(6, 41);
            this.labelTS148.Name = "labelTS148";
            this.labelTS148.Size = new System.Drawing.Size(24, 13);
            this.labelTS148.TabIndex = 52;
            this.labelTS148.Text = "Min";
            // 
            // lblRX2DisplayBinWidth
            // 
            this.lblRX2DisplayBinWidth.AutoSize = true;
            this.lblRX2DisplayBinWidth.BackColor = System.Drawing.Color.Bisque;
            this.lblRX2DisplayBinWidth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRX2DisplayBinWidth.Image = null;
            this.lblRX2DisplayBinWidth.Location = new System.Drawing.Point(87, 79);
            this.lblRX2DisplayBinWidth.MinimumSize = new System.Drawing.Size(35, 0);
            this.lblRX2DisplayBinWidth.Name = "lblRX2DisplayBinWidth";
            this.lblRX2DisplayBinWidth.Size = new System.Drawing.Size(36, 15);
            this.lblRX2DisplayBinWidth.TabIndex = 51;
            this.lblRX2DisplayBinWidth.Text = "0.000";
            // 
            // labelTS140
            // 
            this.labelTS140.AutoSize = true;
            this.labelTS140.Image = null;
            this.labelTS140.Location = new System.Drawing.Point(6, 79);
            this.labelTS140.Name = "labelTS140";
            this.labelTS140.Size = new System.Drawing.Size(75, 13);
            this.labelTS140.TabIndex = 50;
            this.labelTS140.Text = "Bin Width (Hz)";
            // 
            // labelTS141
            // 
            this.labelTS141.AutoSize = true;
            this.labelTS141.Image = null;
            this.labelTS141.Location = new System.Drawing.Point(118, 13);
            this.labelTS141.Name = "labelTS141";
            this.labelTS141.Size = new System.Drawing.Size(27, 13);
            this.labelTS141.TabIndex = 49;
            this.labelTS141.Text = "Size";
            // 
            // tbRX2DisplayFFTSize
            // 
            this.tbRX2DisplayFFTSize.AutoSize = false;
            this.tbRX2DisplayFFTSize.BackColor = System.Drawing.Color.Black;
            this.tbRX2DisplayFFTSize.LargeChange = 1;
            this.tbRX2DisplayFFTSize.Location = new System.Drawing.Point(36, 32);
            this.tbRX2DisplayFFTSize.Maximum = 6;
            this.tbRX2DisplayFFTSize.Name = "tbRX2DisplayFFTSize";
            this.tbRX2DisplayFFTSize.Size = new System.Drawing.Size(185, 32);
            this.tbRX2DisplayFFTSize.TabIndex = 48;
            // 
            // tpDisplayTransmit
            // 
            this.tpDisplayTransmit.BackColor = System.Drawing.SystemColors.Control;
            this.tpDisplayTransmit.Controls.Add(this.grpTXSpectrumGrid);
            this.tpDisplayTransmit.Location = new System.Drawing.Point(4, 22);
            this.tpDisplayTransmit.Name = "tpDisplayTransmit";
            this.tpDisplayTransmit.Size = new System.Drawing.Size(576, 287);
            this.tpDisplayTransmit.TabIndex = 3;
            this.tpDisplayTransmit.Text = "  TX";
            // 
            // grpTXSpectrumGrid
            // 
            this.grpTXSpectrumGrid.Controls.Add(this.chkTXGridControl);
            this.grpTXSpectrumGrid.Controls.Add(this.chkTXPanFill);
            this.grpTXSpectrumGrid.Controls.Add(this.comboTXLabelAlign);
            this.grpTXSpectrumGrid.Controls.Add(this.lblTXAlign);
            this.grpTXSpectrumGrid.Controls.Add(this.udTXGridStep);
            this.grpTXSpectrumGrid.Controls.Add(this.udTXGridMin);
            this.grpTXSpectrumGrid.Controls.Add(this.udTXGridMax);
            this.grpTXSpectrumGrid.Controls.Add(this.lblTXGridStep);
            this.grpTXSpectrumGrid.Controls.Add(this.lblTXGridMin);
            this.grpTXSpectrumGrid.Controls.Add(this.lblTXGridMax);
            this.grpTXSpectrumGrid.Location = new System.Drawing.Point(20, 5);
            this.grpTXSpectrumGrid.Name = "grpTXSpectrumGrid";
            this.grpTXSpectrumGrid.Size = new System.Drawing.Size(112, 216);
            this.grpTXSpectrumGrid.TabIndex = 81;
            this.grpTXSpectrumGrid.TabStop = false;
            this.grpTXSpectrumGrid.Text = "TX Grid Scale";
            // 
            // chkTXGridControl
            // 
            this.chkTXGridControl.Checked = true;
            this.chkTXGridControl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTXGridControl.Image = null;
            this.chkTXGridControl.Location = new System.Drawing.Point(8, 161);
            this.chkTXGridControl.Name = "chkTXGridControl";
            this.chkTXGridControl.Size = new System.Drawing.Size(98, 16);
            this.chkTXGridControl.TabIndex = 83;
            this.chkTXGridControl.Text = "Display Grid";
            // 
            // chkTXPanFill
            // 
            this.chkTXPanFill.Checked = true;
            this.chkTXPanFill.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTXPanFill.Enabled = false;
            this.chkTXPanFill.Image = null;
            this.chkTXPanFill.Location = new System.Drawing.Point(8, 139);
            this.chkTXPanFill.Name = "chkTXPanFill";
            this.chkTXPanFill.Size = new System.Drawing.Size(100, 16);
            this.chkTXPanFill.TabIndex = 41;
            this.chkTXPanFill.Text = "Fill Panadapter";
            // 
            // comboTXLabelAlign
            // 
            this.comboTXLabelAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTXLabelAlign.DropDownWidth = 48;
            this.comboTXLabelAlign.Items.AddRange(new object[] {
            "Left",
            "Cntr",
            "Right",
            "Auto",
            "Off"});
            this.comboTXLabelAlign.Location = new System.Drawing.Point(48, 96);
            this.comboTXLabelAlign.Name = "comboTXLabelAlign";
            this.comboTXLabelAlign.Size = new System.Drawing.Size(56, 21);
            this.comboTXLabelAlign.TabIndex = 30;
            // 
            // lblTXAlign
            // 
            this.lblTXAlign.Image = null;
            this.lblTXAlign.Location = new System.Drawing.Point(8, 96);
            this.lblTXAlign.Name = "lblTXAlign";
            this.lblTXAlign.Size = new System.Drawing.Size(40, 16);
            this.lblTXAlign.TabIndex = 29;
            this.lblTXAlign.Text = "Align:";
            // 
            // udTXGridStep
            // 
            this.udTXGridStep.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udTXGridStep.Location = new System.Drawing.Point(48, 72);
            this.udTXGridStep.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udTXGridStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udTXGridStep.Name = "udTXGridStep";
            this.udTXGridStep.Size = new System.Drawing.Size(56, 20);
            this.udTXGridStep.TabIndex = 25;
            this.udTXGridStep.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // udTXGridMin
            // 
            this.udTXGridMin.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udTXGridMin.Location = new System.Drawing.Point(48, 48);
            this.udTXGridMin.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udTXGridMin.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udTXGridMin.Name = "udTXGridMin";
            this.udTXGridMin.Size = new System.Drawing.Size(56, 20);
            this.udTXGridMin.TabIndex = 24;
            this.udTXGridMin.Value = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            // 
            // udTXGridMax
            // 
            this.udTXGridMax.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udTXGridMax.Location = new System.Drawing.Point(48, 24);
            this.udTXGridMax.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udTXGridMax.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udTXGridMax.Name = "udTXGridMax";
            this.udTXGridMax.Size = new System.Drawing.Size(56, 20);
            this.udTXGridMax.TabIndex = 23;
            this.udTXGridMax.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblTXGridStep
            // 
            this.lblTXGridStep.Image = null;
            this.lblTXGridStep.Location = new System.Drawing.Point(8, 72);
            this.lblTXGridStep.Name = "lblTXGridStep";
            this.lblTXGridStep.Size = new System.Drawing.Size(32, 16);
            this.lblTXGridStep.TabIndex = 28;
            this.lblTXGridStep.Text = "Step:";
            // 
            // lblTXGridMin
            // 
            this.lblTXGridMin.Image = null;
            this.lblTXGridMin.Location = new System.Drawing.Point(8, 48);
            this.lblTXGridMin.Name = "lblTXGridMin";
            this.lblTXGridMin.Size = new System.Drawing.Size(32, 16);
            this.lblTXGridMin.TabIndex = 27;
            this.lblTXGridMin.Text = "Min:";
            // 
            // lblTXGridMax
            // 
            this.lblTXGridMax.Image = null;
            this.lblTXGridMax.Location = new System.Drawing.Point(8, 24);
            this.lblTXGridMax.Name = "lblTXGridMax";
            this.lblTXGridMax.Size = new System.Drawing.Size(32, 16);
            this.lblTXGridMax.TabIndex = 26;
            this.lblTXGridMax.Text = "Max:";
            // 
            // tpDSP
            // 
            this.tpDSP.Controls.Add(this.tcDSP);
            this.tpDSP.Location = new System.Drawing.Point(4, 22);
            this.tpDSP.Name = "tpDSP";
            this.tpDSP.Size = new System.Drawing.Size(584, 364);
            this.tpDSP.TabIndex = 1;
            this.tpDSP.Text = "DSP";
            // 
            // tcDSP
            // 
            this.tcDSP.Controls.Add(this.tpDSPOptions);
            this.tcDSP.Controls.Add(this.tpDSPKeyer);
            this.tcDSP.Controls.Add(this.tpDSPAGCALC);
            this.tcDSP.Controls.Add(this.tpDSPAMSAM);
            this.tcDSP.Controls.Add(this.tpDSPFM);
            this.tcDSP.Controls.Add(this.tpDSPAudio);
            this.tcDSP.Controls.Add(this.tpDSPNR);
            this.tcDSP.Location = new System.Drawing.Point(0, 0);
            this.tcDSP.Name = "tcDSP";
            this.tcDSP.SelectedIndex = 0;
            this.tcDSP.Size = new System.Drawing.Size(600, 344);
            this.tcDSP.TabIndex = 0;
            // 
            // tpDSPOptions
            // 
            this.tpDSPOptions.Controls.Add(this.grpDSPBufferSize);
            this.tpDSPOptions.Controls.Add(this.grpDSPNB);
            this.tpDSPOptions.Controls.Add(this.grpDSPWintype);
            this.tpDSPOptions.Location = new System.Drawing.Point(4, 22);
            this.tpDSPOptions.Name = "tpDSPOptions";
            this.tpDSPOptions.Size = new System.Drawing.Size(592, 318);
            this.tpDSPOptions.TabIndex = 2;
            this.tpDSPOptions.Text = "Options";
            // 
            // grpDSPBufferSize
            // 
            this.grpDSPBufferSize.Controls.Add(this.grpDSPBufDig);
            this.grpDSPBufferSize.Controls.Add(this.grpDSPBufCW);
            this.grpDSPBufferSize.Controls.Add(this.grpDSPBufPhone);
            this.grpDSPBufferSize.Location = new System.Drawing.Point(8, 8);
            this.grpDSPBufferSize.Name = "grpDSPBufferSize";
            this.grpDSPBufferSize.Size = new System.Drawing.Size(120, 248);
            this.grpDSPBufferSize.TabIndex = 37;
            this.grpDSPBufferSize.TabStop = false;
            this.grpDSPBufferSize.Text = "Buffer Size";
            // 
            // grpDSPBufDig
            // 
            this.grpDSPBufDig.Controls.Add(this.comboDSPDigTXBuf);
            this.grpDSPBufDig.Controls.Add(this.lblDSPDigBufferRX);
            this.grpDSPBufDig.Controls.Add(this.comboDSPDigRXBuf);
            this.grpDSPBufDig.Controls.Add(this.lblDSPDigBufferTX);
            this.grpDSPBufDig.Location = new System.Drawing.Point(8, 160);
            this.grpDSPBufDig.Name = "grpDSPBufDig";
            this.grpDSPBufDig.Size = new System.Drawing.Size(104, 72);
            this.grpDSPBufDig.TabIndex = 41;
            this.grpDSPBufDig.TabStop = false;
            this.grpDSPBufDig.Text = "Digital";
            // 
            // comboDSPDigTXBuf
            // 
            this.comboDSPDigTXBuf.DisplayMember = "2048";
            this.comboDSPDigTXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPDigTXBuf.DropDownWidth = 64;
            this.comboDSPDigTXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPDigTXBuf.Location = new System.Drawing.Point(32, 48);
            this.comboDSPDigTXBuf.Name = "comboDSPDigTXBuf";
            this.comboDSPDigTXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPDigTXBuf.TabIndex = 20;
            this.comboDSPDigTXBuf.ValueMember = "1024";
            // 
            // lblDSPDigBufferRX
            // 
            this.lblDSPDigBufferRX.Image = null;
            this.lblDSPDigBufferRX.Location = new System.Drawing.Point(8, 24);
            this.lblDSPDigBufferRX.Name = "lblDSPDigBufferRX";
            this.lblDSPDigBufferRX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPDigBufferRX.TabIndex = 19;
            this.lblDSPDigBufferRX.Text = "RX:";
            // 
            // comboDSPDigRXBuf
            // 
            this.comboDSPDigRXBuf.DisplayMember = "2048";
            this.comboDSPDigRXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPDigRXBuf.DropDownWidth = 64;
            this.comboDSPDigRXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPDigRXBuf.Location = new System.Drawing.Point(32, 24);
            this.comboDSPDigRXBuf.Name = "comboDSPDigRXBuf";
            this.comboDSPDigRXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPDigRXBuf.TabIndex = 18;
            this.comboDSPDigRXBuf.ValueMember = "1024";
            // 
            // lblDSPDigBufferTX
            // 
            this.lblDSPDigBufferTX.Image = null;
            this.lblDSPDigBufferTX.Location = new System.Drawing.Point(8, 48);
            this.lblDSPDigBufferTX.Name = "lblDSPDigBufferTX";
            this.lblDSPDigBufferTX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPDigBufferTX.TabIndex = 21;
            this.lblDSPDigBufferTX.Text = "TX:";
            // 
            // grpDSPBufCW
            // 
            this.grpDSPBufCW.Controls.Add(this.comboDSPCWTXBuf);
            this.grpDSPBufCW.Controls.Add(this.lblDSPCWBufferRX);
            this.grpDSPBufCW.Controls.Add(this.comboDSPCWRXBuf);
            this.grpDSPBufCW.Controls.Add(this.lblDSPCWBufferTX);
            this.grpDSPBufCW.Location = new System.Drawing.Point(8, 88);
            this.grpDSPBufCW.Name = "grpDSPBufCW";
            this.grpDSPBufCW.Size = new System.Drawing.Size(104, 72);
            this.grpDSPBufCW.TabIndex = 40;
            this.grpDSPBufCW.TabStop = false;
            this.grpDSPBufCW.Text = "CW";
            // 
            // comboDSPCWTXBuf
            // 
            this.comboDSPCWTXBuf.DisplayMember = "2048";
            this.comboDSPCWTXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPCWTXBuf.DropDownWidth = 64;
            this.comboDSPCWTXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPCWTXBuf.Location = new System.Drawing.Point(32, 48);
            this.comboDSPCWTXBuf.Name = "comboDSPCWTXBuf";
            this.comboDSPCWTXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPCWTXBuf.TabIndex = 20;
            this.comboDSPCWTXBuf.ValueMember = "1024";
            // 
            // lblDSPCWBufferRX
            // 
            this.lblDSPCWBufferRX.Image = null;
            this.lblDSPCWBufferRX.Location = new System.Drawing.Point(8, 24);
            this.lblDSPCWBufferRX.Name = "lblDSPCWBufferRX";
            this.lblDSPCWBufferRX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPCWBufferRX.TabIndex = 19;
            this.lblDSPCWBufferRX.Text = "RX:";
            // 
            // comboDSPCWRXBuf
            // 
            this.comboDSPCWRXBuf.DisplayMember = "2048";
            this.comboDSPCWRXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPCWRXBuf.DropDownWidth = 64;
            this.comboDSPCWRXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPCWRXBuf.Location = new System.Drawing.Point(32, 24);
            this.comboDSPCWRXBuf.Name = "comboDSPCWRXBuf";
            this.comboDSPCWRXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPCWRXBuf.TabIndex = 18;
            this.comboDSPCWRXBuf.ValueMember = "1024";
            // 
            // lblDSPCWBufferTX
            // 
            this.lblDSPCWBufferTX.Image = null;
            this.lblDSPCWBufferTX.Location = new System.Drawing.Point(8, 48);
            this.lblDSPCWBufferTX.Name = "lblDSPCWBufferTX";
            this.lblDSPCWBufferTX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPCWBufferTX.TabIndex = 21;
            this.lblDSPCWBufferTX.Text = "TX:";
            // 
            // grpDSPBufPhone
            // 
            this.grpDSPBufPhone.Controls.Add(this.comboDSPPhoneTXBuf);
            this.grpDSPBufPhone.Controls.Add(this.lblDSPPhoneBufferRX);
            this.grpDSPBufPhone.Controls.Add(this.comboDSPPhoneRXBuf);
            this.grpDSPBufPhone.Controls.Add(this.lblDSPPhoneBufferTX);
            this.grpDSPBufPhone.Location = new System.Drawing.Point(8, 16);
            this.grpDSPBufPhone.Name = "grpDSPBufPhone";
            this.grpDSPBufPhone.Size = new System.Drawing.Size(104, 72);
            this.grpDSPBufPhone.TabIndex = 39;
            this.grpDSPBufPhone.TabStop = false;
            this.grpDSPBufPhone.Text = "Phone";
            // 
            // comboDSPPhoneTXBuf
            // 
            this.comboDSPPhoneTXBuf.DisplayMember = "2048";
            this.comboDSPPhoneTXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPPhoneTXBuf.DropDownWidth = 64;
            this.comboDSPPhoneTXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPPhoneTXBuf.Location = new System.Drawing.Point(32, 48);
            this.comboDSPPhoneTXBuf.Name = "comboDSPPhoneTXBuf";
            this.comboDSPPhoneTXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPPhoneTXBuf.TabIndex = 20;
            this.comboDSPPhoneTXBuf.ValueMember = "1024";
            // 
            // lblDSPPhoneBufferRX
            // 
            this.lblDSPPhoneBufferRX.Image = null;
            this.lblDSPPhoneBufferRX.Location = new System.Drawing.Point(8, 24);
            this.lblDSPPhoneBufferRX.Name = "lblDSPPhoneBufferRX";
            this.lblDSPPhoneBufferRX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPPhoneBufferRX.TabIndex = 19;
            this.lblDSPPhoneBufferRX.Text = "RX:";
            // 
            // comboDSPPhoneRXBuf
            // 
            this.comboDSPPhoneRXBuf.DisplayMember = "4096";
            this.comboDSPPhoneRXBuf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPPhoneRXBuf.DropDownWidth = 64;
            this.comboDSPPhoneRXBuf.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048",
            "4096",
            "8192",
            "16384"});
            this.comboDSPPhoneRXBuf.Location = new System.Drawing.Point(32, 24);
            this.comboDSPPhoneRXBuf.Name = "comboDSPPhoneRXBuf";
            this.comboDSPPhoneRXBuf.Size = new System.Drawing.Size(64, 21);
            this.comboDSPPhoneRXBuf.TabIndex = 18;
            this.comboDSPPhoneRXBuf.ValueMember = "1024";
            // 
            // lblDSPPhoneBufferTX
            // 
            this.lblDSPPhoneBufferTX.Image = null;
            this.lblDSPPhoneBufferTX.Location = new System.Drawing.Point(8, 48);
            this.lblDSPPhoneBufferTX.Name = "lblDSPPhoneBufferTX";
            this.lblDSPPhoneBufferTX.Size = new System.Drawing.Size(24, 16);
            this.lblDSPPhoneBufferTX.TabIndex = 21;
            this.lblDSPPhoneBufferTX.Text = "TX:";
            // 
            // grpDSPNB
            // 
            this.grpDSPNB.Controls.Add(this.labelTS326);
            this.grpDSPNB.Controls.Add(this.comboDSPNOBmode);
            this.grpDSPNB.Controls.Add(this.labelTS154);
            this.grpDSPNB.Controls.Add(this.udDSPNBLag);
            this.grpDSPNB.Controls.Add(this.labelTS153);
            this.grpDSPNB.Controls.Add(this.udDSPNBLead);
            this.grpDSPNB.Controls.Add(this.labelTS152);
            this.grpDSPNB.Controls.Add(this.udDSPNBTransition);
            this.grpDSPNB.Controls.Add(this.labelTS151);
            this.grpDSPNB.Controls.Add(this.udDSPNB);
            this.grpDSPNB.Controls.Add(this.lblDSPNBThreshold);
            this.grpDSPNB.Location = new System.Drawing.Point(249, 8);
            this.grpDSPNB.Name = "grpDSPNB";
            this.grpDSPNB.Size = new System.Drawing.Size(109, 211);
            this.grpDSPNB.TabIndex = 35;
            this.grpDSPNB.TabStop = false;
            this.grpDSPNB.Text = "Noise Blanker";
            // 
            // labelTS326
            // 
            this.labelTS326.AutoSize = true;
            this.labelTS326.Image = null;
            this.labelTS326.Location = new System.Drawing.Point(6, 161);
            this.labelTS326.Name = "labelTS326";
            this.labelTS326.Size = new System.Drawing.Size(63, 13);
            this.labelTS326.TabIndex = 18;
            this.labelTS326.Text = "NB2 MODE";
            // 
            // comboDSPNOBmode
            // 
            this.comboDSPNOBmode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPNOBmode.FormattingEnabled = true;
            this.comboDSPNOBmode.Items.AddRange(new object[] {
            "Zero",
            "Sample & Hold",
            "Mean-Hold",
            "Hold & Sample",
            "Linear Interpolate"});
            this.comboDSPNOBmode.Location = new System.Drawing.Point(9, 180);
            this.comboDSPNOBmode.Name = "comboDSPNOBmode";
            this.comboDSPNOBmode.Size = new System.Drawing.Size(95, 21);
            this.comboDSPNOBmode.TabIndex = 17;
            // 
            // labelTS154
            // 
            this.labelTS154.AutoSize = true;
            this.labelTS154.Image = null;
            this.labelTS154.Location = new System.Drawing.Point(6, 58);
            this.labelTS154.Name = "labelTS154";
            this.labelTS154.Size = new System.Drawing.Size(65, 13);
            this.labelTS154.TabIndex = 16;
            this.labelTS154.Text = "TIMES (ms):";
            // 
            // udDSPNBLag
            // 
            this.udDSPNBLag.DecimalPlaces = 2;
            this.udDSPNBLag.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBLag.Location = new System.Drawing.Point(40, 127);
            this.udDSPNBLag.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            65536});
            this.udDSPNBLag.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBLag.Name = "udDSPNBLag";
            this.udDSPNBLag.Size = new System.Drawing.Size(64, 20);
            this.udDSPNBLag.TabIndex = 14;
            this.udDSPNBLag.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // labelTS153
            // 
            this.labelTS153.Image = null;
            this.labelTS153.Location = new System.Drawing.Point(6, 129);
            this.labelTS153.Name = "labelTS153";
            this.labelTS153.Size = new System.Drawing.Size(64, 16);
            this.labelTS153.TabIndex = 15;
            this.labelTS153.Text = "Lag";
            // 
            // udDSPNBLead
            // 
            this.udDSPNBLead.DecimalPlaces = 2;
            this.udDSPNBLead.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBLead.Location = new System.Drawing.Point(40, 103);
            this.udDSPNBLead.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            65536});
            this.udDSPNBLead.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBLead.Name = "udDSPNBLead";
            this.udDSPNBLead.Size = new System.Drawing.Size(64, 20);
            this.udDSPNBLead.TabIndex = 12;
            this.udDSPNBLead.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // labelTS152
            // 
            this.labelTS152.Image = null;
            this.labelTS152.Location = new System.Drawing.Point(6, 105);
            this.labelTS152.Name = "labelTS152";
            this.labelTS152.Size = new System.Drawing.Size(64, 16);
            this.labelTS152.TabIndex = 13;
            this.labelTS152.Text = "Lead";
            // 
            // udDSPNBTransition
            // 
            this.udDSPNBTransition.DecimalPlaces = 2;
            this.udDSPNBTransition.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBTransition.Location = new System.Drawing.Point(40, 77);
            this.udDSPNBTransition.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            65536});
            this.udDSPNBTransition.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.udDSPNBTransition.Name = "udDSPNBTransition";
            this.udDSPNBTransition.Size = new System.Drawing.Size(64, 20);
            this.udDSPNBTransition.TabIndex = 10;
            this.udDSPNBTransition.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // labelTS151
            // 
            this.labelTS151.Image = null;
            this.labelTS151.Location = new System.Drawing.Point(6, 79);
            this.labelTS151.Name = "labelTS151";
            this.labelTS151.Size = new System.Drawing.Size(64, 16);
            this.labelTS151.TabIndex = 11;
            this.labelTS151.Text = "Slew";
            // 
            // udDSPNB
            // 
            this.udDSPNB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB.Location = new System.Drawing.Point(64, 24);
            this.udDSPNB.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udDSPNB.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB.Name = "udDSPNB";
            this.udDSPNB.Size = new System.Drawing.Size(40, 20);
            this.udDSPNB.TabIndex = 0;
            this.udDSPNB.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblDSPNBThreshold
            // 
            this.lblDSPNBThreshold.Image = null;
            this.lblDSPNBThreshold.Location = new System.Drawing.Point(6, 26);
            this.lblDSPNBThreshold.Name = "lblDSPNBThreshold";
            this.lblDSPNBThreshold.Size = new System.Drawing.Size(64, 16);
            this.lblDSPNBThreshold.TabIndex = 9;
            this.lblDSPNBThreshold.Text = "Threshold";
            // 
            // grpDSPWintype
            // 
            this.grpDSPWintype.Controls.Add(this.labelTS144);
            this.grpDSPWintype.Controls.Add(this.labelTS302);
            this.grpDSPWintype.Controls.Add(this.comboDSPTxWindow);
            this.grpDSPWintype.Controls.Add(this.comboDSPRxWindow);
            this.grpDSPWintype.Location = new System.Drawing.Point(134, 8);
            this.grpDSPWintype.Name = "grpDSPWintype";
            this.grpDSPWintype.Size = new System.Drawing.Size(109, 85);
            this.grpDSPWintype.TabIndex = 34;
            this.grpDSPWintype.TabStop = false;
            this.grpDSPWintype.Text = "Filter Windows";
            // 
            // labelTS144
            // 
            this.labelTS144.Image = null;
            this.labelTS144.Location = new System.Drawing.Point(6, 25);
            this.labelTS144.Name = "labelTS144";
            this.labelTS144.Size = new System.Drawing.Size(24, 16);
            this.labelTS144.TabIndex = 22;
            this.labelTS144.Text = "RX";
            // 
            // labelTS302
            // 
            this.labelTS302.Image = null;
            this.labelTS302.Location = new System.Drawing.Point(6, 49);
            this.labelTS302.Name = "labelTS302";
            this.labelTS302.Size = new System.Drawing.Size(24, 16);
            this.labelTS302.TabIndex = 23;
            this.labelTS302.Text = "TX";
            // 
            // comboDSPTxWindow
            // 
            this.comboDSPTxWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPTxWindow.FormattingEnabled = true;
            this.comboDSPTxWindow.Items.AddRange(new object[] {
            "BH - 4",
            "BH - 7"});
            this.comboDSPTxWindow.Location = new System.Drawing.Point(36, 46);
            this.comboDSPTxWindow.Name = "comboDSPTxWindow";
            this.comboDSPTxWindow.Size = new System.Drawing.Size(67, 21);
            this.comboDSPTxWindow.TabIndex = 1;
            // 
            // comboDSPRxWindow
            // 
            this.comboDSPRxWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPRxWindow.FormattingEnabled = true;
            this.comboDSPRxWindow.Items.AddRange(new object[] {
            "BH - 4",
            "BH - 7"});
            this.comboDSPRxWindow.Location = new System.Drawing.Point(36, 22);
            this.comboDSPRxWindow.Name = "comboDSPRxWindow";
            this.comboDSPRxWindow.Size = new System.Drawing.Size(67, 21);
            this.comboDSPRxWindow.TabIndex = 0;
            // 
            // tpDSPKeyer
            // 
            this.tpDSPKeyer.Controls.Add(this.chkCWDisableUI);
            this.tpDSPKeyer.Controls.Add(this.grpKeyerConnections);
            this.tpDSPKeyer.Controls.Add(this.grpDSPCWPitch);
            this.tpDSPKeyer.Controls.Add(this.grpDSPKeyerOptions);
            this.tpDSPKeyer.Controls.Add(this.grpDSPKeyerSemiBreakIn);
            this.tpDSPKeyer.Location = new System.Drawing.Point(4, 22);
            this.tpDSPKeyer.Name = "tpDSPKeyer";
            this.tpDSPKeyer.Size = new System.Drawing.Size(592, 318);
            this.tpDSPKeyer.TabIndex = 0;
            this.tpDSPKeyer.Text = "CW";
            // 
            // chkCWDisableUI
            // 
            this.chkCWDisableUI.Checked = true;
            this.chkCWDisableUI.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCWDisableUI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWDisableUI.Image = null;
            this.chkCWDisableUI.Location = new System.Drawing.Point(161, 152);
            this.chkCWDisableUI.Name = "chkCWDisableUI";
            this.chkCWDisableUI.Size = new System.Drawing.Size(109, 32);
            this.chkCWDisableUI.TabIndex = 42;
            this.chkCWDisableUI.Text = "Disable UI MOX Changes";
            // 
            // grpKeyerConnections
            // 
            this.grpKeyerConnections.Controls.Add(this.comboKeyerConnKeyLine);
            this.grpKeyerConnections.Controls.Add(this.comboKeyerConnSecondary);
            this.grpKeyerConnections.Controls.Add(this.lblKeyerConnSecondary);
            this.grpKeyerConnections.Controls.Add(this.lblKeyerConnKeyLine);
            this.grpKeyerConnections.Controls.Add(this.comboKeyerConnPTTLine);
            this.grpKeyerConnections.Controls.Add(this.lblKeyerConnPrimary);
            this.grpKeyerConnections.Controls.Add(this.lblKeyerConnPTTLine);
            this.grpKeyerConnections.Controls.Add(this.comboKeyerConnPrimary);
            this.grpKeyerConnections.Location = new System.Drawing.Point(112, 8);
            this.grpKeyerConnections.Name = "grpKeyerConnections";
            this.grpKeyerConnections.Size = new System.Drawing.Size(176, 128);
            this.grpKeyerConnections.TabIndex = 40;
            this.grpKeyerConnections.TabStop = false;
            this.grpKeyerConnections.Text = "Connections";
            // 
            // comboKeyerConnKeyLine
            // 
            this.comboKeyerConnKeyLine.DisplayMember = "None";
            this.comboKeyerConnKeyLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKeyerConnKeyLine.DropDownWidth = 64;
            this.comboKeyerConnKeyLine.Items.AddRange(new object[] {
            "None",
            "DTR",
            "RTS"});
            this.comboKeyerConnKeyLine.Location = new System.Drawing.Point(104, 96);
            this.comboKeyerConnKeyLine.Name = "comboKeyerConnKeyLine";
            this.comboKeyerConnKeyLine.Size = new System.Drawing.Size(64, 21);
            this.comboKeyerConnKeyLine.TabIndex = 51;
            this.comboKeyerConnKeyLine.ValueMember = "None";
            this.comboKeyerConnKeyLine.Visible = false;
            // 
            // comboKeyerConnSecondary
            // 
            this.comboKeyerConnSecondary.DisplayMember = "None";
            this.comboKeyerConnSecondary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKeyerConnSecondary.DropDownWidth = 64;
            this.comboKeyerConnSecondary.Items.AddRange(new object[] {
            "None"});
            this.comboKeyerConnSecondary.Location = new System.Drawing.Point(104, 48);
            this.comboKeyerConnSecondary.Name = "comboKeyerConnSecondary";
            this.comboKeyerConnSecondary.Size = new System.Drawing.Size(64, 21);
            this.comboKeyerConnSecondary.TabIndex = 53;
            this.comboKeyerConnSecondary.ValueMember = "None";
            // 
            // lblKeyerConnSecondary
            // 
            this.lblKeyerConnSecondary.Image = null;
            this.lblKeyerConnSecondary.Location = new System.Drawing.Point(16, 48);
            this.lblKeyerConnSecondary.Name = "lblKeyerConnSecondary";
            this.lblKeyerConnSecondary.Size = new System.Drawing.Size(68, 16);
            this.lblKeyerConnSecondary.TabIndex = 52;
            this.lblKeyerConnSecondary.Text = "Secondary:";
            // 
            // lblKeyerConnKeyLine
            // 
            this.lblKeyerConnKeyLine.Image = null;
            this.lblKeyerConnKeyLine.Location = new System.Drawing.Point(16, 96);
            this.lblKeyerConnKeyLine.Name = "lblKeyerConnKeyLine";
            this.lblKeyerConnKeyLine.Size = new System.Drawing.Size(68, 16);
            this.lblKeyerConnKeyLine.TabIndex = 50;
            this.lblKeyerConnKeyLine.Text = "Key Line:";
            this.lblKeyerConnKeyLine.Visible = false;
            // 
            // comboKeyerConnPTTLine
            // 
            this.comboKeyerConnPTTLine.DisplayMember = "None";
            this.comboKeyerConnPTTLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKeyerConnPTTLine.DropDownWidth = 64;
            this.comboKeyerConnPTTLine.Items.AddRange(new object[] {
            "None",
            "DTR",
            "RTS"});
            this.comboKeyerConnPTTLine.Location = new System.Drawing.Point(104, 72);
            this.comboKeyerConnPTTLine.Name = "comboKeyerConnPTTLine";
            this.comboKeyerConnPTTLine.Size = new System.Drawing.Size(64, 21);
            this.comboKeyerConnPTTLine.TabIndex = 49;
            this.comboKeyerConnPTTLine.ValueMember = "None";
            this.comboKeyerConnPTTLine.Visible = false;
            // 
            // lblKeyerConnPrimary
            // 
            this.lblKeyerConnPrimary.Image = null;
            this.lblKeyerConnPrimary.Location = new System.Drawing.Point(16, 24);
            this.lblKeyerConnPrimary.Name = "lblKeyerConnPrimary";
            this.lblKeyerConnPrimary.Size = new System.Drawing.Size(88, 16);
            this.lblKeyerConnPrimary.TabIndex = 41;
            this.lblKeyerConnPrimary.Text = "Primary:";
            // 
            // lblKeyerConnPTTLine
            // 
            this.lblKeyerConnPTTLine.Image = null;
            this.lblKeyerConnPTTLine.Location = new System.Drawing.Point(16, 72);
            this.lblKeyerConnPTTLine.Name = "lblKeyerConnPTTLine";
            this.lblKeyerConnPTTLine.Size = new System.Drawing.Size(68, 16);
            this.lblKeyerConnPTTLine.TabIndex = 48;
            this.lblKeyerConnPTTLine.Text = "PTT Line:";
            this.lblKeyerConnPTTLine.Visible = false;
            // 
            // comboKeyerConnPrimary
            // 
            this.comboKeyerConnPrimary.DisplayMember = "LPT";
            this.comboKeyerConnPrimary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKeyerConnPrimary.DropDownWidth = 64;
            this.comboKeyerConnPrimary.Items.AddRange(new object[] {
            "Radio"});
            this.comboKeyerConnPrimary.Location = new System.Drawing.Point(104, 24);
            this.comboKeyerConnPrimary.Name = "comboKeyerConnPrimary";
            this.comboKeyerConnPrimary.Size = new System.Drawing.Size(64, 21);
            this.comboKeyerConnPrimary.TabIndex = 40;
            this.comboKeyerConnPrimary.ValueMember = "LPT";
            // 
            // grpDSPCWPitch
            // 
            this.grpDSPCWPitch.Controls.Add(this.lblDSPCWPitchFreq);
            this.grpDSPCWPitch.Controls.Add(this.udDSPCWPitch);
            this.grpDSPCWPitch.Location = new System.Drawing.Point(8, 8);
            this.grpDSPCWPitch.Name = "grpDSPCWPitch";
            this.grpDSPCWPitch.Size = new System.Drawing.Size(96, 57);
            this.grpDSPCWPitch.TabIndex = 39;
            this.grpDSPCWPitch.TabStop = false;
            this.grpDSPCWPitch.Text = "CW Pitch (Hz)";
            // 
            // lblDSPCWPitchFreq
            // 
            this.lblDSPCWPitchFreq.Image = null;
            this.lblDSPCWPitchFreq.Location = new System.Drawing.Point(8, 24);
            this.lblDSPCWPitchFreq.Name = "lblDSPCWPitchFreq";
            this.lblDSPCWPitchFreq.Size = new System.Drawing.Size(32, 16);
            this.lblDSPCWPitchFreq.TabIndex = 8;
            this.lblDSPCWPitchFreq.Text = "Freq:";
            // 
            // udDSPCWPitch
            // 
            this.udDSPCWPitch.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPCWPitch.Location = new System.Drawing.Point(40, 24);
            this.udDSPCWPitch.Maximum = new decimal(new int[] {
            2250,
            0,
            0,
            0});
            this.udDSPCWPitch.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDSPCWPitch.Name = "udDSPCWPitch";
            this.udDSPCWPitch.Size = new System.Drawing.Size(48, 20);
            this.udDSPCWPitch.TabIndex = 7;
            this.udDSPCWPitch.Value = new decimal(new int[] {
            600,
            0,
            0,
            0});
            // 
            // grpDSPKeyerOptions
            // 
            this.grpDSPKeyerOptions.Controls.Add(this.udCWKeyerWeight);
            this.grpDSPKeyerOptions.Controls.Add(this.chkDSPKeyerSidetone);
            this.grpDSPKeyerOptions.Controls.Add(this.chkStrictCharSpacing);
            this.grpDSPKeyerOptions.Controls.Add(this.chkCWKeyerMode);
            this.grpDSPKeyerOptions.Controls.Add(this.chkCWKeyerRevPdl);
            this.grpDSPKeyerOptions.Controls.Add(this.lblCWWeight);
            this.grpDSPKeyerOptions.Controls.Add(this.chkCWKeyerIambic);
            this.grpDSPKeyerOptions.Controls.Add(this.chkCWAutoSwitchMode);
            this.grpDSPKeyerOptions.Location = new System.Drawing.Point(296, 8);
            this.grpDSPKeyerOptions.Name = "grpDSPKeyerOptions";
            this.grpDSPKeyerOptions.Size = new System.Drawing.Size(142, 204);
            this.grpDSPKeyerOptions.TabIndex = 37;
            this.grpDSPKeyerOptions.TabStop = false;
            this.grpDSPKeyerOptions.Text = "Options";
            // 
            // udCWKeyerWeight
            // 
            this.udCWKeyerWeight.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udCWKeyerWeight.Location = new System.Drawing.Point(72, 178);
            this.udCWKeyerWeight.Maximum = new decimal(new int[] {
            66,
            0,
            0,
            0});
            this.udCWKeyerWeight.Minimum = new decimal(new int[] {
            33,
            0,
            0,
            0});
            this.udCWKeyerWeight.Name = "udCWKeyerWeight";
            this.udCWKeyerWeight.Size = new System.Drawing.Size(40, 20);
            this.udCWKeyerWeight.TabIndex = 40;
            this.udCWKeyerWeight.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // chkDSPKeyerSidetone
            // 
            this.chkDSPKeyerSidetone.Checked = true;
            this.chkDSPKeyerSidetone.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDSPKeyerSidetone.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDSPKeyerSidetone.Image = null;
            this.chkDSPKeyerSidetone.Location = new System.Drawing.Point(16, 48);
            this.chkDSPKeyerSidetone.Name = "chkDSPKeyerSidetone";
            this.chkDSPKeyerSidetone.Size = new System.Drawing.Size(113, 16);
            this.chkDSPKeyerSidetone.TabIndex = 47;
            this.chkDSPKeyerSidetone.Text = "Sidetone";
            // 
            // chkStrictCharSpacing
            // 
            this.chkStrictCharSpacing.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStrictCharSpacing.Image = null;
            this.chkStrictCharSpacing.Location = new System.Drawing.Point(16, 140);
            this.chkStrictCharSpacing.Name = "chkStrictCharSpacing";
            this.chkStrictCharSpacing.Size = new System.Drawing.Size(113, 16);
            this.chkStrictCharSpacing.TabIndex = 46;
            this.chkStrictCharSpacing.Text = "Strict Char Space";
            // 
            // chkCWKeyerMode
            // 
            this.chkCWKeyerMode.Checked = true;
            this.chkCWKeyerMode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCWKeyerMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWKeyerMode.Image = null;
            this.chkCWKeyerMode.Location = new System.Drawing.Point(16, 94);
            this.chkCWKeyerMode.Name = "chkCWKeyerMode";
            this.chkCWKeyerMode.Size = new System.Drawing.Size(96, 16);
            this.chkCWKeyerMode.TabIndex = 40;
            this.chkCWKeyerMode.Text = "Mode B";
            // 
            // chkCWKeyerRevPdl
            // 
            this.chkCWKeyerRevPdl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWKeyerRevPdl.Image = null;
            this.chkCWKeyerRevPdl.Location = new System.Drawing.Point(16, 72);
            this.chkCWKeyerRevPdl.Name = "chkCWKeyerRevPdl";
            this.chkCWKeyerRevPdl.Size = new System.Drawing.Size(113, 16);
            this.chkCWKeyerRevPdl.TabIndex = 38;
            this.chkCWKeyerRevPdl.Text = "Reverse Paddles";
            // 
            // lblCWWeight
            // 
            this.lblCWWeight.Image = null;
            this.lblCWWeight.Location = new System.Drawing.Point(13, 178);
            this.lblCWWeight.Name = "lblCWWeight";
            this.lblCWWeight.Size = new System.Drawing.Size(48, 16);
            this.lblCWWeight.TabIndex = 39;
            this.lblCWWeight.Text = "Weight:";
            // 
            // chkCWKeyerIambic
            // 
            this.chkCWKeyerIambic.Checked = true;
            this.chkCWKeyerIambic.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCWKeyerIambic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWKeyerIambic.Image = null;
            this.chkCWKeyerIambic.Location = new System.Drawing.Point(16, 24);
            this.chkCWKeyerIambic.Name = "chkCWKeyerIambic";
            this.chkCWKeyerIambic.Size = new System.Drawing.Size(64, 16);
            this.chkCWKeyerIambic.TabIndex = 36;
            this.chkCWKeyerIambic.Text = "Iambic";
            // 
            // chkCWAutoSwitchMode
            // 
            this.chkCWAutoSwitchMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWAutoSwitchMode.Image = null;
            this.chkCWAutoSwitchMode.Location = new System.Drawing.Point(16, 116);
            this.chkCWAutoSwitchMode.Name = "chkCWAutoSwitchMode";
            this.chkCWAutoSwitchMode.Size = new System.Drawing.Size(109, 16);
            this.chkCWAutoSwitchMode.TabIndex = 41;
            this.chkCWAutoSwitchMode.Text = "Auto Mode Swch";
            // 
            // grpDSPKeyerSemiBreakIn
            // 
            this.grpDSPKeyerSemiBreakIn.Controls.Add(this.chkCWBreakInEnabled);
            this.grpDSPKeyerSemiBreakIn.Controls.Add(this.lblCWBreakInDelay);
            this.grpDSPKeyerSemiBreakIn.Controls.Add(this.udCWBreakInDelay);
            this.grpDSPKeyerSemiBreakIn.Location = new System.Drawing.Point(8, 136);
            this.grpDSPKeyerSemiBreakIn.Name = "grpDSPKeyerSemiBreakIn";
            this.grpDSPKeyerSemiBreakIn.Size = new System.Drawing.Size(136, 76);
            this.grpDSPKeyerSemiBreakIn.TabIndex = 38;
            this.grpDSPKeyerSemiBreakIn.TabStop = false;
            this.grpDSPKeyerSemiBreakIn.Text = "Break In";
            // 
            // chkCWBreakInEnabled
            // 
            this.chkCWBreakInEnabled.Checked = true;
            this.chkCWBreakInEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCWBreakInEnabled.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCWBreakInEnabled.Image = null;
            this.chkCWBreakInEnabled.Location = new System.Drawing.Point(16, 24);
            this.chkCWBreakInEnabled.Name = "chkCWBreakInEnabled";
            this.chkCWBreakInEnabled.Size = new System.Drawing.Size(80, 16);
            this.chkCWBreakInEnabled.TabIndex = 36;
            this.chkCWBreakInEnabled.Text = "Enabled";
            // 
            // lblCWBreakInDelay
            // 
            this.lblCWBreakInDelay.Image = null;
            this.lblCWBreakInDelay.Location = new System.Drawing.Point(8, 48);
            this.lblCWBreakInDelay.Name = "lblCWBreakInDelay";
            this.lblCWBreakInDelay.Size = new System.Drawing.Size(64, 16);
            this.lblCWBreakInDelay.TabIndex = 34;
            this.lblCWBreakInDelay.Text = "Delay (ms):";
            // 
            // udCWBreakInDelay
            // 
            this.udCWBreakInDelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udCWBreakInDelay.Location = new System.Drawing.Point(72, 48);
            this.udCWBreakInDelay.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udCWBreakInDelay.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udCWBreakInDelay.Name = "udCWBreakInDelay";
            this.udCWBreakInDelay.Size = new System.Drawing.Size(48, 20);
            this.udCWBreakInDelay.TabIndex = 35;
            this.udCWBreakInDelay.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // tpDSPAGCALC
            // 
            this.tpDSPAGCALC.Controls.Add(this.grpDSPLeveler);
            this.tpDSPAGCALC.Controls.Add(this.grpDSPALC);
            this.tpDSPAGCALC.Controls.Add(this.grpDSPAGC);
            this.tpDSPAGCALC.Location = new System.Drawing.Point(4, 22);
            this.tpDSPAGCALC.Name = "tpDSPAGCALC";
            this.tpDSPAGCALC.Size = new System.Drawing.Size(592, 318);
            this.tpDSPAGCALC.TabIndex = 3;
            this.tpDSPAGCALC.Text = "AGC/ALC";
            // 
            // grpDSPLeveler
            // 
            this.grpDSPLeveler.Controls.Add(this.chkDSPLevelerEnabled);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerHangThreshold);
            this.grpDSPLeveler.Controls.Add(this.udDSPLevelerHangTime);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerHangTime);
            this.grpDSPLeveler.Controls.Add(this.udDSPLevelerThreshold);
            this.grpDSPLeveler.Controls.Add(this.udDSPLevelerSlope);
            this.grpDSPLeveler.Controls.Add(this.udDSPLevelerDecay);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerSlope);
            this.grpDSPLeveler.Controls.Add(this.udDSPLevelerAttack);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerDecay);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerAttack);
            this.grpDSPLeveler.Controls.Add(this.lblDSPLevelerThreshold);
            this.grpDSPLeveler.Controls.Add(this.tbDSPLevelerHangThreshold);
            this.grpDSPLeveler.Location = new System.Drawing.Point(264, 8);
            this.grpDSPLeveler.Name = "grpDSPLeveler";
            this.grpDSPLeveler.Size = new System.Drawing.Size(144, 216);
            this.grpDSPLeveler.TabIndex = 39;
            this.grpDSPLeveler.TabStop = false;
            this.grpDSPLeveler.Text = "Leveler";
            // 
            // chkDSPLevelerEnabled
            // 
            this.chkDSPLevelerEnabled.Checked = true;
            this.chkDSPLevelerEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDSPLevelerEnabled.Image = null;
            this.chkDSPLevelerEnabled.Location = new System.Drawing.Point(16, 24);
            this.chkDSPLevelerEnabled.Name = "chkDSPLevelerEnabled";
            this.chkDSPLevelerEnabled.Size = new System.Drawing.Size(104, 16);
            this.chkDSPLevelerEnabled.TabIndex = 42;
            this.chkDSPLevelerEnabled.Text = "Enabled";
            // 
            // lblDSPLevelerHangThreshold
            // 
            this.lblDSPLevelerHangThreshold.Image = null;
            this.lblDSPLevelerHangThreshold.Location = new System.Drawing.Point(8, 168);
            this.lblDSPLevelerHangThreshold.Name = "lblDSPLevelerHangThreshold";
            this.lblDSPLevelerHangThreshold.Size = new System.Drawing.Size(88, 16);
            this.lblDSPLevelerHangThreshold.TabIndex = 41;
            this.lblDSPLevelerHangThreshold.Text = "Hang Threshold:";
            this.lblDSPLevelerHangThreshold.Visible = false;
            // 
            // udDSPLevelerHangTime
            // 
            this.udDSPLevelerHangTime.Enabled = false;
            this.udDSPLevelerHangTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerHangTime.Location = new System.Drawing.Point(88, 144);
            this.udDSPLevelerHangTime.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPLevelerHangTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPLevelerHangTime.Name = "udDSPLevelerHangTime";
            this.udDSPLevelerHangTime.Size = new System.Drawing.Size(48, 20);
            this.udDSPLevelerHangTime.TabIndex = 15;
            this.udDSPLevelerHangTime.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udDSPLevelerHangTime.Visible = false;
            // 
            // lblDSPLevelerHangTime
            // 
            this.lblDSPLevelerHangTime.Image = null;
            this.lblDSPLevelerHangTime.Location = new System.Drawing.Point(8, 144);
            this.lblDSPLevelerHangTime.Name = "lblDSPLevelerHangTime";
            this.lblDSPLevelerHangTime.Size = new System.Drawing.Size(72, 16);
            this.lblDSPLevelerHangTime.TabIndex = 14;
            this.lblDSPLevelerHangTime.Text = "Hang (ms):";
            this.lblDSPLevelerHangTime.Visible = false;
            // 
            // udDSPLevelerThreshold
            // 
            this.udDSPLevelerThreshold.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerThreshold.Location = new System.Drawing.Point(88, 72);
            this.udDSPLevelerThreshold.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.udDSPLevelerThreshold.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPLevelerThreshold.Name = "udDSPLevelerThreshold";
            this.udDSPLevelerThreshold.Size = new System.Drawing.Size(40, 20);
            this.udDSPLevelerThreshold.TabIndex = 6;
            this.udDSPLevelerThreshold.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // udDSPLevelerSlope
            // 
            this.udDSPLevelerSlope.Enabled = false;
            this.udDSPLevelerSlope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerSlope.Location = new System.Drawing.Point(88, 48);
            this.udDSPLevelerSlope.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDSPLevelerSlope.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPLevelerSlope.Name = "udDSPLevelerSlope";
            this.udDSPLevelerSlope.Size = new System.Drawing.Size(40, 20);
            this.udDSPLevelerSlope.TabIndex = 13;
            this.udDSPLevelerSlope.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPLevelerSlope.Visible = false;
            // 
            // udDSPLevelerDecay
            // 
            this.udDSPLevelerDecay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerDecay.Location = new System.Drawing.Point(88, 120);
            this.udDSPLevelerDecay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPLevelerDecay.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPLevelerDecay.Name = "udDSPLevelerDecay";
            this.udDSPLevelerDecay.Size = new System.Drawing.Size(48, 20);
            this.udDSPLevelerDecay.TabIndex = 12;
            this.udDSPLevelerDecay.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // lblDSPLevelerSlope
            // 
            this.lblDSPLevelerSlope.Enabled = false;
            this.lblDSPLevelerSlope.Image = null;
            this.lblDSPLevelerSlope.Location = new System.Drawing.Point(8, 48);
            this.lblDSPLevelerSlope.Name = "lblDSPLevelerSlope";
            this.lblDSPLevelerSlope.Size = new System.Drawing.Size(64, 16);
            this.lblDSPLevelerSlope.TabIndex = 11;
            this.lblDSPLevelerSlope.Text = "Slope (dB):";
            this.lblDSPLevelerSlope.Visible = false;
            // 
            // udDSPLevelerAttack
            // 
            this.udDSPLevelerAttack.Enabled = false;
            this.udDSPLevelerAttack.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerAttack.Location = new System.Drawing.Point(88, 96);
            this.udDSPLevelerAttack.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPLevelerAttack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPLevelerAttack.Name = "udDSPLevelerAttack";
            this.udDSPLevelerAttack.Size = new System.Drawing.Size(40, 20);
            this.udDSPLevelerAttack.TabIndex = 10;
            this.udDSPLevelerAttack.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.udDSPLevelerAttack.Visible = false;
            // 
            // lblDSPLevelerDecay
            // 
            this.lblDSPLevelerDecay.Image = null;
            this.lblDSPLevelerDecay.Location = new System.Drawing.Point(8, 120);
            this.lblDSPLevelerDecay.Name = "lblDSPLevelerDecay";
            this.lblDSPLevelerDecay.Size = new System.Drawing.Size(72, 16);
            this.lblDSPLevelerDecay.TabIndex = 9;
            this.lblDSPLevelerDecay.Text = "Decay (ms):";
            // 
            // lblDSPLevelerAttack
            // 
            this.lblDSPLevelerAttack.Image = null;
            this.lblDSPLevelerAttack.Location = new System.Drawing.Point(8, 96);
            this.lblDSPLevelerAttack.Name = "lblDSPLevelerAttack";
            this.lblDSPLevelerAttack.Size = new System.Drawing.Size(64, 16);
            this.lblDSPLevelerAttack.TabIndex = 8;
            this.lblDSPLevelerAttack.Text = "Attack (ms):";
            this.lblDSPLevelerAttack.Visible = false;
            // 
            // lblDSPLevelerThreshold
            // 
            this.lblDSPLevelerThreshold.Image = null;
            this.lblDSPLevelerThreshold.Location = new System.Drawing.Point(8, 72);
            this.lblDSPLevelerThreshold.Name = "lblDSPLevelerThreshold";
            this.lblDSPLevelerThreshold.Size = new System.Drawing.Size(88, 24);
            this.lblDSPLevelerThreshold.TabIndex = 7;
            this.lblDSPLevelerThreshold.Text = "Max.Gain (dB):";
            // 
            // tbDSPLevelerHangThreshold
            // 
            this.tbDSPLevelerHangThreshold.AutoSize = false;
            this.tbDSPLevelerHangThreshold.Enabled = false;
            this.tbDSPLevelerHangThreshold.LargeChange = 1;
            this.tbDSPLevelerHangThreshold.Location = new System.Drawing.Point(8, 184);
            this.tbDSPLevelerHangThreshold.Maximum = 100;
            this.tbDSPLevelerHangThreshold.Name = "tbDSPLevelerHangThreshold";
            this.tbDSPLevelerHangThreshold.Size = new System.Drawing.Size(128, 16);
            this.tbDSPLevelerHangThreshold.TabIndex = 40;
            this.tbDSPLevelerHangThreshold.TickFrequency = 10;
            this.tbDSPLevelerHangThreshold.Visible = false;
            // 
            // grpDSPALC
            // 
            this.grpDSPALC.Controls.Add(this.lblDSPALCHangThreshold);
            this.grpDSPALC.Controls.Add(this.tbDSPALCHangThreshold);
            this.grpDSPALC.Controls.Add(this.udDSPALCHangTime);
            this.grpDSPALC.Controls.Add(this.lblDSPALCHangTime);
            this.grpDSPALC.Controls.Add(this.udDSPALCThreshold);
            this.grpDSPALC.Controls.Add(this.udDSPALCSlope);
            this.grpDSPALC.Controls.Add(this.udDSPALCDecay);
            this.grpDSPALC.Controls.Add(this.lblDSPALCSlope);
            this.grpDSPALC.Controls.Add(this.udDSPALCAttack);
            this.grpDSPALC.Controls.Add(this.lblDSPALCDecay);
            this.grpDSPALC.Controls.Add(this.lblDSPALCAttack);
            this.grpDSPALC.Controls.Add(this.lblDSPALCThreshold);
            this.grpDSPALC.Location = new System.Drawing.Point(416, 8);
            this.grpDSPALC.Name = "grpDSPALC";
            this.grpDSPALC.Size = new System.Drawing.Size(144, 216);
            this.grpDSPALC.TabIndex = 38;
            this.grpDSPALC.TabStop = false;
            this.grpDSPALC.Text = "ALC";
            // 
            // lblDSPALCHangThreshold
            // 
            this.lblDSPALCHangThreshold.Image = null;
            this.lblDSPALCHangThreshold.Location = new System.Drawing.Point(8, 168);
            this.lblDSPALCHangThreshold.Name = "lblDSPALCHangThreshold";
            this.lblDSPALCHangThreshold.Size = new System.Drawing.Size(88, 16);
            this.lblDSPALCHangThreshold.TabIndex = 43;
            this.lblDSPALCHangThreshold.Text = "Hang Threshold:";
            this.lblDSPALCHangThreshold.Visible = false;
            // 
            // tbDSPALCHangThreshold
            // 
            this.tbDSPALCHangThreshold.AutoSize = false;
            this.tbDSPALCHangThreshold.Enabled = false;
            this.tbDSPALCHangThreshold.LargeChange = 1;
            this.tbDSPALCHangThreshold.Location = new System.Drawing.Point(8, 184);
            this.tbDSPALCHangThreshold.Maximum = 100;
            this.tbDSPALCHangThreshold.Name = "tbDSPALCHangThreshold";
            this.tbDSPALCHangThreshold.Size = new System.Drawing.Size(128, 16);
            this.tbDSPALCHangThreshold.TabIndex = 42;
            this.tbDSPALCHangThreshold.TickFrequency = 10;
            this.tbDSPALCHangThreshold.Visible = false;
            // 
            // udDSPALCHangTime
            // 
            this.udDSPALCHangTime.Enabled = false;
            this.udDSPALCHangTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCHangTime.Location = new System.Drawing.Point(88, 144);
            this.udDSPALCHangTime.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPALCHangTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPALCHangTime.Name = "udDSPALCHangTime";
            this.udDSPALCHangTime.Size = new System.Drawing.Size(48, 20);
            this.udDSPALCHangTime.TabIndex = 17;
            this.udDSPALCHangTime.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udDSPALCHangTime.Visible = false;
            // 
            // lblDSPALCHangTime
            // 
            this.lblDSPALCHangTime.Image = null;
            this.lblDSPALCHangTime.Location = new System.Drawing.Point(8, 144);
            this.lblDSPALCHangTime.Name = "lblDSPALCHangTime";
            this.lblDSPALCHangTime.Size = new System.Drawing.Size(72, 16);
            this.lblDSPALCHangTime.TabIndex = 16;
            this.lblDSPALCHangTime.Text = "Hang (ms):";
            this.lblDSPALCHangTime.Visible = false;
            // 
            // udDSPALCThreshold
            // 
            this.udDSPALCThreshold.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCThreshold.Location = new System.Drawing.Point(88, 72);
            this.udDSPALCThreshold.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPALCThreshold.Minimum = new decimal(new int[] {
            120,
            0,
            0,
            -2147483648});
            this.udDSPALCThreshold.Name = "udDSPALCThreshold";
            this.udDSPALCThreshold.Size = new System.Drawing.Size(48, 20);
            this.udDSPALCThreshold.TabIndex = 6;
            this.udDSPALCThreshold.Value = new decimal(new int[] {
            120,
            0,
            0,
            -2147483648});
            this.udDSPALCThreshold.Visible = false;
            // 
            // udDSPALCSlope
            // 
            this.udDSPALCSlope.Enabled = false;
            this.udDSPALCSlope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCSlope.Location = new System.Drawing.Point(88, 48);
            this.udDSPALCSlope.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDSPALCSlope.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPALCSlope.Name = "udDSPALCSlope";
            this.udDSPALCSlope.Size = new System.Drawing.Size(40, 20);
            this.udDSPALCSlope.TabIndex = 13;
            this.udDSPALCSlope.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPALCSlope.Visible = false;
            // 
            // udDSPALCDecay
            // 
            this.udDSPALCDecay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCDecay.Location = new System.Drawing.Point(88, 120);
            this.udDSPALCDecay.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udDSPALCDecay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCDecay.Name = "udDSPALCDecay";
            this.udDSPALCDecay.Size = new System.Drawing.Size(48, 20);
            this.udDSPALCDecay.TabIndex = 12;
            this.udDSPALCDecay.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblDSPALCSlope
            // 
            this.lblDSPALCSlope.Image = null;
            this.lblDSPALCSlope.Location = new System.Drawing.Point(8, 48);
            this.lblDSPALCSlope.Name = "lblDSPALCSlope";
            this.lblDSPALCSlope.Size = new System.Drawing.Size(64, 16);
            this.lblDSPALCSlope.TabIndex = 11;
            this.lblDSPALCSlope.Text = "Slope (dB):";
            this.lblDSPALCSlope.Visible = false;
            // 
            // udDSPALCAttack
            // 
            this.udDSPALCAttack.Enabled = false;
            this.udDSPALCAttack.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCAttack.Location = new System.Drawing.Point(88, 96);
            this.udDSPALCAttack.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPALCAttack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPALCAttack.Name = "udDSPALCAttack";
            this.udDSPALCAttack.Size = new System.Drawing.Size(40, 20);
            this.udDSPALCAttack.TabIndex = 10;
            this.udDSPALCAttack.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.udDSPALCAttack.Visible = false;
            // 
            // lblDSPALCDecay
            // 
            this.lblDSPALCDecay.Image = null;
            this.lblDSPALCDecay.Location = new System.Drawing.Point(8, 120);
            this.lblDSPALCDecay.Name = "lblDSPALCDecay";
            this.lblDSPALCDecay.Size = new System.Drawing.Size(72, 16);
            this.lblDSPALCDecay.TabIndex = 9;
            this.lblDSPALCDecay.Text = "Decay (ms):";
            // 
            // lblDSPALCAttack
            // 
            this.lblDSPALCAttack.Image = null;
            this.lblDSPALCAttack.Location = new System.Drawing.Point(8, 96);
            this.lblDSPALCAttack.Name = "lblDSPALCAttack";
            this.lblDSPALCAttack.Size = new System.Drawing.Size(64, 16);
            this.lblDSPALCAttack.TabIndex = 8;
            this.lblDSPALCAttack.Text = "Attack (ms):";
            this.lblDSPALCAttack.Visible = false;
            // 
            // lblDSPALCThreshold
            // 
            this.lblDSPALCThreshold.Image = null;
            this.lblDSPALCThreshold.Location = new System.Drawing.Point(8, 72);
            this.lblDSPALCThreshold.Name = "lblDSPALCThreshold";
            this.lblDSPALCThreshold.Size = new System.Drawing.Size(88, 24);
            this.lblDSPALCThreshold.TabIndex = 7;
            this.lblDSPALCThreshold.Text = "Neg. Gain (dB):";
            this.lblDSPALCThreshold.Visible = false;
            // 
            // grpDSPAGC
            // 
            this.grpDSPAGC.Controls.Add(this.chkAGCHangSpectrumLine);
            this.grpDSPAGC.Controls.Add(this.chkAGCDisplayHangLine);
            this.grpDSPAGC.Controls.Add(this.chkSpectrumLine);
            this.grpDSPAGC.Controls.Add(this.chkShowAGC);
            this.grpDSPAGC.Controls.Add(this.label13);
            this.grpDSPAGC.Controls.Add(this.lblRX1Vol);
            this.grpDSPAGC.Controls.Add(this.labelTS137);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2HangTime);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2Decay);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2Attack);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2Slope);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2MaxGaindB);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCRX2FixedGaindB);
            this.grpDSPAGC.Controls.Add(this.tbDSPAGCHangThreshold);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCHangThreshold);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCHangTime);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCHangTime);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCMaxGaindB);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCSlope);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCDecay);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCSlope);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCAttack);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCDecay);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCAttack);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCMaxGain);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCFixedGaindB);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCFixed);
            this.grpDSPAGC.Location = new System.Drawing.Point(8, 8);
            this.grpDSPAGC.Name = "grpDSPAGC";
            this.grpDSPAGC.Size = new System.Drawing.Size(250, 258);
            this.grpDSPAGC.TabIndex = 31;
            this.grpDSPAGC.TabStop = false;
            this.grpDSPAGC.Text = "AGC";
            // 
            // chkAGCHangSpectrumLine
            // 
            this.chkAGCHangSpectrumLine.Checked = true;
            this.chkAGCHangSpectrumLine.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAGCHangSpectrumLine.Image = null;
            this.chkAGCHangSpectrumLine.Location = new System.Drawing.Point(161, 226);
            this.chkAGCHangSpectrumLine.Name = "chkAGCHangSpectrumLine";
            this.chkAGCHangSpectrumLine.Size = new System.Drawing.Size(85, 16);
            this.chkAGCHangSpectrumLine.TabIndex = 125;
            this.chkAGCHangSpectrumLine.Text = "Spectrum";
            // 
            // chkAGCDisplayHangLine
            // 
            this.chkAGCDisplayHangLine.Checked = true;
            this.chkAGCDisplayHangLine.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAGCDisplayHangLine.Image = null;
            this.chkAGCDisplayHangLine.Location = new System.Drawing.Point(11, 226);
            this.chkAGCDisplayHangLine.Name = "chkAGCDisplayHangLine";
            this.chkAGCDisplayHangLine.Size = new System.Drawing.Size(144, 18);
            this.chkAGCDisplayHangLine.TabIndex = 124;
            this.chkAGCDisplayHangLine.Text = "Display RX1 Hang Line";
            // 
            // chkSpectrumLine
            // 
            this.chkSpectrumLine.Checked = true;
            this.chkSpectrumLine.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSpectrumLine.Image = null;
            this.chkSpectrumLine.Location = new System.Drawing.Point(161, 204);
            this.chkSpectrumLine.Name = "chkSpectrumLine";
            this.chkSpectrumLine.Size = new System.Drawing.Size(85, 16);
            this.chkSpectrumLine.TabIndex = 123;
            this.chkSpectrumLine.Text = "Spectrum";
            // 
            // chkShowAGC
            // 
            this.chkShowAGC.Checked = true;
            this.chkShowAGC.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowAGC.Image = null;
            this.chkShowAGC.Location = new System.Drawing.Point(11, 204);
            this.chkShowAGC.Name = "chkShowAGC";
            this.chkShowAGC.Size = new System.Drawing.Size(144, 16);
            this.chkShowAGC.TabIndex = 122;
            this.chkShowAGC.Text = "Display RX1 Gain Line";
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F);
            this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.label13.Location = new System.Drawing.Point(179, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(38, 12);
            this.label13.TabIndex = 120;
            this.label13.Text = "RX2";
            // 
            // lblRX1Vol
            // 
            this.lblRX1Vol.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F);
            this.lblRX1Vol.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRX1Vol.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.lblRX1Vol.Location = new System.Drawing.Point(106, 9);
            this.lblRX1Vol.Name = "lblRX1Vol";
            this.lblRX1Vol.Size = new System.Drawing.Size(38, 12);
            this.lblRX1Vol.TabIndex = 119;
            this.lblRX1Vol.Text = "RX1";
            // 
            // labelTS137
            // 
            this.labelTS137.Image = null;
            this.labelTS137.Location = new System.Drawing.Point(158, 182);
            this.labelTS137.Name = "labelTS137";
            this.labelTS137.Size = new System.Drawing.Size(36, 16);
            this.labelTS137.TabIndex = 55;
            this.labelTS137.Text = "RX1";
            // 
            // udDSPAGCRX2HangTime
            // 
            this.udDSPAGCRX2HangTime.Enabled = false;
            this.udDSPAGCRX2HangTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2HangTime.Location = new System.Drawing.Point(177, 120);
            this.udDSPAGCRX2HangTime.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCRX2HangTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCRX2HangTime.Name = "udDSPAGCRX2HangTime";
            this.udDSPAGCRX2HangTime.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCRX2HangTime.TabIndex = 54;
            this.udDSPAGCRX2HangTime.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // udDSPAGCRX2Decay
            // 
            this.udDSPAGCRX2Decay.Enabled = false;
            this.udDSPAGCRX2Decay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2Decay.Location = new System.Drawing.Point(177, 96);
            this.udDSPAGCRX2Decay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCRX2Decay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2Decay.Name = "udDSPAGCRX2Decay";
            this.udDSPAGCRX2Decay.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCRX2Decay.TabIndex = 53;
            this.udDSPAGCRX2Decay.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // udDSPAGCRX2Attack
            // 
            this.udDSPAGCRX2Attack.Enabled = false;
            this.udDSPAGCRX2Attack.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2Attack.Location = new System.Drawing.Point(177, 72);
            this.udDSPAGCRX2Attack.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCRX2Attack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2Attack.Name = "udDSPAGCRX2Attack";
            this.udDSPAGCRX2Attack.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCRX2Attack.TabIndex = 52;
            this.udDSPAGCRX2Attack.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.udDSPAGCRX2Attack.Visible = false;
            // 
            // udDSPAGCRX2Slope
            // 
            this.udDSPAGCRX2Slope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2Slope.Location = new System.Drawing.Point(177, 24);
            this.udDSPAGCRX2Slope.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.udDSPAGCRX2Slope.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPAGCRX2Slope.Name = "udDSPAGCRX2Slope";
            this.udDSPAGCRX2Slope.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCRX2Slope.TabIndex = 51;
            this.udDSPAGCRX2Slope.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCRX2Slope.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udDSPAGCRX2MaxGaindB
            // 
            this.udDSPAGCRX2MaxGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2MaxGaindB.Location = new System.Drawing.Point(177, 48);
            this.udDSPAGCRX2MaxGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCRX2MaxGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCRX2MaxGaindB.Name = "udDSPAGCRX2MaxGaindB";
            this.udDSPAGCRX2MaxGaindB.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCRX2MaxGaindB.TabIndex = 49;
            this.udDSPAGCRX2MaxGaindB.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // udDSPAGCRX2FixedGaindB
            // 
            this.udDSPAGCRX2FixedGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCRX2FixedGaindB.Location = new System.Drawing.Point(177, 146);
            this.udDSPAGCRX2FixedGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCRX2FixedGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCRX2FixedGaindB.Name = "udDSPAGCRX2FixedGaindB";
            this.udDSPAGCRX2FixedGaindB.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCRX2FixedGaindB.TabIndex = 48;
            this.udDSPAGCRX2FixedGaindB.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // tbDSPAGCHangThreshold
            // 
            this.tbDSPAGCHangThreshold.AutoSize = false;
            this.tbDSPAGCHangThreshold.BackColor = System.Drawing.Color.Black;
            this.tbDSPAGCHangThreshold.LargeChange = 1;
            this.tbDSPAGCHangThreshold.Location = new System.Drawing.Point(8, 182);
            this.tbDSPAGCHangThreshold.Maximum = 100;
            this.tbDSPAGCHangThreshold.Name = "tbDSPAGCHangThreshold";
            this.tbDSPAGCHangThreshold.Size = new System.Drawing.Size(144, 16);
            this.tbDSPAGCHangThreshold.TabIndex = 47;
            this.tbDSPAGCHangThreshold.TickFrequency = 10;
            // 
            // lblDSPAGCHangThreshold
            // 
            this.lblDSPAGCHangThreshold.Image = null;
            this.lblDSPAGCHangThreshold.Location = new System.Drawing.Point(8, 165);
            this.lblDSPAGCHangThreshold.Name = "lblDSPAGCHangThreshold";
            this.lblDSPAGCHangThreshold.Size = new System.Drawing.Size(88, 16);
            this.lblDSPAGCHangThreshold.TabIndex = 46;
            this.lblDSPAGCHangThreshold.Text = "Hang Threshold:";
            // 
            // lblDSPAGCHangTime
            // 
            this.lblDSPAGCHangTime.Image = null;
            this.lblDSPAGCHangTime.Location = new System.Drawing.Point(8, 122);
            this.lblDSPAGCHangTime.Name = "lblDSPAGCHangTime";
            this.lblDSPAGCHangTime.Size = new System.Drawing.Size(72, 16);
            this.lblDSPAGCHangTime.TabIndex = 45;
            this.lblDSPAGCHangTime.Text = "Hang (ms):";
            // 
            // udDSPAGCHangTime
            // 
            this.udDSPAGCHangTime.Enabled = false;
            this.udDSPAGCHangTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Location = new System.Drawing.Point(104, 120);
            this.udDSPAGCHangTime.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Name = "udDSPAGCHangTime";
            this.udDSPAGCHangTime.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCHangTime.TabIndex = 44;
            this.udDSPAGCHangTime.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // udDSPAGCMaxGaindB
            // 
            this.udDSPAGCMaxGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCMaxGaindB.Location = new System.Drawing.Point(104, 48);
            this.udDSPAGCMaxGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCMaxGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCMaxGaindB.Name = "udDSPAGCMaxGaindB";
            this.udDSPAGCMaxGaindB.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCMaxGaindB.TabIndex = 6;
            this.udDSPAGCMaxGaindB.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // udDSPAGCSlope
            // 
            this.udDSPAGCSlope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCSlope.Location = new System.Drawing.Point(104, 24);
            this.udDSPAGCSlope.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.udDSPAGCSlope.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPAGCSlope.Name = "udDSPAGCSlope";
            this.udDSPAGCSlope.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCSlope.TabIndex = 13;
            this.udDSPAGCSlope.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCSlope.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udDSPAGCDecay
            // 
            this.udDSPAGCDecay.Enabled = false;
            this.udDSPAGCDecay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCDecay.Location = new System.Drawing.Point(104, 96);
            this.udDSPAGCDecay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCDecay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCDecay.Name = "udDSPAGCDecay";
            this.udDSPAGCDecay.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCDecay.TabIndex = 12;
            this.udDSPAGCDecay.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // lblDSPAGCSlope
            // 
            this.lblDSPAGCSlope.Image = null;
            this.lblDSPAGCSlope.Location = new System.Drawing.Point(8, 26);
            this.lblDSPAGCSlope.Name = "lblDSPAGCSlope";
            this.lblDSPAGCSlope.Size = new System.Drawing.Size(80, 16);
            this.lblDSPAGCSlope.TabIndex = 11;
            this.lblDSPAGCSlope.Text = "Slope (dB):";
            // 
            // udDSPAGCAttack
            // 
            this.udDSPAGCAttack.Enabled = false;
            this.udDSPAGCAttack.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCAttack.Location = new System.Drawing.Point(104, 72);
            this.udDSPAGCAttack.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCAttack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCAttack.Name = "udDSPAGCAttack";
            this.udDSPAGCAttack.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCAttack.TabIndex = 10;
            this.udDSPAGCAttack.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.udDSPAGCAttack.Visible = false;
            // 
            // lblDSPAGCDecay
            // 
            this.lblDSPAGCDecay.Image = null;
            this.lblDSPAGCDecay.Location = new System.Drawing.Point(8, 98);
            this.lblDSPAGCDecay.Name = "lblDSPAGCDecay";
            this.lblDSPAGCDecay.Size = new System.Drawing.Size(72, 16);
            this.lblDSPAGCDecay.TabIndex = 9;
            this.lblDSPAGCDecay.Text = "Decay (ms):";
            // 
            // lblDSPAGCAttack
            // 
            this.lblDSPAGCAttack.Image = null;
            this.lblDSPAGCAttack.Location = new System.Drawing.Point(8, 74);
            this.lblDSPAGCAttack.Name = "lblDSPAGCAttack";
            this.lblDSPAGCAttack.Size = new System.Drawing.Size(64, 16);
            this.lblDSPAGCAttack.TabIndex = 8;
            this.lblDSPAGCAttack.Text = "Attack (ms):";
            this.lblDSPAGCAttack.Visible = false;
            // 
            // lblDSPAGCMaxGain
            // 
            this.lblDSPAGCMaxGain.Image = null;
            this.lblDSPAGCMaxGain.Location = new System.Drawing.Point(8, 50);
            this.lblDSPAGCMaxGain.Name = "lblDSPAGCMaxGain";
            this.lblDSPAGCMaxGain.Size = new System.Drawing.Size(88, 24);
            this.lblDSPAGCMaxGain.TabIndex = 7;
            this.lblDSPAGCMaxGain.Text = "Max Gain (dB):";
            // 
            // udDSPAGCFixedGaindB
            // 
            this.udDSPAGCFixedGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCFixedGaindB.Location = new System.Drawing.Point(104, 144);
            this.udDSPAGCFixedGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCFixedGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCFixedGaindB.Name = "udDSPAGCFixedGaindB";
            this.udDSPAGCFixedGaindB.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCFixedGaindB.TabIndex = 4;
            this.udDSPAGCFixedGaindB.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblDSPAGCFixed
            // 
            this.lblDSPAGCFixed.Image = null;
            this.lblDSPAGCFixed.Location = new System.Drawing.Point(8, 146);
            this.lblDSPAGCFixed.Name = "lblDSPAGCFixed";
            this.lblDSPAGCFixed.Size = new System.Drawing.Size(88, 16);
            this.lblDSPAGCFixed.TabIndex = 5;
            this.lblDSPAGCFixed.Text = "Fixed Gain (dB):";
            // 
            // tpDSPAMSAM
            // 
            this.tpDSPAMSAM.BackColor = System.Drawing.SystemColors.Control;
            this.tpDSPAMSAM.Controls.Add(this.grpAMSQMaxTail);
            this.tpDSPAMSAM.Controls.Add(this.grpAMSAM);
            this.tpDSPAMSAM.Location = new System.Drawing.Point(4, 22);
            this.tpDSPAMSAM.Name = "tpDSPAMSAM";
            this.tpDSPAMSAM.Padding = new System.Windows.Forms.Padding(3);
            this.tpDSPAMSAM.Size = new System.Drawing.Size(592, 318);
            this.tpDSPAMSAM.TabIndex = 4;
            this.tpDSPAMSAM.Text = "AM/SAM";
            // 
            // grpAMSQMaxTail
            // 
            this.grpAMSQMaxTail.Controls.Add(this.labelTS355);
            this.grpAMSQMaxTail.Controls.Add(this.udRXAMSQMaxTail);
            this.grpAMSQMaxTail.Location = new System.Drawing.Point(252, 17);
            this.grpAMSQMaxTail.Name = "grpAMSQMaxTail";
            this.grpAMSQMaxTail.Size = new System.Drawing.Size(172, 92);
            this.grpAMSQMaxTail.TabIndex = 43;
            this.grpAMSQMaxTail.TabStop = false;
            this.grpAMSQMaxTail.Text = "RX AM/SSB Max Squelch Tail";
            // 
            // labelTS355
            // 
            this.labelTS355.AutoSize = true;
            this.labelTS355.Image = null;
            this.labelTS355.Location = new System.Drawing.Point(13, 39);
            this.labelTS355.Name = "labelTS355";
            this.labelTS355.Size = new System.Drawing.Size(43, 13);
            this.labelTS355.TabIndex = 1;
            this.labelTS355.Text = "Length:";
            // 
            // udRXAMSQMaxTail
            // 
            this.udRXAMSQMaxTail.DecimalPlaces = 1;
            this.udRXAMSQMaxTail.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.udRXAMSQMaxTail.Location = new System.Drawing.Point(62, 35);
            this.udRXAMSQMaxTail.Maximum = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            this.udRXAMSQMaxTail.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXAMSQMaxTail.Name = "udRXAMSQMaxTail";
            this.udRXAMSQMaxTail.Size = new System.Drawing.Size(38, 20);
            this.udRXAMSQMaxTail.TabIndex = 0;
            this.udRXAMSQMaxTail.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            // 
            // grpAMSAM
            // 
            this.grpAMSAM.Controls.Add(this.chkCBlock);
            this.grpAMSAM.Controls.Add(this.chkLevelFades);
            this.grpAMSAM.Controls.Add(this.grpAMSBSEL);
            this.grpAMSAM.Location = new System.Drawing.Point(6, 17);
            this.grpAMSAM.Name = "grpAMSAM";
            this.grpAMSAM.Size = new System.Drawing.Size(240, 92);
            this.grpAMSAM.TabIndex = 42;
            this.grpAMSAM.TabStop = false;
            this.grpAMSAM.Text = "RX1 - AM / SAM Demodulation";
            // 
            // chkCBlock
            // 
            this.chkCBlock.AutoSize = true;
            this.chkCBlock.Checked = true;
            this.chkCBlock.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCBlock.Image = null;
            this.chkCBlock.Location = new System.Drawing.Point(163, 21);
            this.chkCBlock.Name = "chkCBlock";
            this.chkCBlock.Size = new System.Drawing.Size(71, 17);
            this.chkCBlock.TabIndex = 2;
            this.chkCBlock.Text = "DC Block";
            this.chkCBlock.UseVisualStyleBackColor = true;
            // 
            // chkLevelFades
            // 
            this.chkLevelFades.AutoSize = true;
            this.chkLevelFades.Checked = true;
            this.chkLevelFades.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLevelFades.Image = null;
            this.chkLevelFades.Location = new System.Drawing.Point(16, 21);
            this.chkLevelFades.Name = "chkLevelFades";
            this.chkLevelFades.Size = new System.Drawing.Size(88, 17);
            this.chkLevelFades.TabIndex = 1;
            this.chkLevelFades.Text = "Fade Leveler";
            this.chkLevelFades.UseVisualStyleBackColor = true;
            // 
            // grpAMSBSEL
            // 
            this.grpAMSBSEL.Controls.Add(this.radUSB);
            this.grpAMSBSEL.Controls.Add(this.radLSB);
            this.grpAMSBSEL.Controls.Add(this.radLSBUSB);
            this.grpAMSBSEL.Location = new System.Drawing.Point(6, 46);
            this.grpAMSBSEL.Name = "grpAMSBSEL";
            this.grpAMSBSEL.Size = new System.Drawing.Size(228, 40);
            this.grpAMSBSEL.TabIndex = 0;
            this.grpAMSBSEL.TabStop = false;
            this.grpAMSBSEL.Text = "Sideband Select (SAM ONLY)";
            // 
            // radUSB
            // 
            this.radUSB.AutoSize = true;
            this.radUSB.Image = null;
            this.radUSB.Location = new System.Drawing.Point(174, 17);
            this.radUSB.Name = "radUSB";
            this.radUSB.Size = new System.Drawing.Size(47, 17);
            this.radUSB.TabIndex = 2;
            this.radUSB.Text = "USB";
            this.radUSB.UseVisualStyleBackColor = true;
            // 
            // radLSB
            // 
            this.radLSB.AutoSize = true;
            this.radLSB.Image = null;
            this.radLSB.Location = new System.Drawing.Point(95, 17);
            this.radLSB.Name = "radLSB";
            this.radLSB.Size = new System.Drawing.Size(45, 17);
            this.radLSB.TabIndex = 1;
            this.radLSB.Text = "LSB";
            this.radLSB.UseVisualStyleBackColor = true;
            // 
            // radLSBUSB
            // 
            this.radLSBUSB.AutoSize = true;
            this.radLSBUSB.Checked = true;
            this.radLSBUSB.Image = null;
            this.radLSBUSB.Location = new System.Drawing.Point(10, 17);
            this.radLSBUSB.Name = "radLSBUSB";
            this.radLSBUSB.Size = new System.Drawing.Size(73, 17);
            this.radLSBUSB.TabIndex = 0;
            this.radLSBUSB.TabStop = true;
            this.radLSBUSB.Text = "LSB+USB";
            this.radLSBUSB.UseVisualStyleBackColor = true;
            // 
            // tpDSPFM
            // 
            this.tpDSPFM.BackColor = System.Drawing.SystemColors.Control;
            this.tpDSPFM.Controls.Add(this.grpFMRX);
            this.tpDSPFM.Location = new System.Drawing.Point(4, 22);
            this.tpDSPFM.Name = "tpDSPFM";
            this.tpDSPFM.Padding = new System.Windows.Forms.Padding(3);
            this.tpDSPFM.Size = new System.Drawing.Size(592, 318);
            this.tpDSPFM.TabIndex = 5;
            this.tpDSPFM.Text = "FM";
            // 
            // grpFMRX
            // 
            this.grpFMRX.Controls.Add(this.chkRemoveTone);
            this.grpFMRX.Location = new System.Drawing.Point(6, 6);
            this.grpFMRX.Name = "grpFMRX";
            this.grpFMRX.Size = new System.Drawing.Size(268, 73);
            this.grpFMRX.TabIndex = 1;
            this.grpFMRX.TabStop = false;
            this.grpFMRX.Text = "FM Receiver";
            // 
            // chkRemoveTone
            // 
            this.chkRemoveTone.AutoSize = true;
            this.chkRemoveTone.Checked = true;
            this.chkRemoveTone.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRemoveTone.Image = null;
            this.chkRemoveTone.Location = new System.Drawing.Point(6, 27);
            this.chkRemoveTone.Name = "chkRemoveTone";
            this.chkRemoveTone.Size = new System.Drawing.Size(132, 17);
            this.chkRemoveTone.TabIndex = 0;
            this.chkRemoveTone.Text = "Remove CTCSS Tone";
            this.chkRemoveTone.UseVisualStyleBackColor = true;
            // 
            // tpDSPAudio
            // 
            this.tpDSPAudio.BackColor = System.Drawing.SystemColors.Control;
            this.tpDSPAudio.Controls.Add(this.grpDSPAudRX1Dolly);
            this.tpDSPAudio.Controls.Add(this.grpDSPAudAPFControls);
            this.tpDSPAudio.Controls.Add(this.grpDSPAudRX1APF);
            this.tpDSPAudio.Location = new System.Drawing.Point(4, 22);
            this.tpDSPAudio.Name = "tpDSPAudio";
            this.tpDSPAudio.Padding = new System.Windows.Forms.Padding(3);
            this.tpDSPAudio.Size = new System.Drawing.Size(592, 318);
            this.tpDSPAudio.TabIndex = 7;
            this.tpDSPAudio.Text = "Audio";
            // 
            // grpDSPAudRX1Dolly
            // 
            this.grpDSPAudRX1Dolly.Controls.Add(this.labelDSPRX1DollyF1);
            this.grpDSPAudRX1Dolly.Controls.Add(this.labelDSPRX1DollyF0);
            this.grpDSPAudRX1Dolly.Controls.Add(this.udDSPRX1DollyF1);
            this.grpDSPAudRX1Dolly.Controls.Add(this.udDSPRX1DollyF0);
            this.grpDSPAudRX1Dolly.Controls.Add(this.chkDSPRX1DollyEnable);
            this.grpDSPAudRX1Dolly.Location = new System.Drawing.Point(256, 60);
            this.grpDSPAudRX1Dolly.Name = "grpDSPAudRX1Dolly";
            this.grpDSPAudRX1Dolly.Size = new System.Drawing.Size(321, 45);
            this.grpDSPAudRX1Dolly.TabIndex = 3;
            this.grpDSPAudRX1Dolly.TabStop = false;
            this.grpDSPAudRX1Dolly.Text = "RX1 - Dolly Filter";
            // 
            // labelDSPRX1DollyF1
            // 
            this.labelDSPRX1DollyF1.AutoSize = true;
            this.labelDSPRX1DollyF1.Image = null;
            this.labelDSPRX1DollyF1.Location = new System.Drawing.Point(208, 20);
            this.labelDSPRX1DollyF1.Name = "labelDSPRX1DollyF1";
            this.labelDSPRX1DollyF1.Size = new System.Drawing.Size(38, 13);
            this.labelDSPRX1DollyF1.TabIndex = 5;
            this.labelDSPRX1DollyF1.Text = "f1 (Hz)";
            // 
            // labelDSPRX1DollyF0
            // 
            this.labelDSPRX1DollyF0.AutoSize = true;
            this.labelDSPRX1DollyF0.Image = null;
            this.labelDSPRX1DollyF0.Location = new System.Drawing.Point(90, 20);
            this.labelDSPRX1DollyF0.Name = "labelDSPRX1DollyF0";
            this.labelDSPRX1DollyF0.Size = new System.Drawing.Size(38, 13);
            this.labelDSPRX1DollyF0.TabIndex = 4;
            this.labelDSPRX1DollyF0.Text = "f0 (Hz)";
            // 
            // udDSPRX1DollyF1
            // 
            this.udDSPRX1DollyF1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPRX1DollyF1.Location = new System.Drawing.Point(252, 18);
            this.udDSPRX1DollyF1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDSPRX1DollyF1.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDSPRX1DollyF1.Name = "udDSPRX1DollyF1";
            this.udDSPRX1DollyF1.Size = new System.Drawing.Size(50, 20);
            this.udDSPRX1DollyF1.TabIndex = 3;
            this.udDSPRX1DollyF1.Value = new decimal(new int[] {
            2295,
            0,
            0,
            0});
            // 
            // udDSPRX1DollyF0
            // 
            this.udDSPRX1DollyF0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPRX1DollyF0.Location = new System.Drawing.Point(134, 18);
            this.udDSPRX1DollyF0.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDSPRX1DollyF0.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDSPRX1DollyF0.Name = "udDSPRX1DollyF0";
            this.udDSPRX1DollyF0.Size = new System.Drawing.Size(50, 20);
            this.udDSPRX1DollyF0.TabIndex = 2;
            this.udDSPRX1DollyF0.Value = new decimal(new int[] {
            2125,
            0,
            0,
            0});
            // 
            // chkDSPRX1DollyEnable
            // 
            this.chkDSPRX1DollyEnable.AutoSize = true;
            this.chkDSPRX1DollyEnable.Image = null;
            this.chkDSPRX1DollyEnable.Location = new System.Drawing.Point(6, 19);
            this.chkDSPRX1DollyEnable.Name = "chkDSPRX1DollyEnable";
            this.chkDSPRX1DollyEnable.Size = new System.Drawing.Size(59, 17);
            this.chkDSPRX1DollyEnable.TabIndex = 1;
            this.chkDSPRX1DollyEnable.Text = "Enable";
            this.chkDSPRX1DollyEnable.UseVisualStyleBackColor = true;
            // 
            // grpDSPAudAPFControls
            // 
            this.grpDSPAudAPFControls.Controls.Add(this.radDSPRX1APFControls);
            this.grpDSPAudAPFControls.Controls.Add(this.radDSPRX2APFControls);
            this.grpDSPAudAPFControls.Controls.Add(this.radDSPRX1subAPFControls);
            this.grpDSPAudAPFControls.Location = new System.Drawing.Point(256, 3);
            this.grpDSPAudAPFControls.Name = "grpDSPAudAPFControls";
            this.grpDSPAudAPFControls.Size = new System.Drawing.Size(187, 42);
            this.grpDSPAudAPFControls.TabIndex = 47;
            this.grpDSPAudAPFControls.TabStop = false;
            this.grpDSPAudAPFControls.Text = "Console APF Controls";
            // 
            // radDSPRX1APFControls
            // 
            this.radDSPRX1APFControls.AutoSize = true;
            this.radDSPRX1APFControls.Checked = true;
            this.radDSPRX1APFControls.Image = null;
            this.radDSPRX1APFControls.Location = new System.Drawing.Point(7, 19);
            this.radDSPRX1APFControls.Name = "radDSPRX1APFControls";
            this.radDSPRX1APFControls.Size = new System.Drawing.Size(46, 17);
            this.radDSPRX1APFControls.TabIndex = 50;
            this.radDSPRX1APFControls.TabStop = true;
            this.radDSPRX1APFControls.Text = "RX1";
            this.radDSPRX1APFControls.UseVisualStyleBackColor = true;
            // 
            // radDSPRX2APFControls
            // 
            this.radDSPRX2APFControls.AutoSize = true;
            this.radDSPRX2APFControls.Image = null;
            this.radDSPRX2APFControls.Location = new System.Drawing.Point(134, 19);
            this.radDSPRX2APFControls.Name = "radDSPRX2APFControls";
            this.radDSPRX2APFControls.Size = new System.Drawing.Size(46, 17);
            this.radDSPRX2APFControls.TabIndex = 52;
            this.radDSPRX2APFControls.Text = "RX2";
            this.radDSPRX2APFControls.UseVisualStyleBackColor = true;
            // 
            // radDSPRX1subAPFControls
            // 
            this.radDSPRX1subAPFControls.AutoSize = true;
            this.radDSPRX1subAPFControls.Image = null;
            this.radDSPRX1subAPFControls.Location = new System.Drawing.Point(59, 19);
            this.radDSPRX1subAPFControls.Name = "radDSPRX1subAPFControls";
            this.radDSPRX1subAPFControls.Size = new System.Drawing.Size(68, 17);
            this.radDSPRX1subAPFControls.TabIndex = 51;
            this.radDSPRX1subAPFControls.Text = "RX1 Sub";
            this.radDSPRX1subAPFControls.UseVisualStyleBackColor = true;
            // 
            // grpDSPAudRX1APF
            // 
            this.grpDSPAudRX1APF.Controls.Add(this.tbDSPAudRX1APFGain);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFBWR);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFBWL);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFTuneR);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFtuneL);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFTuneC);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFBW);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFTune);
            this.grpDSPAudRX1APF.Controls.Add(this.tbRX1APFBW);
            this.grpDSPAudRX1APF.Controls.Add(this.tbRX1APFTune);
            this.grpDSPAudRX1APF.Controls.Add(this.labelRX1APFGain);
            this.grpDSPAudRX1APF.Controls.Add(this.chkDSPRX1APFEnable);
            this.grpDSPAudRX1APF.Location = new System.Drawing.Point(6, 3);
            this.grpDSPAudRX1APF.Name = "grpDSPAudRX1APF";
            this.grpDSPAudRX1APF.Size = new System.Drawing.Size(244, 102);
            this.grpDSPAudRX1APF.TabIndex = 44;
            this.grpDSPAudRX1APF.TabStop = false;
            this.grpDSPAudRX1APF.Text = "RX1 - APF";
            // 
            // tbDSPAudRX1APFGain
            // 
            this.tbDSPAudRX1APFGain.AutoSize = false;
            this.tbDSPAudRX1APFGain.BackColor = System.Drawing.Color.Black;
            this.tbDSPAudRX1APFGain.LargeChange = 1;
            this.tbDSPAudRX1APFGain.Location = new System.Drawing.Point(135, 14);
            this.tbDSPAudRX1APFGain.Maximum = 100;
            this.tbDSPAudRX1APFGain.Name = "tbDSPAudRX1APFGain";
            this.tbDSPAudRX1APFGain.Size = new System.Drawing.Size(100, 16);
            this.tbDSPAudRX1APFGain.TabIndex = 61;
            this.tbDSPAudRX1APFGain.TickFrequency = 10;
            // 
            // labelRX1APFBWR
            // 
            this.labelRX1APFBWR.AutoSize = true;
            this.labelRX1APFBWR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRX1APFBWR.Image = null;
            this.labelRX1APFBWR.Location = new System.Drawing.Point(218, 65);
            this.labelRX1APFBWR.Name = "labelRX1APFBWR";
            this.labelRX1APFBWR.Size = new System.Drawing.Size(20, 12);
            this.labelRX1APFBWR.TabIndex = 59;
            this.labelRX1APFBWR.Text = "150";
            // 
            // labelRX1APFBWL
            // 
            this.labelRX1APFBWL.AutoSize = true;
            this.labelRX1APFBWL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRX1APFBWL.Image = null;
            this.labelRX1APFBWL.Location = new System.Drawing.Point(41, 64);
            this.labelRX1APFBWL.Name = "labelRX1APFBWL";
            this.labelRX1APFBWL.Size = new System.Drawing.Size(15, 12);
            this.labelRX1APFBWL.TabIndex = 58;
            this.labelRX1APFBWL.Text = "10";
            // 
            // labelRX1APFTuneR
            // 
            this.labelRX1APFTuneR.AutoSize = true;
            this.labelRX1APFTuneR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRX1APFTuneR.Image = null;
            this.labelRX1APFTuneR.Location = new System.Drawing.Point(213, 33);
            this.labelRX1APFTuneR.Name = "labelRX1APFTuneR";
            this.labelRX1APFTuneR.Size = new System.Drawing.Size(25, 12);
            this.labelRX1APFTuneR.TabIndex = 57;
            this.labelRX1APFTuneR.Text = "+250";
            // 
            // labelRX1APFtuneL
            // 
            this.labelRX1APFtuneL.AutoSize = true;
            this.labelRX1APFtuneL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRX1APFtuneL.Image = null;
            this.labelRX1APFtuneL.Location = new System.Drawing.Point(39, 33);
            this.labelRX1APFtuneL.Name = "labelRX1APFtuneL";
            this.labelRX1APFtuneL.Size = new System.Drawing.Size(23, 12);
            this.labelRX1APFtuneL.TabIndex = 56;
            this.labelRX1APFtuneL.Text = "-250";
            // 
            // labelRX1APFTuneC
            // 
            this.labelRX1APFTuneC.AutoSize = true;
            this.labelRX1APFTuneC.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRX1APFTuneC.Image = null;
            this.labelRX1APFTuneC.Location = new System.Drawing.Point(88, 33);
            this.labelRX1APFTuneC.Name = "labelRX1APFTuneC";
            this.labelRX1APFTuneC.Size = new System.Drawing.Size(91, 12);
            this.labelRX1APFTuneC.TabIndex = 55;
            this.labelRX1APFTuneC.Text = "Relative to CW Pitch";
            // 
            // labelRX1APFBW
            // 
            this.labelRX1APFBW.AutoSize = true;
            this.labelRX1APFBW.Image = null;
            this.labelRX1APFBW.Location = new System.Drawing.Point(5, 78);
            this.labelRX1APFBW.Name = "labelRX1APFBW";
            this.labelRX1APFBW.Size = new System.Drawing.Size(25, 13);
            this.labelRX1APFBW.TabIndex = 54;
            this.labelRX1APFBW.Text = "BW";
            // 
            // labelRX1APFTune
            // 
            this.labelRX1APFTune.AutoSize = true;
            this.labelRX1APFTune.Image = null;
            this.labelRX1APFTune.Location = new System.Drawing.Point(5, 46);
            this.labelRX1APFTune.Name = "labelRX1APFTune";
            this.labelRX1APFTune.Size = new System.Drawing.Size(32, 13);
            this.labelRX1APFTune.TabIndex = 53;
            this.labelRX1APFTune.Text = "Tune";
            // 
            // tbRX1APFBW
            // 
            this.tbRX1APFBW.AutoSize = false;
            this.tbRX1APFBW.BackColor = System.Drawing.Color.Black;
            this.tbRX1APFBW.LargeChange = 1;
            this.tbRX1APFBW.Location = new System.Drawing.Point(42, 78);
            this.tbRX1APFBW.Maximum = 150;
            this.tbRX1APFBW.Minimum = 10;
            this.tbRX1APFBW.Name = "tbRX1APFBW";
            this.tbRX1APFBW.Size = new System.Drawing.Size(193, 16);
            this.tbRX1APFBW.TabIndex = 52;
            this.tbRX1APFBW.TickFrequency = 20;
            this.tbRX1APFBW.Value = 150;
            // 
            // tbRX1APFTune
            // 
            this.tbRX1APFTune.AutoSize = false;
            this.tbRX1APFTune.BackColor = System.Drawing.Color.Black;
            this.tbRX1APFTune.LargeChange = 1;
            this.tbRX1APFTune.Location = new System.Drawing.Point(42, 46);
            this.tbRX1APFTune.Maximum = 250;
            this.tbRX1APFTune.Minimum = -250;
            this.tbRX1APFTune.Name = "tbRX1APFTune";
            this.tbRX1APFTune.Size = new System.Drawing.Size(193, 16);
            this.tbRX1APFTune.TabIndex = 51;
            this.tbRX1APFTune.TickFrequency = 50;
            // 
            // labelRX1APFGain
            // 
            this.labelRX1APFGain.Image = null;
            this.labelRX1APFGain.Location = new System.Drawing.Point(77, 14);
            this.labelRX1APFGain.Name = "labelRX1APFGain";
            this.labelRX1APFGain.Size = new System.Drawing.Size(55, 16);
            this.labelRX1APFGain.TabIndex = 36;
            this.labelRX1APFGain.Text = "Gain (dB)";
            // 
            // chkDSPRX1APFEnable
            // 
            this.chkDSPRX1APFEnable.AutoSize = true;
            this.chkDSPRX1APFEnable.Enabled = false;
            this.chkDSPRX1APFEnable.Image = null;
            this.chkDSPRX1APFEnable.Location = new System.Drawing.Point(8, 13);
            this.chkDSPRX1APFEnable.Name = "chkDSPRX1APFEnable";
            this.chkDSPRX1APFEnable.Size = new System.Drawing.Size(59, 17);
            this.chkDSPRX1APFEnable.TabIndex = 0;
            this.chkDSPRX1APFEnable.Text = "Enable";
            this.chkDSPRX1APFEnable.UseVisualStyleBackColor = true;
            // 
            // tpDSPNR
            // 
            this.tpDSPNR.BackColor = System.Drawing.SystemColors.Control;
            this.tpDSPNR.Controls.Add(this.grpDSPNR2);
            this.tpDSPNR.Controls.Add(this.grpDSPLMSNR);
            this.tpDSPNR.Controls.Add(this.groupBoxTS4);
            this.tpDSPNR.Controls.Add(this.grpDSPLMSANF);
            this.tpDSPNR.Location = new System.Drawing.Point(4, 22);
            this.tpDSPNR.Name = "tpDSPNR";
            this.tpDSPNR.Padding = new System.Windows.Forms.Padding(3);
            this.tpDSPNR.Size = new System.Drawing.Size(592, 318);
            this.tpDSPNR.TabIndex = 8;
            this.tpDSPNR.Text = "NR/ANF";
            // 
            // grpDSPNR2
            // 
            this.grpDSPNR2.Controls.Add(this.grpDSPNR2NPEMethod);
            this.grpDSPNR2.Controls.Add(this.chkDSPNR2AE);
            this.grpDSPNR2.Controls.Add(this.grpDSPGainMethod);
            this.grpDSPNR2.Location = new System.Drawing.Point(352, 6);
            this.grpDSPNR2.Name = "grpDSPNR2";
            this.grpDSPNR2.Size = new System.Drawing.Size(104, 257);
            this.grpDSPNR2.TabIndex = 0;
            this.grpDSPNR2.TabStop = false;
            this.grpDSPNR2.Text = "NR2";
            // 
            // grpDSPNR2NPEMethod
            // 
            this.grpDSPNR2NPEMethod.Controls.Add(this.radDSPNR2MMSE);
            this.grpDSPNR2NPEMethod.Controls.Add(this.radDSPNR2OSMS);
            this.grpDSPNR2NPEMethod.Location = new System.Drawing.Point(6, 142);
            this.grpDSPNR2NPEMethod.Name = "grpDSPNR2NPEMethod";
            this.grpDSPNR2NPEMethod.Size = new System.Drawing.Size(89, 69);
            this.grpDSPNR2NPEMethod.TabIndex = 2;
            this.grpDSPNR2NPEMethod.TabStop = false;
            this.grpDSPNR2NPEMethod.Text = "NPE Method";
            // 
            // radDSPNR2MMSE
            // 
            this.radDSPNR2MMSE.AutoSize = true;
            this.radDSPNR2MMSE.Image = null;
            this.radDSPNR2MMSE.Location = new System.Drawing.Point(6, 41);
            this.radDSPNR2MMSE.Name = "radDSPNR2MMSE";
            this.radDSPNR2MMSE.Size = new System.Drawing.Size(57, 17);
            this.radDSPNR2MMSE.TabIndex = 1;
            this.radDSPNR2MMSE.Text = "MMSE";
            this.radDSPNR2MMSE.UseVisualStyleBackColor = true;
            // 
            // radDSPNR2OSMS
            // 
            this.radDSPNR2OSMS.AutoSize = true;
            this.radDSPNR2OSMS.Checked = true;
            this.radDSPNR2OSMS.Image = null;
            this.radDSPNR2OSMS.Location = new System.Drawing.Point(6, 16);
            this.radDSPNR2OSMS.Name = "radDSPNR2OSMS";
            this.radDSPNR2OSMS.Size = new System.Drawing.Size(56, 17);
            this.radDSPNR2OSMS.TabIndex = 0;
            this.radDSPNR2OSMS.TabStop = true;
            this.radDSPNR2OSMS.Text = "OSMS";
            this.radDSPNR2OSMS.UseVisualStyleBackColor = true;
            // 
            // chkDSPNR2AE
            // 
            this.chkDSPNR2AE.AutoSize = true;
            this.chkDSPNR2AE.Checked = true;
            this.chkDSPNR2AE.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDSPNR2AE.Image = null;
            this.chkDSPNR2AE.Location = new System.Drawing.Point(12, 225);
            this.chkDSPNR2AE.Name = "chkDSPNR2AE";
            this.chkDSPNR2AE.Size = new System.Drawing.Size(65, 17);
            this.chkDSPNR2AE.TabIndex = 1;
            this.chkDSPNR2AE.Text = "AE Filter";
            this.chkDSPNR2AE.UseVisualStyleBackColor = true;
            // 
            // grpDSPGainMethod
            // 
            this.grpDSPGainMethod.Controls.Add(this.radDSPNR2Gamma);
            this.grpDSPGainMethod.Controls.Add(this.radDSPNR2Log);
            this.grpDSPGainMethod.Controls.Add(this.radDSPNR2Linear);
            this.grpDSPGainMethod.Location = new System.Drawing.Point(6, 16);
            this.grpDSPGainMethod.Name = "grpDSPGainMethod";
            this.grpDSPGainMethod.Size = new System.Drawing.Size(89, 96);
            this.grpDSPGainMethod.TabIndex = 0;
            this.grpDSPGainMethod.TabStop = false;
            this.grpDSPGainMethod.Text = "Gain Method";
            // 
            // radDSPNR2Gamma
            // 
            this.radDSPNR2Gamma.AutoSize = true;
            this.radDSPNR2Gamma.Checked = true;
            this.radDSPNR2Gamma.Image = null;
            this.radDSPNR2Gamma.Location = new System.Drawing.Point(7, 67);
            this.radDSPNR2Gamma.Name = "radDSPNR2Gamma";
            this.radDSPNR2Gamma.Size = new System.Drawing.Size(61, 17);
            this.radDSPNR2Gamma.TabIndex = 2;
            this.radDSPNR2Gamma.TabStop = true;
            this.radDSPNR2Gamma.Text = "Gamma";
            this.radDSPNR2Gamma.UseVisualStyleBackColor = true;
            // 
            // radDSPNR2Log
            // 
            this.radDSPNR2Log.AutoSize = true;
            this.radDSPNR2Log.Image = null;
            this.radDSPNR2Log.Location = new System.Drawing.Point(7, 42);
            this.radDSPNR2Log.Name = "radDSPNR2Log";
            this.radDSPNR2Log.Size = new System.Drawing.Size(43, 17);
            this.radDSPNR2Log.TabIndex = 1;
            this.radDSPNR2Log.Text = "Log";
            this.radDSPNR2Log.UseVisualStyleBackColor = true;
            // 
            // radDSPNR2Linear
            // 
            this.radDSPNR2Linear.AutoSize = true;
            this.radDSPNR2Linear.Image = null;
            this.radDSPNR2Linear.Location = new System.Drawing.Point(7, 17);
            this.radDSPNR2Linear.Name = "radDSPNR2Linear";
            this.radDSPNR2Linear.Size = new System.Drawing.Size(54, 17);
            this.radDSPNR2Linear.TabIndex = 0;
            this.radDSPNR2Linear.Text = "Linear";
            this.radDSPNR2Linear.UseVisualStyleBackColor = true;
            // 
            // grpDSPLMSNR
            // 
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRLeak);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRLeak);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRgain);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRgain);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRdelay);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRdelay);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRtaps);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRtaps);
            this.grpDSPLMSNR.Location = new System.Drawing.Point(6, 6);
            this.grpDSPLMSNR.Name = "grpDSPLMSNR";
            this.grpDSPLMSNR.Size = new System.Drawing.Size(112, 128);
            this.grpDSPLMSNR.TabIndex = 33;
            this.grpDSPLMSNR.TabStop = false;
            this.grpDSPLMSNR.Text = "NR";
            // 
            // lblLMSNRLeak
            // 
            this.lblLMSNRLeak.Image = null;
            this.lblLMSNRLeak.Location = new System.Drawing.Point(8, 96);
            this.lblLMSNRLeak.Name = "lblLMSNRLeak";
            this.lblLMSNRLeak.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRLeak.TabIndex = 11;
            this.lblLMSNRLeak.Text = "Leak:";
            // 
            // udLMSNRLeak
            // 
            this.udLMSNRLeak.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRLeak.Location = new System.Drawing.Point(56, 96);
            this.udLMSNRLeak.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSNRLeak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRLeak.Name = "udLMSNRLeak";
            this.udLMSNRLeak.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRLeak.TabIndex = 10;
            this.udLMSNRLeak.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblLMSNRgain
            // 
            this.lblLMSNRgain.Image = null;
            this.lblLMSNRgain.Location = new System.Drawing.Point(8, 72);
            this.lblLMSNRgain.Name = "lblLMSNRgain";
            this.lblLMSNRgain.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRgain.TabIndex = 9;
            this.lblLMSNRgain.Text = "Gain:";
            // 
            // udLMSNRgain
            // 
            this.udLMSNRgain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRgain.Location = new System.Drawing.Point(56, 72);
            this.udLMSNRgain.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSNRgain.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRgain.Name = "udLMSNRgain";
            this.udLMSNRgain.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRgain.TabIndex = 7;
            this.udLMSNRgain.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // udLMSNRdelay
            // 
            this.udLMSNRdelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRdelay.Location = new System.Drawing.Point(56, 48);
            this.udLMSNRdelay.Maximum = new decimal(new int[] {
            1023,
            0,
            0,
            0});
            this.udLMSNRdelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRdelay.Name = "udLMSNRdelay";
            this.udLMSNRdelay.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRdelay.TabIndex = 6;
            this.udLMSNRdelay.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // lblLMSNRdelay
            // 
            this.lblLMSNRdelay.Image = null;
            this.lblLMSNRdelay.Location = new System.Drawing.Point(8, 48);
            this.lblLMSNRdelay.Name = "lblLMSNRdelay";
            this.lblLMSNRdelay.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRdelay.TabIndex = 5;
            this.lblLMSNRdelay.Text = "Delay:";
            // 
            // udLMSNRtaps
            // 
            this.udLMSNRtaps.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRtaps.Location = new System.Drawing.Point(56, 24);
            this.udLMSNRtaps.Maximum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.udLMSNRtaps.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRtaps.Name = "udLMSNRtaps";
            this.udLMSNRtaps.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRtaps.TabIndex = 5;
            this.udLMSNRtaps.Value = new decimal(new int[] {
            64,
            0,
            0,
            0});
            // 
            // lblLMSNRtaps
            // 
            this.lblLMSNRtaps.Image = null;
            this.lblLMSNRtaps.Location = new System.Drawing.Point(8, 24);
            this.lblLMSNRtaps.Name = "lblLMSNRtaps";
            this.lblLMSNRtaps.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRtaps.TabIndex = 3;
            this.lblLMSNRtaps.Text = "Taps:";
            // 
            // groupBoxTS4
            // 
            this.groupBoxTS4.Controls.Add(this.radANFPreAGC);
            this.groupBoxTS4.Controls.Add(this.radANFPostAGC);
            this.groupBoxTS4.Location = new System.Drawing.Point(247, 6);
            this.groupBoxTS4.Name = "groupBoxTS4";
            this.groupBoxTS4.Size = new System.Drawing.Size(99, 128);
            this.groupBoxTS4.TabIndex = 41;
            this.groupBoxTS4.TabStop = false;
            this.groupBoxTS4.Text = "NR/NR2/ANF Position";
            // 
            // radANFPreAGC
            // 
            this.radANFPreAGC.AutoSize = true;
            this.radANFPreAGC.Image = null;
            this.radANFPreAGC.Location = new System.Drawing.Point(6, 42);
            this.radANFPreAGC.Name = "radANFPreAGC";
            this.radANFPreAGC.Size = new System.Drawing.Size(66, 17);
            this.radANFPreAGC.TabIndex = 10;
            this.radANFPreAGC.Text = "Pre-AGC";
            this.radANFPreAGC.UseVisualStyleBackColor = true;
            // 
            // radANFPostAGC
            // 
            this.radANFPostAGC.AutoSize = true;
            this.radANFPostAGC.Checked = true;
            this.radANFPostAGC.Image = null;
            this.radANFPostAGC.Location = new System.Drawing.Point(6, 65);
            this.radANFPostAGC.Name = "radANFPostAGC";
            this.radANFPostAGC.Size = new System.Drawing.Size(71, 17);
            this.radANFPostAGC.TabIndex = 11;
            this.radANFPostAGC.TabStop = true;
            this.radANFPostAGC.Text = "Post-AGC";
            this.radANFPostAGC.UseVisualStyleBackColor = true;
            // 
            // grpDSPLMSANF
            // 
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFLeak);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFLeak);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFgain);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFgain);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFdelay);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFdelay);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFTaps);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFtaps);
            this.grpDSPLMSANF.Location = new System.Drawing.Point(126, 6);
            this.grpDSPLMSANF.Name = "grpDSPLMSANF";
            this.grpDSPLMSANF.Size = new System.Drawing.Size(115, 128);
            this.grpDSPLMSANF.TabIndex = 32;
            this.grpDSPLMSANF.TabStop = false;
            this.grpDSPLMSANF.Text = "ANF";
            // 
            // lblLMSANFLeak
            // 
            this.lblLMSANFLeak.Image = null;
            this.lblLMSANFLeak.Location = new System.Drawing.Point(8, 96);
            this.lblLMSANFLeak.Name = "lblLMSANFLeak";
            this.lblLMSANFLeak.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFLeak.TabIndex = 9;
            this.lblLMSANFLeak.Text = "Leak:";
            // 
            // udLMSANFLeak
            // 
            this.udLMSANFLeak.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFLeak.Location = new System.Drawing.Point(56, 96);
            this.udLMSANFLeak.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSANFLeak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFLeak.Name = "udLMSANFLeak";
            this.udLMSANFLeak.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFLeak.TabIndex = 8;
            this.udLMSANFLeak.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblLMSANFgain
            // 
            this.lblLMSANFgain.Image = null;
            this.lblLMSANFgain.Location = new System.Drawing.Point(8, 72);
            this.lblLMSANFgain.Name = "lblLMSANFgain";
            this.lblLMSANFgain.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFgain.TabIndex = 6;
            this.lblLMSANFgain.Text = "Gain:";
            // 
            // udLMSANFgain
            // 
            this.udLMSANFgain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFgain.Location = new System.Drawing.Point(56, 72);
            this.udLMSANFgain.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSANFgain.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFgain.Name = "udLMSANFgain";
            this.udLMSANFgain.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFgain.TabIndex = 3;
            this.udLMSANFgain.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblLMSANFdelay
            // 
            this.lblLMSANFdelay.Image = null;
            this.lblLMSANFdelay.Location = new System.Drawing.Point(8, 48);
            this.lblLMSANFdelay.Name = "lblLMSANFdelay";
            this.lblLMSANFdelay.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFdelay.TabIndex = 4;
            this.lblLMSANFdelay.Text = "Delay:";
            // 
            // udLMSANFdelay
            // 
            this.udLMSANFdelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFdelay.Location = new System.Drawing.Point(56, 48);
            this.udLMSANFdelay.Maximum = new decimal(new int[] {
            1023,
            0,
            0,
            0});
            this.udLMSANFdelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFdelay.Name = "udLMSANFdelay";
            this.udLMSANFdelay.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFdelay.TabIndex = 2;
            this.udLMSANFdelay.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // lblLMSANFTaps
            // 
            this.lblLMSANFTaps.Image = null;
            this.lblLMSANFTaps.Location = new System.Drawing.Point(8, 24);
            this.lblLMSANFTaps.Name = "lblLMSANFTaps";
            this.lblLMSANFTaps.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFTaps.TabIndex = 2;
            this.lblLMSANFTaps.Text = "Taps:";
            // 
            // udLMSANFtaps
            // 
            this.udLMSANFtaps.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFtaps.Location = new System.Drawing.Point(56, 24);
            this.udLMSANFtaps.Maximum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.udLMSANFtaps.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFtaps.Name = "udLMSANFtaps";
            this.udLMSANFtaps.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFtaps.TabIndex = 1;
            this.udLMSANFtaps.Value = new decimal(new int[] {
            64,
            0,
            0,
            0});
            // 
            // tpAppearance
            // 
            this.tpAppearance.Controls.Add(this.tcAppearance);
            this.tpAppearance.Location = new System.Drawing.Point(4, 22);
            this.tpAppearance.Name = "tpAppearance";
            this.tpAppearance.Size = new System.Drawing.Size(584, 364);
            this.tpAppearance.TabIndex = 6;
            this.tpAppearance.Text = "Appearance";
            // 
            // tcAppearance
            // 
            this.tcAppearance.Controls.Add(this.tpAppearanceGeneral);
            this.tcAppearance.Controls.Add(this.tpAppearanceDisplay);
            this.tcAppearance.Controls.Add(this.tpAppearanceMeter);
            this.tcAppearance.Location = new System.Drawing.Point(0, 0);
            this.tcAppearance.Name = "tcAppearance";
            this.tcAppearance.SelectedIndex = 0;
            this.tcAppearance.Size = new System.Drawing.Size(600, 344);
            this.tcAppearance.TabIndex = 40;
            // 
            // tpAppearanceGeneral
            // 
            this.tpAppearanceGeneral.BackColor = System.Drawing.SystemColors.Control;
            this.tpAppearanceGeneral.Controls.Add(this.chkEnableLEDFont);
            this.tpAppearanceGeneral.Controls.Add(this.btnSkinExport);
            this.tpAppearanceGeneral.Controls.Add(this.lblGenBackground);
            this.tpAppearanceGeneral.Controls.Add(this.clrbtnGenBackground);
            this.tpAppearanceGeneral.Controls.Add(this.grpAppearanceBand);
            this.tpAppearanceGeneral.Controls.Add(this.grpAppearanceVFO);
            this.tpAppearanceGeneral.Controls.Add(this.clrbtnBtnSel);
            this.tpAppearanceGeneral.Controls.Add(this.lblAppearanceGenBtnSel);
            this.tpAppearanceGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpAppearanceGeneral.Name = "tpAppearanceGeneral";
            this.tpAppearanceGeneral.Size = new System.Drawing.Size(592, 318);
            this.tpAppearanceGeneral.TabIndex = 0;
            this.tpAppearanceGeneral.Text = "General";
            // 
            // chkEnableLEDFont
            // 
            this.chkEnableLEDFont.AutoSize = true;
            this.chkEnableLEDFont.Image = null;
            this.chkEnableLEDFont.Location = new System.Drawing.Point(457, 27);
            this.chkEnableLEDFont.Name = "chkEnableLEDFont";
            this.chkEnableLEDFont.Size = new System.Drawing.Size(71, 17);
            this.chkEnableLEDFont.TabIndex = 88;
            this.chkEnableLEDFont.Text = "LED Font";
            this.chkEnableLEDFont.UseVisualStyleBackColor = true;
            // 
            // btnSkinExport
            // 
            this.btnSkinExport.Image = null;
            this.btnSkinExport.Location = new System.Drawing.Point(16, 65);
            this.btnSkinExport.Name = "btnSkinExport";
            this.btnSkinExport.Size = new System.Drawing.Size(51, 23);
            this.btnSkinExport.TabIndex = 86;
            this.btnSkinExport.Text = "Export";
            this.btnSkinExport.UseVisualStyleBackColor = true;
            this.btnSkinExport.Visible = false;
            // 
            // lblGenBackground
            // 
            this.lblGenBackground.Image = null;
            this.lblGenBackground.Location = new System.Drawing.Point(16, 136);
            this.lblGenBackground.Name = "lblGenBackground";
            this.lblGenBackground.Size = new System.Drawing.Size(72, 32);
            this.lblGenBackground.TabIndex = 84;
            this.lblGenBackground.Text = "Overall Background:";
            this.lblGenBackground.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGenBackground.Visible = false;
            // 
            // clrbtnGenBackground
            // 
            this.clrbtnGenBackground.Automatic = "Automatic";
            this.clrbtnGenBackground.Color = System.Drawing.SystemColors.ControlDark;
            this.clrbtnGenBackground.Image = null;
            this.clrbtnGenBackground.Location = new System.Drawing.Point(88, 136);
            this.clrbtnGenBackground.MoreColors = "More Colors...";
            this.clrbtnGenBackground.Name = "clrbtnGenBackground";
            this.clrbtnGenBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnGenBackground.TabIndex = 83;
            this.clrbtnGenBackground.Visible = false;
            // 
            // grpAppearanceBand
            // 
            this.grpAppearanceBand.Controls.Add(this.clrbtnBandBackground);
            this.grpAppearanceBand.Controls.Add(this.lblBandBackground);
            this.grpAppearanceBand.Controls.Add(this.clrbtnBandLight);
            this.grpAppearanceBand.Controls.Add(this.clrbtnBandDark);
            this.grpAppearanceBand.Controls.Add(this.lblBandLight);
            this.grpAppearanceBand.Controls.Add(this.lblBandDark);
            this.grpAppearanceBand.Controls.Add(this.clrbtnOutOfBand);
            this.grpAppearanceBand.Controls.Add(this.lblOutOfBand);
            this.grpAppearanceBand.Location = new System.Drawing.Point(296, 8);
            this.grpAppearanceBand.Name = "grpAppearanceBand";
            this.grpAppearanceBand.Size = new System.Drawing.Size(144, 152);
            this.grpAppearanceBand.TabIndex = 74;
            this.grpAppearanceBand.TabStop = false;
            this.grpAppearanceBand.Text = "Band Data";
            // 
            // clrbtnBandBackground
            // 
            this.clrbtnBandBackground.Automatic = "Automatic";
            this.clrbtnBandBackground.Color = System.Drawing.Color.Black;
            this.clrbtnBandBackground.Image = null;
            this.clrbtnBandBackground.Location = new System.Drawing.Point(88, 120);
            this.clrbtnBandBackground.MoreColors = "More Colors...";
            this.clrbtnBandBackground.Name = "clrbtnBandBackground";
            this.clrbtnBandBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBandBackground.TabIndex = 75;
            // 
            // lblBandBackground
            // 
            this.lblBandBackground.Image = null;
            this.lblBandBackground.Location = new System.Drawing.Point(16, 120);
            this.lblBandBackground.Name = "lblBandBackground";
            this.lblBandBackground.Size = new System.Drawing.Size(72, 24);
            this.lblBandBackground.TabIndex = 74;
            this.lblBandBackground.Text = "Background:";
            // 
            // clrbtnBandLight
            // 
            this.clrbtnBandLight.Automatic = "Automatic";
            this.clrbtnBandLight.Color = System.Drawing.Color.Lime;
            this.clrbtnBandLight.Image = null;
            this.clrbtnBandLight.Location = new System.Drawing.Point(88, 56);
            this.clrbtnBandLight.MoreColors = "More Colors...";
            this.clrbtnBandLight.Name = "clrbtnBandLight";
            this.clrbtnBandLight.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBandLight.TabIndex = 70;
            // 
            // clrbtnBandDark
            // 
            this.clrbtnBandDark.Automatic = "Automatic";
            this.clrbtnBandDark.Color = System.Drawing.Color.Green;
            this.clrbtnBandDark.Image = null;
            this.clrbtnBandDark.Location = new System.Drawing.Point(88, 24);
            this.clrbtnBandDark.MoreColors = "More Colors...";
            this.clrbtnBandDark.Name = "clrbtnBandDark";
            this.clrbtnBandDark.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBandDark.TabIndex = 69;
            // 
            // lblBandLight
            // 
            this.lblBandLight.Image = null;
            this.lblBandLight.Location = new System.Drawing.Point(16, 56);
            this.lblBandLight.Name = "lblBandLight";
            this.lblBandLight.Size = new System.Drawing.Size(64, 24);
            this.lblBandLight.TabIndex = 63;
            this.lblBandLight.Text = "Active:";
            // 
            // lblBandDark
            // 
            this.lblBandDark.Image = null;
            this.lblBandDark.Location = new System.Drawing.Point(16, 24);
            this.lblBandDark.Name = "lblBandDark";
            this.lblBandDark.Size = new System.Drawing.Size(64, 24);
            this.lblBandDark.TabIndex = 61;
            this.lblBandDark.Text = "Inactive:";
            // 
            // clrbtnOutOfBand
            // 
            this.clrbtnOutOfBand.Automatic = "Automatic";
            this.clrbtnOutOfBand.Color = System.Drawing.Color.DimGray;
            this.clrbtnOutOfBand.Image = null;
            this.clrbtnOutOfBand.Location = new System.Drawing.Point(88, 88);
            this.clrbtnOutOfBand.MoreColors = "More Colors...";
            this.clrbtnOutOfBand.Name = "clrbtnOutOfBand";
            this.clrbtnOutOfBand.Size = new System.Drawing.Size(40, 23);
            this.clrbtnOutOfBand.TabIndex = 73;
            // 
            // lblOutOfBand
            // 
            this.lblOutOfBand.Image = null;
            this.lblOutOfBand.Location = new System.Drawing.Point(16, 88);
            this.lblOutOfBand.Name = "lblOutOfBand";
            this.lblOutOfBand.Size = new System.Drawing.Size(72, 24);
            this.lblOutOfBand.TabIndex = 72;
            this.lblOutOfBand.Text = "Out Of Band:";
            // 
            // grpAppearanceVFO
            // 
            this.grpAppearanceVFO.Controls.Add(this.clrbtnInfoButtonsColor);
            this.grpAppearanceVFO.Controls.Add(this.labelTS58);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOBackground);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOBackground);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOSmallColor);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOSmallColor);
            this.grpAppearanceVFO.Controls.Add(this.chkVFOSmallLSD);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOLight);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFODark);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOPowerOn);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOPowerOff);
            this.grpAppearanceVFO.Location = new System.Drawing.Point(144, 8);
            this.grpAppearanceVFO.Name = "grpAppearanceVFO";
            this.grpAppearanceVFO.Size = new System.Drawing.Size(144, 231);
            this.grpAppearanceVFO.TabIndex = 39;
            this.grpAppearanceVFO.TabStop = false;
            this.grpAppearanceVFO.Text = "VFO";
            // 
            // clrbtnInfoButtonsColor
            // 
            this.clrbtnInfoButtonsColor.Automatic = "Automatic";
            this.clrbtnInfoButtonsColor.Color = System.Drawing.Color.DarkOrange;
            this.clrbtnInfoButtonsColor.Image = null;
            this.clrbtnInfoButtonsColor.Location = new System.Drawing.Point(88, 189);
            this.clrbtnInfoButtonsColor.MoreColors = "More Colors...";
            this.clrbtnInfoButtonsColor.Name = "clrbtnInfoButtonsColor";
            this.clrbtnInfoButtonsColor.Size = new System.Drawing.Size(40, 23);
            this.clrbtnInfoButtonsColor.TabIndex = 75;
            // 
            // labelTS58
            // 
            this.labelTS58.Image = null;
            this.labelTS58.Location = new System.Drawing.Point(18, 189);
            this.labelTS58.Name = "labelTS58";
            this.labelTS58.Size = new System.Drawing.Size(60, 23);
            this.labelTS58.TabIndex = 74;
            this.labelTS58.Text = "Info Color:";
            // 
            // clrbtnVFOBackground
            // 
            this.clrbtnVFOBackground.Automatic = "Automatic";
            this.clrbtnVFOBackground.Color = System.Drawing.Color.Black;
            this.clrbtnVFOBackground.Image = null;
            this.clrbtnVFOBackground.Location = new System.Drawing.Point(88, 88);
            this.clrbtnVFOBackground.MoreColors = "More Colors...";
            this.clrbtnVFOBackground.Name = "clrbtnVFOBackground";
            this.clrbtnVFOBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOBackground.TabIndex = 73;
            // 
            // lblVFOBackground
            // 
            this.lblVFOBackground.Image = null;
            this.lblVFOBackground.Location = new System.Drawing.Point(16, 88);
            this.lblVFOBackground.Name = "lblVFOBackground";
            this.lblVFOBackground.Size = new System.Drawing.Size(72, 24);
            this.lblVFOBackground.TabIndex = 72;
            this.lblVFOBackground.Text = "Background:";
            // 
            // clrbtnVFOSmallColor
            // 
            this.clrbtnVFOSmallColor.Automatic = "Automatic";
            this.clrbtnVFOSmallColor.Color = System.Drawing.Color.OrangeRed;
            this.clrbtnVFOSmallColor.Image = null;
            this.clrbtnVFOSmallColor.Location = new System.Drawing.Point(88, 152);
            this.clrbtnVFOSmallColor.MoreColors = "More Colors...";
            this.clrbtnVFOSmallColor.Name = "clrbtnVFOSmallColor";
            this.clrbtnVFOSmallColor.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOSmallColor.TabIndex = 71;
            // 
            // lblVFOSmallColor
            // 
            this.lblVFOSmallColor.Image = null;
            this.lblVFOSmallColor.Location = new System.Drawing.Point(16, 152);
            this.lblVFOSmallColor.Name = "lblVFOSmallColor";
            this.lblVFOSmallColor.Size = new System.Drawing.Size(72, 24);
            this.lblVFOSmallColor.TabIndex = 70;
            this.lblVFOSmallColor.Text = "Small Color:";
            // 
            // chkVFOSmallLSD
            // 
            this.chkVFOSmallLSD.Checked = true;
            this.chkVFOSmallLSD.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVFOSmallLSD.Image = null;
            this.chkVFOSmallLSD.Location = new System.Drawing.Point(16, 120);
            this.chkVFOSmallLSD.Name = "chkVFOSmallLSD";
            this.chkVFOSmallLSD.Size = new System.Drawing.Size(104, 24);
            this.chkVFOSmallLSD.TabIndex = 69;
            this.chkVFOSmallLSD.Text = "Small 3 Digits";
            // 
            // clrbtnVFOLight
            // 
            this.clrbtnVFOLight.Automatic = "Automatic";
            this.clrbtnVFOLight.Color = System.Drawing.Color.Yellow;
            this.clrbtnVFOLight.Image = null;
            this.clrbtnVFOLight.Location = new System.Drawing.Point(88, 56);
            this.clrbtnVFOLight.MoreColors = "More Colors...";
            this.clrbtnVFOLight.Name = "clrbtnVFOLight";
            this.clrbtnVFOLight.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOLight.TabIndex = 68;
            // 
            // clrbtnVFODark
            // 
            this.clrbtnVFODark.Automatic = "Automatic";
            this.clrbtnVFODark.Color = System.Drawing.Color.Olive;
            this.clrbtnVFODark.Image = null;
            this.clrbtnVFODark.Location = new System.Drawing.Point(88, 24);
            this.clrbtnVFODark.MoreColors = "More Colors...";
            this.clrbtnVFODark.Name = "clrbtnVFODark";
            this.clrbtnVFODark.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFODark.TabIndex = 67;
            // 
            // lblVFOPowerOn
            // 
            this.lblVFOPowerOn.Image = null;
            this.lblVFOPowerOn.Location = new System.Drawing.Point(16, 56);
            this.lblVFOPowerOn.Name = "lblVFOPowerOn";
            this.lblVFOPowerOn.Size = new System.Drawing.Size(64, 24);
            this.lblVFOPowerOn.TabIndex = 59;
            this.lblVFOPowerOn.Text = "Active:";
            // 
            // lblVFOPowerOff
            // 
            this.lblVFOPowerOff.Image = null;
            this.lblVFOPowerOff.Location = new System.Drawing.Point(16, 24);
            this.lblVFOPowerOff.Name = "lblVFOPowerOff";
            this.lblVFOPowerOff.Size = new System.Drawing.Size(64, 24);
            this.lblVFOPowerOff.TabIndex = 57;
            this.lblVFOPowerOff.Text = "Inactive:";
            // 
            // clrbtnBtnSel
            // 
            this.clrbtnBtnSel.Automatic = "Automatic";
            this.clrbtnBtnSel.Color = System.Drawing.Color.Yellow;
            this.clrbtnBtnSel.Image = null;
            this.clrbtnBtnSel.Location = new System.Drawing.Point(88, 101);
            this.clrbtnBtnSel.MoreColors = "More Colors...";
            this.clrbtnBtnSel.Name = "clrbtnBtnSel";
            this.clrbtnBtnSel.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBtnSel.TabIndex = 66;
            // 
            // lblAppearanceGenBtnSel
            // 
            this.lblAppearanceGenBtnSel.Image = null;
            this.lblAppearanceGenBtnSel.Location = new System.Drawing.Point(16, 101);
            this.lblAppearanceGenBtnSel.Name = "lblAppearanceGenBtnSel";
            this.lblAppearanceGenBtnSel.Size = new System.Drawing.Size(64, 32);
            this.lblAppearanceGenBtnSel.TabIndex = 55;
            this.lblAppearanceGenBtnSel.Text = "Button Selected:";
            // 
            // tpAppearanceDisplay
            // 
            this.tpAppearanceDisplay.BackColor = System.Drawing.SystemColors.Control;
            this.tpAppearanceDisplay.Controls.Add(this.lblMultiRXFilterAlpha);
            this.tpAppearanceDisplay.Controls.Add(this.grpAppGrid);
            this.tpAppearanceDisplay.Controls.Add(this.grpAppPanadapter);
            this.tpAppearanceDisplay.Controls.Add(this.lblRX1FilterAlpha);
            this.tpAppearanceDisplay.Controls.Add(this.grpDisplayPeakCursor);
            this.tpAppearanceDisplay.Controls.Add(this.lblGridFineAlpha);
            this.tpAppearanceDisplay.Controls.Add(this.lblBackgroundAlpha);
            this.tpAppearanceDisplay.Controls.Add(this.lblGridCourseAlpha);
            this.tpAppearanceDisplay.Location = new System.Drawing.Point(4, 22);
            this.tpAppearanceDisplay.Name = "tpAppearanceDisplay";
            this.tpAppearanceDisplay.Size = new System.Drawing.Size(592, 318);
            this.tpAppearanceDisplay.TabIndex = 1;
            this.tpAppearanceDisplay.Text = "RX Display";
            // 
            // lblMultiRXFilterAlpha
            // 
            this.lblMultiRXFilterAlpha.Image = null;
            this.lblMultiRXFilterAlpha.Location = new System.Drawing.Point(521, 159);
            this.lblMultiRXFilterAlpha.Name = "lblMultiRXFilterAlpha";
            this.lblMultiRXFilterAlpha.Size = new System.Drawing.Size(40, 18);
            this.lblMultiRXFilterAlpha.TabIndex = 83;
            this.lblMultiRXFilterAlpha.Text = "Alpha:";
            this.lblMultiRXFilterAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMultiRXFilterAlpha.Visible = false;
            // 
            // grpAppGrid
            // 
            this.grpAppGrid.Controls.Add(this.tbHGridColorAlpha);
            this.grpAppGrid.Controls.Add(this.clrbtnHGridColor);
            this.grpAppGrid.Controls.Add(this.lblHGrid);
            this.grpAppGrid.Controls.Add(this.tbGridFineAlpha);
            this.grpAppGrid.Controls.Add(this.tbGridCourseAlpha);
            this.grpAppGrid.Controls.Add(this.tbBackgroundAlpha);
            this.grpAppGrid.Controls.Add(this.clrbtnGridFine);
            this.grpAppGrid.Controls.Add(this.lblGridFine);
            this.grpAppGrid.Controls.Add(this.lblDisplayGridColor);
            this.grpAppGrid.Controls.Add(this.clrbtnBackground);
            this.grpAppGrid.Controls.Add(this.udDisplayLineWidth);
            this.grpAppGrid.Controls.Add(this.clrbtnGrid);
            this.grpAppGrid.Controls.Add(this.lblDisplayLineWidth);
            this.grpAppGrid.Controls.Add(this.lblDisplayBackgroundColor);
            this.grpAppGrid.Controls.Add(this.clrbtnDataLine);
            this.grpAppGrid.Controls.Add(this.clrbtnZeroLine);
            this.grpAppGrid.Controls.Add(this.lblDisplayDataLineColor);
            this.grpAppGrid.Controls.Add(this.lblDisplayZeroLineColor);
            this.grpAppGrid.Controls.Add(this.clrbtnText);
            this.grpAppGrid.Controls.Add(this.lblDisplayTextColor);
            this.grpAppGrid.Location = new System.Drawing.Point(230, 5);
            this.grpAppGrid.Name = "grpAppGrid";
            this.grpAppGrid.Size = new System.Drawing.Size(200, 256);
            this.grpAppGrid.TabIndex = 78;
            this.grpAppGrid.TabStop = false;
            this.grpAppGrid.Text = "Grid                                     Alpha";
            // 
            // tbHGridColorAlpha
            // 
            this.tbHGridColorAlpha.AutoSize = false;
            this.tbHGridColorAlpha.Location = new System.Drawing.Point(130, 110);
            this.tbHGridColorAlpha.Maximum = 255;
            this.tbHGridColorAlpha.Name = "tbHGridColorAlpha";
            this.tbHGridColorAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbHGridColorAlpha.TabIndex = 88;
            this.tbHGridColorAlpha.TickFrequency = 64;
            this.tbHGridColorAlpha.Value = 16;
            // 
            // clrbtnHGridColor
            // 
            this.clrbtnHGridColor.Automatic = "Automatic";
            this.clrbtnHGridColor.Color = System.Drawing.Color.White;
            this.clrbtnHGridColor.Image = null;
            this.clrbtnHGridColor.Location = new System.Drawing.Point(82, 110);
            this.clrbtnHGridColor.MoreColors = "More Colors...";
            this.clrbtnHGridColor.Name = "clrbtnHGridColor";
            this.clrbtnHGridColor.Size = new System.Drawing.Size(40, 23);
            this.clrbtnHGridColor.TabIndex = 87;
            // 
            // lblHGrid
            // 
            this.lblHGrid.Image = null;
            this.lblHGrid.Location = new System.Drawing.Point(8, 110);
            this.lblHGrid.Name = "lblHGrid";
            this.lblHGrid.Size = new System.Drawing.Size(60, 20);
            this.lblHGrid.TabIndex = 86;
            this.lblHGrid.Text = "H-Grid:";
            this.lblHGrid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbGridFineAlpha
            // 
            this.tbGridFineAlpha.AutoSize = false;
            this.tbGridFineAlpha.Location = new System.Drawing.Point(130, 80);
            this.tbGridFineAlpha.Maximum = 255;
            this.tbGridFineAlpha.Name = "tbGridFineAlpha";
            this.tbGridFineAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbGridFineAlpha.TabIndex = 85;
            this.tbGridFineAlpha.TickFrequency = 64;
            this.tbGridFineAlpha.Value = 16;
            // 
            // tbGridCourseAlpha
            // 
            this.tbGridCourseAlpha.AutoSize = false;
            this.tbGridCourseAlpha.Location = new System.Drawing.Point(130, 50);
            this.tbGridCourseAlpha.Maximum = 255;
            this.tbGridCourseAlpha.Name = "tbGridCourseAlpha";
            this.tbGridCourseAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbGridCourseAlpha.TabIndex = 84;
            this.tbGridCourseAlpha.TickFrequency = 64;
            this.tbGridCourseAlpha.Value = 42;
            // 
            // tbBackgroundAlpha
            // 
            this.tbBackgroundAlpha.AutoSize = false;
            this.tbBackgroundAlpha.Location = new System.Drawing.Point(130, 20);
            this.tbBackgroundAlpha.Maximum = 255;
            this.tbBackgroundAlpha.Name = "tbBackgroundAlpha";
            this.tbBackgroundAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbBackgroundAlpha.TabIndex = 83;
            this.tbBackgroundAlpha.TickFrequency = 64;
            this.tbBackgroundAlpha.Value = 16;
            // 
            // clrbtnGridFine
            // 
            this.clrbtnGridFine.Automatic = "Automatic";
            this.clrbtnGridFine.Color = System.Drawing.Color.White;
            this.clrbtnGridFine.Image = null;
            this.clrbtnGridFine.Location = new System.Drawing.Point(82, 80);
            this.clrbtnGridFine.MoreColors = "More Colors...";
            this.clrbtnGridFine.Name = "clrbtnGridFine";
            this.clrbtnGridFine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnGridFine.TabIndex = 75;
            // 
            // lblGridFine
            // 
            this.lblGridFine.Image = null;
            this.lblGridFine.Location = new System.Drawing.Point(8, 80);
            this.lblGridFine.Name = "lblGridFine";
            this.lblGridFine.Size = new System.Drawing.Size(72, 20);
            this.lblGridFine.TabIndex = 74;
            this.lblGridFine.Text = "V-Grid Fine:";
            this.lblGridFine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDisplayGridColor
            // 
            this.lblDisplayGridColor.Image = null;
            this.lblDisplayGridColor.Location = new System.Drawing.Point(8, 50);
            this.lblDisplayGridColor.Name = "lblDisplayGridColor";
            this.lblDisplayGridColor.Size = new System.Drawing.Size(72, 20);
            this.lblDisplayGridColor.TabIndex = 35;
            this.lblDisplayGridColor.Text = "V-Grid:";
            this.lblDisplayGridColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnBackground
            // 
            this.clrbtnBackground.Automatic = "Automatic";
            this.clrbtnBackground.Color = System.Drawing.Color.Black;
            this.clrbtnBackground.Image = null;
            this.clrbtnBackground.Location = new System.Drawing.Point(82, 20);
            this.clrbtnBackground.MoreColors = "More Colors...";
            this.clrbtnBackground.Name = "clrbtnBackground";
            this.clrbtnBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBackground.TabIndex = 68;
            // 
            // udDisplayLineWidth
            // 
            this.udDisplayLineWidth.DecimalPlaces = 1;
            this.udDisplayLineWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.udDisplayLineWidth.Location = new System.Drawing.Point(82, 230);
            this.udDisplayLineWidth.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            65536});
            this.udDisplayLineWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.udDisplayLineWidth.Name = "udDisplayLineWidth";
            this.udDisplayLineWidth.Size = new System.Drawing.Size(40, 20);
            this.udDisplayLineWidth.TabIndex = 42;
            this.udDisplayLineWidth.Value = new decimal(new int[] {
            10,
            0,
            0,
            65536});
            // 
            // clrbtnGrid
            // 
            this.clrbtnGrid.Automatic = "Automatic";
            this.clrbtnGrid.Color = System.Drawing.Color.White;
            this.clrbtnGrid.Image = null;
            this.clrbtnGrid.Location = new System.Drawing.Point(82, 50);
            this.clrbtnGrid.MoreColors = "More Colors...";
            this.clrbtnGrid.Name = "clrbtnGrid";
            this.clrbtnGrid.Size = new System.Drawing.Size(40, 23);
            this.clrbtnGrid.TabIndex = 69;
            // 
            // lblDisplayLineWidth
            // 
            this.lblDisplayLineWidth.Image = null;
            this.lblDisplayLineWidth.Location = new System.Drawing.Point(8, 230);
            this.lblDisplayLineWidth.Name = "lblDisplayLineWidth";
            this.lblDisplayLineWidth.Size = new System.Drawing.Size(64, 20);
            this.lblDisplayLineWidth.TabIndex = 43;
            this.lblDisplayLineWidth.Text = "Line Width:";
            this.lblDisplayLineWidth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDisplayBackgroundColor
            // 
            this.lblDisplayBackgroundColor.Image = null;
            this.lblDisplayBackgroundColor.Location = new System.Drawing.Point(8, 23);
            this.lblDisplayBackgroundColor.Name = "lblDisplayBackgroundColor";
            this.lblDisplayBackgroundColor.Size = new System.Drawing.Size(72, 20);
            this.lblDisplayBackgroundColor.TabIndex = 34;
            this.lblDisplayBackgroundColor.Text = "Background:";
            this.lblDisplayBackgroundColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnDataLine
            // 
            this.clrbtnDataLine.Automatic = "Automatic";
            this.clrbtnDataLine.Color = System.Drawing.Color.White;
            this.clrbtnDataLine.Image = null;
            this.clrbtnDataLine.Location = new System.Drawing.Point(82, 200);
            this.clrbtnDataLine.MoreColors = "More Colors...";
            this.clrbtnDataLine.Name = "clrbtnDataLine";
            this.clrbtnDataLine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnDataLine.TabIndex = 73;
            // 
            // clrbtnZeroLine
            // 
            this.clrbtnZeroLine.Automatic = "Automatic";
            this.clrbtnZeroLine.Color = System.Drawing.Color.Red;
            this.clrbtnZeroLine.Image = null;
            this.clrbtnZeroLine.Location = new System.Drawing.Point(82, 140);
            this.clrbtnZeroLine.MoreColors = "More Colors...";
            this.clrbtnZeroLine.Name = "clrbtnZeroLine";
            this.clrbtnZeroLine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnZeroLine.TabIndex = 70;
            // 
            // lblDisplayDataLineColor
            // 
            this.lblDisplayDataLineColor.Image = null;
            this.lblDisplayDataLineColor.Location = new System.Drawing.Point(8, 200);
            this.lblDisplayDataLineColor.Name = "lblDisplayDataLineColor";
            this.lblDisplayDataLineColor.Size = new System.Drawing.Size(64, 20);
            this.lblDisplayDataLineColor.TabIndex = 41;
            this.lblDisplayDataLineColor.Text = "Data Line:";
            this.lblDisplayDataLineColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDisplayZeroLineColor
            // 
            this.lblDisplayZeroLineColor.Image = null;
            this.lblDisplayZeroLineColor.Location = new System.Drawing.Point(8, 140);
            this.lblDisplayZeroLineColor.Name = "lblDisplayZeroLineColor";
            this.lblDisplayZeroLineColor.Size = new System.Drawing.Size(72, 20);
            this.lblDisplayZeroLineColor.TabIndex = 36;
            this.lblDisplayZeroLineColor.Text = "Zero Line:";
            this.lblDisplayZeroLineColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnText
            // 
            this.clrbtnText.Automatic = "Automatic";
            this.clrbtnText.Color = System.Drawing.Color.Yellow;
            this.clrbtnText.Image = null;
            this.clrbtnText.Location = new System.Drawing.Point(82, 170);
            this.clrbtnText.MoreColors = "More Colors...";
            this.clrbtnText.Name = "clrbtnText";
            this.clrbtnText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnText.TabIndex = 72;
            // 
            // lblDisplayTextColor
            // 
            this.lblDisplayTextColor.Image = null;
            this.lblDisplayTextColor.Location = new System.Drawing.Point(8, 170);
            this.lblDisplayTextColor.Name = "lblDisplayTextColor";
            this.lblDisplayTextColor.Size = new System.Drawing.Size(64, 20);
            this.lblDisplayTextColor.TabIndex = 39;
            this.lblDisplayTextColor.Text = "Text:";
            this.lblDisplayTextColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpAppPanadapter
            // 
            this.grpAppPanadapter.Controls.Add(this.chkGridControl);
            this.grpAppPanadapter.Controls.Add(this.tbMultiRXFilterAlpha);
            this.grpAppPanadapter.Controls.Add(this.clrbtnSubRXZero);
            this.grpAppPanadapter.Controls.Add(this.chkShowFreqOffset);
            this.grpAppPanadapter.Controls.Add(this.tbRX1FilterAlpha);
            this.grpAppPanadapter.Controls.Add(this.lblSubRXZeroLine);
            this.grpAppPanadapter.Controls.Add(this.clrbtnSubRXFilter);
            this.grpAppPanadapter.Controls.Add(this.lblSubRXFilterColor);
            this.grpAppPanadapter.Controls.Add(this.clrbtnBandEdge);
            this.grpAppPanadapter.Controls.Add(this.lblBandEdge);
            this.grpAppPanadapter.Controls.Add(this.clrbtnTXFilter);
            this.grpAppPanadapter.Controls.Add(this.lblTXFilterColor);
            this.grpAppPanadapter.Controls.Add(this.lblDisplayFilterColor);
            this.grpAppPanadapter.Controls.Add(this.clrbtnFilter);
            this.grpAppPanadapter.Location = new System.Drawing.Point(20, 5);
            this.grpAppPanadapter.Name = "grpAppPanadapter";
            this.grpAppPanadapter.Size = new System.Drawing.Size(200, 256);
            this.grpAppPanadapter.TabIndex = 77;
            this.grpAppPanadapter.TabStop = false;
            this.grpAppPanadapter.Text = "Panadapter                           Alpha";
            // 
            // chkGridControl
            // 
            this.chkGridControl.Checked = true;
            this.chkGridControl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGridControl.Image = null;
            this.chkGridControl.Location = new System.Drawing.Point(8, 200);
            this.chkGridControl.Name = "chkGridControl";
            this.chkGridControl.Size = new System.Drawing.Size(120, 16);
            this.chkGridControl.TabIndex = 83;
            this.chkGridControl.Text = "Display Grid";
            // 
            // tbMultiRXFilterAlpha
            // 
            this.tbMultiRXFilterAlpha.AutoSize = false;
            this.tbMultiRXFilterAlpha.Location = new System.Drawing.Point(130, 110);
            this.tbMultiRXFilterAlpha.Maximum = 255;
            this.tbMultiRXFilterAlpha.Name = "tbMultiRXFilterAlpha";
            this.tbMultiRXFilterAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbMultiRXFilterAlpha.TabIndex = 82;
            this.tbMultiRXFilterAlpha.TickFrequency = 64;
            this.tbMultiRXFilterAlpha.Value = 65;
            // 
            // clrbtnSubRXZero
            // 
            this.clrbtnSubRXZero.Automatic = "Automatic";
            this.clrbtnSubRXZero.Color = System.Drawing.Color.LightSkyBlue;
            this.clrbtnSubRXZero.Image = null;
            this.clrbtnSubRXZero.Location = new System.Drawing.Point(80, 140);
            this.clrbtnSubRXZero.MoreColors = "More Colors...";
            this.clrbtnSubRXZero.Name = "clrbtnSubRXZero";
            this.clrbtnSubRXZero.Size = new System.Drawing.Size(40, 23);
            this.clrbtnSubRXZero.TabIndex = 81;
            // 
            // chkShowFreqOffset
            // 
            this.chkShowFreqOffset.Image = null;
            this.chkShowFreqOffset.Location = new System.Drawing.Point(8, 230);
            this.chkShowFreqOffset.Name = "chkShowFreqOffset";
            this.chkShowFreqOffset.Size = new System.Drawing.Size(120, 16);
            this.chkShowFreqOffset.TabIndex = 77;
            this.chkShowFreqOffset.Text = "Show Freq Offset";
            // 
            // tbRX1FilterAlpha
            // 
            this.tbRX1FilterAlpha.AutoSize = false;
            this.tbRX1FilterAlpha.Location = new System.Drawing.Point(130, 20);
            this.tbRX1FilterAlpha.Maximum = 255;
            this.tbRX1FilterAlpha.Name = "tbRX1FilterAlpha";
            this.tbRX1FilterAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbRX1FilterAlpha.TabIndex = 78;
            this.tbRX1FilterAlpha.TickFrequency = 64;
            this.tbRX1FilterAlpha.Value = 65;
            // 
            // lblSubRXZeroLine
            // 
            this.lblSubRXZeroLine.Image = null;
            this.lblSubRXZeroLine.Location = new System.Drawing.Point(8, 140);
            this.lblSubRXZeroLine.Name = "lblSubRXZeroLine";
            this.lblSubRXZeroLine.Size = new System.Drawing.Size(64, 30);
            this.lblSubRXZeroLine.TabIndex = 80;
            this.lblSubRXZeroLine.Text = "MultiRX Zero Line:";
            // 
            // clrbtnSubRXFilter
            // 
            this.clrbtnSubRXFilter.Automatic = "Automatic";
            this.clrbtnSubRXFilter.Color = System.Drawing.Color.Blue;
            this.clrbtnSubRXFilter.Image = null;
            this.clrbtnSubRXFilter.Location = new System.Drawing.Point(80, 110);
            this.clrbtnSubRXFilter.MoreColors = "More Colors...";
            this.clrbtnSubRXFilter.Name = "clrbtnSubRXFilter";
            this.clrbtnSubRXFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnSubRXFilter.TabIndex = 79;
            // 
            // lblSubRXFilterColor
            // 
            this.lblSubRXFilterColor.Image = null;
            this.lblSubRXFilterColor.Location = new System.Drawing.Point(8, 110);
            this.lblSubRXFilterColor.Name = "lblSubRXFilterColor";
            this.lblSubRXFilterColor.Size = new System.Drawing.Size(64, 32);
            this.lblSubRXFilterColor.TabIndex = 78;
            this.lblSubRXFilterColor.Text = "MultiRX Filter Color:";
            // 
            // clrbtnBandEdge
            // 
            this.clrbtnBandEdge.Automatic = "Automatic";
            this.clrbtnBandEdge.Color = System.Drawing.Color.Red;
            this.clrbtnBandEdge.Image = null;
            this.clrbtnBandEdge.Location = new System.Drawing.Point(80, 80);
            this.clrbtnBandEdge.MoreColors = "More Colors...";
            this.clrbtnBandEdge.Name = "clrbtnBandEdge";
            this.clrbtnBandEdge.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBandEdge.TabIndex = 71;
            // 
            // lblBandEdge
            // 
            this.lblBandEdge.Image = null;
            this.lblBandEdge.Location = new System.Drawing.Point(8, 80);
            this.lblBandEdge.Name = "lblBandEdge";
            this.lblBandEdge.Size = new System.Drawing.Size(64, 24);
            this.lblBandEdge.TabIndex = 65;
            this.lblBandEdge.Text = "Band Edge:";
            this.lblBandEdge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnTXFilter
            // 
            this.clrbtnTXFilter.Automatic = "Automatic";
            this.clrbtnTXFilter.Color = System.Drawing.Color.Yellow;
            this.clrbtnTXFilter.Image = null;
            this.clrbtnTXFilter.Location = new System.Drawing.Point(80, 50);
            this.clrbtnTXFilter.MoreColors = "More Colors...";
            this.clrbtnTXFilter.Name = "clrbtnTXFilter";
            this.clrbtnTXFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnTXFilter.TabIndex = 76;
            // 
            // lblTXFilterColor
            // 
            this.lblTXFilterColor.Image = null;
            this.lblTXFilterColor.Location = new System.Drawing.Point(8, 50);
            this.lblTXFilterColor.Name = "lblTXFilterColor";
            this.lblTXFilterColor.Size = new System.Drawing.Size(64, 30);
            this.lblTXFilterColor.TabIndex = 75;
            this.lblTXFilterColor.Text = "TX Filter Color:";
            // 
            // lblDisplayFilterColor
            // 
            this.lblDisplayFilterColor.Image = null;
            this.lblDisplayFilterColor.Location = new System.Drawing.Point(8, 20);
            this.lblDisplayFilterColor.Name = "lblDisplayFilterColor";
            this.lblDisplayFilterColor.Size = new System.Drawing.Size(64, 30);
            this.lblDisplayFilterColor.TabIndex = 45;
            this.lblDisplayFilterColor.Text = "Main RX Filter Color:";
            // 
            // clrbtnFilter
            // 
            this.clrbtnFilter.Automatic = "Automatic";
            this.clrbtnFilter.Color = System.Drawing.Color.White;
            this.clrbtnFilter.Image = null;
            this.clrbtnFilter.Location = new System.Drawing.Point(80, 20);
            this.clrbtnFilter.MoreColors = "More Colors...";
            this.clrbtnFilter.Name = "clrbtnFilter";
            this.clrbtnFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnFilter.TabIndex = 71;
            // 
            // lblRX1FilterAlpha
            // 
            this.lblRX1FilterAlpha.Image = null;
            this.lblRX1FilterAlpha.Location = new System.Drawing.Point(521, 120);
            this.lblRX1FilterAlpha.Name = "lblRX1FilterAlpha";
            this.lblRX1FilterAlpha.Size = new System.Drawing.Size(40, 18);
            this.lblRX1FilterAlpha.TabIndex = 79;
            this.lblRX1FilterAlpha.Text = "Alpha:";
            this.lblRX1FilterAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRX1FilterAlpha.Visible = false;
            // 
            // grpDisplayPeakCursor
            // 
            this.grpDisplayPeakCursor.Controls.Add(this.clrbtnPeakBackground);
            this.grpDisplayPeakCursor.Controls.Add(this.lblPeakBackground);
            this.grpDisplayPeakCursor.Controls.Add(this.clrbtnPeakText);
            this.grpDisplayPeakCursor.Controls.Add(this.lblPeakText);
            this.grpDisplayPeakCursor.Location = new System.Drawing.Point(441, 5);
            this.grpDisplayPeakCursor.Name = "grpDisplayPeakCursor";
            this.grpDisplayPeakCursor.Size = new System.Drawing.Size(136, 96);
            this.grpDisplayPeakCursor.TabIndex = 74;
            this.grpDisplayPeakCursor.TabStop = false;
            this.grpDisplayPeakCursor.Text = "Cursor/Peak Readout";
            // 
            // clrbtnPeakBackground
            // 
            this.clrbtnPeakBackground.Automatic = "Automatic";
            this.clrbtnPeakBackground.Color = System.Drawing.Color.Black;
            this.clrbtnPeakBackground.Image = null;
            this.clrbtnPeakBackground.Location = new System.Drawing.Point(80, 56);
            this.clrbtnPeakBackground.MoreColors = "More Colors...";
            this.clrbtnPeakBackground.Name = "clrbtnPeakBackground";
            this.clrbtnPeakBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnPeakBackground.TabIndex = 73;
            // 
            // lblPeakBackground
            // 
            this.lblPeakBackground.Image = null;
            this.lblPeakBackground.Location = new System.Drawing.Point(8, 56);
            this.lblPeakBackground.Name = "lblPeakBackground";
            this.lblPeakBackground.Size = new System.Drawing.Size(72, 20);
            this.lblPeakBackground.TabIndex = 72;
            this.lblPeakBackground.Text = "Background:";
            this.lblPeakBackground.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnPeakText
            // 
            this.clrbtnPeakText.Automatic = "Automatic";
            this.clrbtnPeakText.Color = System.Drawing.Color.DodgerBlue;
            this.clrbtnPeakText.Image = null;
            this.clrbtnPeakText.Location = new System.Drawing.Point(80, 24);
            this.clrbtnPeakText.MoreColors = "More Colors...";
            this.clrbtnPeakText.Name = "clrbtnPeakText";
            this.clrbtnPeakText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnPeakText.TabIndex = 71;
            // 
            // lblPeakText
            // 
            this.lblPeakText.Image = null;
            this.lblPeakText.Location = new System.Drawing.Point(8, 24);
            this.lblPeakText.Name = "lblPeakText";
            this.lblPeakText.Size = new System.Drawing.Size(64, 20);
            this.lblPeakText.TabIndex = 65;
            this.lblPeakText.Text = "Peak Text:";
            this.lblPeakText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGridFineAlpha
            // 
            this.lblGridFineAlpha.Image = null;
            this.lblGridFineAlpha.Location = new System.Drawing.Point(473, 202);
            this.lblGridFineAlpha.Name = "lblGridFineAlpha";
            this.lblGridFineAlpha.Size = new System.Drawing.Size(40, 18);
            this.lblGridFineAlpha.TabIndex = 82;
            this.lblGridFineAlpha.Text = "Alpha:";
            this.lblGridFineAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGridFineAlpha.Visible = false;
            // 
            // lblBackgroundAlpha
            // 
            this.lblBackgroundAlpha.Image = null;
            this.lblBackgroundAlpha.Location = new System.Drawing.Point(473, 120);
            this.lblBackgroundAlpha.Name = "lblBackgroundAlpha";
            this.lblBackgroundAlpha.Size = new System.Drawing.Size(40, 18);
            this.lblBackgroundAlpha.TabIndex = 80;
            this.lblBackgroundAlpha.Text = "Alpha:";
            this.lblBackgroundAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBackgroundAlpha.Visible = false;
            // 
            // lblGridCourseAlpha
            // 
            this.lblGridCourseAlpha.Image = null;
            this.lblGridCourseAlpha.Location = new System.Drawing.Point(473, 159);
            this.lblGridCourseAlpha.Name = "lblGridCourseAlpha";
            this.lblGridCourseAlpha.Size = new System.Drawing.Size(40, 18);
            this.lblGridCourseAlpha.TabIndex = 81;
            this.lblGridCourseAlpha.Text = "Alpha:";
            this.lblGridCourseAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGridCourseAlpha.Visible = false;
            // 
            // tpAppearanceMeter
            // 
            this.tpAppearanceMeter.BackColor = System.Drawing.SystemColors.Control;
            this.tpAppearanceMeter.Controls.Add(this.labelTS2);
            this.tpAppearanceMeter.Controls.Add(this.clrbtnMeterDigBackground);
            this.tpAppearanceMeter.Controls.Add(this.lblMeterDigitalText);
            this.tpAppearanceMeter.Controls.Add(this.clrbtnMeterDigText);
            this.tpAppearanceMeter.Controls.Add(this.grpMeterEdge);
            this.tpAppearanceMeter.Controls.Add(this.grpAppearanceMeter);
            this.tpAppearanceMeter.Controls.Add(this.lblMeterType);
            this.tpAppearanceMeter.Controls.Add(this.comboMeterType);
            this.tpAppearanceMeter.Location = new System.Drawing.Point(4, 22);
            this.tpAppearanceMeter.Name = "tpAppearanceMeter";
            this.tpAppearanceMeter.Size = new System.Drawing.Size(592, 318);
            this.tpAppearanceMeter.TabIndex = 2;
            this.tpAppearanceMeter.Text = "Meter";
            // 
            // labelTS2
            // 
            this.labelTS2.Image = null;
            this.labelTS2.Location = new System.Drawing.Point(24, 80);
            this.labelTS2.Name = "labelTS2";
            this.labelTS2.Size = new System.Drawing.Size(72, 32);
            this.labelTS2.TabIndex = 83;
            this.labelTS2.Text = "Digital Background:";
            // 
            // clrbtnMeterDigBackground
            // 
            this.clrbtnMeterDigBackground.Automatic = "Automatic";
            this.clrbtnMeterDigBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterDigBackground.Image = null;
            this.clrbtnMeterDigBackground.Location = new System.Drawing.Point(96, 80);
            this.clrbtnMeterDigBackground.MoreColors = "More Colors...";
            this.clrbtnMeterDigBackground.Name = "clrbtnMeterDigBackground";
            this.clrbtnMeterDigBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterDigBackground.TabIndex = 84;
            // 
            // lblMeterDigitalText
            // 
            this.lblMeterDigitalText.Image = null;
            this.lblMeterDigitalText.Location = new System.Drawing.Point(24, 48);
            this.lblMeterDigitalText.Name = "lblMeterDigitalText";
            this.lblMeterDigitalText.Size = new System.Drawing.Size(72, 24);
            this.lblMeterDigitalText.TabIndex = 81;
            this.lblMeterDigitalText.Text = "Digital Text:";
            // 
            // clrbtnMeterDigText
            // 
            this.clrbtnMeterDigText.Automatic = "Automatic";
            this.clrbtnMeterDigText.Color = System.Drawing.Color.Yellow;
            this.clrbtnMeterDigText.Image = null;
            this.clrbtnMeterDigText.Location = new System.Drawing.Point(96, 48);
            this.clrbtnMeterDigText.MoreColors = "More Colors...";
            this.clrbtnMeterDigText.Name = "clrbtnMeterDigText";
            this.clrbtnMeterDigText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterDigText.TabIndex = 82;
            // 
            // grpMeterEdge
            // 
            this.grpMeterEdge.Controls.Add(this.tbMeterEdgeBackgroundAlpha);
            this.grpMeterEdge.Controls.Add(this.clrbtnEdgeIndicator);
            this.grpMeterEdge.Controls.Add(this.labelTS1);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeBackground);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeBackground);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeHigh);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeHigh);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeLow);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeLow);
            this.grpMeterEdge.Location = new System.Drawing.Point(312, 8);
            this.grpMeterEdge.Name = "grpMeterEdge";
            this.grpMeterEdge.Size = new System.Drawing.Size(206, 160);
            this.grpMeterEdge.TabIndex = 80;
            this.grpMeterEdge.TabStop = false;
            this.grpMeterEdge.Text = "Edge Style";
            // 
            // tbMeterEdgeBackgroundAlpha
            // 
            this.tbMeterEdgeBackgroundAlpha.AutoSize = false;
            this.tbMeterEdgeBackgroundAlpha.Location = new System.Drawing.Point(128, 88);
            this.tbMeterEdgeBackgroundAlpha.Maximum = 255;
            this.tbMeterEdgeBackgroundAlpha.Name = "tbMeterEdgeBackgroundAlpha";
            this.tbMeterEdgeBackgroundAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbMeterEdgeBackgroundAlpha.TabIndex = 89;
            this.tbMeterEdgeBackgroundAlpha.TickFrequency = 64;
            this.tbMeterEdgeBackgroundAlpha.Value = 255;
            // 
            // clrbtnEdgeIndicator
            // 
            this.clrbtnEdgeIndicator.Automatic = "Automatic";
            this.clrbtnEdgeIndicator.Color = System.Drawing.Color.Yellow;
            this.clrbtnEdgeIndicator.ForeColor = System.Drawing.Color.Black;
            this.clrbtnEdgeIndicator.Image = null;
            this.clrbtnEdgeIndicator.Location = new System.Drawing.Point(80, 120);
            this.clrbtnEdgeIndicator.MoreColors = "More Colors...";
            this.clrbtnEdgeIndicator.Name = "clrbtnEdgeIndicator";
            this.clrbtnEdgeIndicator.Size = new System.Drawing.Size(40, 23);
            this.clrbtnEdgeIndicator.TabIndex = 79;
            // 
            // labelTS1
            // 
            this.labelTS1.Image = null;
            this.labelTS1.Location = new System.Drawing.Point(8, 120);
            this.labelTS1.Name = "labelTS1";
            this.labelTS1.Size = new System.Drawing.Size(56, 24);
            this.labelTS1.TabIndex = 78;
            this.labelTS1.Text = "Indicator:";
            // 
            // clrbtnMeterEdgeBackground
            // 
            this.clrbtnMeterEdgeBackground.Automatic = "Automatic";
            this.clrbtnMeterEdgeBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterEdgeBackground.ForeColor = System.Drawing.Color.Black;
            this.clrbtnMeterEdgeBackground.Image = null;
            this.clrbtnMeterEdgeBackground.Location = new System.Drawing.Point(80, 88);
            this.clrbtnMeterEdgeBackground.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeBackground.Name = "clrbtnMeterEdgeBackground";
            this.clrbtnMeterEdgeBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeBackground.TabIndex = 77;
            // 
            // lblMeterEdgeBackground
            // 
            this.lblMeterEdgeBackground.Image = null;
            this.lblMeterEdgeBackground.Location = new System.Drawing.Point(8, 88);
            this.lblMeterEdgeBackground.Name = "lblMeterEdgeBackground";
            this.lblMeterEdgeBackground.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeBackground.TabIndex = 76;
            this.lblMeterEdgeBackground.Text = "Background:";
            // 
            // clrbtnMeterEdgeHigh
            // 
            this.clrbtnMeterEdgeHigh.Automatic = "Automatic";
            this.clrbtnMeterEdgeHigh.Color = System.Drawing.Color.Red;
            this.clrbtnMeterEdgeHigh.Image = null;
            this.clrbtnMeterEdgeHigh.Location = new System.Drawing.Point(80, 56);
            this.clrbtnMeterEdgeHigh.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeHigh.Name = "clrbtnMeterEdgeHigh";
            this.clrbtnMeterEdgeHigh.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeHigh.TabIndex = 75;
            // 
            // lblMeterEdgeHigh
            // 
            this.lblMeterEdgeHigh.Image = null;
            this.lblMeterEdgeHigh.Location = new System.Drawing.Point(8, 56);
            this.lblMeterEdgeHigh.Name = "lblMeterEdgeHigh";
            this.lblMeterEdgeHigh.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeHigh.TabIndex = 53;
            this.lblMeterEdgeHigh.Text = "High Color:";
            // 
            // lblMeterEdgeLow
            // 
            this.lblMeterEdgeLow.Image = null;
            this.lblMeterEdgeLow.Location = new System.Drawing.Point(8, 24);
            this.lblMeterEdgeLow.Name = "lblMeterEdgeLow";
            this.lblMeterEdgeLow.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeLow.TabIndex = 51;
            this.lblMeterEdgeLow.Text = "Low Color:";
            // 
            // clrbtnMeterEdgeLow
            // 
            this.clrbtnMeterEdgeLow.Automatic = "Automatic";
            this.clrbtnMeterEdgeLow.Color = System.Drawing.Color.White;
            this.clrbtnMeterEdgeLow.Image = null;
            this.clrbtnMeterEdgeLow.Location = new System.Drawing.Point(80, 24);
            this.clrbtnMeterEdgeLow.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeLow.Name = "clrbtnMeterEdgeLow";
            this.clrbtnMeterEdgeLow.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeLow.TabIndex = 74;
            // 
            // grpAppearanceMeter
            // 
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterBackground);
            this.grpAppearanceMeter.Controls.Add(this.lblMeterBackground);
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterRight);
            this.grpAppearanceMeter.Controls.Add(this.lblAppearanceMeterRight);
            this.grpAppearanceMeter.Controls.Add(this.lblAppearanceMeterLeft);
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterLeft);
            this.grpAppearanceMeter.Location = new System.Drawing.Point(168, 8);
            this.grpAppearanceMeter.Name = "grpAppearanceMeter";
            this.grpAppearanceMeter.Size = new System.Drawing.Size(136, 120);
            this.grpAppearanceMeter.TabIndex = 38;
            this.grpAppearanceMeter.TabStop = false;
            this.grpAppearanceMeter.Text = "Original Style";
            // 
            // clrbtnMeterBackground
            // 
            this.clrbtnMeterBackground.Automatic = "Automatic";
            this.clrbtnMeterBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterBackground.Image = null;
            this.clrbtnMeterBackground.Location = new System.Drawing.Point(80, 88);
            this.clrbtnMeterBackground.MoreColors = "More Colors...";
            this.clrbtnMeterBackground.Name = "clrbtnMeterBackground";
            this.clrbtnMeterBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterBackground.TabIndex = 77;
            // 
            // lblMeterBackground
            // 
            this.lblMeterBackground.Image = null;
            this.lblMeterBackground.Location = new System.Drawing.Point(8, 88);
            this.lblMeterBackground.Name = "lblMeterBackground";
            this.lblMeterBackground.Size = new System.Drawing.Size(72, 24);
            this.lblMeterBackground.TabIndex = 76;
            this.lblMeterBackground.Text = "Background:";
            // 
            // clrbtnMeterRight
            // 
            this.clrbtnMeterRight.Automatic = "Automatic";
            this.clrbtnMeterRight.Color = System.Drawing.Color.Lime;
            this.clrbtnMeterRight.Image = null;
            this.clrbtnMeterRight.Location = new System.Drawing.Point(80, 56);
            this.clrbtnMeterRight.MoreColors = "More Colors...";
            this.clrbtnMeterRight.Name = "clrbtnMeterRight";
            this.clrbtnMeterRight.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterRight.TabIndex = 75;
            // 
            // lblAppearanceMeterRight
            // 
            this.lblAppearanceMeterRight.Image = null;
            this.lblAppearanceMeterRight.Location = new System.Drawing.Point(8, 56);
            this.lblAppearanceMeterRight.Name = "lblAppearanceMeterRight";
            this.lblAppearanceMeterRight.Size = new System.Drawing.Size(72, 24);
            this.lblAppearanceMeterRight.TabIndex = 53;
            this.lblAppearanceMeterRight.Text = "Right Color:";
            // 
            // lblAppearanceMeterLeft
            // 
            this.lblAppearanceMeterLeft.Image = null;
            this.lblAppearanceMeterLeft.Location = new System.Drawing.Point(8, 24);
            this.lblAppearanceMeterLeft.Name = "lblAppearanceMeterLeft";
            this.lblAppearanceMeterLeft.Size = new System.Drawing.Size(72, 24);
            this.lblAppearanceMeterLeft.TabIndex = 51;
            this.lblAppearanceMeterLeft.Text = "Left Color:";
            // 
            // clrbtnMeterLeft
            // 
            this.clrbtnMeterLeft.Automatic = "Automatic";
            this.clrbtnMeterLeft.Color = System.Drawing.Color.Green;
            this.clrbtnMeterLeft.Image = null;
            this.clrbtnMeterLeft.Location = new System.Drawing.Point(80, 24);
            this.clrbtnMeterLeft.MoreColors = "More Colors...";
            this.clrbtnMeterLeft.Name = "clrbtnMeterLeft";
            this.clrbtnMeterLeft.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterLeft.TabIndex = 74;
            // 
            // lblMeterType
            // 
            this.lblMeterType.Image = null;
            this.lblMeterType.Location = new System.Drawing.Point(16, 16);
            this.lblMeterType.Name = "lblMeterType";
            this.lblMeterType.Size = new System.Drawing.Size(64, 24);
            this.lblMeterType.TabIndex = 79;
            this.lblMeterType.Text = "Meter Type:";
            // 
            // comboMeterType
            // 
            this.comboMeterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMeterType.DropDownWidth = 80;
            this.comboMeterType.Items.AddRange(new object[] {
            "Original",
            "Edge"});
            this.comboMeterType.Location = new System.Drawing.Point(80, 16);
            this.comboMeterType.Name = "comboMeterType";
            this.comboMeterType.Size = new System.Drawing.Size(80, 21);
            this.comboMeterType.TabIndex = 78;
            // 
            // rxaControls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 397);
            this.CloseButton = false;
            this.CloseButtonVisible = false;
            this.Controls.Add(this.tcSetup);
            this.DockAreas = WeifenLuo.WinFormsUI.Docking.DockAreas.DockRight;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideOnClose = true;
            this.Name = "rxaControls";
            this.ShowIcon = false;
            this.Text = "Settings";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tcSetup.ResumeLayout(false);
            this.tpGeneral.ResumeLayout(false);
            this.tcGeneral.ResumeLayout(false);
            this.tpGeneralOptions.ResumeLayout(false);
            this.grpGenCustomTitleText.ResumeLayout(false);
            this.grpGenCustomTitleText.PerformLayout();
            this.grpOptMisc.ResumeLayout(false);
            this.tpFilters.ResumeLayout(false);
            this.grpOptFilterControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udFilterDefaultLowCut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptMaxFilterShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptMaxFilterWidth)).EndInit();
            this.tpADC.ResumeLayout(false);
            this.tpADC.PerformLayout();
            this.grpRX7ADC.ResumeLayout(false);
            this.grpRX7ADC.PerformLayout();
            this.grpRX6ADC.ResumeLayout(false);
            this.grpRX6ADC.PerformLayout();
            this.grpRX5ADC.ResumeLayout(false);
            this.grpRX5ADC.PerformLayout();
            this.grpRX4ADC.ResumeLayout(false);
            this.grpRX4ADC.PerformLayout();
            this.grpRX3ADC.ResumeLayout(false);
            this.grpRX3ADC.PerformLayout();
            this.grpRX2ADC.ResumeLayout(false);
            this.grpRX2ADC.PerformLayout();
            this.grpRX1ADC.ResumeLayout(false);
            this.grpRX1ADC.PerformLayout();
            this.tpAudio.ResumeLayout(false);
            this.tcAudio.ResumeLayout(false);
            this.tpAudioCard1.ResumeLayout(false);
            this.grpAudioSampleRate1.ResumeLayout(false);
            this.tpDisplay.ResumeLayout(false);
            this.tcDisplay.ResumeLayout(false);
            this.tpDisplayGeneral.ResumeLayout(false);
            this.grpDisplayMultimeter.ResumeLayout(false);
            this.grpDisplayDriverEngine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udMeterDigitalDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterAvg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiTextHoldTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiPeakHoldTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterDelay)).EndInit();
            this.grpDisplayRefreshRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayPeakText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayFPS)).EndInit();
            this.tpDisplayTop.ResumeLayout(false);
            this.grpDisplaySpectrumGrid.ResumeLayout(false);
            this.grpDisplaySpectrumGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMax)).EndInit();
            this.grpDisplayAverage.ResumeLayout(false);
            this.grpDisplayAverage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayAVGTime)).EndInit();
            this.grpDisplayRX1Pan.ResumeLayout(false);
            this.grpDisplayRX1Pan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDisplayFFTSize)).EndInit();
            this.grpDisplayWaterfall.ResumeLayout(false);
            this.grpDisplayWaterfall.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallUpdatePeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallAvgTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallLowLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallHighLevel)).EndInit();
            this.tpDisplayBottom.ResumeLayout(false);
            this.grpRX2DisplayWaterfall.ResumeLayout(false);
            this.grpRX2DisplayWaterfall.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallUpdatePeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallAvgTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallLowLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayWaterfallHighLevel)).EndInit();
            this.grpRX2DisplaySpectrumGrid.ResumeLayout(false);
            this.grpRX2DisplaySpectrumGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayGridMax)).EndInit();
            this.grpRX2DisplayPolyPhase.ResumeLayout(false);
            this.grpRX2DisplayAverage.ResumeLayout(false);
            this.grpRX2DisplayAverage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRX2DisplayAVGTime)).EndInit();
            this.grpDisplayRX2Pan.ResumeLayout(false);
            this.grpDisplayRX2Pan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX2DisplayFFTSize)).EndInit();
            this.tpDisplayTransmit.ResumeLayout(false);
            this.grpTXSpectrumGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udTXGridMax)).EndInit();
            this.tpDSP.ResumeLayout(false);
            this.tcDSP.ResumeLayout(false);
            this.tpDSPOptions.ResumeLayout(false);
            this.grpDSPBufferSize.ResumeLayout(false);
            this.grpDSPBufDig.ResumeLayout(false);
            this.grpDSPBufCW.ResumeLayout(false);
            this.grpDSPBufPhone.ResumeLayout(false);
            this.grpDSPNB.ResumeLayout(false);
            this.grpDSPNB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBLag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBLead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNBTransition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB)).EndInit();
            this.grpDSPWintype.ResumeLayout(false);
            this.tpDSPKeyer.ResumeLayout(false);
            this.grpKeyerConnections.ResumeLayout(false);
            this.grpDSPCWPitch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDSPCWPitch)).EndInit();
            this.grpDSPKeyerOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udCWKeyerWeight)).EndInit();
            this.grpDSPKeyerSemiBreakIn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udCWBreakInDelay)).EndInit();
            this.tpDSPAGCALC.ResumeLayout(false);
            this.grpDSPLeveler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerHangTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerDecay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPLevelerAttack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPLevelerHangThreshold)).EndInit();
            this.grpDSPALC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPALCHangThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCHangTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCDecay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPALCAttack)).EndInit();
            this.grpDSPAGC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2HangTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Decay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Attack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2Slope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2MaxGaindB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCRX2FixedGaindB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAGCHangThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCHangTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCMaxGaindB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCDecay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCAttack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCFixedGaindB)).EndInit();
            this.tpDSPAMSAM.ResumeLayout(false);
            this.grpAMSQMaxTail.ResumeLayout(false);
            this.grpAMSQMaxTail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRXAMSQMaxTail)).EndInit();
            this.grpAMSAM.ResumeLayout(false);
            this.grpAMSAM.PerformLayout();
            this.grpAMSBSEL.ResumeLayout(false);
            this.grpAMSBSEL.PerformLayout();
            this.tpDSPFM.ResumeLayout(false);
            this.grpFMRX.ResumeLayout(false);
            this.grpFMRX.PerformLayout();
            this.tpDSPAudio.ResumeLayout(false);
            this.grpDSPAudRX1Dolly.ResumeLayout(false);
            this.grpDSPAudRX1Dolly.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPRX1DollyF1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPRX1DollyF0)).EndInit();
            this.grpDSPAudAPFControls.ResumeLayout(false);
            this.grpDSPAudAPFControls.PerformLayout();
            this.grpDSPAudRX1APF.ResumeLayout(false);
            this.grpDSPAudRX1APF.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAudRX1APFGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1APFBW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1APFTune)).EndInit();
            this.tpDSPNR.ResumeLayout(false);
            this.grpDSPNR2.ResumeLayout(false);
            this.grpDSPNR2.PerformLayout();
            this.grpDSPNR2NPEMethod.ResumeLayout(false);
            this.grpDSPNR2NPEMethod.PerformLayout();
            this.grpDSPGainMethod.ResumeLayout(false);
            this.grpDSPGainMethod.PerformLayout();
            this.grpDSPLMSNR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRLeak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRdelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRtaps)).EndInit();
            this.groupBoxTS4.ResumeLayout(false);
            this.groupBoxTS4.PerformLayout();
            this.grpDSPLMSANF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFLeak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFdelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFtaps)).EndInit();
            this.tpAppearance.ResumeLayout(false);
            this.tcAppearance.ResumeLayout(false);
            this.tpAppearanceGeneral.ResumeLayout(false);
            this.tpAppearanceGeneral.PerformLayout();
            this.grpAppearanceBand.ResumeLayout(false);
            this.grpAppearanceVFO.ResumeLayout(false);
            this.tpAppearanceDisplay.ResumeLayout(false);
            this.grpAppGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbHGridColorAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridFineAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridCourseAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBackgroundAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayLineWidth)).EndInit();
            this.grpAppPanadapter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbMultiRXFilterAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1FilterAlpha)).EndInit();
            this.grpDisplayPeakCursor.ResumeLayout(false);
            this.tpAppearanceMeter.ResumeLayout(false);
            this.grpMeterEdge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbMeterEdgeBackgroundAlpha)).EndInit();
            this.grpAppearanceMeter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.TabControl tcSetup;
        private System.Windows.Forms.TabPage tpGeneral;
        private System.Windows.Forms.TabControl tcGeneral;
        private System.Windows.Forms.TabPage tpGeneralOptions;
        private System.Windows.Forms.GroupBoxTS grpGenCustomTitleText;
        private System.Windows.Forms.TextBoxTS txtGenCustomTitle;
        private System.Windows.Forms.GroupBoxTS grpOptMisc;
        private System.Windows.Forms.CheckBoxTS chkClickTuneDrag;
        private System.Windows.Forms.CheckBoxTS chkShowCTHLine;
        private System.Windows.Forms.CheckBoxTS chkClickTuneFilter;
        private System.Windows.Forms.CheckBoxTS chkMouseTuneStep;
        private System.Windows.Forms.CheckBoxTS chkZeroBeatRIT;
        private System.Windows.Forms.CheckBoxTS chkSnapClickTune;
        private System.Windows.Forms.CheckBoxTS chkOptAlwaysOnTop;
        private System.Windows.Forms.TabPage tpFilters;
        private System.Windows.Forms.GroupBoxTS grpOptFilterControls;
        private System.Windows.Forms.NumericUpDownTS udFilterDefaultLowCut;
        private System.Windows.Forms.LabelTS lblDefaultLowCut;
        private System.Windows.Forms.NumericUpDownTS udOptMaxFilterShift;
        private System.Windows.Forms.LabelTS lblOptMaxFilterShift;
        private System.Windows.Forms.ComboBoxTS comboOptFilterWidthMode;
        private System.Windows.Forms.LabelTS lblOptWidthSliderMode;
        private System.Windows.Forms.NumericUpDownTS udOptMaxFilterWidth;
        private System.Windows.Forms.LabelTS lblOptMaxFilter;
        private System.Windows.Forms.CheckBoxTS chkOptFilterSaveChanges;
        private System.Windows.Forms.TabPage tpADC;
        private System.Windows.Forms.GroupBoxTS grpRX7ADC;
        private System.Windows.Forms.RadioButtonTS radRX7ADC3;
        private System.Windows.Forms.RadioButtonTS radRX7ADC2;
        private System.Windows.Forms.RadioButtonTS radRX7ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX6ADC;
        private System.Windows.Forms.RadioButtonTS radRX6ADC3;
        private System.Windows.Forms.RadioButtonTS radRX6ADC2;
        private System.Windows.Forms.RadioButtonTS radRX6ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX5ADC;
        private System.Windows.Forms.RadioButtonTS radRX5ADC3;
        private System.Windows.Forms.RadioButtonTS radRX5ADC2;
        private System.Windows.Forms.RadioButtonTS radRX5ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX4ADC;
        private System.Windows.Forms.RadioButtonTS radRX4ADC3;
        private System.Windows.Forms.RadioButtonTS radRX4ADC2;
        private System.Windows.Forms.RadioButtonTS radRX4ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX3ADC;
        private System.Windows.Forms.RadioButtonTS radRX3ADC3;
        private System.Windows.Forms.RadioButtonTS radRX3ADC2;
        private System.Windows.Forms.RadioButtonTS radRX3ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX2ADC;
        private System.Windows.Forms.RadioButtonTS radRX2ADC3;
        private System.Windows.Forms.RadioButtonTS radRX2ADC2;
        private System.Windows.Forms.RadioButtonTS radRX2ADC1;
        private System.Windows.Forms.GroupBoxTS grpRX1ADC;
        private System.Windows.Forms.RadioButtonTS radRX1ADC3;
        private System.Windows.Forms.RadioButtonTS radRX1ADC2;
        private System.Windows.Forms.RadioButtonTS radRX1ADC1;
        public System.Windows.Forms.TabPage tpAudio;
        private System.Windows.Forms.TabControl tcAudio;
        private System.Windows.Forms.TabPage tpAudioCard1;
        private System.Windows.Forms.GroupBoxTS grpAudioSampleRate1;
        private System.Windows.Forms.ComboBoxTS comboAudioSampleRate;
        private System.Windows.Forms.TabPage tpDisplay;
        private System.Windows.Forms.TabControl tcDisplay;
        private System.Windows.Forms.TabPage tpDisplayGeneral;
        private System.Windows.Forms.GroupBoxTS grpDisplayMultimeter;
        private System.Windows.Forms.CheckBoxTS chkSMeter;
        private System.Windows.Forms.GroupBoxTS grpDisplayDriverEngine;
        private System.Windows.Forms.ComboBoxTS comboDisplayDriver;
        private System.Windows.Forms.CheckBoxTS chkDisplayMeterShowDecimal;
        private System.Windows.Forms.NumericUpDownTS udMeterDigitalDelay;
        private System.Windows.Forms.LabelTS lblMultimeterDigitalDelay;
        private System.Windows.Forms.NumericUpDownTS udDisplayMeterAvg;
        private System.Windows.Forms.LabelTS lblDisplayMeterAvg;
        private System.Windows.Forms.NumericUpDownTS udDisplayMultiTextHoldTime;
        private System.Windows.Forms.LabelTS lblDisplayMeterTextHoldTime;
        private System.Windows.Forms.NumericUpDownTS udDisplayMultiPeakHoldTime;
        private System.Windows.Forms.LabelTS lblDisplayMultiPeakHoldTime;
        private System.Windows.Forms.NumericUpDownTS udDisplayMeterDelay;
        private System.Windows.Forms.LabelTS lblDisplayMeterDelay;
        private System.Windows.Forms.GroupBoxTS grpDisplayRefreshRates;
        private System.Windows.Forms.CheckBoxTS chkDisplayPanFill;
        private System.Windows.Forms.NumericUpDownTS udDisplayPeakText;
        private System.Windows.Forms.LabelTS lblDisplayPeakText;
        private System.Windows.Forms.NumericUpDownTS udDisplayFPS;
        private System.Windows.Forms.LabelTS lblDisplayFPS;
        private System.Windows.Forms.TabPage tpDisplayTop;
        private System.Windows.Forms.GroupBoxTS grpDisplaySpectrumGrid;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtDisplayGridBandLevel;
        private System.Windows.Forms.ComboBoxTS comboDisplayLabelAlign;
        private System.Windows.Forms.LabelTS lblDisplayAlign;
        private System.Windows.Forms.NumericUpDownTS udDisplayGridStep;
        public System.Windows.Forms.NumericUpDownTS udDisplayGridMin;
        public System.Windows.Forms.NumericUpDownTS udDisplayGridMax;
        private System.Windows.Forms.LabelTS lblDisplayGridStep;
        private System.Windows.Forms.LabelTS lblDisplayGridMin;
        private System.Windows.Forms.LabelTS lblDisplayGridMax;
        private System.Windows.Forms.GroupBoxTS grpDisplayAverage;
        private System.Windows.Forms.RadioButtonTS radDispLowNoiseFloor;
        private System.Windows.Forms.RadioButtonTS radDispWindowLinear;
        private System.Windows.Forms.RadioButtonTS radDispWeightedLinear;
        private System.Windows.Forms.RadioButtonTS radDispWindowLog;
        private System.Windows.Forms.RadioButtonTS radDispWeightedLog;
        private System.Windows.Forms.NumericUpDownTS udDisplayAVGTime;
        private System.Windows.Forms.LabelTS lblDisplayAVGTime;
        private ColorButton clrbtnWaterfallMid;
        private System.Windows.Forms.GroupBoxTS grpDisplayRX1Pan;
        private System.Windows.Forms.ComboBoxTS comboDispWinType;
        private System.Windows.Forms.LabelTS labelTS147;
        private System.Windows.Forms.LabelTS labelTS146;
        private System.Windows.Forms.LabelTS labelTS145;
        private System.Windows.Forms.LabelTS lblDisplayBinWidth;
        private System.Windows.Forms.LabelTS labelTS142;
        private System.Windows.Forms.LabelTS labelTS139;
        public System.Windows.Forms.TrackBarTS tbDisplayFFTSize;
        private ColorButton clrbtnWaterfallHigh;
        private System.Windows.Forms.GroupBoxTS grpDisplayWaterfall;
        private System.Windows.Forms.CheckBoxTS chkRX1WaterfallAGC;
        private System.Windows.Forms.Label lblWaterfallLevels;
        private System.Windows.Forms.TextBox txtWaterFallBandLevel;
        private System.Windows.Forms.ComboBoxTS comboColorPalette;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDownTS udDisplayWaterfallUpdatePeriod;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallUpdatePeriod;
        private System.Windows.Forms.NumericUpDownTS udDisplayWaterfallAvgTime;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallAverageTime;
        private ColorButton clrbtnWaterfallLow;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallLowColor;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallLowLevel;
        public System.Windows.Forms.NumericUpDownTS udDisplayWaterfallLowLevel;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallHighLevel;
        public System.Windows.Forms.NumericUpDownTS udDisplayWaterfallHighLevel;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallMidColor;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallHighColor;
        private System.Windows.Forms.TabPage tpDisplayBottom;
        private System.Windows.Forms.GroupBoxTS grpRX2DisplayWaterfall;
        private System.Windows.Forms.CheckBoxTS chkRX2WaterfallAGC;
        private System.Windows.Forms.Label lblRX2WaterfallLevels;
        private System.Windows.Forms.TextBox txtRX2WaterFallBandLevel;
        private System.Windows.Forms.ComboBoxTS comboRX2ColorPalette;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.NumericUpDownTS udRX2DisplayWaterfallUpdatePeriod;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallUpdatePeriod;
        private System.Windows.Forms.NumericUpDownTS udRX2DisplayWaterfallAvgTime;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallAverageTime;
        private ColorButton clrbtnRX2WaterfallLow;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallLowColor;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallLowLevel;
        public System.Windows.Forms.NumericUpDownTS udRX2DisplayWaterfallLowLevel;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallHighLevel;
        public System.Windows.Forms.NumericUpDownTS udRX2DisplayWaterfallHighLevel;
        private System.Windows.Forms.GroupBoxTS grpRX2DisplaySpectrumGrid;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtRX2DisplayGridBandLevel;
        private System.Windows.Forms.ComboBoxTS comboBoxTS1;
        private System.Windows.Forms.LabelTS labelTS133;
        private System.Windows.Forms.NumericUpDownTS udRX2DisplayGridStep;
        public System.Windows.Forms.NumericUpDownTS udRX2DisplayGridMin;
        public System.Windows.Forms.NumericUpDownTS udRX2DisplayGridMax;
        private System.Windows.Forms.LabelTS lblRX2DisplayGridStep;
        private System.Windows.Forms.LabelTS lblRX2DisplayGridMin;
        private System.Windows.Forms.LabelTS lblRX2DisplayGridMax;
        private ColorButton clrbtnRX2WaterfallMid;
        private System.Windows.Forms.GroupBoxTS grpRX2DisplayPolyPhase;
        private System.Windows.Forms.CheckBoxTS chkRX2SpectrumPolyphase;
        private ColorButton clrbtnRX2WaterfallHigh;
        private System.Windows.Forms.GroupBoxTS grpRX2DisplayAverage;
        private System.Windows.Forms.RadioButtonTS radRX2DispLowNoiseFloor;
        private System.Windows.Forms.RadioButtonTS radRX2DispWindowLinear;
        private System.Windows.Forms.RadioButtonTS radRX2DispWeightedLinear;
        private System.Windows.Forms.RadioButtonTS radRX2DispWindowLog;
        private System.Windows.Forms.RadioButtonTS radRX2DispWeightedLog;
        private System.Windows.Forms.NumericUpDownTS udRX2DisplayAVGTime;
        private System.Windows.Forms.LabelTS labelTS143;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallMidColor;
        private System.Windows.Forms.LabelTS lblRX2DisplayWaterfallHighColor;
        private System.Windows.Forms.GroupBoxTS grpDisplayRX2Pan;
        private System.Windows.Forms.ComboBoxTS comboRX2DispWinType;
        private System.Windows.Forms.LabelTS labelTS150;
        private System.Windows.Forms.LabelTS labelTS149;
        private System.Windows.Forms.LabelTS labelTS148;
        private System.Windows.Forms.LabelTS lblRX2DisplayBinWidth;
        private System.Windows.Forms.LabelTS labelTS140;
        private System.Windows.Forms.LabelTS labelTS141;
        public System.Windows.Forms.TrackBarTS tbRX2DisplayFFTSize;
        private System.Windows.Forms.TabPage tpDisplayTransmit;
        private System.Windows.Forms.GroupBoxTS grpTXSpectrumGrid;
        private System.Windows.Forms.CheckBoxTS chkTXGridControl;
        private System.Windows.Forms.CheckBoxTS chkTXPanFill;
        private System.Windows.Forms.ComboBoxTS comboTXLabelAlign;
        private System.Windows.Forms.LabelTS lblTXAlign;
        private System.Windows.Forms.NumericUpDownTS udTXGridStep;
        public System.Windows.Forms.NumericUpDownTS udTXGridMin;
        public System.Windows.Forms.NumericUpDownTS udTXGridMax;
        private System.Windows.Forms.LabelTS lblTXGridStep;
        private System.Windows.Forms.LabelTS lblTXGridMin;
        private System.Windows.Forms.LabelTS lblTXGridMax;
        private System.Windows.Forms.TabPage tpDSP;
        private System.Windows.Forms.TabControl tcDSP;
        private System.Windows.Forms.TabPage tpDSPOptions;
        private System.Windows.Forms.GroupBoxTS grpDSPBufferSize;
        private System.Windows.Forms.GroupBoxTS grpDSPBufDig;
        private System.Windows.Forms.ComboBoxTS comboDSPDigTXBuf;
        private System.Windows.Forms.LabelTS lblDSPDigBufferRX;
        private System.Windows.Forms.ComboBoxTS comboDSPDigRXBuf;
        private System.Windows.Forms.LabelTS lblDSPDigBufferTX;
        private System.Windows.Forms.GroupBoxTS grpDSPBufCW;
        private System.Windows.Forms.ComboBoxTS comboDSPCWTXBuf;
        private System.Windows.Forms.LabelTS lblDSPCWBufferRX;
        private System.Windows.Forms.ComboBoxTS comboDSPCWRXBuf;
        private System.Windows.Forms.LabelTS lblDSPCWBufferTX;
        private System.Windows.Forms.GroupBoxTS grpDSPBufPhone;
        private System.Windows.Forms.ComboBoxTS comboDSPPhoneTXBuf;
        private System.Windows.Forms.LabelTS lblDSPPhoneBufferRX;
        private System.Windows.Forms.ComboBoxTS comboDSPPhoneRXBuf;
        private System.Windows.Forms.LabelTS lblDSPPhoneBufferTX;
        private System.Windows.Forms.GroupBoxTS grpDSPNB;
        private System.Windows.Forms.LabelTS labelTS326;
        private System.Windows.Forms.ComboBoxTS comboDSPNOBmode;
        private System.Windows.Forms.LabelTS labelTS154;
        private System.Windows.Forms.NumericUpDownTS udDSPNBLag;
        private System.Windows.Forms.LabelTS labelTS153;
        private System.Windows.Forms.NumericUpDownTS udDSPNBLead;
        private System.Windows.Forms.LabelTS labelTS152;
        private System.Windows.Forms.NumericUpDownTS udDSPNBTransition;
        private System.Windows.Forms.LabelTS labelTS151;
        private System.Windows.Forms.NumericUpDownTS udDSPNB;
        private System.Windows.Forms.LabelTS lblDSPNBThreshold;
        private System.Windows.Forms.GroupBoxTS grpDSPWintype;
        private System.Windows.Forms.LabelTS labelTS144;
        private System.Windows.Forms.LabelTS labelTS302;
        private System.Windows.Forms.ComboBoxTS comboDSPTxWindow;
        private System.Windows.Forms.ComboBoxTS comboDSPRxWindow;
        private System.Windows.Forms.TabPage tpDSPKeyer;
        private System.Windows.Forms.CheckBoxTS chkCWDisableUI;
        private System.Windows.Forms.GroupBoxTS grpKeyerConnections;
        private System.Windows.Forms.ComboBoxTS comboKeyerConnKeyLine;
        private System.Windows.Forms.ComboBoxTS comboKeyerConnSecondary;
        private System.Windows.Forms.LabelTS lblKeyerConnSecondary;
        private System.Windows.Forms.LabelTS lblKeyerConnKeyLine;
        private System.Windows.Forms.ComboBoxTS comboKeyerConnPTTLine;
        private System.Windows.Forms.LabelTS lblKeyerConnPrimary;
        private System.Windows.Forms.LabelTS lblKeyerConnPTTLine;
        private System.Windows.Forms.ComboBoxTS comboKeyerConnPrimary;
        private System.Windows.Forms.GroupBoxTS grpDSPCWPitch;
        private System.Windows.Forms.LabelTS lblDSPCWPitchFreq;
        private System.Windows.Forms.NumericUpDownTS udDSPCWPitch;
        private System.Windows.Forms.GroupBoxTS grpDSPKeyerOptions;
        private System.Windows.Forms.NumericUpDownTS udCWKeyerWeight;
        private System.Windows.Forms.CheckBoxTS chkDSPKeyerSidetone;
        private System.Windows.Forms.CheckBoxTS chkStrictCharSpacing;
        private System.Windows.Forms.CheckBoxTS chkCWKeyerMode;
        private System.Windows.Forms.CheckBoxTS chkCWKeyerRevPdl;
        private System.Windows.Forms.LabelTS lblCWWeight;
        private System.Windows.Forms.CheckBoxTS chkCWKeyerIambic;
        private System.Windows.Forms.CheckBoxTS chkCWAutoSwitchMode;
        private System.Windows.Forms.GroupBoxTS grpDSPKeyerSemiBreakIn;
        private System.Windows.Forms.CheckBoxTS chkCWBreakInEnabled;
        private System.Windows.Forms.LabelTS lblCWBreakInDelay;
        private System.Windows.Forms.NumericUpDownTS udCWBreakInDelay;
        private System.Windows.Forms.TabPage tpDSPAGCALC;
        private System.Windows.Forms.GroupBoxTS grpDSPLeveler;
        private System.Windows.Forms.CheckBoxTS chkDSPLevelerEnabled;
        private System.Windows.Forms.LabelTS lblDSPLevelerHangThreshold;
        private System.Windows.Forms.NumericUpDownTS udDSPLevelerHangTime;
        private System.Windows.Forms.LabelTS lblDSPLevelerHangTime;
        private System.Windows.Forms.NumericUpDownTS udDSPLevelerThreshold;
        private System.Windows.Forms.NumericUpDownTS udDSPLevelerSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPLevelerDecay;
        private System.Windows.Forms.LabelTS lblDSPLevelerSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPLevelerAttack;
        private System.Windows.Forms.LabelTS lblDSPLevelerDecay;
        private System.Windows.Forms.LabelTS lblDSPLevelerAttack;
        private System.Windows.Forms.LabelTS lblDSPLevelerThreshold;
        private System.Windows.Forms.TrackBarTS tbDSPLevelerHangThreshold;
        private System.Windows.Forms.GroupBoxTS grpDSPALC;
        private System.Windows.Forms.LabelTS lblDSPALCHangThreshold;
        private System.Windows.Forms.TrackBarTS tbDSPALCHangThreshold;
        private System.Windows.Forms.NumericUpDownTS udDSPALCHangTime;
        private System.Windows.Forms.LabelTS lblDSPALCHangTime;
        private System.Windows.Forms.NumericUpDownTS udDSPALCThreshold;
        private System.Windows.Forms.NumericUpDownTS udDSPALCSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPALCDecay;
        private System.Windows.Forms.LabelTS lblDSPALCSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPALCAttack;
        private System.Windows.Forms.LabelTS lblDSPALCDecay;
        private System.Windows.Forms.LabelTS lblDSPALCAttack;
        private System.Windows.Forms.LabelTS lblDSPALCThreshold;
        private System.Windows.Forms.GroupBoxTS grpDSPAGC;
        private System.Windows.Forms.CheckBoxTS chkAGCHangSpectrumLine;
        private System.Windows.Forms.CheckBoxTS chkAGCDisplayHangLine;
        private System.Windows.Forms.CheckBoxTS chkSpectrumLine;
        private System.Windows.Forms.CheckBoxTS chkShowAGC;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblRX1Vol;
        private System.Windows.Forms.LabelTS labelTS137;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2HangTime;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2Decay;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2Attack;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2Slope;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2MaxGaindB;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCRX2FixedGaindB;
        public System.Windows.Forms.TrackBarTS tbDSPAGCHangThreshold;
        private System.Windows.Forms.LabelTS lblDSPAGCHangThreshold;
        private System.Windows.Forms.LabelTS lblDSPAGCHangTime;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCHangTime;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCMaxGaindB;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCDecay;
        private System.Windows.Forms.LabelTS lblDSPAGCSlope;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCAttack;
        private System.Windows.Forms.LabelTS lblDSPAGCDecay;
        private System.Windows.Forms.LabelTS lblDSPAGCAttack;
        private System.Windows.Forms.LabelTS lblDSPAGCMaxGain;
        private System.Windows.Forms.NumericUpDownTS udDSPAGCFixedGaindB;
        private System.Windows.Forms.LabelTS lblDSPAGCFixed;
        private System.Windows.Forms.TabPage tpDSPAMSAM;
        private System.Windows.Forms.GroupBoxTS grpAMSQMaxTail;
        private System.Windows.Forms.LabelTS labelTS355;
        private System.Windows.Forms.NumericUpDownTS udRXAMSQMaxTail;
        private System.Windows.Forms.GroupBoxTS grpAMSAM;
        private System.Windows.Forms.CheckBoxTS chkCBlock;
        private System.Windows.Forms.CheckBoxTS chkLevelFades;
        private System.Windows.Forms.GroupBoxTS grpAMSBSEL;
        private System.Windows.Forms.RadioButtonTS radUSB;
        private System.Windows.Forms.RadioButtonTS radLSB;
        private System.Windows.Forms.RadioButtonTS radLSBUSB;
        private System.Windows.Forms.TabPage tpDSPFM;
        private System.Windows.Forms.GroupBoxTS grpFMRX;
        private System.Windows.Forms.CheckBoxTS chkRemoveTone;
        private System.Windows.Forms.TabPage tpDSPAudio;
        private System.Windows.Forms.GroupBoxTS grpDSPAudRX1Dolly;
        private System.Windows.Forms.LabelTS labelDSPRX1DollyF1;
        private System.Windows.Forms.LabelTS labelDSPRX1DollyF0;
        private System.Windows.Forms.NumericUpDownTS udDSPRX1DollyF1;
        private System.Windows.Forms.NumericUpDownTS udDSPRX1DollyF0;
        private System.Windows.Forms.CheckBoxTS chkDSPRX1DollyEnable;
        private System.Windows.Forms.GroupBoxTS grpDSPAudAPFControls;
        private System.Windows.Forms.RadioButtonTS radDSPRX1APFControls;
        private System.Windows.Forms.RadioButtonTS radDSPRX2APFControls;
        private System.Windows.Forms.RadioButtonTS radDSPRX1subAPFControls;
        private System.Windows.Forms.GroupBoxTS grpDSPAudRX1APF;
        private System.Windows.Forms.TrackBarTS tbDSPAudRX1APFGain;
        private System.Windows.Forms.LabelTS labelRX1APFBWR;
        private System.Windows.Forms.LabelTS labelRX1APFBWL;
        private System.Windows.Forms.LabelTS labelRX1APFTuneR;
        private System.Windows.Forms.LabelTS labelRX1APFtuneL;
        private System.Windows.Forms.LabelTS labelRX1APFTuneC;
        private System.Windows.Forms.LabelTS labelRX1APFBW;
        private System.Windows.Forms.LabelTS labelRX1APFTune;
        private System.Windows.Forms.TrackBarTS tbRX1APFBW;
        private System.Windows.Forms.TrackBarTS tbRX1APFTune;
        private System.Windows.Forms.LabelTS labelRX1APFGain;
        private System.Windows.Forms.CheckBoxTS chkDSPRX1APFEnable;
        private System.Windows.Forms.TabPage tpDSPNR;
        private System.Windows.Forms.GroupBoxTS grpDSPNR2;
        private System.Windows.Forms.GroupBoxTS grpDSPNR2NPEMethod;
        private System.Windows.Forms.RadioButtonTS radDSPNR2MMSE;
        private System.Windows.Forms.RadioButtonTS radDSPNR2OSMS;
        private System.Windows.Forms.CheckBoxTS chkDSPNR2AE;
        private System.Windows.Forms.GroupBoxTS grpDSPGainMethod;
        private System.Windows.Forms.RadioButtonTS radDSPNR2Gamma;
        private System.Windows.Forms.RadioButtonTS radDSPNR2Log;
        private System.Windows.Forms.RadioButtonTS radDSPNR2Linear;
        private System.Windows.Forms.GroupBoxTS grpDSPLMSNR;
        private System.Windows.Forms.LabelTS lblLMSNRLeak;
        private System.Windows.Forms.NumericUpDownTS udLMSNRLeak;
        private System.Windows.Forms.LabelTS lblLMSNRgain;
        private System.Windows.Forms.NumericUpDownTS udLMSNRgain;
        private System.Windows.Forms.NumericUpDownTS udLMSNRdelay;
        private System.Windows.Forms.LabelTS lblLMSNRdelay;
        private System.Windows.Forms.NumericUpDownTS udLMSNRtaps;
        private System.Windows.Forms.LabelTS lblLMSNRtaps;
        private System.Windows.Forms.GroupBoxTS groupBoxTS4;
        private System.Windows.Forms.RadioButtonTS radANFPreAGC;
        private System.Windows.Forms.RadioButtonTS radANFPostAGC;
        private System.Windows.Forms.GroupBoxTS grpDSPLMSANF;
        private System.Windows.Forms.LabelTS lblLMSANFLeak;
        private System.Windows.Forms.NumericUpDownTS udLMSANFLeak;
        private System.Windows.Forms.LabelTS lblLMSANFgain;
        private System.Windows.Forms.NumericUpDownTS udLMSANFgain;
        private System.Windows.Forms.LabelTS lblLMSANFdelay;
        private System.Windows.Forms.NumericUpDownTS udLMSANFdelay;
        private System.Windows.Forms.LabelTS lblLMSANFTaps;
        private System.Windows.Forms.NumericUpDownTS udLMSANFtaps;
        private System.Windows.Forms.TabPage tpAppearance;
        private System.Windows.Forms.TabControl tcAppearance;
        private System.Windows.Forms.TabPage tpAppearanceGeneral;
        private System.Windows.Forms.CheckBoxTS chkEnableLEDFont;
        private System.Windows.Forms.ButtonTS btnSkinExport;
        private System.Windows.Forms.LabelTS lblGenBackground;
        private ColorButton clrbtnGenBackground;
        private System.Windows.Forms.GroupBoxTS grpAppearanceBand;
        private ColorButton clrbtnBandBackground;
        private System.Windows.Forms.LabelTS lblBandBackground;
        private ColorButton clrbtnBandLight;
        private ColorButton clrbtnBandDark;
        private System.Windows.Forms.LabelTS lblBandLight;
        private System.Windows.Forms.LabelTS lblBandDark;
        private ColorButton clrbtnOutOfBand;
        private System.Windows.Forms.LabelTS lblOutOfBand;
        private System.Windows.Forms.GroupBoxTS grpAppearanceVFO;
        private ColorButton clrbtnInfoButtonsColor;
        private System.Windows.Forms.LabelTS labelTS58;
        private ColorButton clrbtnVFOBackground;
        private System.Windows.Forms.LabelTS lblVFOBackground;
        private ColorButton clrbtnVFOSmallColor;
        private System.Windows.Forms.LabelTS lblVFOSmallColor;
        private System.Windows.Forms.CheckBoxTS chkVFOSmallLSD;
        private ColorButton clrbtnVFOLight;
        private ColorButton clrbtnVFODark;
        private System.Windows.Forms.LabelTS lblVFOPowerOn;
        private System.Windows.Forms.LabelTS lblVFOPowerOff;
        private ColorButton clrbtnBtnSel;
        private System.Windows.Forms.LabelTS lblAppearanceGenBtnSel;
        private System.Windows.Forms.TabPage tpAppearanceDisplay;
        private System.Windows.Forms.LabelTS lblMultiRXFilterAlpha;
        private System.Windows.Forms.GroupBoxTS grpAppGrid;
        private System.Windows.Forms.TrackBarTS tbHGridColorAlpha;
        private ColorButton clrbtnHGridColor;
        private System.Windows.Forms.LabelTS lblHGrid;
        private System.Windows.Forms.TrackBarTS tbGridFineAlpha;
        private System.Windows.Forms.TrackBarTS tbGridCourseAlpha;
        private System.Windows.Forms.TrackBarTS tbBackgroundAlpha;
        private ColorButton clrbtnGridFine;
        private System.Windows.Forms.LabelTS lblGridFine;
        private System.Windows.Forms.LabelTS lblDisplayGridColor;
        private ColorButton clrbtnBackground;
        private System.Windows.Forms.NumericUpDownTS udDisplayLineWidth;
        private ColorButton clrbtnGrid;
        private System.Windows.Forms.LabelTS lblDisplayLineWidth;
        private System.Windows.Forms.LabelTS lblDisplayBackgroundColor;
        private ColorButton clrbtnDataLine;
        private ColorButton clrbtnZeroLine;
        private System.Windows.Forms.LabelTS lblDisplayDataLineColor;
        private System.Windows.Forms.LabelTS lblDisplayZeroLineColor;
        public ColorButton clrbtnText;
        private System.Windows.Forms.LabelTS lblDisplayTextColor;
        private System.Windows.Forms.GroupBoxTS grpAppPanadapter;
        private System.Windows.Forms.CheckBoxTS chkGridControl;
        private System.Windows.Forms.TrackBarTS tbMultiRXFilterAlpha;
        private ColorButton clrbtnSubRXZero;
        private System.Windows.Forms.CheckBoxTS chkShowFreqOffset;
        private System.Windows.Forms.TrackBarTS tbRX1FilterAlpha;
        private System.Windows.Forms.LabelTS lblSubRXZeroLine;
        private ColorButton clrbtnSubRXFilter;
        private System.Windows.Forms.LabelTS lblSubRXFilterColor;
        private ColorButton clrbtnBandEdge;
        private System.Windows.Forms.LabelTS lblBandEdge;
        private ColorButton clrbtnTXFilter;
        private System.Windows.Forms.LabelTS lblTXFilterColor;
        private System.Windows.Forms.LabelTS lblDisplayFilterColor;
        private ColorButton clrbtnFilter;
        private System.Windows.Forms.LabelTS lblRX1FilterAlpha;
        private System.Windows.Forms.GroupBoxTS grpDisplayPeakCursor;
        private ColorButton clrbtnPeakBackground;
        private System.Windows.Forms.LabelTS lblPeakBackground;
        private ColorButton clrbtnPeakText;
        private System.Windows.Forms.LabelTS lblPeakText;
        private System.Windows.Forms.LabelTS lblGridFineAlpha;
        private System.Windows.Forms.LabelTS lblBackgroundAlpha;
        private System.Windows.Forms.LabelTS lblGridCourseAlpha;
        private System.Windows.Forms.TabPage tpAppearanceMeter;
        private System.Windows.Forms.LabelTS labelTS2;
        private ColorButton clrbtnMeterDigBackground;
        private System.Windows.Forms.LabelTS lblMeterDigitalText;
        private ColorButton clrbtnMeterDigText;
        private System.Windows.Forms.GroupBoxTS grpMeterEdge;
        private System.Windows.Forms.TrackBarTS tbMeterEdgeBackgroundAlpha;
        private ColorButton clrbtnEdgeIndicator;
        private System.Windows.Forms.LabelTS labelTS1;
        private ColorButton clrbtnMeterEdgeBackground;
        private System.Windows.Forms.LabelTS lblMeterEdgeBackground;
        private ColorButton clrbtnMeterEdgeHigh;
        private System.Windows.Forms.LabelTS lblMeterEdgeHigh;
        private System.Windows.Forms.LabelTS lblMeterEdgeLow;
        private ColorButton clrbtnMeterEdgeLow;
        private System.Windows.Forms.GroupBoxTS grpAppearanceMeter;
        private ColorButton clrbtnMeterBackground;
        private System.Windows.Forms.LabelTS lblMeterBackground;
        private ColorButton clrbtnMeterRight;
        private System.Windows.Forms.LabelTS lblAppearanceMeterRight;
        private System.Windows.Forms.LabelTS lblAppearanceMeterLeft;
        private ColorButton clrbtnMeterLeft;
        private System.Windows.Forms.LabelTS lblMeterType;
        public System.Windows.Forms.ComboBoxTS comboMeterType;

    }
}