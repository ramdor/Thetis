/*  SliderChecks.cs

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

// MW0LGE(ai) Actual slider settings, input and off-screen rendering. No radio, database or audio devices.
using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Runtime.Serialization;
using System.Windows.Forms;
using D2D = SharpDX.Direct2D1;
using D3D = SharpDX.Direct3D11;
using DX = SharpDX.DXGI;
using Bar = Thetis.PrettyTrackBar;
using Radio = Thetis.Console;

internal static partial class SliderChecks
{
    private const BindingFlags _flags = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static readonly Type _manager = typeof(Radio).Assembly.GetType("Thetis.MeterManager", true);
    private static readonly string[] _targets = {
        "AF", "RX1AF/RX2AF", "RX0Gain/RX2Gain", "RX1Gain", "PanMainRX/RX2Pan", "PanSubRX", "RF/RX2RF",
        "Squelch/RX2Squelch", "PWR", "Tune", "Mic", "FMMic", "CPDR", "VOX", "VOX", "VACRXGain", "VACTXGain",
        "FilterWidth", "FilterShift", "DisplayZoom", "DisplayPan", "CWSpeed", "CWAPFGain", "CWAPFBandwidth", "CWAPFFreq"
    };

    private static void check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static object get(object item, string name)
    {
        return item.GetType().GetField(name, _flags).GetValue(item);
    }

    private static void set(object item, string name, object value)
    {
        item.GetType().GetField(name, _flags).SetValue(item, value);
    }

    private static object call(object item, string name, params object[] args)
    {
        return item.GetType().GetMethod(name, _flags).Invoke(item, args);
    }

    private static object create(string name, params object[] args)
    {
        return Activator.CreateInstance(_manager.GetNestedType(name, _flags), _flags, null, args, null);
    }

    private static Radio consoleStub()
    {
        Radio radio = (Radio)FormatterServices.GetUninitializedObject(typeof(Radio));
        GC.SuppressFinalize(radio);
        foreach (FieldInfo field in typeof(Radio).GetFields(_flags))
        {
            if ((field.FieldType == typeof(Bar) && field.Name.StartsWith("ptb")) || field.Name == "udFilterHigh" || field.Name == "udFilterLow" ||
                typeof(CheckBox).IsAssignableFrom(field.FieldType) || typeof(RadioButton).IsAssignableFrom(field.FieldType) ||
                typeof(Button).IsAssignableFrom(field.FieldType) || typeof(Label).IsAssignableFrom(field.FieldType))
                field.SetValue(radio, Activator.CreateInstance(field.FieldType));
        }
        ((CheckBox)get(radio, "chkSquelch")).ThreeState = true;
        ((CheckBox)get(radio, "chkRX2Squelch")).ThreeState = true;
        ((Button)get(radio, "btnAPF_type")).Text = "BI";
        set(radio, "rx2_enabled", true);
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        _manager.GetField("_console", _flags).SetValue(null, radio);
        return radio;
    }

    private static void selectMeter(Thetis.Setup setup, object meter)
    {
        IDictionary meters = (IDictionary)_manager.GetField("_meters", _flags).GetValue(null);
        meters.Add("test", meter);
        object choice = Activator.CreateInstance(typeof(Thetis.Setup).GetNestedType("clsContainerComboboxItem", _flags));
        choice.GetType().GetProperty("ID").SetValue(choice, "test", null);
        set(setup, "initializing", true);
        ComboBox containers = (ComboBox)get(setup, "comboContainerSelect");
        containers.SelectedIndex = containers.Items.Add(choice);
        call(setup, "setupMMSettingsGroupBoxes", Thetis.MeterType.SLIDER, false);
        call(setup, "updateMeterLists");
        set(setup, "initializing", false);
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        check(list.Items.Count == 2, "Multiple slider instances");
        // MW0LGE(ai) The palette follows its colour bands, the layout retains the user's order.
        ListBox palette = (ListBox)get(setup, "lstMetersAvailable");
        int last_group = -1;
        string last_name = "";
        bool[] found = new bool[(int)Thetis.MeterType.LAST];
        foreach (object entry in palette.Items)
        {
            Thetis.MeterType type = (Thetis.MeterType)call(entry, "get_MeterType");
            int band = (int)_manager.GetMethod("GetMeterTXRXType", _flags).Invoke(null, new object[] { type });
            check(!found[(int)type] && (band == last_group + 1 || (band == last_group &&
                StringComparer.CurrentCultureIgnoreCase.Compare(last_name, entry.ToString()) <= 0)), "Catalogue order " + entry);
            last_group = band;
            last_name = entry.ToString();
            found[(int)type] = true;
        }
        check(last_group == 2 && palette.Items.Count == found.Length - 1, "Incomplete catalogue");
        list.SelectedIndex = 0;
        Control group = (Control)get(setup, "grpMeterItemSlider");
        check(group.Parent == (Control)get(setup, "grpMultiMeterHolder"), "Slider settings panel");
        group.PerformLayout();
        foreach (Control control in group.Controls)
            check(group.ClientRectangle.Contains(control.Bounds), "Clipped control " + control.Name + " " + control.Bounds);
    }

    private static void settings(Thetis.Setup setup, Radio radio, object meter, object slider)
    {
        ComboBox functions = (ComboBox)get(setup, "comboSliderFunction");
        ComboBox receiver = (ComboBox)get(setup, "comboSliderReceiver");
        check(functions.Items.Count == _targets.Length && receiver.Items.Count == 3, "Source choices");
        int count = 0;
        for (int i = 0; i < _targets.Length; i++)
        {
            functions.SelectedIndex = i;
            string[] pair = _targets[i].Split('/');
            check(receiver.Enabled == (pair.Length == 2), "Receiver selection " + i);
            for (int j = 0; j < pair.Length; j++)
            {
                receiver.SelectedIndex = j + 1;
                object source = call(slider, "Source", meter);
                Bar bar = (Bar)get(radio, "ptb" + pair[j]);
                check(get(source, "Bar") == bar, "Wrong slider " + pair[j]);
                bar.Value = 23;
                check((int)get(get(source, "State"), "Value") == 23, "Silent update " + pair[j]);
                count++;
            }
        }
        check(count == 30, "Coverage");
        functions.SelectedIndex = 6;
        receiver.SelectedIndex = 0;
        meter.GetType().GetProperty("RX").SetValue(meter, 2, null);
        check(get(call(slider, "Source", meter), "Bar") == get(radio, "ptbRX2RF"), "Follow container");
        receiver.SelectedIndex = 1;
        check(get(call(slider, "Source", meter), "Bar") == get(radio, "ptbRF"), "Fixed RX1");
        receiver.SelectedIndex = 2;
        set(radio, "rx2_enabled", false);
        check(!(bool)call(slider, "Available", meter, call(slider, "Source", meter)), "Disabled RX2");
        set(radio, "rx2_enabled", true);
        functions.SelectedIndex = 8;
        ((TextBox)get(setup, "txtSliderLabel")).Text = "PA / drive";
        ((NumericUpDown)get(setup, "nudSliderHeight")).Value = 110;
        object saved = call(meter, "GetSettingsForMeterGroup", Thetis.MeterType.SLIDER, 0);
        object loaded = create("clsIGSettings");
        check((bool)call(loaded, "TryParse2", call(saved, "ToString2")), "Serialised settings");
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        list.SelectedIndex = 1;
        check(functions.SelectedIndex == -1, "Missing restored function must remain unassigned");
        Bar drive = (Bar)get(radio, "ptbPWR");
        drive.Value = 50;
        call(meter, "ApplySettingsForMeterGroup", Thetis.MeterType.SLIDER, loaded, null, 1, false, false);
        list.SelectedIndex = 0;
        list.SelectedIndex = 1;
        check(functions.SelectedIndex == 8 && ((TextBox)get(setup, "txtSliderLabel")).Text == "PA / drive" &&
            ((NumericUpDown)get(setup, "nudSliderHeight")).Value == 110 && drive.Value == 50, "Restored appearance or overwritten level");
        Console.WriteLine("Slider settings, 30 assignments, follow/fixed RX, duplicate controls and restore passed");
    }

    private static MouseEventArgs mouse(int x, MouseButtons button = MouseButtons.Left, int delta = 0)
    {
        return new MouseEventArgs(button, 1, x, 24, delta);
    }

    private static void input(Radio radio, object renderer, object meter, object slider)
    {
        Bar bar = (Bar)get(radio, "ptbPWR");
        bar.LimitEnabled = true;
        bar.LimitValue = 73;
        bar.LargeChange = 1;
        int scrolls = 0, limits = 0, ups = 0;
        bar.Scroll += delegate(object sender, EventArgs e)
        {
            check(sender != bar, "Container stole focus");
            if (e is Bar.LimitConstraint) limits++;
            else scrolls++;
        };
        bar.MouseUp += delegate { ups++; };
        call(renderer, "sliderDown", mouse(265));
        call(renderer, "sliderUp", mouse(265));
        check(bar.Value == 51 && scrolls == 1, "Power track click should step");
        bar.Value = 50;
        scrolls = ups = 0;
        call(renderer, "sliderDown", mouse(204));
        call(renderer, "sliderMove", mouse(501));
        call(renderer, "sliderUp", mouse(501));
        check(bar.Value == 100 && bar.ConstrainedValue == 73 && scrolls == 1 && ups == 1, "Drag, clamp and release");
        call(renderer, "sliderDown", mouse(214, MouseButtons.Right));
        call(renderer, "sliderMove", mouse(-10, MouseButtons.Right));
        call(renderer, "sliderUp", mouse(-10, MouseButtons.Right));
        check(bar.Value == 100 && bar.LimitValue == 0 && limits == 2, "Separate limit drag");
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, -120));
        check(bar.Value == 99 && scrolls == 2, "Wheel");
        bar.Enabled = false;
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, -120));
        check(bar.Value == 99 && scrolls == 2, "Disabled control");
        bar.Enabled = true;
        bar.Value = 50;
        call(renderer, "sliderDown", mouse(204));
        call(renderer, "sliderUp", new object[] { null });
        call(renderer, "sliderMove", mouse(80));
        check(bar.Value == 50 && ups == 3, "Capture loss");
        object source = call(slider, "Source", meter);
        bar.Value = 40;
        check((int)get(get(source, "State"), "Value") == 40, "External change");
        // MW0LGE(ai) Use the same contact filter as WM_TOUCH before dispatching a drag.
        Type touch = typeof(Radio).Assembly.GetType("Thetis.TouchHandler").GetNestedType("ControlTouchInfo", _flags);
        object contact = Activator.CreateInstance(touch, true);
        IntPtr device = new IntPtr(1);
        bar.Value = 50;
        check((bool)call(contact, "AcceptContact", device, 0, 2), "Contact zero down");
        call(renderer, "HandleTouchDown", 204, 24);
        check(!(bool)call(contact, "AcceptContact", device, 7, 2) &&
            !(bool)call(contact, "AcceptContact", device, 7, 1) &&
            !(bool)call(contact, "AcceptContact", new IntPtr(2), 0, 1) &&
            !(bool)call(contact, "AcceptContact", device, 7, 4), "Second touch took ownership");
        check((bool)call(contact, "AcceptContact", device, 0, 1), "Original move");
        call(renderer, "HandleTouchMove", 176, 24);
        check(bar.Value < 50 && (bool)call(contact, "AcceptContact", device, 0, 4), "Original up");
        call(renderer, "HandleTouchUp", 176, 24);
        check(!(bool)call(contact, "AcceptContact", device, 7, 1) &&
            (bool)call(contact, "AcceptContact", device, 7, 2), "Contact reuse after release");

        bar.Value = 50;
        call(renderer, "sliderDown", mouse(204));
        call(renderer, "target_Resize", null, EventArgs.Empty);
        call(renderer, "sliderMove", mouse(300));
        check(bar.Value == 50 && get(renderer, "_drag_slider") == null, "Resized drive");
        call(renderer, "sliderDown", mouse(204, MouseButtons.Right));
        int limit = bar.LimitValue;
        set(renderer, "_targetWidth", 250);
        call(renderer, "sliderMove", mouse(205, MouseButtons.Right));
        check(bar.LimitValue == limit && get(renderer, "_drag_slider") == null &&
            !(bool)call(bar, "get_AdjustingLimit"), "Resized limit drag");
        set(renderer, "_targetWidth", 400);
        bar.Value = 40;
        Console.WriteLine("Slider drag, wheel, power limits, capture, touch ownership and resize passed");
    }

    // MW0LGE(ai) Track the actual list invalidations and resolve live help through the panel hit test.
    private static void appearance(Thetis.Setup setup, Radio radio, object renderer, object meter, Panel panel)
    {
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        list.SelectedIndex = 0;
        ComboBox functions = (ComboBox)get(setup, "comboSliderFunction");
        TextBox label = (TextBox)get(setup, "txtSliderLabel");
        label.Text = "";
        functions.SelectedIndex = 13;
        ((CheckBox)get(setup, "chkSliderButton")).Checked = true;
        check(((Button)get(setup, "btnSliderButtonStyle")).Enabled, "Slider button style disabled");
        call(setup, "btnControlButtonStyle_Click", get(setup, "btnSliderButtonStyle"), EventArgs.Empty);
        check(localVisible(setup, "btnControlButtonsBack") && !localVisible(setup, "nudBandButtons_columns"),
            "Slider did not use the shared Button Box editor");
        ((NumericUpDown)get(setup, "nudBandButtons_radius")).Value = 0.15m;
        ((NumericUpDown)get(setup, "nudBandButtons_margin")).Value = 0.03m;
        ((NumericUpDown)get(setup, "nudBandButtons_border")).Value = 0.04m;
        ((CheckBox)get(setup, "chkBandButtons_use_indicator")).Checked = true;
        ((NumericUpDown)get(setup, "nudBandButtons_indicator_style")).Value = 3;
        call(setup, "btnControlButtonsBack_Click", null, EventArgs.Empty);
        check(localVisible(setup, "grpMeterItemSlider") && !localVisible(setup, "btnControlButtonsBack") &&
            localVisible(setup, "nudBandButtons_columns"), "Button editor did not restore normal controls");
        object stored = call(meter, "GetSettingsForMeterGroup", Thetis.MeterType.SLIDER, 0);
        object loaded = create("clsIGSettings");
        check((bool)call(loaded, "TryParse2", call(stored, "ToString2")), "Slider button settings");
        object buttons_saved = get(create("SliderSettings", loaded), "Buttons");
        check((float)get(buttons_saved, "Margin") == 0.03f && (float)get(buttons_saved, "Radius") == 0.15f &&
            (float)get(buttons_saved, "Border") == 0.04f && (bool)get(buttons_saved, "UseIndicator") &&
            get(buttons_saved, "IndicatorType").ToString() == "BAR_BOTTOM", "Slider button style round trip");
        list.SelectedIndex = 1;
        check((float)get(get(create("SliderSettings", call(meter, "GetSettingsForMeterGroup", Thetis.MeterType.SLIDER, 1)),
            "Buttons"), "Margin") == 0, "Button style leaked into a different slider");
        list.SelectedIndex = 0;
        check(list.Handle != IntPtr.Zero, "List handle");
        int changes = 0;
        Rectangle invalid = Rectangle.Empty;
        InvalidateEventHandler changed = delegate(object sender, InvalidateEventArgs args)
        {
            changes++;
            invalid = args.InvalidRect;
        };
        list.Invalidated += changed;
        ((NumericUpDown)get(setup, "nudSliderThickness")).Value = 24;
        ((NumericUpDown)get(setup, "nudSliderHeight")).Value = 95;
        ((CheckBox)get(setup, "chkSliderTip")).Checked = false;
        check(changes == 0, "Appearance repainted the item list " + changes);
        functions.SelectedIndex = 14;
        check(changes == 1 && invalid == list.GetItemRectangle(0) && list.SelectedItem.ToString().Contains("DEXP"),
            "Assignment did not update exactly one row " + changes + " " + invalid);
        label.Text = "Gate";
        check(changes == 2 && list.SelectedItem.ToString().Contains("Gate"), "Custom label repaint");
        functions.SelectedIndex = 13;
        check(changes == 2, "Hidden function name triggered a repaint");
        list.Invalidated -= changed;
        using (ToolTip tips = new ToolTip())
        {
            set(radio, "toolTip1", tips);
            string[] buttons = { "chkVOX", "chkNoiseGate", "btnDisplayZTB", "radDisplayZoom05", "radDisplayZoom1x",
                "radDisplayZoom2x", "radDisplayZoom4x", "chkSquelch", "chkRX2Squelch" };
            foreach (string name in buttons) tips.SetToolTip((Control)get(radio, name), "Main " + name);
            for (int i = 0; i < buttons.Length; i++)
            {
                functions.SelectedIndex = i < 2 ? 13 + i : i < 7 ? 19 : 7;
                if (i >= 7) ((ComboBox)get(setup, "comboSliderReceiver")).SelectedIndex = i - 6;
                int x = i < 2 || i > 6 ? 25 : 20 + 29 * (i - 2);
                call(renderer, "OnMouseMove", panel, mouse(x, MouseButtons.None));
                check((string)call(renderer, "buttonTipText") == "Main " + buttons[i], "Wrong tooltip " + buttons[i]);
            }
            tips.SetToolTip((Control)get(radio, "chkRX2Squelch"), "New tip");
            check((string)call(renderer, "buttonTipText") == "New tip", "Stale tooltip");
            radio.DisableToolTips = true;
            check(call(renderer, "buttonTipText") == null, "Disabled help");
            radio.DisableToolTips = false;
            call(renderer, "OnMouseMove", panel, mouse(180, MouseButtons.None));
            check(call(renderer, "buttonTipText") == null, "Tooltip over track");
            call(renderer, "OnMouseMove", panel, mouse(25, MouseButtons.None));
            call(renderer, "OnMouseLeave", panel, EventArgs.Empty);
            check(call(renderer, "buttonTipText") == null, "Tooltip after leave");
            // MW0LGE(ai) The visible slot may have moved. Check the mapped action and the Setup fallback.
            object box = stub(_manager.GetNestedType("clsOtherButtons", _flags));
            call(box, "set_Buttons", 384);
            set(box, "_map_lock", new object());
            short[] map = { 4 * 32 + 7, 3 * 32 + 24, 1 * 32 + 3 };
            set(box, "_map", map);
            check((string)call(radio, "ContainerButtonTip", box, 0, 2) == "New tip" &&
                (string)call(radio, "ContainerButtonTip", box, 1, 1) == "Main radDisplayZoom1x" &&
                (string)call(radio, "ContainerButtonTip", box, 2, 1) == Thetis.OtherButtonIdHelpers.OtherButtonIDToTooltip(Thetis.OtherButtonId.NR3),
                "Mapped Other Buttons tooltips");
            object modes = stub(_manager.GetNestedType("clsModeButtonBox", _flags));
            call(modes, "set_Buttons", 12);
            FieldInfo field = typeof(Radio).GetField("panelRX2Mode", _flags);
            using (Control mode_panel = (Control)Activator.CreateInstance(field.FieldType))
            {
                field.SetValue(radio, mode_panel);
                Control fm = (Control)get(radio, "radRX2ModeFMN");
                fm.Name = "radRX2ModeFMN";
                mode_panel.Controls.Add(fm);
                tips.SetToolTip(fm, "RX2 FM");
                check((string)call(radio, "ContainerButtonTip", modes, (int)Thetis.DSPMode.FM, 2) == "RX2 FM", "Mode button tooltip");
                // MW0LGE(ai) The real FM and WFM tooltip must follow each receiver independently.
                FieldInfo first = typeof(Radio).GetField("panelMode", _flags);
                using (Control primary = (Control)Activator.CreateInstance(first.FieldType))
                {
                    first.SetValue(radio, primary);
                    Control fm1 = (Control)get(radio, "radModeFMN");
                    fm1.Name = "radModeFMN";
                    primary.Controls.Add(fm1);
                    foreach (int rx in new int[] { 1, 2, 0 })
                    {
                        set(radio, "broadcast1", rx == 1 ? 1 : 0);
                        set(radio, "broadcast2", rx == 2 ? 1 : 0);
                        call(radio, "updateFMButtons");
                        for (int i = 1; i <= 2; i++)
                        {
                            Control button = i == 1 ? fm1 : fm;
                            string tip = (string)call(radio, "ContainerButtonTip", modes, (int)Thetis.DSPMode.FM, i);
                            check(button.Text == (rx == i ? "WFM" : "FM") && tip == tips.GetToolTip(button) &&
                                tip.Contains(rx == i ? "Wideband" : "Narrow"), "FM tooltip RX" + i);
                        }
                    }
                    primary.Controls.Remove(fm1);
                    first.SetValue(radio, null);
                }
                mode_panel.Controls.Remove(fm);
                field.SetValue(radio, null);
            }
            call(renderer, "disposeSliderTip");
            set(radio, "toolTip1", null);
        }
        ((CheckBox)get(setup, "chkSliderTip")).Checked = true;
        ((NumericUpDown)get(setup, "nudSliderHeight")).Value = 110;
        Console.WriteLine("Single-row invalidation, live companion tips, receiver, preset and disable checks passed");
    }

    private static void gestures(Thetis.Setup setup, Radio radio, object renderer, object meter, object slider, Panel panel)
    {
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        list.SelectedIndex = 0;
        ComboBox functions = (ComboBox)get(setup, "comboSliderFunction");
        ComboBox receiver = (ComboBox)get(setup, "comboSliderReceiver");
        ((TextBox)get(setup, "txtSliderLabel")).Text = "";
        functions.SelectedIndex = 6;
        receiver.SelectedIndex = 0;
        check(list.SelectedItem.ToString().Contains("AGC"), "Slider list label");
        Bar agc = (Bar)get(radio, "ptbRX2RF");
        agc.Click += (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), radio, "ptbRX2RF_Click");
        agc.MouseDown += (MouseEventHandler)Delegate.CreateDelegate(typeof(MouseEventHandler), radio, "ptbRX2RF_MouseDown");
        agc.Value = 50;
        call(renderer, "OnMouseDown", panel, mouse(204, MouseButtons.Right));
        call(renderer, "OnMouseUp", panel, mouse(204, MouseButtons.Right));
        check(radio.AutoAGCRX2 && agc.GreenThumb, "Right-click auto AGC");
        call(renderer, "OnMouseDown", panel, mouse(30));
        call(renderer, "OnMouseUp", panel, mouse(30));
        call(renderer, "OnMouseWheel", panel, mouse(370, MouseButtons.None, 120));
        check(radio.AutoAGCRX2 && agc.Value == 50, "AGC caption changed the setting");
        call(renderer, "OnMouseDown", panel, mouse(204));
        check(!radio.AutoAGCRX2 && !agc.GreenThumb, "Manual AGC");
        meter.GetType().GetProperty("RX").SetValue(meter, 1, null);
        call(renderer, "OnMouseMove", panel, mouse(280));
        check(agc.Value == 50 && ((Bar)get(radio, "ptbRF")).Value == 23, "Changed receiver mid-drag");

        functions.SelectedIndex = 4;
        ((CheckBox)get(setup, "chkSliderButton")).Checked = false;
        Bar pan = (Bar)get(radio, "ptbPanMainRX");
        // MW0LGE(ai) The main handler leaves keyboard focus on the floating container.
        pan.DoubleClick += delegate
        {
            check((bool)call(pan, "get_ContainerDoubleClick"), "Pan requested console focus");
            pan.Value = 50;
        };
        call(renderer, "OnMouseDown", panel, new MouseEventArgs(MouseButtons.Left, 2, 150, 24, 0));
        call(renderer, "OnMouseUp", panel, mouse(150));
        check(pan.Value == 50 && !(bool)call(pan, "get_ContainerDoubleClick"), "Double-click reset");
        ((CheckBox)get(setup, "chkSliderFadeRX")).Checked = true;
        call(renderer, "OnMouseWheel", panel, mouse(200, MouseButtons.None, 120));
        check(pan.Value == 50, "Faded control changed");
        ((CheckBox)get(setup, "chkSliderFadeRX")).Checked = false;
        functions.SelectedIndex = 17;
        Bar width = (Bar)get(radio, "ptbFilterWidth");
        width.LargeChange = 1;
        int delta = 0;
        width.Scroll += delegate(object sender, EventArgs e) { delta = ((MouseEventArgs)e).Delta; };
        call(renderer, "OnMouseWheel", panel, mouse(200, MouseButtons.None, -120));
        check(delta == -120 && width.Value == 22, "Filter wheel direction");
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.FM);
        call(renderer, "OnMouseWheel", panel, mouse(200, MouseButtons.None, 120));
        check(width.Value == 22, "FM filter lock");
        functions.SelectedIndex = 8;
        Bar drive = (Bar)get(radio, "ptbPWR");
        drive.Value = 50;
        call(renderer, "sliderDown", mouse(204));
        call(meter, "RemoveMeterType", Thetis.MeterType.SLIDER, 0, true);
        call(renderer, "sliderMove", mouse(310));
        check(drive.Value == 50, "Removed slider still active");
        Console.WriteLine("AGC, RX change mid-drag, reset, fade, filter wheel, mode and removal passed");
    }

    // MW0LGE(ai) Read back the real Direct2D output, including the centre of the rail.
    private static int pixel(D3D.Device device, D3D.Texture2D target, int x, int y)
    {
        D3D.Texture2DDescription desc = target.Description;
        desc.Usage = D3D.ResourceUsage.Staging;
        desc.BindFlags = D3D.BindFlags.None;
        desc.CpuAccessFlags = D3D.CpuAccessFlags.Read;
        using (D3D.Texture2D read = new D3D.Texture2D(device, desc))
        {
            D3D.DeviceContext context = device.ImmediateContext;
            context.CopyResource(target, read);
            SharpDX.DataBox map = context.MapSubresource(read, 0, D3D.MapMode.Read, D3D.MapFlags.None);
            int value = System.Runtime.InteropServices.Marshal.ReadInt32(map.DataPointer, y * map.RowPitch + x * 4);
            context.UnmapSubresource(read, 0);
            return value & 0xffffff;
        }
    }

    private static void pixels(D3D.Device device, D3D.Texture2D target, D2D.RenderTarget rt, object renderer, object meter, object slider)
    {
        object source = call(slider, "Source", meter);
        Bar bar = (Bar)get(source, "Bar");
        object layout = create("SliderLayout", slider, 399f, source);
        int y = (int)((float)get(layout, "Y") + (float)get(layout, "Height") / 2);
        float left = (float)get(layout, "Left");
        float width = (float)get(layout, "Right") - left;
        object style = get(slider, "Settings");
        if (bar.LimitEnabled)
        {
            int old = bar.Value, old_limit = bar.LimitValue;
            bar.LimitValue = 55;
            bar.LimitBarColor = Color.Red;
            for (int i = 0; i < 3; i++)
            {
                bar.Value = i == 0 ? 30 : 70;
                if (i == 2) call(renderer, "sliderDown", mouse(180, MouseButtons.Right));
                rt.BeginDraw();
                call(renderer, "renderSlider", slider, meter);
                rt.EndDraw();
                int actual = pixel(device, target, (int)(left + width * 0.9f), y);
                int expected = new int[] { 110, 170, 255 }[i] << 16;
                check(actual == expected, "Drive limit pixel " + i + " " + actual.ToString("X6"));
                if (i == 2) call(renderer, "sliderUp", mouse(180, MouseButtons.Right));
            }
            bar.LimitValue = old_limit;
            bar.Value = old;
        }
        else
        {
            call(source, "sample");
            rt.BeginDraw();
            call(renderer, "renderSlider", slider, meter);
            rt.EndDraw();
            float threshold = (bar.Value - bar.Minimum) / (float)(bar.Maximum - bar.Minimum);
            int below = pixel(device, target, (int)(left + width * 0.2f), y);
            int above = pixel(device, target, (int)(left + width * (threshold + 0.075f)), y);
            check(below == 0x32cd32 && above == 0xff0000, "Threshold feedback " + below.ToString("X6") + " " + above.ToString("X6"));
        }
        for (int i = 0; i < 4; i++)
        {
            set(style, "Handle", i);
            foreach (int size in new int[] { 50, 150 })
            {
                set(style, "HandleSize", size);
                rt.BeginDraw();
                call(renderer, "renderSlider", slider, meter);
                rt.EndDraw();
            }
        }
        set(style, "Handle", 0);
        set(style, "HandleSize", 100);
    }

    // MW0LGE(ai) Exercise all indicator positions and the actual Direct2D button colours.
    private static void buttonPixels(D3D.Device device, D3D.Texture2D target, D2D.RenderTarget rt, object renderer)
    {
        object settings = create("clsIGSettings");
        IDictionary options = (IDictionary)get(settings, "_settings");
        options["buttonbox_border"] = 0.1f;
        options["buttonbox_radius"] = 0.25f;
        options["buttonbox_fill_colour"] = Color.Black;
        options["buttonbox_on_colour"] = Color.Lime;
        options["buttonbox_off_colour"] = Color.Blue;
        options["buttonbox_hover_colour"] = Color.Red;
        options["buttonbox_click_colour"] = Color.Yellow;
        options["buttonbox_use_off_colour"] = true;
        options["buttonbox_indicator_border"] = 0.1f;
        SharpDX.RectangleF box = new SharpDX.RectangleF(10, 10, 180, 40);
        Type indicator = _manager.GetNestedType("clsButtonBox", _flags).GetNestedType("IndicatorType", _flags);
        for (int i = -4; i <= 13; i++)
        {
            options["buttonbox_use_indicator"] = i >= 0;
            options["buttonbox_indicator_type"] = Enum.ToObject(indicator, Math.Max(i, 0));
            object style = create("SliderSettings", settings);
            rt.BeginDraw();
            call(renderer, "drawControlButton", style, box, 400f, "Test", 255, i >= -1, i == -3, i == -2, false, false);
            rt.EndDraw();
            int fill = pixel(device, target, 45, 30);
            int expected = i == -4 ? 0x0000ff : i == -3 ? 0xc0003f : i == -2 ? 0xc0c03f : i == -1 ? 0x00ff00 : 0;
            check(fill == expected && pixel(device, target, 45, 11) == 0xffffff,
                "Button state " + i + " " + fill.ToString("X6"));
            if (i == 3) check(pixel(device, target, 45, 41) == 0x00ff00, "Bottom indicator");
        }
    }

    private static void draw(object meter, object slider)
    {
        Radio radio = (Radio)_manager.GetField("_console", _flags).GetValue(null);
        using (Panel surface_panel = new Panel { Size = new Size(400, 128) })
        {
            object renderer = create("DXRenderer", "pixels", 1, surface_panel, radio, meter, null);
            D3D.Texture2DDescription desc = new D3D.Texture2DDescription {
                Width = 400, Height = 128, ArraySize = 1, MipLevels = 1, Format = DX.Format.B8G8R8A8_UNorm,
                SampleDescription = new DX.SampleDescription(1, 0), BindFlags = D3D.BindFlags.RenderTarget
            };
            using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport))
            using (D2D.Factory factory = new D2D.Factory())
            using (D3D.Texture2D target = new D3D.Texture2D(device, desc))
            using (DX.Surface surface = target.QueryInterface<DX.Surface>())
            using (D2D.RenderTarget rt = new D2D.RenderTarget(factory, surface,
                new D2D.RenderTargetProperties(new D2D.PixelFormat(desc.Format, D2D.AlphaMode.Premultiplied))))
            {
                set(renderer, "_renderTarget", rt);
                set(renderer, "_bDXSetup", true);
                set(renderer, "_pixels_per_point_width", 96f / 72f);
                set(renderer, "_pixels_per_point_height", 96f / 72f);
                call(renderer, "buildDXFonts");
                rt.BeginDraw();
                if (slider.GetType().Name == "clsConsoleGroupItem") // MW0LGE(ai)
                {
                    call(renderer, "renderConsoleGroup", slider);
                    rt.EndDraw();
                    check(((IDictionary)get(renderer, "_textFormats")).Count > 0, "Group drawing");
                    if ((Thetis.MeterType)get(get(slider, "Source"), "Type") == Thetis.MeterType.RIT_XIT)
                        buttonPixels(device, target, rt, renderer); // MW0LGE(ai)
                }
                else if (slider.GetType().Name == "clsTXProfileItem") // MW0LGE(ai)
                {
                    call(renderer, "renderTXProfile", slider, meter);
                    rt.EndDraw();
                    check(pixel(device, target, 25, 18) != pixel(device, target, 118, 18) &&
                        ((IDictionary)get(renderer, "_textFormats")).Count > 0, "Profile selector field and text");
                }
                else
                {
                    call(renderer, "renderSlider", slider, meter);
                    rt.EndDraw();
                    check(((IDictionary)get(renderer, "_DXBrushes")).Count >= 5 &&
                        ((IDictionary)get(renderer, "_textFormats")).Count > 0, "Slider drawing");
                    pixels(device, target, rt, renderer, meter, slider);
                }
                call(renderer, "releaseDXFonts");
                call(renderer, "releaseDXResources");
                set(renderer, "_bDXSetup", false);
            }
        }
        Console.WriteLine("Off-screen pixels and drawing passed for " + slider.GetType().Name);
    }

    // MW0LGE(ai) Exercise real command and Setup handlers. Keep native audio and RF writes off.
    private static object stub(Type type)
    {
        object instance = FormatterServices.GetUninitializedObject(type);
        GC.SuppressFinalize(instance);
        return instance;
    }

    private static object state(object slider, object meter)
    {
        return get(call(slider, "Source", meter), "State");
    }

    private static void choose(Thetis.Setup setup, int function)
    {
        set(setup, "initializing", false);
        ((ComboBox)get(setup, "comboSliderFunction")).SelectedIndex = function;
        // Setup's native device setters are suppressed for these off-radio checks.
        set(setup, "initializing", true);
    }

    private static void extended(Thetis.Setup setup, Radio radio, object renderer, object meter, object slider)
    {
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        list.SelectedIndex = 0;
        ((TextBox)get(setup, "txtSliderLabel")).Text = "";
        ((ComboBox)get(setup, "comboSliderReceiver")).SelectedIndex = 1;
        set(radio, "m_objSetupFormLocker", new object());
        set(radio, "m_frmSetupForm", setup);
        set(radio, "tx_xvtr_index", -1);
        set(radio, "_tx_band", Thetis.Band.B20M);
        set(radio, "power_by_band", new int[(int)Thetis.Band.LAST]);
        Thetis.CATParser parser = (Thetis.CATParser)stub(typeof(Thetis.CATParser));
        Thetis.CATCommands commands = new Thetis.CATCommands();
        set(commands, "parser", parser);
        set(commands, "console", radio);
        object midi = stub(typeof(Thetis.Midi2CatCommands));
        set(midi, "parser", parser);
        set(midi, "commands", commands);
        set(midi, "console", radio);

        choose(setup, 8);
        Thetis.Setup.PAProfile profile = new Thetis.Setup.PAProfile("check", Thetis.HPSDRModel.FIRST, false);
        profile.SetMaxPower(Thetis.Band.B20M, 200);
        profile.SetMaxPowerUse(Thetis.Band.B20M, true);
        ComboBox profiles = (ComboBox)get(setup, "comboPAProfile");
        profiles.SelectedIndex = profiles.Items.Add("check");
        set(setup, "_PAProfiles", new System.Collections.Generic.Dictionary<string, Thetis.Setup.PAProfile> { { "check", profile } });
        Bar drive = (Bar)get(radio, "ptbPWR");
        drive.LimitValue = 60;
        drive.Value = 75;
        radio.UpdateDriveLabel(false, EventArgs.Empty);
        check((string)get(state(slider, meter), "WithUnits") == "(120 W)", "Calibrated PA cap");
        check((string)get(state(slider, meter), "DragText") == "150 W (limit 120 W)", "Capped drag tooltip");
        radio.UpdateDriveLabel(true, new Bar.LimitConstraint { LimitValue = 60 });
        check((bool)get(state(slider, meter), "ShowLimit") &&
            (string)get(state(slider, meter), "LimitUnits") == "120 W", "Shared limit readout");
        radio.UpdateDriveLabel(false, EventArgs.Empty);
        check(!(bool)get(state(slider, meter), "ShowLimit"), "Limit cleared");
        drive.LimitBarColor = Color.Aqua;
        check((Color)get(state(slider, meter), "LimitColor") == Color.Aqua, "Limit colour update");
        drive.LimitBarColor = Color.Red;
        call(renderer, "sliderDown", mouse(200, MouseButtons.Right));
        int before = drive.LimitValue;
        set(radio, "_tx_band", Thetis.Band.B40M);
        call(renderer, "sliderMove", mouse(290, MouseButtons.Right));
        check(drive.LimitValue == before && get(renderer, "_drag_slider") == null, "Band changed under limit drag");
        drive.Value = 50;
        call(renderer, "sliderDown", mouse(204));
        set(radio, "_tx_profile", "other");
        call(renderer, "sliderMove", mouse(290));
        check(drive.Value == 50, "TX profile changed under drag");

        // The same power calculation as the live console with bSetPower=false.
        Thetis.XVTRForm xvtr = (Thetis.XVTRForm)stub(typeof(Thetis.XVTRForm));
        CheckBoxTS[] enabled = new CheckBoxTS[16];
        for (int i = 0; i < enabled.Length; i++) enabled[i] = new CheckBoxTS();
        NumericUpDownTS output = new NumericUpDownTS();
        set(xvtr, "power", new NumericUpDownTS[] { output });
        set(xvtr, "enabled", enabled);
        set(radio, "XVTRForm", xvtr);
        set(radio, "tx_xvtr_index", 0);
        Bar.ScrollHandler compute = delegate {
            bool constrain;
            double dbm;
            int watts = radio.SetPowerUsingTargetDBM(out constrain, out dbm, false, false, false);
            check(constrain && watts == drive.ConstrainedValue, "Transverter cap");
        };
        drive.Scroll += compute;
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(output.Value == drive.Value && output.Value == 51 && get(radio, "_container_power_input") == null, "Transverter update");
        drive.Scroll -= compute;
        set(radio, "tx_xvtr_index", -1);
        set(radio, "XVTRForm", null);
        foreach (CheckBoxTS box in enabled) box.Dispose();
        output.Dispose();

        choose(setup, 9);
        object tune = call(slider, "Source", meter);
        check(!(bool)call(slider, "Available", meter, tune), "Unused Tune");
        Type origin = typeof(Radio).GetField("_2ToneDrivePowerSource", _flags).FieldType;
        set(radio, "_2ToneDrivePowerSource", Enum.Parse(origin, "TUNE_SLIDER"));
        radio.UpdateTuneLabel(false, EventArgs.Empty);
        check((bool)call(slider, "Available", meter, tune) && (string)get(state(slider, meter), "Caption") == "2Tone", "Two-tone assignment");
        Console.WriteLine("Band, profile, calibrated Drive, limit, transverter and Tune source checks passed");

        choose(setup, 16);
        Bar vac = (Bar)get(radio, "ptbVACTXGain");
        vac.Minimum = -40;
        vac.Maximum = 40;
        vac.Value = 0;
        vac.LargeChange = 1;
        vac.Scroll += (Bar.ScrollHandler)Delegate.CreateDelegate(typeof(Bar.ScrollHandler), radio, "ptbVACTXGain_Scroll");
        CheckBox rx2 = (CheckBox)get(radio, "chkRX2");
        CheckBox vfo_b = (CheckBox)get(radio, "chkVFOBTX");
        CheckBox vac2 = (CheckBox)get(radio, "chkVAC2");
        rx2.Checked = vac2.Checked = true;
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(vac.Value == 0, "USB must reject VAC TX before moving the thumb");
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.DIGU);
        parser.nSet = 3;
        parser.nGet = 0;
        commands.ZZVC("+04");
        check(vac.Value == 4 && setup.VACTXGain == 4 && radio.VACTXGain == 4, "CAT VAC1 with VAC2 enabled");
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(vac.Value == 5 && setup.VACTXGain == 5, "VAC1 wheel through original handler");
        call(renderer, "sliderDown", mouse(214));
        vfo_b.Checked = true;
        call(renderer, "sliderMove", mouse(260));
        check(vac.Value == 5 && get(renderer, "_drag_slider") == null, "VAC changed under drag");
        // MW0LGE(ai) VFO B is transmitting but VAC2 on Split is off. RX and TX can differ.
        Type router = typeof(Radio).Assembly.GetType("Thetis.VacRouter");
        FieldInfo legacy = router.GetField("_legacy_tx", _flags);
        object layout = router.GetProperty("Layout", _flags).GetValue(null, null);
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        set(radio, "_rx2_dsp_mode", Thetis.DSPMode.DIGU);
        call(radio, "refreshVacTXGain");
        check((string)get(state(slider, meter), "Caption") == "VAC1 TX", "VFO B using VAC1");
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(vac.Value == 6 && setup.VACTXGain == 6, "USB RX1 blocked digital RX2");
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.DIGU);
        set(radio, "_rx2_dsp_mode", Thetis.DSPMode.USB);
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(vac.Value == 6 && setup.VACTXGain == 6, "Digital RX1 enabled USB RX2");
        set(radio, "_rx2_dsp_mode", Thetis.DSPMode.DIGU);
        legacy.SetValue(null, 1);
        call(radio, "refreshVacTXGain");
        radio.VAC2TXGain = -7;
        check(vac.Value == -7 && setup.VAC2TXGain == -7 && (string)get(state(slider, meter), "Caption") == "VAC2 TX", "VAC2 TX gain");
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.DIGL);
        call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
        check(setup.VAC2TXGain == -6 && setup.VACTXGain == 6, "Wrong cable updated");
        commands.ZZVC("+09");
        check(setup.VACTXGain == 9 && vac.Value == -6, "CAT VAC1 disturbed VAC2");
        call(renderer, "sliderDown", mouse(190));
        call(layout, "set_TX", 0);
        call(radio, "refreshVacTXGain");
        call(renderer, "sliderMove", mouse(286));
        check(vac.Value == 9 && get(renderer, "_drag_slider") == null && setup.VAC2TXGain == -6, "Explicit VAC1 drag");
        commands.ZZVX("-08");
        check(setup.VAC2TXGain == -8 && vac.Value == 9, "CAT VAC2 disturbed VAC1");
        commands.ZZVX("-06");
        foreach (int id in new int[] { -2, 2, 1, -1 })
        {
            call(layout, "set_TX", id);
            call(radio, "refreshVacTXGain");
            if (id == -2 || id == 2)
            {
                call(renderer, "sliderWheel", mouse(200, MouseButtons.None, 120));
                check(!vac.Enabled && setup.VACTXGain == 9 && setup.VAC2TXGain == -6, "Mic/custom route wrote legacy VAC");
            }
            else check(vac.Enabled && vac.Value == -6, "VAC2 route not restored");
        }
        legacy.SetValue(null, 0);
        call(radio, "refreshVacTXGain");
        choose(setup, 15);
        Bar receive = (Bar)get(radio, "ptbVACRXGain");
        receive.Minimum = -40;
        radio.VAC2RXGain = -10;
        check(receive.Value == -10 && setup.VAC2RXGain == -10, "RX2 VAC");
        rx2.Checked = false;
        commands.ZZVB("+06");
        check(receive.Value == 6 && setup.VACRXGain == 6, "CAT VAC1 with VFO B and RX2 off");
        rx2.Checked = true;
        set(radio, "_mox", true);
        check((bool)call(slider, "Source", meter).GetType().GetProperty("Transmitting", _flags).GetValue(call(slider, "Source", meter), null), "Global TX");
        choose(setup, 6);
        set(setup, "initializing", false);
        ((CheckBox)get(setup, "chkSliderFadeTX")).Checked = true;
        object rx1 = call(slider, "Source", meter);
        check((bool)call(slider, "Available", meter, rx1), "Fixed RX1 dimmed by B");
        ((ComboBox)get(setup, "comboSliderReceiver")).SelectedIndex = 2;
        check(!(bool)call(slider, "Available", meter, call(slider, "Source", meter)), "Fixed RX2 still active");
        ((CheckBox)get(setup, "chkSliderFadeTX")).Checked = false;
        set(radio, "_mox", false);
        vfo_b.Checked = false;
        Console.WriteLine("Real CAT and Setup gain paths, VAC1/2, split and fixed-RX availability passed");

        choose(setup, 13);
        Bar vox = (Bar)get(radio, "ptbVOX");
        vox.Minimum = -80;
        vox.Maximum = 0;
        vox.Value = -12;
        call(midi, "VOXGain", 64, null);
        check(vox.Value == -39 && setup.VOXSens == -39, "MIDI VOX level " + vox.Value + " " + setup.VOXSens);
        object tci = stub(typeof(Thetis.TCPIPtciSocketListener));
        call(tci, "setProcessing", radio, "tx_vox_threshold_ex", "-37");
        check(vox.Value == -37 && setup.VOXSens == -37 && (int)get(state(slider, meter), "Value") == -37, "TCI VOX level");
        call(tci, "setProcessing", radio, "tx_dexp_threshold_ex", "-29");
        check(vox.Value == -29 && setup.VOXSens == -29, "TCI DEXP level");
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        call(call(slider, "Source", meter), "modeChanged", 1, Thetis.DSPMode.DIGL, Thetis.DSPMode.USB, Thetis.Band.B40M, Thetis.Band.B40M);
        set(setup, "initializing", false);
        list.SelectedIndex = 1;
        ((ComboBox)get(setup, "comboSliderFunction")).SelectedIndex = 14;
        object shared = call(slider, "Source", meter);
        check(call(radio, "GetContainerSlider", 14, 1) == shared, "VOX and DEXP must share a single binding");
        list.SelectedIndex = 0;
        call(renderer, "sliderDown", mouse(24));
        call(renderer, "sliderUp", mouse(24));
        check(((CheckBox)get(radio, "chkVOX")).Checked && !((CheckBox)get(radio, "chkNoiseGate")).Checked && vox.Value == -29, "Button isolated from rail");
        ((CheckBox)get(radio, "chkVOX")).Checked = false;
        check(!(bool)get(state(slider, meter), "ButtonOn"), "External VOX button change");
        set(radio, "_slider_vox_db", -21f);
        call(shared, "sample");
        check((float)shared.GetType().GetProperty("Level", _flags).GetValue(shared, null) == -21, "VOX live peak");
        meter.GetType().GetProperty("Power").SetValue(meter, true, null);
        draw(meter, slider);
        Console.WriteLine("MIDI, TCI, shared VOX and DEXP, peak and companion button checks passed");

        ComboBox functions = (ComboBox)get(setup, "comboSliderFunction");
        functions.SelectedIndex = 7;
        ((ComboBox)get(setup, "comboSliderReceiver")).SelectedIndex = 1;
        object sql = call(slider, "Source", meter);
        Bar squelch = (Bar)get(radio, "ptbSquelch");
        squelch.Minimum = -160;
        squelch.Maximum = 0;
        squelch.Value = -90;
        set(radio, "sql_data", -70f);
        call(sql, "sample");
        check((float)sql.GetType().GetProperty("Level", _flags).GetValue(sql, null) == -70, "SQL live level");
        meter.GetType().GetProperty("Power").SetValue(meter, true, null);
        draw(meter, slider);
        for (int i = 0; i < 3; i++)
        {
            call(renderer, "sliderDown", mouse(26));
            call(renderer, "sliderUp", mouse(26));
            check((int)((CheckBox)get(radio, "chkSquelch")).CheckState == (i + 1) % 3, "SQL three-state cycle");
            check((bool)get(state(slider, meter), "Feedback") == (i != 1), "VSQL feedback");
        }
        ((CheckBox)get(setup, "chkSliderValue")).Checked = false;
        ((CheckBox)get(setup, "chkSliderLabel")).Checked = false;
        ((NumericUpDown)get(setup, "nudSliderFontScale")).Value = 1.25M;
        ((NumericUpDown)get(setup, "nudSliderHandleSize")).Value = 150;
        ((ComboBox)get(setup, "comboSliderHandle")).SelectedIndex = 3;
        object saved = call(meter, "GetSettingsForMeterGroup", Thetis.MeterType.SLIDER, 0);
        object restored = create("clsIGSettings");
        check((bool)call(restored, "TryParse2", call(saved, "ToString2")), "Saved settings");
        object style = create("SliderSettings", restored);
        check((int)get(style, "Function") == 7 && (int)get(style, "Handle") == 3 &&
            (int)get(style, "HandleSize") == 150 && (float)get(style, "FontScale") == 1.25f &&
            !(bool)get(style, "ShowValue") && (bool)get(style, "ShowTip"), "Independent drag value and style settings");
        restored.GetType().GetMethod("SetSetting", new Type[] { typeof(string), typeof(object) })
            .Invoke(restored, new object[] { "slider_id", "unknown" });
        check((int)get(create("SliderSettings", restored), "Function") == -1, "Future ID must not control another setting");
        ((CheckBox)get(setup, "chkSliderValue")).Checked = true;
        ((CheckBox)get(setup, "chkSliderLabel")).Checked = true;
        ((NumericUpDown)get(setup, "nudSliderHandleSize")).Value = 100;
        ((ComboBox)get(setup, "comboSliderHandle")).SelectedIndex = 0;
        list.SelectedIndex = 1;
        functions.SelectedIndex = 8;
        list.SelectedIndex = 0;
        check(call(radio, "GetContainerSlider", 14, 1) == null, "Last threshold binding retained");
        check((int)call(meter, "DelayForUpdate") == int.MaxValue, "Polling slider groups");
        check((int)call(meter, "QuickestUpdateInterval", false, false) == int.MaxValue, "Unexpected periodic rendering");
        call(meter, "BeginSliderFrame");
        check(!(bool)call(meter, "WaitForSlider", 2, 20), "Spurious idle wake");
        squelch.Value = -88;
        check((bool)call(meter, "WaitForSlider", 2, 20), "Missed value change");
        functions.SelectedIndex = 19;
        Bar zoom = (Bar)get(radio, "ptbDisplayZoom");
        int initial_zoom = zoom.Value;
        call(renderer, "sliderDown", mouse(79));
        call(renderer, "sliderUp", mouse(79));
        check(((RadioButton)get(radio, "radDisplayZoom1x")).Checked && zoom.Value == initial_zoom, "Zoom preset hit");
        // MW0LGE(ai) A display stream freezes both sliders and the preset radio buttons.
        foreach (int function in new int[] { 19, 20 })
        {
            functions.SelectedIndex = function;
            Bar display = function == 19 ? zoom : (Bar)get(radio, "ptbDisplayPan");
            display.LargeChange = 1;
            display.Value = 50;
            call(meter, "BeginSliderFrame");
            set(radio, "_tci_display_stream_in_use", true);
            call(radio, "refreshDisplaySliders");
            check((bool)call(meter, "WaitForSlider", 2, 20), "TCI lock redraw");
            call(renderer, "sliderWheel", mouse(245, MouseButtons.None, 120));
            call(renderer, "sliderDown", mouse(300));
            call(renderer, "sliderUp", mouse(300));
            call(renderer, "sliderDown", mouse(112));
            call(renderer, "sliderUp", mouse(112));
            check(display.Value == 50 && !((RadioButton)get(radio, "radDisplayZoom2x")).Checked, "TCI lock");
            set(radio, "_tci_display_stream_in_use", false);
            call(radio, "refreshDisplaySliders");
            call(renderer, "sliderWheel", mouse(245, MouseButtons.None, 120));
            check(display.Value == 51, "TCI release " + function);
        }
        functions.SelectedIndex = 10;
        call(renderer, "sliderDown", mouse(28));
        call(renderer, "sliderUp", mouse(28));
        check(((CheckBox)get(radio, "chkMicMute")).Checked && (string)get(state(slider, meter), "ButtonText") == "MIC", "Console MIC button");
        functions.SelectedIndex = 8;
        set(radio, "m_frmSetupForm", null);
        Console.WriteLine("SQL, style round trip, unknown ID, binding teardown and idle wake checks passed");
    }

    // MW0LGE(ai) Run Setup's real selection, save, DataRow lookup, rollback and load paths.
    // Replace only the modal dialogue and the radio-facing read/write of a row.
    private sealed class ProfileSetup : Thetis.Setup
    {
        internal DialogResult Answer = DialogResult.Cancel;
        internal int Prompts, Writes, Loads, Gain;
        internal bool FailSave;
        internal Action DuringPrompt;

        internal ProfileSetup() : base(null) { }

        protected override DialogResult promptTXProfileChange()
        {
            Prompts++;
            if (DuringPrompt != null) DuringPrompt();
            return Answer;
        }

        protected override bool updateTXProfileInDB(DataRow row)
        {
            Writes++;
            if (FailSave) return false;
            row["MicGain"] = Gain;
            return true;
        }

        protected override void applyTXProfile(DataRow row)
        {
            Loads++;
            Gain = (int)row["MicGain"];
        }
    }

    private static void profileSwitches(Radio radio, object renderer, object profile, object meter)
    {
        FieldInfo database = typeof(Radio).Assembly.GetType("Thetis.DB").GetField("ds", _flags);
        object previous = database.GetValue(null);
        object original_setup = get(radio, "m_frmSetupForm");
        using (ProfileSetup live = new ProfileSetup())
        using (DataSet data = new DataSet())
        {
            try
            {
                Type setup = typeof(Thetis.Setup);
                database.SetValue(null, data);
                DataTable rows = data.Tables.Add("TXProfile");
                rows.Columns.Add("Name");
                rows.Columns.Add("FilterLow", typeof(int));
                rows.Columns.Add("MicGain", typeof(int));
                rows.Rows.Add("Voice", -1, 3);
                rows.Rows.Add("A & B", -1, 7);
                setup.GetField("console", _flags).SetValue(live, radio);
                set(radio, "m_frmSetupForm", live);
                set(radio, "_rx2_dsp_mode", Thetis.DSPMode.USB);
                set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
                setup.GetField("initializing", _flags).SetValue(live, true);
                live.GetTxProfiles();
                radio.BuildTXProfileCombos();
                radio.TXProfile = "Voice";
                live.TXProfile = "Voice";
                setup.GetField("initializing", _flags).SetValue(live, false);
                live.ForceTXProfileUpdate();
                ComboBox combo = (ComboBox)get(radio, "comboTXProfile");
                CheckBox auto = (CheckBox)setup.GetField("chkAutoSaveTXProfile", _flags).GetValue(live);
                check(live.Loads == 1 && live.Gain == 3, "Initial profile recovery");
                auto.Checked = false;
                live.Gain = 17;
                using (ContextMenuStrip menu = (ContextMenuStrip)call(renderer, "createProfileMenu", profile))
                {
                    foreach (string busy in new string[] { "_savingOptions", "_gettingOptions", "initializing" })
                    {
                        FieldInfo flag = setup.GetField(busy, _flags);
                        flag.SetValue(live, true);
                        menu.Items[1].PerformClick();
                        check(call(renderer, "createProfileMenu", profile) == null && combo.Text == "Voice" &&
                            live.Loads == 1 && live.Prompts == 0, "Setup busy " + busy);
                        flag.SetValue(live, false);
                    }
                    ComboBox selector = (ComboBox)setup.GetField("comboTXProfileName", _flags).GetValue(live);
                    selector.Enabled = false;
                    menu.Items[1].PerformClick();
                    check(combo.Text == "Voice" && live.Prompts == 0 && call(renderer, "createProfileMenu", profile) == null,
                        "Disabled Setup selector");
                    selector.Enabled = true;
                    menu.Items[1].PerformClick();
                    check(live.Prompts == 1 && live.Gain == 17 && live.Writes == 0 && live.Loads == 1 &&
                        live.TXProfile == "Voice" && combo.Text == "Voice" && radio.TXProfile == "Voice", "Cancel discarded changes");
                    live.Answer = DialogResult.No;
                    live.DuringPrompt = delegate { set(radio, "_mox", true); };
                    menu.Items[1].PerformClick();
                    check(live.Loads == 1 && combo.Text == "Voice", "TX began during prompt");
                    set(radio, "_mox", false);
                    live.DuringPrompt = null;
                    menu.Items[1].PerformClick();
                    check(live.Prompts == 3 && live.Loads == 2 && live.Gain == 7 && (int)rows.Rows[0]["MicGain"] == 3 &&
                        (string)call(meter, "get_TXProfile") == "A & B", "Explicit discard or load");
                }
                auto.Checked = true;
                live.Gain = 22;
                using (ContextMenuStrip menu = (ContextMenuStrip)call(renderer, "createProfileMenu", profile))
                {
                    live.FailSave = true;
                    menu.Items[0].PerformClick();
                    check(live.Loads == 2 && live.Writes == 1 && combo.Text == "A & B" && live.Gain == 22 &&
                        (int)rows.Rows[1]["MicGain"] == 7, "Failed save did not roll back");
                    live.FailSave = false;
                    menu.Items[0].PerformClick();
                    check(live.Loads == 3 && live.Writes == 2 && live.Gain == 3 && live.Prompts == 3 &&
                        (int)rows.Rows[1]["MicGain"] == 22 && radio.TXProfile == "Voice", "Auto save and recovery");
                }
                auto.Checked = false;
                combo.SelectedItem = "A & B";
                check(live.Prompts == 3 && live.Gain == 22 && live.Loads == 4, "Automated change prompted or lost saved gain");
            }
            finally
            {
                database.SetValue(null, previous);
                set(radio, "m_frmSetupForm", original_setup);
                set(radio, "_rx1_dsp_mode", Thetis.DSPMode.SAM);
                radio.BuildTXProfileCombos();
                radio.TXProfile = "Voice";
            }
        }
        Console.WriteLine("In-memory TX profiles, Setup busy, cancel, TX during prompt, discard, save failure and auto save passed");
    }

    // MW0LGE(ai) Check mode forwarding separately from the in-memory recovery cases.
    private static void profiles(Thetis.Setup setup, Radio radio, object renderer, object meter, Panel panel)
    {
        object group = create("clsItemGroup");
        group.GetType().GetProperty("MeterType").SetValue(group, Thetis.MeterType.TX_PROFILE, null);
        group.GetType().GetProperty("Order").SetValue(group, 0, null);
        object restored = create("clsItemGroup");
        check((bool)call(restored, "TryParse", group.ToString()), "Stored profile group");
        call(meter, "AddMeter", Thetis.MeterType.TX_PROFILE, restored);
        call(meter, "Rebuild");
        Type item_type = _manager.GetNestedType("clsMeterItem", _flags).GetNestedType("MeterItemType", _flags);
        object profile = call(meter, "GetMeterItem", Thetis.MeterType.TX_PROFILE, 0, Enum.Parse(item_type, "TX_PROFILE"));
        check(profile != null && (bool)call(meter, "get_SlidersOnly") &&
            (int)call(meter, "DelayForUpdate") == int.MaxValue, "Profile should be event driven");
        call(setup, "updateMeterLists");
        ListBox list = (ListBox)get(setup, "lstMetersInUse");
        list.SelectedIndex = 0;
        check(list.Items.Count == 1 && list.SelectedItem.ToString().Contains("TX Profile"), "Profile catalogue entry");
        Control settings = (Control)get(setup, "grpMeterItemTXProfile");
        check(settings.Parent == (Control)get(setup, "grpMultiMeterHolder"), "Profile designer settings panel");
        foreach (Control control in settings.Controls)
            check(settings.ClientRectangle.Contains(control.Bounds), "Clipped control " + control.Name);
        check(!localVisible(setup, "comboGroupReceiver"), "Receiver on a TX-only control");
        call(setup, "btnControlButtonStyle_Click", get(setup, "btnProfileButtonStyle"), EventArgs.Empty);
        ((NumericUpDown)get(setup, "nudBandButtons_margin")).Value = 0.08m;
        call(setup, "btnControlButtonsBack_Click", null, EventArgs.Empty);
        ((TextBox)get(setup, "txtProfileItemLabel")).Text = "Station";
        ((NumericUpDown)get(setup, "nudProfileItemHeight")).Value = 106;
        object saved = call(meter, "GetSettingsForMeterGroup", Thetis.MeterType.TX_PROFILE, 0);
        object loaded = create("clsIGSettings");
        check((bool)call(loaded, "TryParse2", call(saved, "ToString2")), "Stored profile appearance");
        object style = create("SliderSettings", loaded);
        check((int)get(style, "Height") == 106 && (string)get(style, "Label") == "Station" &&
            (int)get(style, "Function") == -1, "Profile appearance round trip");
        check((float)get(get(style, "Buttons"), "Margin") == 0.08f, "Profile button style lost");
        check((int)call(renderer, "controlPart", profile, mouse(30)) < 0 &&
            (int)call(renderer, "controlPart", profile, mouse(200)) == 0, "Profile field hit test");
        check(call(renderer, "controlRowAt", mouse(200)) == profile, "Profile hit test");
        call(renderer, "OnMouseDown", panel, mouse(200));
        call(renderer, "OnMouseUp", panel, mouse(500));
        check(get(renderer, "_profile_menu") == null, "Release outside opened profile selector");
        set(setup, "initializing", true);
        set(radio, "m_frmSetupForm", setup);
        set(radio, "_mox", false);
        radio.initializing = false;
        ComboBox selection = (ComboBox)get(setup, "comboTXProfileName");
        selection.Items.Clear();
        selection.Items.AddRange(new string[] { "Voice", "A & B", "Digital" });
        string[] names = { "comboTXProfile", "comboDigTXProfile", "comboFMTXProfile", "comboAMTXProfile" };
        ComboBox[] combos = new ComboBox[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            FieldInfo field = typeof(Radio).GetField(names[i], _flags);
            combos[i] = (ComboBox)Activator.CreateInstance(field.FieldType);
            field.SetValue(radio, combos[i]);
            combos[i].SelectedIndexChanged += (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), radio, names[i] + "_SelectedIndexChanged");
        }
        radio.BuildTXProfileCombos();
        set(setup, "console", radio);
        EventHandler load = (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), setup, "comboTXProfileName_SelectedIndexChanged");
        selection.SelectedIndexChanged -= load;
        set(setup, "initializing", false);
        Radio.TXProfileChanged handler = (Radio.TXProfileChanged)Delegate.CreateDelegate(typeof(Radio.TXProfileChanged),
            _manager.GetMethod("OnTXProfileChanged", _flags));
        radio.TXProfileChangedHandlers += handler;
        meter.GetType().GetProperty("PAProfile").SetValue(meter, "PA", null);
        Thetis.DSPMode[] modes = { Thetis.DSPMode.USB, Thetis.DSPMode.DIGU, Thetis.DSPMode.DIGL, Thetis.DSPMode.FM,
            Thetis.DSPMode.AM, Thetis.DSPMode.SAM };
        int[] active = { 0, 1, 1, 2, 3, 3 };
        for (int i = 0; i < modes.Length; i++)
        {
            set(radio, "_rx1_dsp_mode", modes[i]);
            ComboBox combo = combos[active[i]];
            check(call(radio, "get_ActiveTXProfileCombo") == combo, "Mode combo " + modes[i]);
            radio.TXProfile = "Voice";
            check(selection.Text == "Voice", "Console to Setup " + modes[i]);
            call(meter, "BeginSliderFrame");
            using (ContextMenuStrip menu = (ContextMenuStrip)call(renderer, "createProfileMenu", profile))
            {
                check(menu != null && menu.Items.Count == 3 && ((ToolStripMenuItem)menu.Items[0]).Checked &&
                    menu.Items[1].Text == "A && B", "Names and menu check mark");
                menu.Items[1].Select();
                check(selection.Text == "Voice", "Hover changed the profile");
                menu.Items[1].PerformClick();
                check(combo.Text == "A & B" && selection.Text == "A & B", "Profile selection " + modes[i]);
                check((string)call(meter, "get_TXProfile") == "Voice", "Unconfirmed profile displayed");
                radio.TXProfile = selection.Text;
                check((string)call(meter, "get_TXProfile") == "A & B" && (string)call(meter, "get_PAProfile") == "PA" &&
                    (bool)call(meter, "WaitForSlider", 2, 20), "Confirmed TX and PA synchronisation");
            }
        }
        draw(meter, profile);
        using (ContextMenuStrip menu = (ContextMenuStrip)call(renderer, "createProfileMenu", profile))
        {
            set(radio, "_rx1_dsp_mode", Thetis.DSPMode.FM);
            menu.Items[2].PerformClick();
            check(selection.Text == "A & B", "Stale mode selection");
            set(radio, "_rx1_dsp_mode", Thetis.DSPMode.SAM);
            set(radio, "_mox", true);
            menu.Items[2].PerformClick();
            check(selection.Text == "A & B" && call(renderer, "createProfileMenu", profile) == null, "Selection during TX");
            set(radio, "_mox", false);
            combos[3].Items.Remove("Digital");
            menu.Items[2].PerformClick();
            check(selection.Text == "A & B", "Removed profile selected");
            radio.TXProfile = "Voice";
            menu.Items[1].PerformClick();
            check(selection.Text == "Voice", "Stale selection after external change");
        }
        profileSwitches(radio, renderer, profile, meter);
        combos[3].Items.Remove("Digital");
        using (ContextMenuStrip menu = (ContextMenuStrip)call(renderer, "createProfileMenu", profile))
        {
            check(menu.Items.Count == 2, "Menu did not refresh after removal");
            call(meter, "RemoveAllMeterTypes", true);
            menu.Items[1].PerformClick();
            check(selection.Text == "Voice" && !(bool)call(meter, "get_HasSliders"), "Removed item was still active");
        }
        selection.SelectedIndexChanged += load;
        set(setup, "console", null);
        radio.TXProfileChangedHandlers -= handler;
        set(radio, "m_frmSetupForm", null);
        foreach (ComboBox combo in combos) combo.Dispose();
        Console.WriteLine("Profile settings, six mode paths, actual Setup selection, stale menus, TX guard and redraw passed");
    }

    // MW0LGE(ai) The idle wait must never suppress another item's deadline.
    private static void mixed(Radio radio)
    {
        object meter = create("clsMeter", 1, "mixed", 1f, 1f);
        PropertyInfo only = meter.GetType().GetProperty("SlidersOnly", _flags);
        call(meter, "addSlider", new object[] { null });
        call(meter, "Rebuild");
        check((bool)only.GetValue(meter, null), "Single slider");
        call(meter, "BeginSliderFrame");
        call(meter, "AddClock", 250, 0f, 0f, null);
        call(meter, "Rebuild");
        check(!(bool)only.GetValue(meter, null) && (bool)call(meter, "WaitForSlider", 1, 20),
            "Adding a clock to an idle slider must wake the renderer");
        check((int)call(meter, "QuickestUpdateInterval", false, false) == 250 &&
            (int)call(meter, "QuickestUpdateInterval", true, false) == 250, "Clock RX/TX deadline");
        call(meter, "AddSMeterBarSignal", 10, 0f, 0f, null);
        call(meter, "Rebuild");
        check((int)call(meter, "QuickestUpdateInterval", false, false) == 10 &&
            (int)call(meter, "QuickestUpdateInterval", false, true) == 10 &&
            (int)call(meter, "DelayForUpdate") <= 10, "S-meter data and rendering cadence");
        call(meter, "BeginSliderFrame");
        ((Bar)get(radio, "ptbAF")).Value = 31;
        check((bool)call(meter, "WaitForSlider", 10, 20) && !(bool)only.GetValue(meter, null), "Mixed wake");
        call(meter, "RemoveMeterType", Thetis.MeterType.SIGNAL_STRENGTH, 2, true);
        check(!(bool)only.GetValue(meter, null) && (int)call(meter, "QuickestUpdateInterval", false, false) == 250, "Clock after S-meter removal");
        call(meter, "RemoveMeterType", Thetis.MeterType.CLOCK, 1, true);
        check((bool)only.GetValue(meter, null), "Return to slider-only scheduling");
        call(meter, "RemoveAllMeterTypes", true);
        Console.WriteLine("Mixed container, 250 ms clock, 10 ms S-meter, add/remove and wake checks passed");
    }

    // MW0LGE(ai) Compare the real meter scheduler and WARP draws at three layout sizes.
    private static void benchmark(Radio radio, Panel panel)
    {
        foreach (int count in new int[] { 1, 10, 30 })
        {
            object meter = create("clsMeter", 1, "bench", 1f, 1f);
            for (int i = 0; i < count; i++)
                call(meter, "addSlider", new object[] { null });
            call(meter, "Rebuild");
            object renderer = create("DXRenderer", "bench", 1, panel, radio, meter, null);
            object[] items = new object[count];
            Type item_type = _manager.GetNestedType("clsMeterItem", _flags).GetNestedType("MeterItemType", _flags);
            for (int i = 0; i < count; i++)
                items[i] = call(meter, "GetMeterItem", Thetis.MeterType.SLIDER, i, Enum.Parse(item_type, "SLIDER"));

            D3D.Texture2DDescription desc = new D3D.Texture2DDescription {
                Width = 400, Height = 48 * count, ArraySize = 1, MipLevels = 1, Format = DX.Format.B8G8R8A8_UNorm,
                SampleDescription = new DX.SampleDescription(1, 0), BindFlags = D3D.BindFlags.RenderTarget
            };
            using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport))
            using (D2D.Factory factory = new D2D.Factory())
            using (D3D.Texture2D target = new D3D.Texture2D(device, desc))
            using (DX.Surface surface = target.QueryInterface<DX.Surface>())
            using (D2D.RenderTarget rt = new D2D.RenderTarget(factory, surface,
                new D2D.RenderTargetProperties(new D2D.PixelFormat(desc.Format, D2D.AlphaMode.Premultiplied))))
            {
                set(renderer, "_renderTarget", rt);
                set(renderer, "_bDXSetup", true);
                set(renderer, "_pixels_per_point_width", 96f / 72f);
                set(renderer, "_pixels_per_point_height", 96f / 72f);
                call(renderer, "buildDXFonts");
                Bar bar = (Bar)get(radio, "ptbAF");
                bar.Value = 50;
                call(renderer, "sliderDown", mouse(204));
                int interval = (int)call(meter, "QuickestUpdateInterval", false, false);
                foreach (bool moving in new bool[] { false, true })
                {
                    System.Diagnostics.Stopwatch timer = new System.Diagnostics.Stopwatch();
                    double[] trials = new double[5];
                    for (int trial = -1; trial < trials.Length; trial++)
                    {
                        timer.Restart();
                        for (int frame = 0; frame < 100; frame++)
                        {
                            if (moving) call(renderer, "sliderMove", mouse(120 + frame * 2));
                            rt.BeginDraw();
                            foreach (object item in items) call(renderer, "renderSlider", item, meter);
                            rt.EndDraw();
                        }
                        timer.Stop();
                        if (trial >= 0) trials[trial] = timer.Elapsed.TotalMilliseconds * 10.0;
                    }
                    Array.Sort(trials);
                    Console.WriteLine("{0} sliders, {1}, median {2:F1} us/frame, periodic redraw {3}",
                        count, moving ? "drag" : "forced redraw", trials[2], interval == int.MaxValue ? "off" : interval + " ms");
                }
                check(bar.Value > 90, "Benchmark did not drag");
                call(renderer, "sliderUp", mouse(318));
                call(renderer, "releaseDXFonts");
                call(renderer, "releaseDXResources");
                set(renderer, "_bDXSetup", false);
            }
            call(meter, "RemoveAllMeterTypes", true);
        }
    }

    // MW0LGE(ai) Round-trip both valid and damaged layouts through the actual item settings.
    private static void restoredLimits(Thetis.MeterType type, int minimum, int maximum)
    {
        object meter = create("clsMeter", 1, "limits", 1f, 1f);
        object group = create("clsItemGroup");
        group.GetType().GetProperty("MeterType").SetValue(group, type, null);
        group.GetType().GetProperty("Order").SetValue(group, 0, null);
        call(meter, "AddMeter", type, group);
        call(meter, "Rebuild");
        object saved = call(meter, "GetSettingsForMeterGroup", type, 0);
        IDictionary values = (IDictionary)get(saved, "_settings");
        bool voice = type == Thetis.MeterType.VOICE_RECORD_PLAY_BUTTONS;
        string key = voice ? "buttonbox_recordplayback_slots" : "_updateInterval";
        if (voice) values["buttonbox_recordplayback_label_0"] = "CQ";
        foreach (int? value in new int?[] { null, int.MinValue, 0, minimum - 1, minimum, 11, 123, maximum, maximum + 1, int.MaxValue - 1, int.MaxValue })
        {
            if (value.HasValue) values[key] = value.Value;
            else values.Remove(key);
            object loaded = create("clsIGSettings");
            check((bool)call(loaded, "TryParse2", call(saved, "ToString2")), "Load " + type);
            call(meter, "ApplySettingsForMeterGroup", type, loaded, null, 0, false, true);
            IDictionary restored = (IDictionary)get(call(meter, "GetSettingsForMeterGroup", type, 0), "_settings");
            int original = value ?? (voice ? 8 : 0);
            int expected = Math.Max(minimum, Math.Min(maximum, original));
            if (type == Thetis.MeterType.LED && original < minimum) expected = 100;
            check((int)restored[key] == expected, type + " restored " + value + " as " + restored[key]);
            if (voice) check((string)restored["buttonbox_recordplayback_label_0"] == "CQ", "Lost voice label");
        }
        call(meter, "RemoveAllMeterTypes", true);
    }

    // MW0LGE(ai) The update loop ignores control-only rows. Shutdown must still join its live thread.
    private static void shutdown(object meter)
    {
        call(meter, "addControlRow", Thetis.MeterType.TX_PROFILE, null);
        for (int i = 0; i < 3; i++) call(meter, "addSlider", new object[] { null });
        call(meter, "Rebuild");
        check((int)call(meter, "DelayForUpdate") == int.MaxValue, "Control-only scheduling changed");
        System.Threading.Thread worker = new System.Threading.Thread((System.Threading.ThreadStart)
            Delegate.CreateDelegate(typeof(System.Threading.ThreadStart), _manager.GetMethod("UpdateMeters", _flags)));
        worker.IsBackground = true;
        _manager.GetField("_finishedSetup", _flags).SetValue(null, true);
        _manager.GetField("_meterThread", _flags).SetValue(null, worker);
        worker.Start();
        check(System.Threading.SpinWait.SpinUntil(delegate
        {
            return (worker.ThreadState & System.Threading.ThreadState.WaitSleepJoin) != 0;
        }, 3000), "Meter worker failed to enter idle wait");
        shutdownWhileRendering(); // MW0LGE(ai) Exercise global shutdown with delayed device cleanup.
        check(!worker.IsAlive, "Meter updater did not stop after the frame locks were released");
        call(meter, "RemoveAllMeterTypes", true);
        Console.WriteLine("Live meter thread shutdown with a TX profile and three sliders passed");
    }

    // MW0LGE(ai) Read the local visible flag on controls hosted by an off-screen form.
    private static bool localVisible(object radio, string name)
    {
        return (bool)typeof(Control).GetMethod("GetState", _flags).Invoke(get(radio, name), new object[] { 2 });
    }

    // MW0LGE(ai) Exercise the actual console designer without opening a database or starting the radio.
    // MW0LGE(ai) Use the real console designer and renderer. Substitute only the endpoints that would
    // command the radio, and check that a hidden control still receives the original change event.
    private static object cell(object source, int index)
    {
        return ((Array)call(source, "get_Cells")).GetValue(index);
    }

    private static void controlGroups(Thetis.Setup setup, Radio radio)
    {
        _manager.GetField("_console", _flags).SetValue(null, radio);
        Type item_type = _manager.GetNestedType("clsMeterItem", _flags).GetNestedType("MeterItemType", _flags);
        object kind = Enum.Parse(item_type, "CONSOLE_GROUP");
        string[] endpoints = { "udRIT", "udFilterLow", "udFilterHigh", "udRX2FilterLow", "udRX2FilterHigh",
            "chkQSK", "udFMOffset", "chkVACStereo",
            "comboVACSampleRate", "chkFMTXHigh", "udRX1StepAttData", "udTXStepAttData" };
        object[] originals = new object[endpoints.Length];
        for (int i = 0; i < endpoints.Length; i++)
        {
            originals[i] = get(radio, endpoints[i]);
            set(radio, endpoints[i], Activator.CreateInstance(originals[i].GetType()));
        }
        ((NumericUpDown)get(radio, "udFilterHigh")).Value = 90;
        ((NumericUpDown)get(radio, "udRX2FilterHigh")).Value = 100;
        // MW0LGE(ai) Drive the real item list, receiver selector and shared Button Box panel.
        IDictionary meters = (IDictionary)_manager.GetField("_meters", _flags).GetValue(null);
        object choice = Activator.CreateInstance(typeof(Thetis.Setup).GetNestedType("clsContainerComboboxItem", _flags));
        choice.GetType().GetProperty("ID").SetValue(choice, "controls", null);
        ComboBox containers = (ComboBox)get(setup, "comboContainerSelect");
        set(setup, "initializing", true);
        containers.SelectedIndex = containers.Items.Add(choice);
        set(setup, "initializing", false);
        ((NumericUpDown)get(radio, "udFMOffset")).DecimalPlaces = 3;
        ((CheckBox)get(radio, "chkQSK")).ThreeState = true;
        ((ComboBox)get(radio, "comboVACSampleRate")).Items.AddRange(new string[] { "48000", "96000" });
        set(radio, "_rx1_step_att_enabled", true);
        radio.initializing = false;
        compareGroups(radio); // MW0LGE(ai) The real console controls are bound here.
        int groups = 0;
        foreach (Thetis.MeterType type in Enum.GetValues(typeof(Thetis.MeterType)))
        {
            if (!(bool)_manager.GetMethod("IsConsoleGroup", _flags).Invoke(null, new object[] { type })) continue;
            groups++;
            set(radio, "_rx1_dsp_mode", type == Thetis.MeterType.FM_CONTROLS ? Thetis.DSPMode.FM :
                type == Thetis.MeterType.CW_CONTROLS ? Thetis.DSPMode.CWU : Thetis.DSPMode.USB);
            object meter = create("clsMeter", 1, "controls", 1f, 1f);
            object group = create("clsItemGroup");
            group.GetType().GetProperty("MeterType").SetValue(group, type, null);
            group.GetType().GetProperty("Order").SetValue(group, 0, null);
            object restored = create("clsItemGroup");
            check((bool)call(restored, "TryParse", group.ToString()), "Stored control group " + type);
            call(meter, "AddMeter", type, restored);
            call(meter, "Rebuild");
            object item = call(meter, "GetMeterItem", type, 0, kind);
            check(item != null && (bool)call(meter, "get_SlidersOnly") &&
                (int)call(meter, "DelayForUpdate") == int.MaxValue, "Control scheduling " + type);
            object source = get(item, "Source");
            object saved = call(meter, "GetSettingsForMeterGroup", type, 0);
            object loaded = create("clsIGSettings");
            check((bool)call(loaded, "TryParse2", call(saved, "ToString2")), "Control appearance " + type);
            call(meter, "ApplySettingsForMeterGroup", type, loaded, null, 0, false, false);
            meters.Add("controls", meter);
            call(setup, "updateMeterLists");
            ((ListBox)get(setup, "lstMetersInUse")).SelectedIndex = 0;
            bool paired = type == Thetis.MeterType.FILTER_EDGES || type == Thetis.MeterType.ATTENUATOR;
            check(localVisible(setup, "comboGroupReceiver") == paired, "Receiver visibility " + type);
            ComboBox receiver = (ComboBox)get(setup, "comboGroupReceiver");
            if (paired)
            {
                bool filter = type == Thetis.MeterType.FILTER_EDGES;
                string first = filter ? "udFilterLow" : "lblPreamp";
                string second = filter ? "udRX2FilterLow" : "lblRX2Preamp";
                object old_cell = cell(source, 0);
                int lines = filter ? 2 : 1;
                check(receiver.SelectedIndex == 0 && receiver.Text == "Follow container RX" && get(old_cell, "Control") == get(radio, first) &&
                    (int)get(source, "Lines") == lines, "Default receiver " + type);
                call(meter, "set_RX", 2);
                check(get(cell(source, 0), "Control") == get(radio, second) && !(bool)call(source, "Current", old_cell),
                    "Follow receiver and reject stale edits " + type);
                if (filter)
                {
                    NumericUpDown rx2 = (NumericUpDown)get(radio, second);
                    rx2.Value = 12;
                    check(((string)get(cell(source, 0), "Text")).Contains("12") &&
                        (bool)call(source, "SetNumber", cell(source, 0), 20m) && rx2.Value == 20 &&
                        ((NumericUpDown)get(radio, first)).Value == 0, "Editing RX2 moved the wrong edge");
                    check(get(cell(source, 2), "Control") == get(radio, "udTXFilterLow"), "Missing TX filter");
                    set(radio, "rx2_enabled", false);
                    call(source, "refresh");
                    check(!(bool)call(source, "SetNumber", cell(source, 0), 30m), "Disabled RX2 accepted a filter edit");
                    set(radio, "rx2_enabled", true);
                }
                receiver.SelectedIndex = 1;
                check(get(cell(source, 0), "Control") == get(radio, first), "Fixed RX1 " + type);
                receiver.SelectedIndex = 2;
                call(meter, "set_RX", 1);
                check(get(cell(source, 0), "Control") == get(radio, second), "Fixed RX2 " + type);
                receiver.SelectedIndex = 3;
                check((int)get(source, "Lines") == lines + 1 && get(cell(source, 0), "Control") == get(radio, first) &&
                    get(cell(source, filter ? 2 : 3), "Control") == get(radio, second), "Both receivers " + type);
                object both = call(meter, "GetSettingsForMeterGroup", type, 0);
                object parsed = create("clsIGSettings");
                check((bool)call(parsed, "TryParse2", call(both, "ToString2")), "Both saved " + type);
                receiver.SelectedIndex = 0;
                call(meter, "ApplySettingsForMeterGroup", type, parsed, null, 0, false, true);
                call(setup, "updateItemSettingsControlsForSelected");
                check(receiver.SelectedIndex == 3 && (int)get(source, "Lines") == lines + 1, "Both restored " + type);
                receiver.SelectedIndex = 0;
            }
            check(((Control)get(setup, "grpMeterItemTXProfile")).Text == (string)_manager.GetMethod("MeterName", _flags)
                .Invoke(null, new object[] { type }), "Setup heading " + type);
            draw(meter, item);
            using (Panel panel = new Panel { Size = new Size(400, 128) })
            {
                object renderer = create("DXRenderer", "controls", 1, panel, radio, meter, null);
                Array cells = (Array)call(source, "get_Cells");
                check(cells.Length > 0, "Empty controls " + type);
                for (int i = 0; i < cells.Length; i++)
                {
                    SharpDX.RectangleF box = (SharpDX.RectangleF)call(renderer, "cellBounds", item, cells.GetValue(i), 399f);
                    MouseEventArgs point = new MouseEventArgs(MouseButtons.Left, 1, (int)(box.Left + box.Width / 2),
                        (int)(box.Top + box.Height / 2), 0);
                    check((int)call(renderer, "groupPart", item, point) == i && call(renderer, "controlRowAt", point) == item,
                        "Control hit test " + type + " " + i);
                    check(!string.IsNullOrEmpty((string)call(source, "Tip", i)), "Control tip " + type + " " + i);
                }
                if (type == Thetis.MeterType.RIT_XIT)
                {
                    NumericUpDown rit = (NumericUpDown)get(radio, "udRIT");
                    int changes = 0;
                    rit.ValueChanged += delegate { changes++; };
                    object original = cell(source, 1);
                    check((bool)call(source, "SetNumber", original, 40m) && rit.Value == 40 && changes == 1, "RIT entry");
                    check(!(bool)call(source, "SetNumber", original, 25m), "Stale numeric edit");
                    call(renderer, "sliderWheel", mouse(240, MouseButtons.None, 120));
                    check(rit.Value == 41 && changes == 2, "RIT wheel");
                    call(renderer, "sliderDown", mouse(355));
                    call(renderer, "sliderUp", mouse(200));
                    check(rit.Value == 41, "Release over a different control");
                    call(renderer, "sliderDown", mouse(355));
                    call(renderer, "sliderUp", mouse(355));
                    check(rit.Value == 0 && changes == 3, "RIT zero");
                    using (ContextMenuStrip menu = new ContextMenuStrip())
                    {
                        call(renderer, "numberEditor", menu, source, cell(source, 1), rit, new Func<bool>(delegate { return true; }));
                        ToolStripTextBox editor = (ToolStripTextBox)menu.Items[1];
                        editor.Text = "9999";
                        menu.Items[2].PerformClick();
                        check(rit.Value == 0, "Out of range RIT accepted");
                        editor.Text = "12";
                        menu.Items[2].PerformClick();
                        check(rit.Value == 12 && changes == 4, "Direct RIT entry");
                    }
                }
                else if (type == Thetis.MeterType.FILTER_EDGES)
                {
                    bool forced = false;
                    ((NumericUpDown)get(radio, "udFilterLow")).ValueChanged += delegate
                    {
                        forced = (bool)get(radio, "_filter_console_controls_force_update");
                    };
                    check(!(bool)call(source, "SetNumber", cell(source, 0), 81m), "RX filter overlap");
                    check((bool)call(source, "SetNumber", cell(source, 0), 70m) && forced &&
                        !(bool)get(radio, "_filter_console_controls_force_update"), "Hidden filter update");
                }
                else if (type == Thetis.MeterType.CW_CONTROLS)
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        call(source, "Press", cell(source, 1));
                        check((int)((CheckBox)get(radio, "chkQSK")).CheckState == i % 3, "Break-in cycle");
                    }
                }
                else if (type == Thetis.MeterType.FM_CONTROLS)
                {
                    check((bool)call(source, "SetNumber", cell(source, 4), 0.625m) &&
                        !(bool)call(source, "SetNumber", cell(source, 4), 0.6251m), "FM offset precision");
                    set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
                    check(!(bool)call(source, "SetNumber", cell(source, 4), 0.1m), "Stale FM edit");
                }
                else if (type == Thetis.MeterType.ATTENUATOR)
                {
                    call(radio, "set_AutoAttAppliedRX1", true);
                    check((bool)get(cell(source, 2), "Warning"), "Missing auto attenuation warning");
                    call(radio, "set_AutoAttAppliedRX1", false);
                    check(!(bool)get(cell(source, 2), "Warning"), "Stale auto attenuation warning");
                    set(radio, "_mox", true);
                    set(radio, "m_bATTonTX", true);
                    call(source, "refresh");
                    check(get(cell(source, 1), "Control") == get(radio, "udTXStepAttData"), "TX attenuation target");
                    set(radio, "_mox", false);
                    call(source, "refresh");
                    check(get(cell(source, 1), "Control") == get(radio, "udRX1StepAttData"), "RX attenuation target");
                }
                else if (type == Thetis.MeterType.DIGITAL_VAC)
                {
                    ComboBox combo = (ComboBox)get(radio, "comboVACSampleRate");
                    using (ContextMenuStrip menu = new ContextMenuStrip())
                    {
                        call(source, "Choices", cell(source, 0), menu, new Func<bool>(delegate { return true; }));
                        check(menu.Items.Count == 2, "Choice count " + type);
                        int previous = combo.SelectedIndex;
                        set(radio, "_mox", true);
                        menu.Items[1].PerformClick();
                        check(combo.SelectedIndex == previous, "Selection during TX " + type);
                        set(radio, "_mox", false);
                        menu.Items[1].PerformClick();
                        check(combo.SelectedIndex == 1, "Selection " + type);
                        call(source, "Press", cell(source, 1));
                        check(((CheckBox)get(radio, "chkVACStereo")).Checked, "VAC stereo");
                        menu.Items[0].PerformClick();
                        check(combo.SelectedIndex == 1, "Stale VAC menu accepted");
                    }
                }
                else if (type == Thetis.MeterType.QUICK_MEMORY)
                {
                    ((TextBox)get(radio, "txtMemoryQuick")).Text = "7.123456";
                    check((string)get(cell(source, 1), "Text") == "7.123456", "Quick memory sync");
                    object pad = get(radio, "ucQuickRecallPad");
                    IList history = (IList)get(pad, "m_lstVFOAFrequencies");
                    object entry = Activator.CreateInstance(pad.GetType().GetNestedType("QuickInfo", _flags));
                    set(entry, "dFrequency", 7.123456);
                    history.Add(entry);
                    using (ContextMenuStrip menu = new ContextMenuStrip())
                    {
                        call(source, "Choices", cell(source, 4), menu, new Func<bool>(delegate { return true; }));
                        check(menu.Items.Count == 1 && menu.Items[0].Text.Contains("123.456"), "Recall history");
                        history.Clear();
                        menu.Items[0].PerformClick();
                        check((int)get(pad, "m_nVFOASelectedIndex") == -1, "Stale recall history");
                    }
                }
                call(setup, "btnControlButtonStyle_Click", get(setup, "btnProfileButtonStyle"), EventArgs.Empty);
                check(((NumericUpDown)get(setup, "nudBandButtons_margin")).Value == 0, "Style leaked " + type);
                ((NumericUpDown)get(setup, "nudBandButtons_margin")).Value = 0.16m;
                ((NumericUpDown)get(setup, "nudBandButtons_radius")).Value = 0.25m;
                SharpDX.RectangleF bounds = (SharpDX.RectangleF)call(renderer, "cellBounds", item, cell(source, 0), 399f);
                MouseEventArgs corner = new MouseEventArgs(MouseButtons.Left, 1, (int)Math.Ceiling(bounds.Left),
                    (int)Math.Ceiling(bounds.Top), 0);
                check((int)call(renderer, "groupPart", item, corner) == -1, "Rounded corner was active " + type);
                check((int)call(renderer, "groupPart", item, mouse((int)bounds.Right + 2)) == -1, "Gap was active " + type);
                call(renderer, "disposeSliderTip");
            }
            call(meter, "RemoveAllMeterTypes", true);
            meters.Remove("controls");
            check((bool)get(source, "_removed") && !(bool)call(meter, "get_HasSliders"), "Detach " + type);
        }
        check(groups == 7, "Missing grouped controls");
        radio.initializing = true;
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        set(radio, "_rx1_step_att_enabled", false);
        for (int i = 0; i < endpoints.Length; i++)
        {
            ((Control)get(radio, endpoints[i])).Dispose();
            set(radio, endpoints[i], originals[i]);
        }
        Console.WriteLine("All seven console groups, rendering, input, mode locks, settings and removal passed");
    }


    private static void legacy(Thetis.Setup setup)
    {
        Radio radio = (Radio)stub(typeof(Radio));
        ((MethodBase)typeof(Form).GetConstructor(Type.EmptyTypes)).Invoke(radio, new object[0]);
        radio.initializing = true;
        set(radio, "_tci_display_stream_in_use", true); // Skip DSP pan and zoom writes.
        set(radio, "m_sCustomTitle", "");
        set(radio, "_isexpanded", true);
        set(radio, "_rx1_dsp_mode", Thetis.DSPMode.USB);
        set(radio, "m_objSetupFormLocker", new object());
        set(radio, "m_frmSetupForm", setup);
        call(radio, "InitializeComponent");
        radio.GrabConsoleSizeBasis();
        Type controller = typeof(Radio).Assembly.GetType("Thetis.LegacyItemController", true);
        controller.GetMethod("Init", _flags).Invoke(null, new object[] { radio });
        controller.GetMethod("Update", _flags).Invoke(null, null);
        set(setup, "console", radio);
        set(setup, "initializing", false);
        set(radio, "rx2_enabled", true);
        set(radio, "_rx2_preamp_present", true);
        Control display = (Control)get(radio, "panelDisplay");
        Control surface = (Control)get(radio, "pnlDisplay");
        Control info = (Control)get(radio, "infoBar");
        Control vfo = (Control)get(radio, "panelVFO");
        Control phone = (Control)get(radio, "panelModeSpecificPhone");
        Rectangle baseline = display.Bounds;
        int vfo_top = vfo.Top;
        int drive = ((Bar)get(radio, "ptbPWR")).Value;
        int original_gap = display.Height - info.Bottom;
        CheckBox pa = (CheckBox)get(setup, "chkLegacyItems_hide_pa"); // MW0LGE(ai)
        check(!pa.Checked && localVisible(radio, "lblPAProfile"), "PA profile should start visible");
        pa.Checked = true;
        check(!localVisible(radio, "lblPAProfile") && localVisible(radio, "comboTXProfile") &&
            display.Bounds == baseline, "PA-only hide affected other controls");
        pa.Checked = false;
        check(localVisible(radio, "lblPAProfile"), "PA profile did not return");
        CheckBox buttons = (CheckBox)get(setup, "chkLegacyItems_hide_mic_comp");
        CheckBox mic = (CheckBox)get(setup, "chkLegacyItems_hide_mic_processing");
        buttons.Checked = true;
        check(localVisible(radio, "ptbMic") && !localVisible(radio, "chkMicMute"), "Old buttons-only setting");
        mic.Checked = true;
        buttons.Checked = false;
        check(!localVisible(radio, "ptbMic") && !localVisible(radio, "chkMicMute"), "Overlapping control groups");
        mic.Checked = false;
        check(localVisible(radio, "ptbMic") && localVisible(radio, "chkMicMute"), "Restore microphone group");

        foreach (Control group in ((Control)get(setup, "tpLegacyItems")).Controls)
        {
            foreach (Control item in group.Controls)
            {
                CheckBox box = item as CheckBox;
                if (box == null) continue;
                check(!box.Checked && group.ClientRectangle.Contains(box.Bounds), "Default or clipped " + box.Name);
                box.Checked = true;
            }
        }
        foreach (string name in new[] { "ptbAF", "ptbPWR", "panelMultiRX", "panelRX2Mixer", "ptbSquelch",
            "chkRX2Squelch", "comboPreamp", "udRX2StepAttData", "btnDisplayZTB", "ptbDisplayPan", "ptbFMMic",
            "ptbVOX", "comboTXProfile", "comboAMTXProfile", "comboFMTXProfile", "comboDigTXProfile",
            "ptbVACRXGain", "ptbVACTXGain", "ptbCWSpeed", "grpCWAPF" })
            check(!localVisible(radio, name), "Still visible " + name);
        Rectangle expanded = display.Bounds;
        CheckBox power = (CheckBox)get(setup, "chkLegacyItems_power_rx2");
        power.Checked = false;
        check(display.Left == baseline.Left && display.Right == expanded.Right, "Left expansion covered Power");
        power.Checked = true;
        CheckBox pan_zoom = (CheckBox)get(setup, "chkLegacyItems_hide_pan_zoom");
        pan_zoom.Checked = false;
        check(original_gap > 0 && display.Height - info.Bottom == original_gap && surface.Bottom == info.Top, "Pan/zoom gap");
        pan_zoom.Checked = true;
        set(radio, "_mox", true);
        set(radio, "m_bATTonTX", true);
        call(radio, "updateAttNudsCombos");
        check(!localVisible(radio, "udTXStepAttData"), "TX re-showed the hidden attenuator");
        set(radio, "_mox", false);
        call(radio, "updateAttNudsCombos");
        check(display.Left < baseline.Left && display.Top < baseline.Top && display.Right > baseline.Right &&
            display.Bottom > baseline.Bottom && surface.Bottom == info.Top && info.Bottom == display.Height,
            "Four-edge expansion and pan/zoom reclaim");
        // MW0LGE(ai) Leave the old settings independent of the additional group options.
        foreach (string name in new[] { "udRIT", "udXIT", "udCWPitch", "grpSemiBreakIn", "udFMOffset",
            "comboFMCTCSS", "grpDIGSampleRate", "grpVACStereo", "ucQuickRecallPad", "labelTS7" })
            check(!localVisible(radio, name), "Group still visible " + name);
        check(pa.Checked && !localVisible(radio, "lblPAProfile"), "PA label still visible");
        pa.Checked = false;
        check(localVisible(radio, "lblPAProfile") && display.Bottom <= ((Control)get(radio, "lblPAProfile")).Top &&
            display.Bottom < expanded.Bottom, "PA label obscured");
        pa.Checked = true;
        check(display.Bounds == expanded && !localVisible(radio, "lblPAProfile"), "PA row not reclaimed");
        foreach (Control item in ((Control)get(setup, "grpLegacyControls")).Controls) ((CheckBox)item).Checked = false;
        check(display.Bottom < expanded.Bottom, "Did not release the bottom strip");
        expanded = display.Bounds;
        check(localVisible(radio, "udRIT") && localVisible(radio, "udXIT") &&
            display.Bottom <= vfo.Top + ((Control)get(radio, "udRIT")).Top &&
            vfo.Bottom <= ((Control)get(radio, "statusStripMain")).Top, "Offset fields obscured");
        CheckBox filters = (CheckBox)get(setup, "chkLegacyItems_filter");
        filters.Checked = false;
        check(display.Right == baseline.Right && display.Bottom <= phone.Top + ((Control)get(radio, "lblTXLow")).Top,
            "TX filter fields obscured");
        filters.Checked = true;
        foreach (Thetis.DSPMode mode in new[] { Thetis.DSPMode.CWU, Thetis.DSPMode.FM, Thetis.DSPMode.DIGU, Thetis.DSPMode.USB })
        {
            set(radio, "_rx1_dsp_mode", mode);
            call(radio, "SelectModeDependentPanel");
            call(radio, "UpdateExpandedDisplay");
            check(mode == Thetis.DSPMode.USB ? display.Bounds == expanded : display.Bottom <= phone.Top, "Mode panel " + mode);
        }

        set(radio, "rx2_enabled", false);
        call(radio, "UpdateExpandedDisplay");
        check(vfo.Top == vfo_top && display.Bottom < expanded.Bottom, "RX2 row still reserved");
        set(radio, "rx2_enabled", true);
        Size original = radio.Size;
        radio.Size = new Size(original.Width + 350, original.Height + 190);
        check(display.Width == expanded.Width + 350 && display.Height == expanded.Height + 190 &&
            surface.Bottom == info.Top && info.Bottom == display.Height, "Resize drift");
        radio.Size = original;
        check(display.Bounds == expanded, "Restore window size");
        // Expanded pan and zoom would normally reconfigure the DSP from the resize event.
        // MW0LGE(ai) Each mode must keep the existing PA label clear, including after a restart of the layout.
        foreach (Control item in ((Control)get(setup, "grpLegacyControls")).Controls) ((CheckBox)item).Checked = true;
        foreach (Thetis.DSPMode mode in new[] { Thetis.DSPMode.FM, Thetis.DSPMode.CWU, Thetis.DSPMode.DIGL, Thetis.DSPMode.USB })
        {
            set(radio, "_rx1_dsp_mode", mode);
            call(radio, "SelectModeDependentPanel");
            call(radio, "UpdateExpandedDisplay");
            check(display.Bottom > expanded.Bottom && !localVisible(radio, "lblPAProfile") &&
                display.Bottom <= ((Control)get(radio, "statusStripMain")).Top,
                "Last row " + mode);
        }
        expanded = display.Bounds;
        surface.Resize -= (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), radio, "pnlDisplay_Resize");
        foreach (bool andromeda in new[] { false, true })
        {
            set(radio, "m_bShowTopControls", !andromeda);
            set(radio, "_showAndromedaTopControls", andromeda);
            radio.CollapseDisplay(false);
            check(display.Height - info.Bottom == original_gap && localVisible(radio, "ptbDisplayPan") &&
                localVisible(radio, "ptbMic") && localVisible(radio, "grpSemiBreakIn") && localVisible(radio, "grpVACStereo") &&
                localVisible(radio, "chkFMCTCSS") && localVisible(radio, "lblPAProfile"), "Collapsed controls inherited expanded visibility");
            radio.initializing = false;
            call(radio, "ExpandDisplay", false);
            radio.initializing = true;
            check(display.Bounds == expanded && info.Bottom == display.Height && !localVisible(radio, "udRIT") &&
                !localVisible(radio, "chkFMCTCSS") && !localVisible(radio, "grpSemiBreakIn"), "Re-expand drift");
        }
        foreach (Control group in ((Control)get(setup, "tpLegacyItems")).Controls)
            foreach (Control item in group.Controls)
                if (item is CheckBox && item.Name != "chkHideLegacyMeters") ((CheckBox)item).Checked = false;
        check(display.Bounds == baseline && display.Height - info.Bottom == original_gap &&
            localVisible(radio, "ptbAF") && localVisible(radio, "ptbVOX") && localVisible(radio, "comboTXProfile"),
            "Original expanded controls or dimensions lost");
        check(((Bar)get(radio, "ptbPWR")).Value == drive, "Visibility changed drive");
        controlGroups(setup, radio); // MW0LGE(ai)
        set(setup, "console", null);
        Console.WriteLine("Grouped visibility, spectrum bounds, modes, RX2, resize and collapse/expand passed");
    }

    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            Application.EnableVisualStyles();
            using (Thetis.Setup setup = new Thetis.Setup(null))
            using (Panel panel = new Panel { Size = new Size(400, 128) })
            {
                Radio radio = consoleStub();
                if (Array.IndexOf(args, "--benchmark") >= 0) benchmark(radio, panel);
                object meter = create("clsMeter", 1, "test", 1f, 1f);
                for (int order = 0; order < 2; order++)
                {
                    object group = create("clsItemGroup");
                    group.GetType().GetProperty("MeterType").SetValue(group, Thetis.MeterType.SLIDER, null);
                    group.GetType().GetProperty("Order").SetValue(group, order, null);
                    object restored = create("clsItemGroup");
                    check((bool)call(restored, "TryParse", group.ToString()), "Stored slider group");
                    call(meter, "AddMeter", Thetis.MeterType.SLIDER, restored);
                }
                call(meter, "Rebuild");
                Type item_type = _manager.GetNestedType("clsMeterItem", _flags).GetNestedType("MeterItemType", _flags);
                object slider = call(meter, "GetMeterItem", Thetis.MeterType.SLIDER, 0, Enum.Parse(item_type, "SLIDER"));
                selectMeter(setup, meter);
                settings(setup, radio, meter, slider);
                object renderer = create("DXRenderer", "test", 2, panel, radio, meter, null);
                input(radio, renderer, meter, slider);
                draw(meter, slider);
                extended(setup, radio, renderer, meter, slider);
                appearance(setup, radio, renderer, meter, panel);
                gestures(setup, radio, renderer, meter, slider, panel);
                call(meter, "RemoveAllMeterTypes", true);
                profiles(setup, radio, renderer, meter, panel);
                mixed(radio);
                // MW0LGE(ai) Keep recording slots isolated from user files and audio devices.
                object recorder = stub(typeof(Thetis.clsAudioRecordPlayback));
                set(recorder, "_sync", new object());
                set(recorder, "_audio_folder", System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test-recordings"));
                set(radio, "_arp", recorder);
                meterShaders(radio, Array.IndexOf(args, "--benchmark") >= 0); // MW0LGE(ai)
                restoredLimits(Thetis.MeterType.WEB_IMAGE, 30, 7200);
                restoredLimits(Thetis.MeterType.SIGNAL_STRENGTH, 15, 5000);
                restoredLimits(Thetis.MeterType.SIGNAL_TEXT, 15, 5000);
                restoredLimits(Thetis.MeterType.MAGIC_EYE, 15, 5000);
                restoredLimits(Thetis.MeterType.CROSS, 15, 5000);
                restoredLimits(Thetis.MeterType.ANANMM, 15, 5000);
                restoredLimits(Thetis.MeterType.ROTATOR, 15, 5000);
                restoredLimits(Thetis.MeterType.DATA_OUT, 100, 5000);
                restoredLimits(Thetis.MeterType.LED, 50, 10000);
                restoredLimits(Thetis.MeterType.VOICE_RECORD_PLAY_BUTTONS, 1, 64);
                Console.WriteLine("Saved container intervals and voice slot limits passed");
                shutdown(meter); // MW0LGE(ai) Run last, after the other meter checks.
                check((int)get(radio, "_slider_bindings") == 0 && call(radio, "GetContainerSlider", 8, 1) == null,
                    "Lingering console binding");
            }
            // MW0LGE(ai) Keep the layout test separate from the slider bindings and live worker.
            using (Thetis.Setup setup = new Thetis.Setup(null)) legacy(setup);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
