/*  MeterSliders.cs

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

// MW0LGE(ai) Horizontal console sliders for docked and floating containers.
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using SharpDX.Mathematics.Interop;
using Rect = SharpDX.RectangleF;

namespace Thetis
{
    internal static partial class MeterManager
    {
        internal sealed class SliderSettings
        {
            internal int Function, Receiver, Height, Thickness, Handle, HandleSize;
            internal readonly ControlButtons Buttons; // MW0LGE(ai)
            internal int GroupReceiver; // MW0LGE(ai) Follow, RX1, RX2 or both.
            internal float FontScale;
            internal float FontSize => 30f * FontScale;
            internal string Label, Font;
            internal FontStyle Style;
            internal bool ShowLabel, ShowValue, ShowUnits, ShowButton, ShowTip, FadeRX, FadeTX;
            internal Color Background, Track, Fill, Thumb, Limit, Text;
            private readonly string _id;
            internal Console.SliderOption Option => Function < 0 ? null : Console.SliderOptions[Function];
            internal bool Dexp => Option?.Id == "dexp";

            internal SliderSettings(clsIGSettings settings)
            {
                Buttons = new ControlButtons(settings);
                _id = settings.GetSetting("slider_id", typeof(string)) as string;
                Function = Array.FindIndex(Console.SliderOptions, option => option.Id == _id);
                Receiver = settings.GetSetting<int>("slider_receiver", true, 0, 2, 0);
                GroupReceiver = settings.GetSetting<int>("group_receiver", true, 0, 3, 0);
                Height = settings.GetSetting<int>("slider_height", true, 40, 250, 90);
                Thickness = settings.GetSetting<int>("slider_thickness", true, 5, 60, 18);
                Handle = settings.GetSetting<int>("slider_handle", true, 0, 3);
                HandleSize = settings.GetSetting<int>("slider_handle_size", true, 50, 150, 100);
                FontScale = settings.GetSetting<float>("slider_font_scale", true, 0.01f, 2f, 1f);
                Font = settings.GetSetting<string>("slider_font", defaultValue: "Segoe UI");
                Label = settings.GetSetting<string>("slider_label", defaultValue: "");
                ShowLabel = settings.GetSetting<bool>("slider_show_label", defaultValue: true);
                ShowValue = settings.GetSetting<bool>("slider_show_value", defaultValue: true);
                ShowUnits = settings.GetSetting<bool>("slider_show_units", defaultValue: true);
                ShowButton = settings.GetSetting<bool>("slider_button", defaultValue: true);
                ShowTip = settings.GetSetting<bool>("slider_tip", defaultValue: true);
                Style = settings.GetSetting<FontStyle>("slider_font_style");
                FadeRX = settings.FadeOnRx;
                FadeTX = settings.FadeOnTx;
                Background = settings.GetSetting<Color>("slider_background", defaultValue: Color.FromArgb(26, 29, 34));
                Track = settings.GetSetting<Color>("slider_track", defaultValue: Color.FromArgb(66, 74, 84));
                Fill = settings.GetSetting<Color>("slider_fill", defaultValue: Color.CornflowerBlue);
                Thumb = settings.GetSetting<Color>("slider_thumb", defaultValue: Color.WhiteSmoke);
                Limit = settings.GetSetting<Color>("slider_limit", defaultValue: Color.Transparent);
                Text = settings.GetSetting<Color>("slider_text", defaultValue: Color.WhiteSmoke);
            }

            internal void Save(clsIGSettings settings, bool profile = false)
            {
                Buttons.Save(settings);
                settings.SetSetting("slider_height", Height);
                settings.SetSetting("slider_font_scale", FontScale);
                settings.SetSetting("slider_font", Font);
                settings.SetSetting("slider_label", Label);
                settings.SetSetting("slider_show_label", ShowLabel);
                settings.SetSetting("slider_font_style", Style);
                settings.SetSetting("slider_background", Background);
                settings.SetSetting("slider_track", Track);
                settings.SetSetting("slider_fill", Fill);
                settings.SetSetting("slider_text", Text);
                if (profile)
                {
                    settings.SetSetting("group_receiver", GroupReceiver);
                    return;
                }
                settings.SetSetting("slider_id", Option?.Id ?? _id ?? "");
                settings.SetSetting("slider_receiver", Receiver);
                settings.SetSetting("slider_thickness", Thickness);
                settings.SetSetting("slider_handle", Handle);
                settings.SetSetting("slider_handle_size", HandleSize);
                settings.SetSetting("slider_show_value", ShowValue);
                settings.SetSetting("slider_show_units", ShowUnits);
                settings.SetSetting("slider_button", ShowButton);
                settings.SetSetting("slider_tip", ShowTip);
                settings.FadeOnRx = FadeRX;
                settings.FadeOnTx = FadeTX;
                settings.SetSetting("slider_thumb", Thumb);
                settings.SetSetting("slider_limit", Limit);
            }
        }

        // MW0LGE(ai) Both controls wake the renderer on changes and share row sizing and appearance.
        internal abstract class clsControlRow : clsMeterItem
        {
            internal SliderSettings Settings;
            internal volatile int Hover = -1; // MW0LGE(ai)
            private bool _removed;
            private readonly clsMeter _owner;

            protected clsControlRow(clsMeter owner, MeterItemType type)
            {
                _owner = owner;
                ItemType = type;
                ReadingSource = Reading.NONE;
                ZOrder = 1;
            }

            public override void Removing()
            {
                if (_removed) return;
                _removed = true;
                if (this is clsSliderItem) _console?.BindContainerSlider(Settings.Function, _owner.SliderChanged, false);
                if (this is clsConsoleGroupItem group) group.Source.Detach(); // MW0LGE(ai)
                _owner.SliderRemoved();
            }

            internal bool Shown(clsMeter meter) =>
                !_removed && (DisplayGroup == 0 || meter.DisplayGroup == 0 || meter.DisplayGroup == DisplayGroup) &&
                (!OnlyWhenTX || meter.MOX) && (!OnlyWhenRX || !meter.MOX);
        }

        internal sealed class clsTXProfileItem : clsControlRow
        {
            internal clsTXProfileItem(clsMeter owner) : base(owner, MeterItemType.TX_PROFILE) { }
        }

        internal sealed class clsSliderItem : clsControlRow
        {
            internal clsSliderItem(clsMeter owner) : base(owner, MeterItemType.SLIDER) { }

            internal string ListName
            {
                get
                {
                    Console.SliderOption option = Settings.Option;
                    if (option == null) return "Unassigned slider";
                    if (!string.IsNullOrWhiteSpace(Settings.Label)) return Settings.Label;
                    string prefix = option.Second == null ? "" : Settings.Receiver == 0 ? "RX " : "RX" + Settings.Receiver + " ";
                    return prefix + option.Caption;
                }
            }

            internal Console.SliderSource Source(clsMeter meter)
            {
                return _console?.GetContainerSlider(Settings.Function, Settings.Receiver == 0 ? meter.RX : Settings.Receiver);
            }

            internal bool Available(clsMeter meter, Console.SliderSource source)
            {
                return Shown(meter) && source != null && source.State.Enabled && source.Available &&
                    (!source.Sub || meter.MultiRxEnabled) && !(source.Transmitting ? FadeOnTx : FadeOnRx);
            }
        }

        public partial class clsMeter
        {
            // Coalesce notifications. No per-item timer, extra render thread or change to the swap chain.
            private readonly object _slider_lock = new object();
            private volatile bool _slider_dirty;
            private volatile int _slider_count;
            internal bool HasSliders => _slider_count > 0;
            internal bool SlidersOnly => HasSliders && _meterItems.Count == _slider_count * 2;

            internal void SliderChanged()
            {
                if (_slider_dirty) return;
                lock (_slider_lock)
                {
                    _slider_dirty = true;
                    Monitor.PulseAll(_slider_lock);
                }
            }

            internal void SliderRemoved()
            {
                _slider_count--;
                SliderChanged();
            }

            internal void BeginSliderFrame()
            {
                lock (_slider_lock) _slider_dirty = false;
            }

            internal bool WaitForSlider(int delay, int elapsed)
            {
                int start = Environment.TickCount;
                lock (_slider_lock)
                {
                    if (!_slider_dirty) Monitor.Wait(_slider_lock, delay);
                    if (!_slider_dirty) return false;
                }
                // Throttle bursts from dragging without splitting another item's normal wait.
                int remaining = Math.Min(delay, 16 - elapsed) - unchecked(Environment.TickCount - start);
                if (remaining > 0) Thread.Sleep(remaining);
                return true;
            }

            private void addSlider(clsItemGroup restore) => addControlRow(MeterType.SLIDER, restore);

            private void addControlRow(MeterType type, clsItemGroup restore)
            {
                clsItemGroup group = new clsItemGroup();
                if (restore != null) group.ID = restore.ID;
                group.ParentID = ID;
                group.MeterType = type;
                group.Order = restore == null ? numberOfMeterGroups() : restore.Order;
                group.TopLeft = new PointF(_fPadX, _fPadY - _fHeight * 0.75f);
                // MW0LGE(ai) Grouped controls share the existing event-driven row lifetime.
                clsControlRow row;
                if (IsConsoleGroup(type)) row = new clsConsoleGroupItem(this, type);
                else if (type == MeterType.TX_PROFILE) row = new clsTXProfileItem(this);
                else row = new clsSliderItem(this);
                row.ParentID = group.ID;
                row.TopLeft = group.TopLeft;
                clsIGSettings initial = new clsIGSettings();
                if (restore == null && type == MeterType.SLIDER) initial.SetSetting("slider_id", "master_af");
                _slider_count++;
                setControlRow(group, row, initial);
                addMeterItem(row);
                addMeterItem(group);
            }

            private void setControlRow(clsItemGroup group, clsControlRow row, clsIGSettings settings)
            {
                SliderSettings previous = row.Settings;
                row.Settings = new SliderSettings(settings);
                if (row is clsSliderItem && previous?.Function != row.Settings.Function)
                {
                    if (previous != null) _console?.BindContainerSlider(previous.Function, SliderChanged, false);
                    _console?.BindContainerSlider(row.Settings.Function, SliderChanged, true);
                }
                row.FadeOnRx = row.Settings.FadeRX;
                row.FadeOnTx = row.Settings.FadeTX;
                int lines = 1;
                if (row is clsConsoleGroupItem controls) // MW0LGE(ai)
                {
                    controls.Source.SelectReceiver(row.Settings.GroupReceiver, RX);
                    lines = controls.Source.Lines;
                }
                row.Size = new SizeF(1f - 2f * _fPadX, lines * row.Settings.Height / 1000f);
                group.Size = new SizeF(row.Size.Width, row.TopLeft.Y + row.Size.Height);
                SliderChanged();
            }
        }

        // Drawing and hit testing share the same dimensions, including during a resize.
        private struct SliderLayout
        {
            internal readonly float X, Y, Width, Height, Left, Right, Radius, LabelWidth, ValueWidth, ButtonWidth;
            internal readonly int Buttons;
            private readonly ControlButtons _style;

            internal SliderLayout(clsSliderItem item, float width, Console.SliderSource source)
            {
                SliderSettings style = item.Settings;
                _style = style.Buttons;
                X = item.DisplayTopLeft.X * width;
                Y = item.DisplayTopLeft.Y * width;
                Width = item.Size.Width * width;
                Height = item.Size.Height * width;
                Buttons = style.ShowButton && style.Option?.Button != null && !(style.Option.Id == "pan" && source.RX == 2)
                    ? (style.Option.Id == "zoom" ? 5 : 1) : 0;
                ButtonWidth = Width * (Buttons > 1 ? 0.38f : Buttons * 0.15f);
                LabelWidth = style.ShowLabel ? (Width - ButtonWidth) * 0.24f : 0;
                ValueWidth = style.ShowValue ? (Width - ButtonWidth) * 0.22f : 0;
                Radius = Math.Min(Height * 0.26f, Width * 0.021f) * style.HandleSize / 100f;
                Left = X + ButtonWidth + LabelWidth + Radius + Width * 0.017f;
                Right = X + Width - ValueWidth - Radius - Width * 0.017f;
            }

            internal Rect ButtonBounds(int index)
            {
                float slot = ButtonWidth / Buttons;
                return _style.Bounds(new Rect(X + index * slot, Y, slot, Height), Width);
            }

            internal int ButtonAt(MouseEventArgs e)
            {
                if (Buttons == 0 || e.X < X || e.X >= X + ButtonWidth || e.Y < Y || e.Y >= Y + Height) return -1;
                int part = Math.Min(Buttons - 1, (int)((e.X - X) * Buttons / ButtonWidth));
                return _style.Contains(ButtonBounds(part), Width, e) ? part : -1;
            }

            internal bool OnTrack(int x) => x >= Left - Radius && x <= Right + Radius;
            internal float Position(Console.SliderState state, int value) => Left + state.Position(value) * (Right - Left);

            internal int Value(Console.SliderState state, float x)
            {
                double fraction = Math.Max(0, Math.Min(1, (x - Left) / (Right - Left)));
                return state.Minimum + (int)Math.Round(fraction * (state.Maximum - state.Minimum));
            }
        }

        private partial class DXRenderer
        {
            private bool _slider_only_frame;
            private clsSliderItem _drag_slider;
            private int _drag_width; // MW0LGE(ai) A resize can also complete after mouse down.
            private Console.SliderSource _drag_source;
            private MouseButtons _drag_button;
            private float _drag_offset;
            private bool _drag_limit, _drag_thumb;
            private int _drag_part;
            private (Band, DSPMode, bool, bool, int, string, string, int, int, int) _drag_context;
            private SliderSettings _drag_style;
            private ToolTip _slider_tip;
            private ToolTip sliderTip() => _slider_tip ?? (_slider_tip = new ToolTip { ShowAlways = true, UseAnimation = false, UseFading = false });
            private clsTXProfileItem _pressed_profile;
            private ContextMenuStrip _profile_menu;
            private string _tip_text;

            // MW0LGE(ai) Only the confirmed profile name crosses to the render thread.
            private void renderTXProfile(clsTXProfileItem item, clsMeter meter)
            {
                SliderSettings style = item.Settings;
                float width = targetWidth - 1f;
                float x = item.DisplayTopLeft.X * width;
                float y = item.DisplayTopLeft.Y * width;
                float w = item.Size.Width * width;
                float h = item.Size.Height * width;
                float centre = y + h / 2f;
                float label = style.ShowLabel ? w * 0.26f : 0;
                item.Disabled = _console.ContainerTXActive;
                int alpha = fade(item, meter);
                _renderTarget.FillRectangle(new Rect(x, y, w, h), getDXBrushForColour(style.Background, style.Background.A));
                if (style.ShowLabel)
                    plotText(string.IsNullOrWhiteSpace(style.Label) ? "TX Profile" : style.Label,
                        x + label / 2f, centre, w, style.FontSize, style.Text, 255, style.Font, style.Style,
                        bAlignCentre: true, fitSizeWidth: label * 0.92f, fitSizeHeight: h * 0.82f, only_shrink: true);
                drawControlButton(style, profileBounds(item, width), w, meter.TXProfile, alpha, false,
                    item.MouseEntered && item.Hover == 0 && !item.Disabled, _pressed_profile == item && !item.Disabled, true);
            }

            // MW0LGE(ai) Open and select on the UI thread, outside the meter locks.
            private void openTXProfile(clsTXProfileItem item, MouseEventArgs e)
            {
                if (_console.initializing || _console.IsSetupFormNull) return;
                if (e.Button == MouseButtons.Right)
                {
                    _console.SetupForm.ShowSetupTab(Setup.SetupTab.Transmit_Tab);
                    return;
                }
                _profile_menu?.Dispose();
                _profile_menu = createProfileMenu(item);
                if (_profile_menu == null) return;
                float width = targetWidth - 1f;
                Rect field = profileBounds(item, width);
                _profile_menu.Show(_displayTarget, (int)field.X, (int)Math.Ceiling(field.Bottom));
            }

            private ContextMenuStrip createProfileMenu(clsTXProfileItem item)
            {
                ComboBox combo = _console.ActiveTXProfileCombo;
                if (combo == null || combo.IsDisposed || !combo.Enabled || combo.Items.Count == 0 ||
                    _console.initializing || _console.IsSetupFormNull ||
                    !_console.SetupForm.CanSelectContainerTXProfile) return null; // MW0LGE(ai)
                string current = _console.TXProfile;
                ContextMenuStrip menu = new ContextMenuStrip();
                foreach (string name in combo.Items)
                {
                    ToolStripMenuItem option = new ToolStripMenuItem(name.Replace("&", "&&")) { Checked = name == current };
                    option.Click += (sender, args) =>
                    {
                        if (!item.Shown(_meter) || _console.initializing || _console.IsSetupFormNull ||
                            _console.ActiveTXProfileCombo != combo || combo.IsDisposed || !combo.Enabled ||
                            _console.TXProfile != current ||
                            name == current || !combo.Items.Contains(name)) return;
                        // MW0LGE(ai) Recheck the Setup lock and use the normal save decision.
                        _console.SetupForm.SelectContainerTXProfile(combo, name);
                    };
                    menu.Items.Add(option);
                }
                return menu;
            }

            private void renderSlider(clsSliderItem item, clsMeter meter)
            {
                Console.SliderSource source = item.Source(meter);
                SliderSettings style = item.Settings;
                if (source == null)
                {
                    plotText("Unassigned slider", (item.DisplayTopLeft.X + item.Size.Width / 2) * targetWidth,
                        (item.DisplayTopLeft.Y + item.Size.Height / 2) * targetWidth, targetWidth, style.FontSize,
                        style.Text, 128, style.Font, style.Style, bAlignCentre: true);
                    return;
                }
                Console.SliderState state = source.State;
                SliderLayout layout = new SliderLayout(item, targetWidth - 1f, source);
                float y = layout.Y + layout.Height * 0.5f;
                float x = layout.Position(state, state.Value);
                float thickness = Math.Max(1, layout.Height * style.Thickness / 100f);
                item.Disabled = !item.Available(meter, source);
                int alpha = fade(item, meter);
                _renderTarget.FillRectangle(new Rect(layout.X, layout.Y, layout.Width, layout.Height),
                    getDXBrushForColour(style.Background, style.Background.A));
                _renderTarget.FillRectangle(new Rect(layout.Left, y - thickness / 2f, layout.Right - layout.Left, thickness),
                    getDXBrushForColour(style.Track, alpha));
                _renderTarget.FillRectangle(new Rect(layout.Left, y - thickness / 2f, x - layout.Left, thickness),
                    getDXBrushForColour(style.Fill, alpha));

                if (state.Limited)
                {
                    float limit = layout.Position(state, state.Limit);
                    Color colour = style.Limit.A == 0 ? state.LimitColor : style.Limit;
                    int intensity = state.Adjusting ? 255 : state.Value > state.Limit ? 170 : 110;
                    colour = item.Disabled ? Color.FromArgb(64, 64, 64) :
                        Color.FromArgb(colour.R * intensity / 255, colour.G * intensity / 255, colour.B * intensity / 255);
                    _renderTarget.FillRectangle(new Rect(limit, y - 1, layout.Right - limit, 2),
                        getDXBrushForColour(colour));
                }

                float level = source.Level;
                if (meter.Power && !float.IsNaN(level) && state.Maximum > state.Minimum)
                {
                    float peak = layout.Left + (layout.Right - layout.Left) *
                        Math.Min(1, Math.Max(0, (level - state.Minimum) / (state.Maximum - state.Minimum)));
                    float h = Math.Max(2, thickness * 0.6f);
                    _renderTarget.FillRectangle(new Rect(layout.Left, y - h / 2, Math.Min(peak, x) - layout.Left, h),
                        getDXBrushForColour(Color.LimeGreen, alpha));
                    if (peak > x) _renderTarget.FillRectangle(new Rect(x, y - h / 2, peak - x, h),
                        getDXBrushForColour(Color.Red, alpha));
                }
                float radius = layout.Radius * (item.MouseEntered && !item.Disabled ? 1.1f : 1f);
                drawSliderHandle(style.Handle, x, y, radius, state.Green ? Color.LimeGreen : style.Thumb, alpha);
                for (int part = 0; part < layout.Buttons; part++)
                {
                    bool on = part > 0 ? source.ZoomSelected == part : style.Dexp ? state.DexpOn : state.ButtonOn;
                    bool enabled = part > 0 ? (source.ZoomEnabled & (1 << (part - 1))) != 0 :
                        style.Dexp ? state.DexpEnabled : state.ButtonEnabled;
                    string text = part > 0 ? Console.SliderSource.ZoomLabels[part] : style.Dexp ? "DEXP" : state.ButtonText;
                    drawControlButton(style, layout.ButtonBounds(part), layout.Width, text, enabled ? alpha : 48, on,
                        enabled && !item.Disabled && item.MouseEntered && item.Hover == part, _drag_slider == item && _drag_part == part);
                }
                if (style.ShowLabel)
                    plotText(state.ShowLimit ? "Limit" : !string.IsNullOrWhiteSpace(style.Label) ? style.Label :
                        style.Dexp ? "DEXP" : state.Caption, layout.X + layout.ButtonWidth + layout.LabelWidth * 0.52f,
                        y, layout.Width, style.FontSize, style.Text, alpha, style.Font, style.Style, bAlignCentre: true,
                        fitSizeWidth: layout.LabelWidth * 0.92f, fitSizeHeight: layout.Height * 0.82f, only_shrink: true);
                if (style.ShowValue)
                    plotText(state.ShowLimit ? (style.ShowUnits ? state.LimitUnits : state.LimitText) :
                        style.ShowUnits ? state.WithUnits : state.Number, layout.X + layout.Width - layout.ValueWidth * 0.52f,
                        y, layout.Width, style.FontSize, style.Text, alpha, style.Font, style.Style, bAlignCentre: true,
                        fitSizeWidth: layout.ValueWidth * 0.92f, fitSizeHeight: layout.Height * 0.82f, only_shrink: true);
            }

            private void drawSliderHandle(int shape, float x, float y, float radius, Color colour, int alpha)
            {
                SharpDX.Direct2D1.Brush brush = getDXBrushForColour(colour, alpha);
                if (shape == 0)
                {
                    _renderTarget.FillEllipse(new SharpDX.Direct2D1.Ellipse(new RawVector2(x, y), radius, radius), brush);
                    return;
                }
                if (shape == 3)
                {
                    SharpDX.Matrix3x2 previous = _renderTarget.Transform;
                    _renderTarget.Transform = SharpDX.Matrix3x2.Rotation((float)Math.PI / 4, new SharpDX.Vector2(x, y)) * previous;
                    float half = radius * 0.7071f;
                    _renderTarget.FillRectangle(new Rect(x - half, y - half, 2 * half, 2 * half), brush);
                    _renderTarget.Transform = previous;
                    return;
                }
                float w = radius * (shape == 1 ? 0.83f : 0.55f);
                _renderTarget.FillRectangle(new Rect(x - w, y - radius, w * 2, radius * 2), brush);
                if (shape == 1)
                {
                    _renderTarget.DrawLine(new RawVector2(x - w, y - radius), new RawVector2(x + w, y - radius),
                        getDXBrushForColour(Color.White, alpha));
                    _renderTarget.DrawLine(new RawVector2(x - w, y + radius), new RawVector2(x + w, y + radius),
                        getDXBrushForColour(Color.Black, alpha));
                }
                _renderTarget.DrawLine(new RawVector2(x, y - radius * 0.8f), new RawVector2(x, y + radius * 0.8f),
                    getDXBrushForColour(colour.GetBrightness() > 0.5f ? Color.Black : Color.White, alpha));
            }

            // Resolve hits under the meter lock, then release it before invoking console handlers.
            private clsControlRow controlRowAt(MouseEventArgs e)
            {
                if (!_meter.HasSliders) return null;
                lock (_meter._meterItemsLock)
                {
                    if (_meter.SortedMeterItemsForZOrder == null || targetWidth <= 1) return null;
                    float width = targetWidth - 1f;
                    foreach (clsMeterItem item in _meter.SortedMeterItemsForZOrder)
                    {
                        if (!(item is clsControlRow row)) continue;
                        float x = row.DisplayTopLeft.X * width;
                        float y = row.DisplayTopLeft.Y * width;
                        if (e.X >= x && e.X < x + row.Size.Width * width &&
                            e.Y >= y && e.Y < y + row.Size.Height * width) return row;
                    }
                }
                return null;
            }

            private bool sliderWheel(MouseEventArgs e)
            {
                clsControlRow row = controlRowAt(e);
                if (row == null) return false;
                if (e is HandledMouseEventArgs handled) handled.Handled = true;
                if (row is clsConsoleGroupItem group) // MW0LGE(ai)
                {
                    if (_drag_slider == null && _pressed_group == null && e.Delta != 0 && group.Shown(_meter))
                        group.Source.Wheel(groupPart(group, e), Math.Sign(e.Delta));
                    return true;
                }
                if (!(row is clsSliderItem slider)) return true;
                Console.SliderSource source = slider.Source(_meter);
                if (_drag_slider == null && slider.Available(_meter, source) &&
                    new SliderLayout(slider, targetWidth - 1f, source).OnTrack(e.X) &&
                    (!Common.ShiftKeyDown || source.State.Limited))
                    source.Adjust(slider, e, 0, false, true);
                return true;
            }

            // MW0LGE(ai) A single delayed lookup per hover, with no work on the rendering thread.
            private System.Windows.Forms.Timer _button_hover;
            private clsMeterItem _hover_item;
            private int _hover_part;
            private Point _hover_point;
            private bool _button_tip_visible;

            private void clearButtonTip()
            {
                _button_hover?.Stop();
                _hover_item = null;
                if (_button_tip_visible && !_displayTarget.IsDisposed) _slider_tip.Hide(_displayTarget);
                _button_tip_visible = false;
            }

            private void trackButtonTip(clsMeterItem item, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.None || e.Delta == int.MinValue || _console?.ContainerTips?.Active != true ||
                    _profile_menu?.Visible == true) item = null;
                int part = 0;
                if (item is clsControlRow row) // MW0LGE(ai)
                {
                    part = row.Hover;
                    if (part < 0 || !row.Shown(_meter)) item = null;
                }
                else if (item is clsButtonBox box)
                {
                    // ButtonIndex is resolved by the next frame. Wait for the pointer to settle.
                    if (!(box is clsOtherButtons || box is clsModeButtonBox || box is clsBandButtonBox)) item = null;
                    if (item != null && _hover_item == item && Math.Abs(e.X - _hover_point.X) < 3 &&
                        Math.Abs(e.Y - _hover_point.Y) < 3) return;
                }
                if (_hover_item == item && (item == null || (!(item is clsButtonBox) && _hover_part == part))) return;
                clearButtonTip();
                if (item == null) return;
                _hover_item = item;
                _hover_part = part;
                _hover_point = e.Location;
                if (_button_hover == null)
                {
                    _button_hover = new System.Windows.Forms.Timer();
                    _button_hover.Tick += showButtonTip;
                }
                _button_hover.Interval = Math.Max(1, _console.ContainerTips.InitialDelay);
                _button_hover.Start();
            }

            private string buttonTipText()
            {
                if (_hover_item == null || !_hover_item.MouseEntered || _console?.ContainerTips?.Active != true) return null;
                lock (_meter._meterItemsLock)
                    if (_meter.SortedMeterItemsForZOrder?.Contains(_hover_item) != true) return null;
                if (_hover_item is clsConsoleGroupItem group && group.Shown(_meter)) // MW0LGE(ai)
                    return group.Source.Tip(_hover_part);
                Control control = null;
                if (_hover_item is clsSliderItem slider && slider.Shown(_meter))
                {
                    Console.SliderSource source = slider.Source(_meter);
                    if (source == null || !slider.Settings.ShowButton) return null;
                    control = source.ButtonControl(slider.Settings.Dexp, _hover_part);
                }
                else if (_hover_item is clsTXProfileItem profile && profile.Shown(_meter))
                {
                    if (_console.ContainerTXActive) return "Change the transmit profile when you are back on receive.";
                    control = _console.ActiveTXProfileCombo;
                }
                else if (_hover_item is clsButtonBox box)
                    return _console.ContainerButtonTip(box, box.ButtonIndex, _meter.RX);
                return control == null || control.IsDisposed ? null : _console.ContainerTips.GetToolTip(control);
            }

            private void showButtonTip(object sender, EventArgs e)
            {
                _button_hover.Stop();
                if (!_displayTarget.IsHandleCreated || !_displayTarget.Visible || _drag_slider != null) return;
                string text = buttonTipText();
                if (string.IsNullOrEmpty(text)) return;
                Point point = _displayTarget.PointToClient(Control.MousePosition);
                if (!_displayTarget.ClientRectangle.Contains(point)) return;
                sliderTip().Show(text, _displayTarget, point.X + 10, point.Y + 20, _console.ContainerTips.AutoPopDelay);
                _button_tip_visible = true;
            }

            private void disposeSliderTip()
            {
                sliderUp(null);
                clearButtonTip();
                _button_hover?.Dispose();
                _button_hover = null;
                _profile_menu?.Dispose();
                _profile_menu = null;
                _slider_tip?.Dispose();
                _slider_tip = null;
            }

            private void showSliderTip(MouseEventArgs e)
            {
                if (!_drag_style.ShowTip || !_displayTarget.IsHandleCreated || !_displayTarget.Visible) return;
                Console.SliderState state = _drag_source.State;
                string text = _drag_limit ? "Limit " + state.LimitUnits : state.DragText;
                if (_tip_text == text) return;
                _tip_text = text;
                sliderTip().Show(text, _displayTarget, Math.Max(0, Math.Min(targetWidth - 60, e.X + 10)), e.Y - 32);
            }

            private bool sliderDown(MouseEventArgs e)
            {
                if (_drag_slider != null || _pressed_profile != null || _pressed_group != null) return true;
                clsControlRow row = controlRowAt(e);
                if (row == null) return false;
                if (row is clsConsoleGroupItem group) // MW0LGE(ai)
                {
                    groupDown(group, e);
                    return true;
                }
                if (row is clsTXProfileItem profile)
                {
                    if (profile.Shown(_meter) && controlPart(profile, e) == 0 &&
                        (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right))
                    {
                        _pressed_profile = profile;
                        _drag_button = e.Button;
                        _drag_width = targetWidth;
                        _drag_style = profile.Settings;
                        _meter.SliderChanged();
                    }
                    return true;
                }
                clsSliderItem slider = (clsSliderItem)row;
                Console.SliderSource source = slider.Source(_meter);
                if (!slider.Available(_meter, source) || (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right))
                    return true;
                _drag_width = targetWidth;
                SliderLayout layout = new SliderLayout(slider, _drag_width - 1f, source);
                int part = layout.ButtonAt(e);
                if (part < 0 && !layout.OnTrack(e.X)) return true;
                Console.SliderState state = source.State;
                _drag_slider = slider;
                _drag_source = source;
                _drag_context = source.Context;
                _drag_style = slider.Settings;
                _drag_button = e.Button;
                _drag_part = part;
                _drag_limit = false;
                _drag_thumb = false;
                if (part >= 0)
                {
                    _meter.SliderChanged();
                    return true;
                }
                source.Bar.ContainerDown(e);
                if (e.Clicks == 2 || _drag_slider == null) return true;

                _drag_offset = e.X - layout.Position(state, state.Value);
                if (e.Button == MouseButtons.Right && state.Limited)
                {
                    _drag_limit = true;
                    source.Adjust(slider, e, layout.Value(state, e.X), true, false);
                }
                else if (e.Button == MouseButtons.Left)
                {
                    // Clicking beside the thumb steps instead of jumping to full drive.
                    _drag_thumb = Math.Abs(_drag_offset) <= Math.Max(4f, layout.Radius * 1.4f);
                    if (!_drag_thumb)
                        source.Adjust(slider, e, state.Value + Math.Sign(_drag_offset) * source.Bar.LargeChange, false, false);
                }
                if (_drag_slider != null && (_drag_limit || e.Button == MouseButtons.Left)) showSliderTip(e);
                return true;
            }

            private bool sameSlider(clsSliderItem slider, Console.SliderSource source)
            {
                return _drag_width == targetWidth && slider.Settings == _drag_style && slider.Available(_meter, source) &&
                    slider.Source(_meter) == source && source.Context.Equals(_drag_context);
            }

            private bool sliderMove(MouseEventArgs e)
            {
                clsSliderItem slider = _drag_slider;
                if (slider == null) return false;
                Console.SliderSource source = _drag_source;
                if ((e.Delta != int.MinValue && (e.Button & _drag_button) == 0) ||
                    !sameSlider(slider, source) || (_drag_limit && !source.State.Limited) || targetWidth <= 1)
                {
                    sliderUp(null);
                    return true;
                }
                if (!_drag_thumb && !_drag_limit) return true;
                SliderLayout layout = new SliderLayout(slider, _drag_width - 1f, source);
                Console.SliderState state = source.State;
                int value = layout.Value(state, e.X - (_drag_limit ? 0 : _drag_offset));
                if (value != (_drag_limit ? state.Limit : state.Value))
                    source.Adjust(slider, e, value, _drag_limit, false);
                if (_drag_slider != null) showSliderTip(e);
                return true;
            }

            private bool sliderUp(MouseEventArgs e)
            {
                if (_pressed_group != null) // MW0LGE(ai)
                {
                    groupUp(e);
                    return true;
                }
                if (_pressed_profile != null)
                {
                    clsTXProfileItem profile = _pressed_profile;
                    _pressed_profile = null;
                    bool unchanged = profile.Settings == _drag_style && targetWidth == _drag_width;
                    _drag_style = null;
                    _meter.SliderChanged();
                    if (unchanged && e != null && e.Button == _drag_button && profile == controlRowAt(e) &&
                        profile.Shown(_meter) && controlPart(profile, e) == 0)
                        openTXProfile(profile, e);
                    return true;
                }
                clsSliderItem slider = _drag_slider;
                if (slider == null) return false;
                if (e != null && e.Button != _drag_button) return true;
                Console.SliderSource source = _drag_source;
                _drag_slider = null;
                _drag_source = null;
                if (_tip_text != null)
                {
                    if (!_displayTarget.IsDisposed) _slider_tip.Hide(_displayTarget);
                    _tip_text = null;
                }
                bool click = e != null && slider == controlRowAt(e) && sameSlider(slider, source);
                _drag_style = null;
                if (_drag_part >= 0)
                {
                    _meter.SliderChanged();
                    if (click && new SliderLayout(slider, targetWidth - 1f, source).ButtonAt(e) == _drag_part)
                        source.Press(slider.Settings.Dexp, _drag_part, e);
                    return true;
                }
                if (!source.Bar.IsDisposed)
                {
                    click = click && e.Button == MouseButtons.Right && !_drag_limit &&
                        new SliderLayout(slider, targetWidth - 1f, source).OnTrack(e.X);
                    source.Bar.ContainerUp(e ?? new MouseEventArgs(_drag_button, 0, 0, 0, 0), click);
                }
                return true;
            }
        }
    }
}
