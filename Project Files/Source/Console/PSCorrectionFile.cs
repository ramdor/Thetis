/*  PSCorrectionFile.cs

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

// MW0LGE(ai) WDSP 2.2.0
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Thetis
{
    // WDSP queues file operations. Its active flag and sticky error code cannot
    // distinguish a successful restore from the previous correction.
    internal sealed class PSCorrectionFile : IDisposable
    {
        private readonly string destination;
        private readonly double[] expected;
        private readonly string output;
        private readonly FileStream source;
        private readonly int previousError;
        public bool Restoring => source != null;
        public bool Submitted { get; private set; }
        public bool ReadingBack { get; private set; }

        public PSCorrectionFile(string path, bool restore)
        {
            previousError = puresignal.Info[12];
            destination = path;
            output = Path.Combine(restore ? Path.GetTempPath() : Path.GetDirectoryName(path),
                "PS-" + Guid.NewGuid().ToString("N") + ".tmp");
            CheckPath(output);
            if (!restore)
            {
                // Never use a legacy correction or unrelated file as a V2 save target.
                if (File.Exists(path))
                    using (FileStream existing = File.OpenRead(path)) Validate(existing);
                return;
            }
            CheckPath(path);
            source = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            try { expected = Validate(source); }
            catch { source.Dispose(); throw; }
        }

        private static void CheckPath(string path)
        {
            byte[] bytes = Encoding.Default.GetBytes(path);
            if (bytes.Length >= 256 || Encoding.Default.GetString(bytes) != path)
                throw new IOException("Use a shorter path supported by the system code page.");
        }

        public void Submit(int channel)
        {
            if (Submitted) return;
            Submitted = true;
            if (Restoring) puresignal.PSRestoreCorr(channel, destination);
            else ReadBack(channel);
        }

        public void ReadBack(int channel)
        {
            if (ReadingBack) return;
            ReadingBack = true;
            puresignal.PSSaveCorr(channel, output);
        }

        public bool TryFinish()
        {
            if (Submitted && puresignal.Info[12] != previousError && puresignal.Info[12] != 0)
                throw new IOException(puresignal.Info[12] == 2 ? "WDSP could not restore the correction." :
                    "WDSP could not write the correction.");
            if (!ReadingBack || !File.Exists(output)) return false;
            FileStream stream;
            try { stream = File.Open(output, FileMode.Open, FileAccess.Read, FileShare.None); }
            catch (IOException) { return false; } // The native writer is still open.
            double[] actual;
            using (stream) actual = Validate(stream);
            if (Restoring)
            {
                if (actual.Length != expected.Length)
                    throw new InvalidDataException("Correction readback failed.");
                for (int i = 0; i < actual.Length; i++)
                    if (Math.Abs(actual[i] - expected[i]) > 1e-12 * Math.Max(1, Math.Abs(expected[i])))
                        throw new InvalidDataException("The active correction differs from the selected file.");
            }
            else if (File.Exists(destination)) File.Replace(output, destination, null);
            else File.Move(output, destination);
            return true;
        }

        public void Dispose()
        {
            source?.Dispose();
            try { File.Delete(output); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static bool IsFinite(double x) => !double.IsNaN(x) && !double.IsInfinity(x);

        // Matches ReadCorrectionFileV2 in nurbs_spline.c, including its checksum tolerance.
        internal static double[] Validate(Stream stream)
        {
            if (stream.Length > 4 * 1024 * 1024) throw new InvalidDataException("Correction file too large.");
            string[] fields;
            using (StreamReader reader = new StreamReader(stream, Encoding.ASCII, false, 4096, true))
                fields = reader.ReadToEnd().Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int pos = 0;
            List<double> values = new List<double>();
            InvalidDataException invalid = new InvalidDataException("Invalid PureSignal V2 correction. Recalibrate or select a valid file.");
            void Expect(string word)
            {
                if (pos >= fields.Length || fields[pos++] != word) throw invalid;
            }
            int Count(int min, int max)
            {
                if (pos >= fields.Length || !int.TryParse(fields[pos++], NumberStyles.None,
                    CultureInfo.InvariantCulture, out int v) || v < min || v > max) throw invalid;
                values.Add(v);
                return v;
            }
            double Number()
            {
                if (pos >= fields.Length || !double.TryParse(fields[pos++], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double v) || !IsFinite(v)) throw invalid;
                values.Add(v);
                return v;
            }

            Expect("correction_file_version");
            Expect("2");
            double sum = 0;
            foreach (string name in new[] { "MAG", "COS", "SIN" })
            {
                Expect("curve");
                Expect(name);
                Expect("curve_ema_alpha");
                double alpha = Number();
                Expect("curve_ema_alpha_lo");
                double low = Number();
                Expect("curve_ema_x_bnd");
                double boundary = Number();
                Expect("curve_ema_clip");
                double min = Number(), max = Number();
                if (alpha < 0 || alpha > 1 || low < 0 || low > 1 || min >= max) throw invalid;
                Expect("curve_ema_count");
                int count = Count(0, int.MaxValue);
                Expect("curve_ema_warmup");
                sum += alpha + low + boundary + min + max + count + Count(0, int.MaxValue);
                Expect("curve_ema_pts");
                Expect("256");
                for (int i = 0; i < 256; i++) sum += Number();
                Expect("n_branches");
                int branches = Count(1, 16);
                sum += branches;
                bool hasPoints = false;
                for (int b = 0; b < branches; b++)
                {
                    Expect("branch");
                    Count(b, b);
                    Expect("n_pts");
                    int points = Count(0, (fields.Length - pos) / 2);
                    Expect("t_mid");
                    sum += points + Number();
                    // WDSP leaves an empty branch for discarded folds.
                    if (points == 1) throw invalid;
                    double previousX = double.NegativeInfinity;
                    for (int i = 0; i < points; i++)
                    {
                        double x = Number();
                        if (x <= previousX) throw invalid;
                        previousX = x;
                        sum += x + Number();
                        hasPoints = true;
                    }
                }
                if (!hasPoints) throw invalid;
            }
            Expect("checksum");
            if (!IsFinite(sum) || Math.Abs(Number() - sum) > Math.Abs(sum) * 1e-9 + 1e-9 || pos != fields.Length)
                throw invalid;
            return values.ToArray();
        }
    }
}
