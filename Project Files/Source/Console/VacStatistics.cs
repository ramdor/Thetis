/*  VacStatistics.cs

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

// MW0LGE(ai) VAC statistics and live timing.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Thetis
{
    internal sealed partial class VacStatistics : Form
    {
        public VacStatistics()
        {
            InitializeComponent();
        }

        internal VacStatistics(Setup setup, int id) : this()
        {
            Icon = setup.Icon;
            Text = "VAC" + (id + 1) + " statistics";
            // MW0LGE(ai) Keep unavailable readings distinct from a measured zero.
            table.CellFormatting += (s, e) =>
            {
                if (e.Value as string != "-") return;
                e.CellStyle.BackColor = SystemColors.Control;
                e.CellStyle.ForeColor = SystemColors.GrayText;
            };
            // MW0LGE(ai) Keep the source visible and scroll instead of squeezing the readings.
            table.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            int number_width = TextRenderer.MeasureText("0000000000", table.Font).Width + 6;
            foreach (DataGridViewColumn column in table.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                int heading_width = TextRenderer.MeasureText(column.HeaderText, table.Font).Width + 16;
                column.MinimumWidth = Math.Max(heading_width, number_width);
                if (column.Index != 0) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            table.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            table.Columns[0].Frozen = true;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            table.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            table.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // MW0LGE(ai) Fixed headings and separate values avoid repainting the whole banner.
            const int fields = 5;
            Label[] titles = { lblDriverInput, lblDriverOutput, lblCallbackCPU, lblMaxGap, lblLate, lblDriverUnderflows, lblDriverOverflows, lblRoutingReadMisses, lblRoutingWriteMisses, lblStream };
            Label[] values = { lblDriverInputValue, lblDriverOutputValue, lblCallbackCPUValue, lblMaxGapValue, lblLateValue, lblDriverUnderflowsValue, lblDriverOverflowsValue, lblRoutingReadMissesValue, lblRoutingWriteMissesValue, lblStreamValue };
            string[] tips = { "Delay reported by the driver for audio coming into Thetis, in milliseconds.\nA dash means this direction is unused or the reading is unavailable.",
                "Delay reported by the driver for audio leaving Thetis, in milliseconds.\nA dash means this direction is unused or the reading is unavailable.",
                "Percentage of the time available for each audio block that is spent processing it.\nAt 100% there is no time to spare. This is for this VAC only.",
                "Longest time between the starts of two audio calls, in milliseconds, since opening or reset.\nSome drivers send blocks in batches, so a long gap alone can be normal.",
                "How often processing a block took longer than the audio in it lasts.\nIf this keeps rising, you may hear clicks or gaps.",
                "How often the driver reported too little audio on input or output. Zero means none reported.",
                "How often the driver reported excess audio on input or output. Zero means none reported.",
                "How often Thetis could not read routed audio in time. A dash means this cable has no routing counters.",
                "How often Thetis could not write routed audio in time. A dash means this cable has no routing counters.",
                "Running means the driver is responding. Stopped means it stopped responding. Closed means no device is open." };
            int field_width = TextRenderer.MeasureText("9999.99 ms", values[0].Font).Width + 10;
            int title_width = field_width;
            for (int i = 0; i < titles.Length; ++i)
            {
                title_width = Math.Max(title_width, TextRenderer.MeasureText(titles[i].Text, Font).Width + 10);
                help.SetToolTip(titles[i], tips[i]);
                help.SetToolTip(values[i], tips[i]);
            }
            // MW0LGE(ai) Let the longer counter headings wrap at the original narrow window sizes.
            int normal_height = header.Height;
            header.Resize += (s, e) =>
            {
                bool wrap = header.ClientSize.Width < title_width * fields;
                if (wrap == (header.RowStyles[2].Height > 1)) return;
                header.RowStyles[2].Height = wrap ? 2 : 1;
                header.Height = normal_height + (wrap ? Font.Height + 5 : 0);
            };
            MinimumSize = new Size(field_width * fields + Width - ClientSize.Width, normal_height + 180);

            // MW0LGE(ai) Keep the original counters usable with earlier ChannelMaster 1.05 builds.
            bool timing = VacRouter.HasVacTiming();
            if (!timing)
                for (int i = colRingMs.Index; i < table.Columns.Count; ++i) table.Columns[i].Visible = false;
            // MW0LGE(ai) Advise from the readings already fetched for this window, with no extra polling.
            help.SetToolTip(advice, "Advice follows changes in the counters. Choose Optimise on VAC routing to test this cable.");
            MinimumSize = new Size(MinimumSize.Width, MinimumSize.Height + advice.Height);
            VacReading previous = null;
            int hold = 0;
            double[] ms = new double[3];
            List<object[]> rows = new List<object[]>();
            string time(double value) => value >= 0 && !double.IsInfinity(value) ? value.ToString("F2") : "-";
            Action<bool> update = reset =>
            {
                int clear = reset ? 1 : 0;
                rows.Clear();
                VacReading reading = new VacReading();
                bool running, stopped;
                double input_ms = -1, output_ms = -1, load = 0, gap_ms = 0;
                int active, missed, dropped, late = 0;
                int? missed_reads = null, missed_writes = null;
                lock (VacRouter.Sync)
                {
                    active = VacRouter.VacDriverStats(id, out missed, out dropped, clear);
                    stopped = active == 0;
                    reading.Driver = missed + dropped;
                    running = timing
                        ? VacRouter.VacStreamTiming(id, out input_ms, out output_ms, out load, out gap_ms, out late, clear) != 0
                        : active >= 0;
                    // -3 is the original VAC1/2 output, -2 routing misses and -1 the cable input.
                    for (int j = timing ? -3 : -2; running && j < VacRouter.Sources.Length; ++j)
                    {
                        int under, over, ring, fill, drops, partner;
                        double ratio;
                        int found = timing
                            ? VacRouter.VacRouteTiming(id, j, out under, out over, out ratio, out ring, out fill, out drops, out partner, clear, ms)
                            : VacRouter.VacRouteStatsGroup(id, j, out under, out over, out ratio, out ring, out fill, out drops, out partner, clear);
                        if (found == 0) continue;
                        reading.Add(j, under, over, drops, ratio, ring, fill, ms[0]);
                        if (j == -2)
                        {
                            missed_reads = under;
                            missed_writes = over;
                            continue;
                        }
                        string source = j == -3 ? "Output" : j == -1 ? "Input" : VacRouter.Sources[j];
                        if (partner >= 0) source += Environment.NewLine + "+ " + VacRouter.Sources[partner];
                        // MW0LGE(ai) Count the current queue once. Omit incomplete readings and round only for display.
                        double buffered = !timing || ms[0] < 0 || (j >= 0 && ms[1] < 0) ? -1 : ms[0] + Math.Max(0, ms[1]);
                        double driver = j == -1 ? input_ms : output_ms;
                        string total = !stopped && buffered >= 0 && driver >= 0 ? time(buffered + driver) : "-";
                        rows.Add(new object[] { source, under, over, j < 0 ? "-" : (object)drops, ratio.ToString("F7"), fill, ring,
                            time(ms[0]), time(ms[1]), time(ms[2]), time(buffered), total });
                    }
                }

                reading.Late = late;
                reading.Load = load;
                if (!running || stopped)
                {
                    advice.Text = stopped ? "The driver has stopped responding. Check the device and re-enable the cable."
                        : "Enable this VAC and start the radio to see live recommendations.";
                    previous = null;
                }
                else
                {
                    if (reset) previous = null;
                    if (previous == null || previous.Mask != reading.Mask || hold <= 0 ||
                        reading.Driver > previous.Driver || reading.Routing > previous.Routing || reading.Late > previous.Late ||
                        reading.Drops > previous.Drops || reading.Under > previous.Under || reading.Over > previous.Over)
                    {
                        advice.Text = reading.Advice(previous);
                        hold = previous == null ? 0 : 12;
                    }
                    else --hold;
                    previous = reading;
                }

                // MW0LGE(ai) Refresh in place outside the audio control lock. Keep selection and scroll position.
                // MW0LGE(ai) Cable-wide counters belong above the individual buffers, even with older drivers.
                string[] readings = { input_ms < 0 ? "-" : $"{input_ms:F2} ms", output_ms < 0 ? "-" : $"{output_ms:F2} ms",
                    $"{load:F1}%", $"{gap_ms:F2} ms", late.ToString(),
                    active < 0 ? "-" : missed.ToString(), active < 0 ? "-" : dropped.ToString(),
                    missed_reads?.ToString() ?? "-", missed_writes?.ToString() ?? "-",
                    stopped ? "Stopped" : running ? "Running" : "Closed" };
                for (int i = 0; i < values.Length; ++i)
                {
                    string text = i < fields && (!running || !timing || stopped) ? "-" : readings[i];
                    if (values[i].Text == text) continue;
                    values[i].Text = text;
                    values[i].ForeColor = text == "-" ? SystemColors.GrayText : SystemColors.ControlText;
                }
                string status = stopped ? "The driver stopped responding. Last available counters shown."
                    : !running ? "No open audio stream." : timing
                    ? "Total ms includes driver, ring and queue. A + marks shared counters."
                    : "Timings unavailable. See the VAC1 and VAC2 tabs for standard counters.";
                if (note.Text != status)
                {
                    note.Text = status;
                    help.SetToolTip(note, stopped ? "Check the device connection and re-enable this VAC." : !running ? "Readings appear when this VAC has an open audio stream. Check that the cable is enabled and the radio is on."
                        : timing ? "Hover over any reading for help. A + means both sources use the same buffer, so count that row only once."
                        : "This version of ChannelMaster does not report timings. A dash means the reading is unavailable.");
                }
                while (table.Rows.Count > rows.Count) table.Rows.RemoveAt(table.Rows.Count - 1);
                for (int i = 0; i < rows.Count; ++i)
                {
                    // MW0LGE(ai) Only set cell help when the row is new or changes source.
                    bool new_source = i == table.Rows.Count || !Equals(table.Rows[i].Cells[0].Value, rows[i][0]);
                    if (i == table.Rows.Count) table.Rows.Add(rows[i]);
                    else
                    {
                        DataGridViewCellCollection cells = table.Rows[i].Cells;
                        for (int j = 0; j < cells.Count; ++j)
                        {
                            object value = j < rows[i].Length ? rows[i][j] : null;
                            if (!Equals(cells[j].Value, value)) cells[j].Value = value;
                        }
                    }
                    if (new_source) setStatisticsTips(table.Rows[i]);
                }
            };
            reset_button.Click += (s, e) => update(true);
            help.SetToolTip(reset_button, "Start counting errors and measuring peaks again.\nAudio keeps flowing. Your settings and the audio already buffered stay as they are.");
            Common.DoubleBufferAll(this, true);
            _timer.Tick += (s, e) => update(false);
            update(false);
            _timer.Start();
        }

        // MW0LGE(ai) Only individual buffers appear in the grid.
        private void setStatisticsTips(DataGridViewRow row)
        {
            DataGridViewCellCollection cells = row.Cells;
            string source = (string)cells[colSource.Index].Value;
            foreach (DataGridViewCell cell in cells) cell.ToolTipText = cell.OwningColumn.ToolTipText;
            cells[colUnderflows.Index].ToolTipText = "Times the ring buffer had too little audio for the next block. This can cause a gap.";
            cells[colOverflows.Index].ToolTipText = "Times the ring buffer filled up and lost audio. Queue drops are counted separately.";
            if (source == "Input" || source == "Output")
            {
                cells[colSource.Index].ToolTipText = source == "Input" ? "Audio coming from the VAC device into Thetis for transmission."
                    : "Audio or IQ data going from Thetis to the VAC device using standard VAC1 or VAC2 settings.";
                cells[colQueueDrops.Index].ToolTipText = cells[colQueueMs.Index].ToolTipText = cells[colPeakMs.Index].ToolTipText =
                    "This path uses the ring buffer only. It has no separate queue.";
                cells[colBufferedMs.Index].ToolTipText = "This path has no queue, so the buffered time is the ring time alone, in milliseconds.";
                cells[colTotalMs.Index].ToolTipText = source == "Input" ? "Input driver delay plus the time in the input ring buffer."
                    : "Output driver delay plus the time in the output ring buffer.";
            }
            else
                cells[colSource.Index].ToolTipText = source.Contains("+") ? "These sources go to the VAC device together. They share one buffer and one set of counters."
                    : "This source goes from Thetis to the VAC device. The readings show how smoothly it is flowing.";
        }
    }
}
