/*  MeterControls.cs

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

// MW0LGE(ai) Event-driven grouped console controls in docked and floating containers.
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Rect = SharpDX.RectangleF;
using RoundedRectangle = SharpDX.Direct2D1.RoundedRectangle;
using RawVector2 = SharpDX.Mathematics.Interop.RawVector2;
using Indicator = Thetis.MeterManager.clsButtonBox.IndicatorType;
using Cell = Thetis.Console.ControlGroup.Cell;

namespace Thetis
{
    internal static partial class MeterManager
    {
        internal static bool IsConsoleGroup(MeterType type) =>
            type >= MeterType.RIT_XIT && type <= MeterType.ATTENUATOR;

        // MW0LGE(ai) The same keys and units as the Button Box editor. Older rows used their track and fill.
        internal sealed class ControlButtons
        {
            internal readonly float Border, Margin, Radius, IndicatorWidth, Scale, ShiftX, ShiftY;
            internal readonly Color BorderColour, Hover, Click, Off, Text;
            internal Color Fill, On;
            internal readonly bool UseOff, UseIndicator, FixedText;
            internal readonly Indicator IndicatorType;

            internal ControlButtons(clsIGSettings settings)
            {
                Border = settings.GetSetting<float>("buttonbox_border", true, 0, 1, 0.05f);
                Margin = settings.GetSetting<float>("buttonbox_margin", true, 0, 1);
                Radius = settings.GetSetting<float>("buttonbox_radius", true, 0, 2);
                IndicatorWidth = settings.GetSetting<float>("buttonbox_indicator_border", true, 0, 1, 0.05f);
                Scale = settings.GetSetting<float>("buttonbox_font_scale", true, 0.01f, 2, 1);
                ShiftX = settings.GetSetting<float>("buttonbox_font_shift_x", true, -0.25f, 0.25f);
                ShiftY = settings.GetSetting<float>("buttonbox_font_shift_y", true, -0.25f, 0.25f);
                BorderColour = settings.GetSetting<Color>("buttonbox_border_colour", defaultValue: Color.White);
                Hover = settings.GetSetting<Color>("buttonbox_hover_colour", defaultValue: Color.LightGray);
                Click = settings.GetSetting<Color>("buttonbox_click_colour", defaultValue: Color.Orange);
                Off = settings.GetSetting<Color>("buttonbox_off_colour", defaultValue: Color.LightGray);
                Fill = settings.GetSetting<Color>("buttonbox_fill_colour", defaultValue:
                    settings.GetSetting<Color>("slider_track", defaultValue: Color.Black));
                On = settings.GetSetting<Color>("buttonbox_on_colour", defaultValue:
                    settings.GetSetting<Color>("slider_fill", defaultValue: Color.CornflowerBlue));
                Text = settings.GetSetting<Color>("buttonbox_font_colour", defaultValue:
                    settings.GetSetting<Color>("slider_text", defaultValue: Color.White));
                FixedText = settings.GetSetting<bool>("buttonbox_fix_text_size");
                UseOff = settings.GetSetting<bool>("buttonbox_use_off_colour");
                UseIndicator = settings.GetSetting<bool>("buttonbox_use_indicator");
                IndicatorType = settings.GetSetting<Indicator>("buttonbox_indicator_type", true, Indicator.RING, Indicator.LAST);
            }

            internal void Save(clsIGSettings settings)
            {
                settings.SetSetting("buttonbox_border", Border);
                settings.SetSetting("buttonbox_margin", Margin);
                settings.SetSetting("buttonbox_radius", Radius);
                settings.SetSetting("buttonbox_indicator_border", IndicatorWidth);
                settings.SetSetting("buttonbox_font_scale", Scale);
                settings.SetSetting("buttonbox_font_shift_x", ShiftX);
                settings.SetSetting("buttonbox_font_shift_y", ShiftY);
                settings.SetSetting("buttonbox_border_colour", BorderColour);
                settings.SetSetting("buttonbox_hover_colour", Hover);
                settings.SetSetting("buttonbox_click_colour", Click);
                settings.SetSetting("buttonbox_off_colour", Off);
                settings.SetSetting("buttonbox_fill_colour", Fill);
                settings.SetSetting("buttonbox_on_colour", On);
                settings.SetSetting("buttonbox_font_colour", Text);
                settings.SetSetting("buttonbox_fix_text_size", FixedText);
                settings.SetSetting("buttonbox_use_off_colour", UseOff);
                settings.SetSetting("buttonbox_use_indicator", UseIndicator);
                settings.SetSetting("buttonbox_indicator_type", IndicatorType);
            }

            // Keep small zoom buttons usable even with the largest margin or corner radius.
            internal Rect Bounds(Rect slot, float width)
            {
                float inset = Math.Min(Margin * width * 0.05f, Math.Min(slot.Width, slot.Height) * 0.25f);
                return new Rect(slot.X + inset, slot.Y + inset, slot.Width - 2 * inset, slot.Height - 2 * inset);
            }

            internal float Corner(Rect box, float width) => Math.Min(Radius * width * 0.1f, Math.Min(box.Width, box.Height) / 2);

            internal bool Contains(Rect box, float width, MouseEventArgs e)
            {
                if (box.Width < 2 || box.Height < 2 || e.X < box.Left || e.X >= box.Right || e.Y < box.Top || e.Y >= box.Bottom)
                    return false;
                float radius = Corner(box, width);
                if (radius <= 0) return true;
                float dx = Math.Max(0, radius - Math.Min(e.X - box.Left, box.Right - e.X));
                float dy = Math.Max(0, radius - Math.Min(e.Y - box.Top, box.Bottom - e.Y));
                return dx * dx + dy * dy <= radius * radius;
            }
        }

        internal sealed class clsConsoleGroupItem : clsControlRow
        {
            internal readonly Console.ControlGroup Source;
            internal clsConsoleGroupItem(clsMeter owner, MeterType type) : base(owner, MeterItemType.CONSOLE_GROUP)
            {
                Source = new Console.ControlGroup(_console, type, owner.SliderChanged);
            }
        }

        private partial class DXRenderer
        {
            private clsConsoleGroupItem _pressed_group;
            private Cell _pressed_cell;

            // Drawing and input use the same fractional bounds and exclude gaps between buttons.
            private static Rect cellBounds(clsConsoleGroupItem item, Cell cell, float width)
            {
                float w = item.Size.Width * width;
                float label = item.Settings.ShowLabel ? 0.24f : 0;
                float field = w * (1f - label);
                float height = item.Size.Height * width / item.Source.Lines;
                return item.Settings.Buttons.Bounds(new Rect(item.DisplayTopLeft.X * width + w * label + cell.Left * field,
                    item.DisplayTopLeft.Y * width + height * cell.Line, (cell.Right - cell.Left) * field, height), w);
            }

            private int groupPart(clsConsoleGroupItem item, MouseEventArgs e)
            {
                Cell[] cells = item.Source.Cells;
                float width = targetWidth - 1f;
                for (int i = 0; i < cells.Length; i++)
                    if (item.Settings.Buttons.Contains(cellBounds(item, cells[i], width), item.Size.Width * width, e)) return i;
                return -1;
            }

            private static Rect profileBounds(clsTXProfileItem item, float width)
            {
                float w = item.Size.Width * width;
                float label = item.Settings.ShowLabel ? w * 0.26f : 0;
                return item.Settings.Buttons.Bounds(new Rect(item.DisplayTopLeft.X * width + label,
                    item.DisplayTopLeft.Y * width, w - label, item.Size.Height * width), w);
            }

            private int controlPart(clsControlRow row, MouseEventArgs e)
            {
                float width = targetWidth - 1f;
                if (row is clsConsoleGroupItem group) return groupPart(group, e);
                if (row is clsTXProfileItem profile)
                    return row.Settings.Buttons.Contains(profileBounds(profile, width), row.Size.Width * width, e) ? 0 : -1;
                clsSliderItem slider = (clsSliderItem)row;
                Console.SliderSource source = slider.Source(_meter);
                return source == null ? -1 : new SliderLayout(slider, width, source).ButtonAt(e);
            }

            // MW0LGE(ai) Draw all row buttons with the same border, state and highlight conventions.
            private void drawControlButton(SliderSettings style, Rect box, float width, string text, int alpha,
                bool on, bool hover, bool pressed, bool choice = false, bool warning = false)
            {
                if (box.Width < 2 || box.Height < 2) return;
                ControlButtons buttons = style.Buttons;
                float edge = Math.Min(box.Width, box.Height);
                float stroke = Math.Min(buttons.Border * width * 0.1f, edge * 0.22f);
                float radius = Math.Max(0, buttons.Corner(box, width) - stroke / 2);
                Rect face = new Rect(box.X + stroke / 2, box.Y + stroke / 2, box.Width - stroke, box.Height - stroke);
                RoundedRectangle shape = new RoundedRectangle { Rect = face, RadiusX = radius, RadiusY = radius };
                Color state = on ? buttons.On : buttons.Off;
                bool show_state = !warning && (on || buttons.UseOff);
                Color background = warning ? Color.Firebrick : show_state && !buttons.UseIndicator ? state : buttons.Fill;
                fillRoundedRectangle(shape, getDXBrushForColour(background, alpha));
                if (hover || pressed)
                {
                    background = pressed ? buttons.Click : buttons.Hover;
                    fillRoundedRectangle(shape, getDXBrushForColour(background, alpha * 192 / 255));
                }
                if (stroke > 0) drawRoundedRectangle(shape, getDXBrushForColour(buttons.BorderColour, alpha), stroke);

                Color foreground = adjustTextColourForContrast(buttons.Text, background);
                Rect content = new Rect(box.X + stroke, box.Y + stroke, box.Width - 2 * stroke, box.Height - 2 * stroke);
                if (show_state && buttons.UseIndicator)
                {
                    if (buttons.IndicatorType == Indicator.TEXT_ICON_COLOUR) foreground = state;
                    else drawControlIndicator(buttons, ref content, width, radius, state, alpha);
                }

                float arrow = choice ? Math.Min(content.Width * 0.09f, content.Height * 0.27f) : 0;
                float centre = content.Y + content.Height / 2;
                float space = content.Width - arrow * 1.7f;
                if (space < 1 || content.Height < 1) return;
                plotText(string.IsNullOrEmpty(text) ? "-" : text,
                    content.X + space * (0.5f + buttons.ShiftX), centre + content.Height * buttons.ShiftY,
                    width, style.FontSize * buttons.Scale, foreground, alpha, style.Font, style.Style,
                    bAlignCentre: true, fitSizeWidth: buttons.FixedText ? 0 : space * 0.9f,
                    fitSizeHeight: buttons.FixedText ? 0 : content.Height * 0.8f, only_shrink: true);
                if (arrow <= 0) return;
                float right = content.Right - arrow;
                SharpDX.Direct2D1.Brush brush = getDXBrushForColour(hover || pressed ? foreground : buttons.On, alpha);
                RawVector2 point = new RawVector2(right, centre + arrow * 0.25f);
                _renderTarget.DrawLine(new RawVector2(right - arrow * 0.5f, centre - arrow * 0.25f), point, brush);
                _renderTarget.DrawLine(point, new RawVector2(right + arrow * 0.5f, centre - arrow * 0.25f), brush);
            }

            private void drawControlIndicator(ControlButtons buttons, ref Rect area, float width, float radius, Color colour, int alpha)
            {
                Indicator type = buttons.IndicatorType;
                float edge = Math.Min(area.Width, area.Height);
                float size = Math.Min(buttons.IndicatorWidth * width * 0.1f, edge * 0.2f);
                if (size <= 0) return;
                SharpDX.Direct2D1.Brush brush = getDXBrushForColour(colour, alpha);
                float inset = Math.Min(width * 0.01f, edge * 0.08f) + size / 2;
                float left = area.Left + inset, right = area.Right - inset;
                float top = area.Top + inset, bottom = area.Bottom - inset;
                if (type == Indicator.RING || type > Indicator.DOT_BOTTOM_RIGHT)
                {
                    float corner = Math.Max(0, radius - inset);
                    drawRoundedRectangle(new RoundedRectangle { Rect = new Rect(left, top, right - left, bottom - top),
                        RadiusX = corner, RadiusY = corner }, brush, size);
                    area = new Rect(left, top, right - left, bottom - top);
                    return;
                }

                bool on_left = type == Indicator.BAR_LEFT || type == Indicator.DOT_LEFT ||
                    type == Indicator.DOT_TOP_LEFT || type == Indicator.DOT_BOTTOM_LEFT;
                bool on_right = type == Indicator.BAR_RIGHT || type == Indicator.DOT_RIGHT ||
                    type == Indicator.DOT_TOP_RIGHT || type == Indicator.DOT_BOTTOM_RIGHT;
                bool at_top = type == Indicator.BAR_TOP || type == Indicator.DOT_TOP ||
                    type == Indicator.DOT_TOP_LEFT || type == Indicator.DOT_TOP_RIGHT;
                bool at_bottom = type == Indicator.BAR_BOTTOM || type == Indicator.DOT_BOTTOM ||
                    type == Indicator.DOT_BOTTOM_LEFT || type == Indicator.DOT_BOTTOM_RIGHT;
                float x = on_left ? left : on_right ? right : (left + right) / 2;
                float y = at_top ? top : at_bottom ? bottom : (top + bottom) / 2;
                if (type <= Indicator.BAR_TOP)
                {
                    float trim = Math.Min(radius * 0.45f, edge * 0.2f);
                    if (on_left || on_right) drawSafeLine(new RawVector2(x, top + trim), new RawVector2(x, bottom - trim), brush, size);
                    else drawSafeLine(new RawVector2(left + trim, y), new RawVector2(right - trim, y), brush, size);
                }
                else
                {
                    if ((on_left || on_right) && (at_top || at_bottom))
                    {
                        float corner = Math.Max(0, radius - inset) * 0.3f;
                        x += on_left ? corner : -corner;
                        y += at_top ? corner : -corner;
                    }
                    _renderTarget.FillEllipse(new SharpDX.Direct2D1.Ellipse(new RawVector2(x, y), size / 2, size / 2), brush);
                }

                float pad = inset + size / 2;
                if (on_left || on_right)
                    area = new Rect(area.X + (on_left ? pad : 0), area.Y, area.Width - pad, area.Height);
                else area = new Rect(area.X, area.Y + (at_top ? pad : 0), area.Width, area.Height - pad);
            }

            private void renderConsoleGroup(clsConsoleGroupItem item)
            {
                SliderSettings style = item.Settings;
                float width = targetWidth - 1f;
                float x = item.DisplayTopLeft.X * width;
                float y = item.DisplayTopLeft.Y * width;
                float w = item.Size.Width * width;
                float h = item.Size.Height * width;
                if (w < 2 || h < 2) return;
                _renderTarget.FillRectangle(new Rect(x, y, w, h), getDXBrushForColour(style.Background, style.Background.A));
                if (style.ShowLabel)
                {
                    string caption = item.Source.Type == MeterType.FILTER_EDGES ? "Filter Hz" : MeterName(item.Source.Type);
                    string label = string.IsNullOrWhiteSpace(style.Label) ? caption : style.Label;
                    plotText(label, x + w * 0.12f, y + h / 2f, w, style.FontSize, style.Text, 255, style.Font,
                        style.Style, bAlignCentre: true, fitSizeWidth: w * 0.225f, fitSizeHeight: h * 0.75f / item.Source.Lines, only_shrink: true);
                }

                Cell[] cells = item.Source.Cells;
                for (int i = 0; i < cells.Length; i++)
                {
                    Cell cell = cells[i];
                    Rect box = cellBounds(item, cell, width);
                    if (box.Width < 2 || box.Height < 2) continue;
                    bool hover = item.MouseEntered && item.Hover == i && cell.Enabled;
                    int alpha = cell.Enabled || cell.Warning || cell.ReadOnly ? 255 : 110;
                    drawControlButton(style, box, w, cell.Text, alpha, cell.Selected, hover,
                        _pressed_group == item && _pressed_cell == cell, cell.Choice, cell.Warning);
                }
            }

            private void groupDown(clsConsoleGroupItem item, MouseEventArgs e)
            {
                if (!item.Shown(_meter) || e.Button != MouseButtons.Left) return;
                int index = groupPart(item, e);
                Cell[] cells = item.Source.Cells;
                if (index < 0 || index >= cells.Length || !cells[index].Enabled) return;
                _pressed_group = item;
                _pressed_cell = cells[index];
                _drag_button = e.Button;
                _drag_width = targetWidth;
                _drag_style = item.Settings;
                _meter.SliderChanged();
            }

            private void groupUp(MouseEventArgs e)
            {
                clsConsoleGroupItem item = _pressed_group;
                Cell cell = _pressed_cell;
                SliderSettings style = _drag_style;
                _pressed_group = null;
                _pressed_cell = null;
                _meter.SliderChanged();
                _drag_style = null;
                if (e == null || e.Button != _drag_button || _drag_width != targetWidth ||
                    item != controlRowAt(e) || !item.Shown(_meter) || item.Settings != style) return;
                int index = groupPart(item, e);
                Cell[] cells = item.Source.Cells;
                if (index < 0 || index >= cells.Length || cells[index] != cell) return;
                if (!item.Source.Current(cell)) return;
                if (!cell.Choice && !(cell.Control is NumericUpDown))
                {
                    item.Source.Press(cell);
                    return;
                }

                _profile_menu?.Dispose();
                ContextMenuStrip menu = new ContextMenuStrip();
                _profile_menu = menu;
                Func<bool> shown = () => !menu.IsDisposed && !_displayTarget.IsDisposed && item.Shown(_meter) && item.Settings == style;
                if (cell.Control is NumericUpDown number)
                    numberEditor(menu, item.Source, cell, number, shown);
                else item.Source.Choices(cell, menu, shown);
                if (menu.Items.Count == 0) return;
                Rect box = cellBounds(item, cell, targetWidth - 1f);
                menu.Show(_displayTarget, (int)box.X, (int)Math.Ceiling(box.Bottom));
            }

            private static void numberEditor(ContextMenuStrip menu, Console.ControlGroup source, Cell cell,
                NumericUpDown number, Func<bool> shown)
            {
                string format = "F" + number.DecimalPlaces;
                ToolStripTextBox editor = new ToolStripTextBox { Text = number.Value.ToString(format), MaxLength = 18 };
                ToolStripMenuItem apply = new ToolStripMenuItem("Apply");
                menu.Items.Add(new ToolStripLabel(number.Minimum.ToString(format) + " to " + number.Maximum.ToString(format)));
                menu.Items.Add(editor);
                menu.Items.Add(apply);
                void commit()
                {
                    if (!shown() || !source.Current(cell)) { menu.Close(); return; }
                    if (decimal.TryParse(editor.Text, NumberStyles.Number & ~NumberStyles.AllowThousands,
                        CultureInfo.CurrentCulture, out decimal value) && source.SetNumber(cell, value))
                    {
                        menu.Close();
                        return;
                    }
                    editor.BackColor = Color.MistyRose;
                    editor.ForeColor = Color.Black;
                    editor.Focus();
                    editor.SelectAll();
                }
                menu.Opened += (sender, args) => { editor.Focus(); editor.SelectAll(); };
                editor.KeyDown += (sender, args) =>
                {
                    if (args.KeyCode != Keys.Enter && args.KeyCode != Keys.Escape) return;
                    args.SuppressKeyPress = true;
                    if (args.KeyCode == Keys.Enter) commit();
                    else menu.Close();
                };
                apply.Click += (sender, args) => commit();
            }
        }
    }
}
