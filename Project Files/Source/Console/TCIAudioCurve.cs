/*  TCIAudioCurve.cs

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

// MW0LGE(ai) Edit the active desktop curve without replacing a profile or changing its band count.
using System;
using System.Globalization;
using System.Linq;

namespace Thetis
{
    internal sealed class TCIAudioCurve
    {
        internal readonly double[] Frequency, Gain, Weight;
        internal double Global;
        internal bool Hold;
        private string _mode;
        internal bool Weighted => _mode == "weighted"; // MW0LGE(ai)

        internal TCIAudioCurve(double[] frequency, double[] gain, double[] weight, double global,
            bool weighted, bool hold = false)
        {
            Frequency = (double[])frequency.Clone();
            Gain = (double[])gain.Clone();
            Weight = (double[])weight.Clone();
            Global = global;
            Hold = hold;
            _mode = weighted ? "weighted" : "linear";
        }

        internal TCIAudioCurve(int[] values, bool rx, bool post, bool hold = false)
        {
            _mode = "legacy";
            int offset = post ? 11 : 0;
            Global = values[offset];
            Hold = hold;
            Frequency = rx
                ? (values.Length == 4 ? new double[] { 400, 1500, 6000 } :
                    new double[] { 32, 63, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 })
                : values.Skip(values.Length - 10).Select(v => (double)v).ToArray();
            Gain = values.Skip(offset + 1).Take(Frequency.Length).Select(v => (double)v).ToArray();
            Weight = Enumerable.Repeat(1.0, Frequency.Length).ToArray();
        }

        internal void CopyLegacy(int[] values, bool rx, bool post)
        {
            int offset = post ? 11 : 0;
            values[offset] = (int)Global;
            for (int i = 0; i < Gain.Length; i++)
            {
                values[offset + i + 1] = (int)Gain[i];
                if (!rx) values[values.Length - 10 + i] = (int)Frequency[i];
            }
        }

        private static string number(double value, int decimals)
        {
            return Math.Round(value, decimals).ToString(CultureInfo.InvariantCulture);
        }

        public override string ToString()
        {
            string[] fields = new string[3 + 3 * Gain.Length];
            fields[0] = _mode;
            fields[1] = Hold ? "true" : "false";
            fields[2] = number(Global, 1);
            for (int i = 0; i < Gain.Length; i++)
            {
                fields[3 + 3 * i] = number(Frequency[i], 3);
                fields[4 + 3 * i] = number(Gain[i], 1);
                fields[5 + 3 * i] = number(Weight[i], 2);
            }
            return string.Join(",", fields);
        }

        private static bool readNumber(string field, double min, double max, int decimals, ref double value)
        {
            if (!double.TryParse(field, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out double parsed) || !(parsed >= min && parsed <= max) ||
                Math.Round(parsed, decimals) != parsed) return false;
            if (parsed != Math.Round(value, decimals)) value = parsed;
            return true;
        }

        // Validate a private copy in full before touching any controls.
        internal bool TryEdit(string[] args, bool rx, bool cfc, bool post)
        {
            bool legacy = _mode == "legacy";
            int min = cfc && !post ? 0 : !legacy ? -24 : cfc ? -10 : -12;
            int max = !legacy ? (cfc && !post ? 16 : 24) : cfc ? 10 : 15;
            // MW0LGE(ai) Allow the NURBS switch only within the current curve editor.
            if (args.Length != 4 + 3 * Gain.Length ||
                (legacy ? args[1] != "legacy" : args[1] != "linear" && args[1] != "weighted") ||
                !bool.TryParse(args[2], out Hold) || (cfc && Hold) ||
                !readNumber(args[3], legacy && post ? -16 : min, legacy && cfc && !post ? 16 : max,
                    legacy ? 0 : 1, ref Global)) return false;

            for (int i = 0; i < Gain.Length; i++)
            {
                int k = 4 + 3 * i;
                double old_frequency = Frequency[i], old_weight = Weight[i];
                bool fixed_hz = legacy ? rx : i == 0 || i == Gain.Length - 1;
                if (!readNumber(args[k], 0, legacy && cfc ? 10000 : 20000, legacy ? 0 : 3, ref Frequency[i]) ||
                    !readNumber(args[k + 1], min, max, legacy ? 0 : 1, ref Gain[i]) ||
                    !readNumber(args[k + 2], 0.2, 20, 2, ref Weight[i]) ||
                    (fixed_hz && Frequency[i] != old_frequency) ||
                    (args[1] != "weighted" && Weight[i] != old_weight) ||
                    (i > 0 && Math.Round(Frequency[i] - Frequency[i - 1], 3) < (legacy ? 1 : 5)))
                    return false;
            }
            _mode = args[1];
            return true;
        }
    }
}
