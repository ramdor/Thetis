/*  SetupDensity.cs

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

// MW0LGE(ai) Static controls live on the Display / DPX designer page. Hold and counters are session-only.
namespace Thetis
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public partial class Setup
    {
        private readonly int[] _dpx_last_count = new int[3];
        private int _dpx_last_tick;

        private void initDensityControls()
        {
            bindDensity(0, comboDPXModeRX1, comboDPXPaletteRX1, pnlDPXRampRX1, udDPXHalfLifeRX1,
                udDPXExposureRX1, udDPXCutoffRX1, udDPXOpacityRX1, udDPXSpreadRX1, chkDPXGlowRX1,
                btnDPXHoldRX1, btnDPXClearRX1, btnDPXDefaultsRX1);
            bindDensity(1, comboDPXModeRX2, comboDPXPaletteRX2, pnlDPXRampRX2, udDPXHalfLifeRX2,
                udDPXExposureRX2, udDPXCutoffRX2, udDPXOpacityRX2, udDPXSpreadRX2, chkDPXGlowRX2,
                btnDPXHoldRX2, btnDPXClearRX2, btnDPXDefaultsRX2);
            bindDensity(2, comboDPXModeTX, comboDPXPaletteTX, pnlDPXRampTX, udDPXHalfLifeTX,
                udDPXExposureTX, udDPXCutoffTX, udDPXOpacityTX, udDPXSpreadTX, chkDPXGlowTX,
                btnDPXHoldTX, btnDPXClearTX, btnDPXDefaultsTX);

            updateDensityStatus(); // MW0LGE(ai) Keep the tab readable while shaders are unavailable.
            tpDisplayDPX.VisibleChanged += (sender, args) =>
            {
                tmrDisplayRenderer.Enabled = grpDisplayDriverEngine.Visible || tpDisplayDPX.Visible;
                if (!tpDisplayDPX.Visible) return;
                _dpx_last_tick = Environment.TickCount;
                for (int i = 0; i < 3; i++) _dpx_last_count[i] = Display.DpxSpectra(i);
                updateDensityStatus();
            };
            tmrDisplayRenderer.Tick += (sender, args) =>
            {
                if (tpDisplayDPX.Visible) updateDensityStatus();
            };
        }

        private void bindDensity(int channel, ComboBox mode, ComboBox palette, Panel ramp, NumericUpDown half_life,
            NumericUpDown exposure, NumericUpDown cutoff, NumericUpDown opacity, NumericUpDown spread,
            CheckBox glow, Button hold, Button clear, Button defaults)
        {
            bool frozen = false, resetting = false;
            mode.SelectedIndex = palette.SelectedIndex = 0;
            void publish(bool erase)
            {
                if (resetting) return;
                if (mode.SelectedIndex <= 0) frozen = false;
                hold.Text = frozen ? "Resume" : "Hold";
                hold.Enabled = clear.Enabled = mode.SelectedIndex > 0;
                Display.SetDpx(channel, mode.SelectedIndex, palette.SelectedIndex, (float)half_life.Value,
                    (int)exposure.Value, (float)cutoff.Value, (int)opacity.Value, (int)spread.Value, glow.Checked, frozen, erase);
            }
            mode.SelectedIndexChanged += (sender, args) => publish(false);
            palette.SelectedIndexChanged += (sender, args) =>
            {
                ramp.Invalidate();
                publish(false);
            };
            ramp.Paint += (sender, args) => paintDensityRamp(args.Graphics, ramp.ClientRectangle, palette.SelectedIndex);
            EventHandler changed = (sender, args) => publish(false);
            half_life.ValueChanged += changed;
            exposure.ValueChanged += changed;
            cutoff.ValueChanged += changed;
            opacity.ValueChanged += changed;
            spread.ValueChanged += changed;
            glow.CheckedChanged += changed;
            hold.Click += (sender, args) =>
            {
                frozen = !frozen;
                publish(false);
            };
            clear.Click += (sender, args) => publish(true);
            defaults.Click += (sender, args) =>
            {
                resetting = true;
                try
                {
                    mode.SelectedIndex = palette.SelectedIndex = 0;
                    half_life.Value = 1;
                    exposure.Value = 100;
                    cutoff.Value = 0;
                    opacity.Value = 90;
                    spread.Value = 2;
                    glow.Checked = true;
                }
                finally { resetting = false; }
                publish(true);
            };
            publish(true);
        }

        private static void paintDensityRamp(Graphics graphics, Rectangle area, int palette)
        {
            if (palette < 0 || palette >= Display.DpxPalettes.Length || area.Width < 1 || area.Height < 1) return;
            int[] stops = Display.DpxPalettes[palette];
            ColorBlend blend = new ColorBlend(stops.Length);
            for (int i = 0; i < stops.Length; i++)
            {
                blend.Positions[i] = i / (float)(stops.Length - 1);
                blend.Colors[i] = Color.FromArgb(stops[i] | unchecked((int)0xff000000));
            }
            using (LinearGradientBrush brush = new LinearGradientBrush(area, Color.Black, Color.White, 0f))
            {
                brush.InterpolationColors = blend;
                graphics.FillRectangle(brush, area);
            }
        }

        private void updateDensityStatus()
        {
            string error = Display.ShaderError ?? Display.DpxError;
            bool active = Display.UseShaders && Display.ShadersActive && error == null;
            // MW0LGE(ai) Hide the controls without removing them from Setup's settings traversal.
            grpDPXRX1.Visible = grpDPXRX2.Visible = grpDPXTX.Visible = active;
            lblDPXStatus.Visible = lblDPXHelp.Visible = active;
            lblDPXUnavailable.Visible = !active;
            if (!active)
            {
                const string requirement = "DPX requires Direct3D 11 shaders.\r\n\r\n";
                string message = !Display.UseShaders ?
                    "Go to Setup > Display > General and select Direct3D 11 (Shaders)\r\nunder DirectX Display Settings." :
                    error != null ? "DPX could not start. Hover here for details.\r\nTo retry, switch to Classic and back to Shaders in Setup > Display > General." :
                    "Waiting for the shader renderer to start.";
                if (lblDPXUnavailable.Text != requirement + message) lblDPXUnavailable.Text = requirement + message;
                if (toolTip1.GetToolTip(lblDPXUnavailable) != (error ?? ""))
                    toolTip1.SetToolTip(lblDPXUnavailable, error ?? "");
                return;
            }

            string status = Display.PausedDisplay ? "Display paused. Use the main Pause button to resume all displays." :
                "Shaders active. Hold freezes just one density map. The main Pause button freezes the whole display.";
            if (lblDPXStatus.Text != status)
            {
                lblDPXStatus.Text = status;
                toolTip1.SetToolTip(lblDPXStatus, "DPX uses the existing spectrum readings from the radio.");
            }
            int now = Environment.TickCount;
            int elapsed = unchecked(now - _dpx_last_tick);
            for (int i = 0; i < 3; i++)
            {
                Display.DpxSettings options = Display.GetDpx(i);
                int count = Display.DpxSpectra(i);
                int rate = elapsed <= 0 ? 0 : (int)Math.Round(unchecked(count - _dpx_last_count[i]) * 1000.0 / elapsed);
                _dpx_last_count[i] = count;
                Label label = i == 0 ? lblDPXRateRX1 : i == 1 ? lblDPXRateRX2 : lblDPXRateTX;
                string text = options == null || options.Mode == 0 ? "Off" :
                    Display.PausedDisplay ? "Display paused" : options.Hold ? "Density held" :
                    rate > 0 ? rate + " new spectra/sec" : "Waiting for data";
                if (text != label.Text) label.Text = text;
            }
            _dpx_last_tick = now;
        }
    }
}
