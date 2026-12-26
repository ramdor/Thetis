/*  SetupSliders.cs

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

// MW0LGE(ai) Settings for the currently selected slider. Live values belong to the console.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Thetis
{
    public partial class Setup
    {
        // MW0LGE(ai) Rows already define the number of buttons, height, font and fade behaviour.
        private bool _editing_control_buttons;

        private void setControlButtonEditor(bool active)
        {
            _editing_control_buttons = active;
            btnControlButtonsBack.Visible = active;
            labelTS249.Visible = nudBandButtons_columns.Visible = !active;
            labelTS241.Visible = nudBandButtons_height_ratio.Visible = !active;
            chkBandButtons_fade_rx.Visible = chkBandButtons_fade_tx.Visible = !active;
        }

        private void btnControlButtonStyle_Click(object sender, EventArgs e)
        {
            MeterManager.clsMeter meter = meterFromSelectedContainer();
            if (meter == null || !(lstMetersInUse.SelectedItem is clsMeterTypeComboboxItem item)) return;
            MeterManager.clsIGSettings settings = meter.GetSettingsForMeterGroup(item.MeterType, item.Order);
            if (settings == null || (item.MeterType != MeterType.SLIDER && item.MeterType != MeterType.TX_PROFILE &&
                !MeterManager.IsConsoleGroup(item.MeterType))) return;

            _ignoreMeterItemChangeEvents = true;
            try
            {
                setupMMSettingsGroupBoxes(MeterType.BAND_BUTTONS);
                setControlButtonEditor(true);
                loadButtonAppearance(settings);
                updateButtonIndicatorControls();
            }
            finally { _ignoreMeterItemChangeEvents = false; }
        }

        private void btnControlButtonsBack_Click(object sender, EventArgs e)
        {
            updateItemSettingsControlsForSelected();
        }

        private void loadSliderSettings(MeterManager.clsIGSettings settings)
        {
            MeterManager.SliderSettings style = new MeterManager.SliderSettings(settings);
            comboSliderFunction.SelectedIndex = style.Function;
            comboSliderReceiver.SelectedIndex = style.Receiver;
            txtSliderLabel.Text = style.Label;
            chkSliderLabel.Checked = style.ShowLabel;
            chkSliderValue.Checked = style.ShowValue;
            chkSliderUnits.Checked = style.ShowUnits;
            chkSliderButton.Checked = style.ShowButton;
            chkSliderTip.Checked = style.ShowTip;
            comboSliderHandle.SelectedIndex = style.Handle;
            nudSliderHandleSize.Value = style.HandleSize;
            chkSliderFadeRX.Checked = style.FadeRX;
            chkSliderFadeTX.Checked = style.FadeTX;
            nudSliderHeight.Value = style.Height;
            nudSliderThickness.Value = style.Thickness;
            nudSliderFontScale.Value = (decimal)style.FontScale;
            _slider_font_name = style.Font;
            _slider_font_style = style.Style;
            toolTip1.SetToolTip(btnSliderFont, _slider_font_name + " (" + _slider_font_style + ")");
            clrbtnSliderBackground.Color = style.Background;
            clrbtnSliderTrack.Color = style.Track;
            clrbtnSliderFill.Color = style.Fill;
            clrbtnSliderThumb.Color = style.Thumb;
            clrbtnSliderLimit.Color = style.Limit;
            clrbtnSliderText.Color = style.Text;
            enableSliderSettings();
        }

        private void saveSliderSettings(MeterManager.clsIGSettings settings)
        {
            if (comboSliderFunction.SelectedIndex < 0) return;
            MeterManager.SliderSettings style = new MeterManager.SliderSettings(settings)
            {
                Function = comboSliderFunction.SelectedIndex,
                Receiver = Math.Max(0, comboSliderReceiver.SelectedIndex),
                Label = txtSliderLabel.Text,
                ShowLabel = chkSliderLabel.Checked,
                ShowValue = chkSliderValue.Checked,
                ShowUnits = chkSliderUnits.Checked,
                ShowButton = chkSliderButton.Checked,
                ShowTip = chkSliderTip.Checked,
                Handle = comboSliderHandle.SelectedIndex,
                HandleSize = (int)nudSliderHandleSize.Value,
                FadeRX = chkSliderFadeRX.Checked,
                FadeTX = chkSliderFadeTX.Checked,
                Height = (int)nudSliderHeight.Value,
                Thickness = (int)nudSliderThickness.Value,
                FontScale = (float)nudSliderFontScale.Value,
                Font = _slider_font_name,
                Style = _slider_font_style,
                Background = clrbtnSliderBackground.Color,
                Track = clrbtnSliderTrack.Color,
                Fill = clrbtnSliderFill.Color,
                Thumb = clrbtnSliderThumb.Color,
                Limit = clrbtnSliderLimit.Color,
                Text = clrbtnSliderText.Color
            };
            style.Save(settings);
            if (_editing_control_buttons) saveButtonAppearance(settings);
        }

        // MW0LGE(ai) Only appearance is stored in the container. The console owns the selected profile.
        private void loadProfileItemSettings(MeterManager.clsIGSettings settings)
        {
            MeterManager.SliderSettings style = new MeterManager.SliderSettings(settings);
            comboGroupReceiver.SelectedIndex = style.GroupReceiver; // MW0LGE(ai)
            txtProfileItemLabel.Text = style.Label;
            chkProfileItemLabel.Checked = style.ShowLabel;
            txtProfileItemLabel.Enabled = style.ShowLabel;
            nudProfileItemHeight.Value = style.Height;
            nudProfileItemFontScale.Value = (decimal)style.FontScale;
            _slider_font_name = style.Font;
            _slider_font_style = style.Style;
            toolTip1.SetToolTip(btnProfileItemFont, _slider_font_name + " (" + _slider_font_style + ")");
            clrbtnProfileItemBackground.Color = style.Background;
            clrbtnProfileItemTrack.Color = style.Buttons.Fill;
            clrbtnProfileItemFill.Color = style.Buttons.On;
            clrbtnProfileItemText.Color = style.Text;
        }

        private void saveProfileItemSettings(MeterManager.clsIGSettings settings)
        {
            MeterManager.SliderSettings style = new MeterManager.SliderSettings(settings)
            {
                GroupReceiver = Math.Max(0, comboGroupReceiver.SelectedIndex), // MW0LGE(ai)
                Label = txtProfileItemLabel.Text,
                ShowLabel = chkProfileItemLabel.Checked,
                Height = (int)nudProfileItemHeight.Value,
                FontScale = (float)nudProfileItemFontScale.Value,
                Font = _slider_font_name,
                Style = _slider_font_style,
                Background = clrbtnProfileItemBackground.Color,
                Track = clrbtnProfileItemTrack.Color,
                Fill = clrbtnProfileItemFill.Color,
                Text = clrbtnProfileItemText.Color
            };
            if (!_editing_control_buttons)
            {
                style.Buttons.Fill = style.Track;
                style.Buttons.On = style.Fill;
            }
            style.Save(settings, true);
            if (_editing_control_buttons) saveButtonAppearance(settings);
        }

        private void profileItemSettings_Changed(object sender, EventArgs e)
        {
            if (initializing || _ignoreMeterItemChangeEvents) return;
            txtProfileItemLabel.Enabled = chkProfileItemLabel.Checked;
            updateMeterType();
        }

        private void enableSliderSettings()
        {
            Console.SliderOption option = comboSliderFunction.SelectedItem as Console.SliderOption;
            comboSliderReceiver.Enabled = option?.Second != null;
            txtSliderLabel.Enabled = chkSliderLabel.Checked;
            chkSliderUnits.Enabled = chkSliderValue.Checked;
            chkSliderButton.Enabled = option?.Button != null && !(option.Id == "pan" && comboSliderReceiver.SelectedIndex == 2);
            btnSliderButtonStyle.Enabled = chkSliderButton.Enabled && chkSliderButton.Checked;
            clrbtnSliderLimit.Enabled = option?.Id == "drive" || option?.Id == "tune";
        }

        private void sliderSettings_Changed(object sender, EventArgs e)
        {
            if (initializing || _ignoreMeterItemChangeEvents) return;
            enableSliderSettings();
            updateMeterType();
        }

        private string _slider_font_name = "Segoe UI";
        private FontStyle _slider_font_style;

        private void btnSliderFont_Click(object sender, EventArgs e)
        {
            using (Font current = new Font(_slider_font_name, 10, _slider_font_style))
            using (FontDialog dialog = new FontDialog { Font = current, ShowEffects = false, FontMustExist = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                using (Font selected = dialog.Font)
                {
                    if (!isFontTrueType(selected)) return;
                    _slider_font_name = selected.Name;
                    _slider_font_style = selected.Style;
                    if (!_editing_control_buttons)
                        toolTip1.SetToolTip((Control)sender, _slider_font_name + " (" + _slider_font_style + ")");
                    updateMeterType();
                }
            }
        }
    }
}
