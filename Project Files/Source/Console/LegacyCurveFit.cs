/*  LegacyCurveFit.cs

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

// MW0LGE(ai) Fit the WDSP 1.29 response when reading a Q-based profile.
// Only the editable copy changes. The profile getters retain the original compressed data.
using System;
using System.Collections.Generic;
using System.Linq;
using Point = Thetis.ucParametricEq.EqJsonPoint;
using Profile = Thetis.ucParametricEq.EqJsonState;

namespace Thetis
{
    internal sealed class LegacyCurveFit
    {
        private const double _spacing = 5.0;
        private const double _tolerance = 0.1;
        private readonly double[] _hz;
        private readonly double[][] _target;
        private readonly int _stride;
        private readonly int _count;
        private readonly double[] _knots;
        private readonly double[] _basis = new double[4];
        private readonly double[] _gradient = new double[12];
        private readonly int[] _index = new int[12];
        private readonly double[] _matrix, _rhs;

        internal static void Convert(double bin_hz, params Profile[] profiles)
        {
            Profile first = profiles[0];
            int bands = first.BandCount;
            if (!first.ParametricEQ || (bands != 5 && bands != 10 && bands != 18) ||
                first.FrequencyMaxHz - first.FrequencyMinHz < 1000 ||
                profiles.Any(c => c.Points.Any(p => p.Weight.HasValue || !p.LegacyQ.HasValue))) return;

            // Sample the original band centres as well as the space between them, including narrow peaks.
            double low = first.FrequencyMinHz, high = first.FrequencyMaxHz;
            int steps = Math.Max(256, (int)Math.Ceiling((high - low) / 10));
            double[] hz = Enumerable.Range(1, steps - 1).Select(i => low + i * (high - low) / steps)
                .Concat(first.Points.Select(p => p.FrequencyHz)).Distinct().OrderBy(x => x).ToArray();
            double[][] targets = profiles.Select(c => response(c, hz, bin_hz, profiles.Length == 2)).ToArray();
            double[] best = null;
            double best_score = double.MaxValue, peak = double.MaxValue;
            foreach (int count in new[] { 5, 10, 18 })
            {
                if (count < bands) continue;
                LegacyCurveFit fit = new LegacyCurveFit(count, hz, targets);
                if (count == bands)
                {
                    // Include the unit-weight import as a baseline. Flat profiles need no changes.
                    double[] original = fit.initial(profiles);
                    fit.consider(original, ref best, ref best_score, ref peak);
                    if (peak <= _tolerance) break;
                }
                fit.refine(fit.initial(null), ref best, ref best_score, ref peak);
                if (peak <= _tolerance) break;

                // At the point limit give the largest residuals extra weight. Keep this
                // pass only if it improves the same rounded score as the first pass.
                if (count == 18 && best != null && best.Length == fit._rhs.Length)
                    fit.refine((double[])best.Clone(), ref best, ref best_score, ref peak, 300);
            }

            if (best == null) return;
            int stride = 1 + 2 * profiles.Length;
            for (int k = 0; k < profiles.Length; k++)
            {
                List<Point> points = new List<Point>();
                for (int i = 0; i < best.Length; i += stride)
                    points.Add(new Point { FrequencyHz = best[i], GainDb = best[i + 1 + 2 * k], Weight = best[i + 2 + 2 * k] });
                profiles[k].Points = points;
                profiles[k].BandCount = points.Count;
            }
        }

        // The local 1.29 eq_impulse and calc_comp summed Gaussian bands in dB.
        // CFC applied the tail normalisation twice. Global gains are separate in both engines.
        private static double[] response(Profile curve, double[] hz, double bin_hz, bool cfc)
        {
            double mix = cfc ? 0.08 : 0.15;
            double tail = cfc ? mix / (1 + mix) : mix;
            double[] db = new double[hz.Length];
            foreach (Point p in curve.Points)
            {
                if (p.GainDb == 0) continue;
                double width = Math.Max(2 * bin_hz, 1000.0 / p.LegacyQ.Value);
                double factor = -4 * Math.Log(2) / (width * width);
                for (int i = 0; i < hz.Length; i++)
                {
                    double offset = hz[i] - p.FrequencyHz;
                    double exponent = factor * offset * offset;
                    db[i] += p.GainDb * (Math.Exp(exponent) + tail * Math.Exp(exponent / 6.25)) / (1 + mix);
                }
            }
            return db;
        }

        private LegacyCurveFit(int count, double[] hz, double[][] target)
        {
            _count = count;
            _hz = hz;
            _target = target;
            // Each control point has one frequency and a gain/weight pair per curve.
            _stride = 1 + 2 * target.Length;
            _knots = new double[count + 4];
            int size = count * _stride;
            _matrix = new double[size * size];
            _rhs = new double[size];
        }

        // Start with both ends. Split the interval with the largest error on either curve.
        private double[] initial(Profile[] original)
        {
            List<int> indices = new List<int> { 0, _hz.Length - 1 };
            while (original == null && indices.Count < _count)
            {
                double worst = -1;
                int next = 0;
                for (int j = 1; j < indices.Count; j++)
                {
                    int a = indices[j - 1], b = indices[j];
                    for (int i = a + 1; i < b; i++)
                    {
                        double gap = Math.Min(_hz[i] - _hz[a], _hz[b] - _hz[i]);
                        if (gap < _spacing) continue;
                        double t = (_hz[i] - _hz[a]) / (_hz[b] - _hz[a]);
                        foreach (double[] db in _target)
                        {
                            double error = Math.Abs(db[i] - db[a] - t * (db[b] - db[a])) + gap * 1e-6;
                            if (error > worst) { worst = error; next = i; }
                        }
                    }
                }
                indices.Insert(~indices.BinarySearch(next), next);
            }
            double[] p = new double[_rhs.Length];
            for (int i = 0; i < _count; i++)
            {
                int j = i * _stride;
                p[j] = original == null ? _hz[indices[i]] : original[0].Points[i].FrequencyHz;
                for (int k = 0; k < _target.Length; k++)
                {
                    p[j + 1 + 2 * k] = original == null ? _target[k][indices[i]] : original[k].Points[i].GainDb;
                    p[j + 2 + 2 * k] = 1;
                }
            }
            constrain(p, false);
            return p;
        }

        private void constrain(double[] p, bool round)
        {
            double last = _hz[_hz.Length - 1];
            for (int i = 0; i < _count; i++)
            {
                int j = i * _stride;
                if (i > 0 && i < _count - 1)
                {
                    p[j] = Math.Max(p[j - _stride] + _spacing, Math.Min(last - (_count - i - 1) * _spacing, p[j]));
                    if (round) p[j] = Math.Round(p[j], 3);
                }
                for (int k = 0; k < _target.Length; k++)
                {
                    int g = j + 1 + 2 * k;
                    bool comp = _target.Length == 2 && k == 0;
                    p[g] = Math.Max(comp ? 0 : -24, Math.Min(comp ? 16 : 24, p[g]));
                    p[g + 1] = Math.Max(0.2, Math.Min(20, p[g + 1]));
                    if (round)
                    {
                        p[g] = Math.Round(p[g], 1);
                        p[g + 1] = Math.Round(p[g + 1], 2);
                    }
                }
            }
        }

        // WDSP Ucalc method 0. The spline parameter is not frequency; invert the
        // weighted X coordinate before computing the error at each frequency.
        private double evaluate(double[] p, bool equations, out double peak, double bias = 0)
        {
            if (equations)
            {
                Array.Clear(_matrix, 0, _matrix.Length);
                Array.Clear(_rhs, 0, _rhs.Length);
            }
            int spans = _count - 3;
            for (int i = 0; i < _knots.Length; i++)
            {
                double pos = Math.Max(0, Math.Min(spans, i - 3)) * (double)(_count - 1) / spans;
                int j = Math.Min((int)pos, _count - 2);
                _knots[i] = p[j * _stride] + (pos - j) * (p[(j + 1) * _stride] - p[j * _stride]);
            }

            peak = 0;
            double total = 0;
            for (int k = 0; k < _target.Length; k++)
            {
                int gain = 1 + 2 * k;
                double u = _hz[0], velocity = 1;
                for (int i = 0; i < _hz.Length; i++)
                {
                    double x = _hz[i], y = 0, slope = 0;
                    double left = u, right = _knots[_count];
                    int start = 0;
                    if (i > 0) u = Math.Min(right, left + (x - _hz[i - 1]) / velocity);
                    for (int iteration = 0; iteration < 24; iteration++)
                    {
                        int span = 3;
                        while (span < _count - 1 && u >= _knots[span + 1]) span++;
                        start = (span - 3) * _stride;
                        // Cubic derivatives use the three quadratic basis functions.
                        ucParametricEq.SplineBasis(_knots, span, 2, u, _basis);
                        double dx = 0, dy = 0, dw = 0;
                        for (int j = 0; j < 3; j++)
                        {
                            int a = start + j * _stride, b = a + _stride;
                            double f = 3 * _basis[j] / (_knots[span + j + 1] - _knots[span + j - 2]);
                            double wa = f * p[a + gain + 1], wb = f * p[b + gain + 1];
                            dx += wb * p[b] - wa * p[a];
                            dy += wb * p[b + gain] - wa * p[a + gain];
                            dw += wb - wa;
                        }
                        ucParametricEq.SplineBasis(_knots, span, 3, u, _basis);
                        double sum = 0, offset = 0;
                        y = 0;
                        for (int j = 0; j < 4; j++)
                        {
                            int a = start + j * _stride;
                            double w = _basis[j] *= p[a + gain + 1];
                            sum += w;
                            offset += w * (p[a] - x);
                            y += w * p[a + gain];
                        }
                        y /= sum;
                        velocity = Math.Max(1e-10, (dx - (x + offset / sum) * dw) / sum);
                        slope = (dy - y * dw) / (sum * velocity);
                        if (Math.Abs(offset) <= 1e-6 * sum || iteration == 23)
                        {
                            for (int j = 0; j < 4; j++) _basis[j] /= sum;
                            break;
                        }
                        if (offset < 0) left = u; else right = u;
                        double next = u - offset / (sum * velocity);
                        u = next > left && next < right ? next : (left + right) / 2;
                    }

                    double error = _target[k][i] - y;
                    // End gains can extend outside the graph. Include their error in the fit.
                    double importance = (i == 0 || i == _hz.Length - 1) ? 8 : 1;
                    double penalty = bias * error * error;
                    total += importance * error * error * (1 + 0.5 * penalty);
                    peak = Math.Max(peak, Math.Abs(error));
                    if (!equations) continue;
                    // Local Jacobian at fixed Hz. Rebuild the knots and check the actual
                    // response after each trial step before accepting a frequency move.
                    for (int j = 0; j < 4; j++)
                    {
                        int a = start + j * _stride, g = a + gain;
                        _index[3 * j] = a;
                        _index[3 * j + 1] = g;
                        _index[3 * j + 2] = g + 1;
                        double b = _basis[j];
                        _gradient[3 * j] = a == 0 || a == p.Length - _stride ? 0 : -slope * b;
                        _gradient[3 * j + 1] = b;
                        _gradient[3 * j + 2] = b * (p[g] - y - slope * (p[a] - x)) / p[g + 1];
                    }
                    for (int j = 0; j < 12; j++)
                    {
                        int row = _index[j] * p.Length;
                        double factor = importance * _gradient[j] * (1 + penalty);
                        _rhs[_index[j]] += factor * error;
                        for (int m = 0; m <= j; m++)
                            _matrix[row + _index[m]] += factor * _gradient[m];
                    }
                }
            }
            return total;
        }

        // Damped least squares. Only four adjacent control points contribute to each
        // sample, so the Cholesky factor has the same narrow band as the normal matrix.
        private void solve(double damping)
        {
            int n = _rhs.Length, width = 4 * _stride - 1;
            for (int i = 0; i < n; i++)
            {
                int row = i * n, first = Math.Max(0, i - width);
                _matrix[row + i] += damping * (_matrix[row + i] + (i % _stride == 0 ? 1e-5 : 0.01));
                for (int j = first; j <= i; j++)
                {
                    double v = _matrix[row + j];
                    for (int k = first; k < j; k++) v -= _matrix[row + k] * _matrix[j * n + k];
                    if (j == i) _matrix[row + i] = Math.Sqrt(v);
                    else
                    {
                        _matrix[row + j] = v / _matrix[j * n + j];
                        _rhs[i] -= _matrix[row + j] * _rhs[j];
                    }
                }
                _rhs[i] /= _matrix[row + i];
            }
            for (int i = n - 1; i >= 0; i--)
            {
                for (int j = i + 1; j <= Math.Min(n - 1, i + width); j++)
                    _rhs[i] -= _matrix[j * n + i] * _rhs[j];
                _rhs[i] /= _matrix[i * n + i];
            }
        }

        // Score the values the editor will actually save, including rounding and peak error.
        private void consider(double[] p, ref double[] best, ref double best_score, ref double best_peak)
        {
            double[] rounded = (double[])p.Clone();
            constrain(rounded, true);
            double sum = evaluate(rounded, false, out double peak);
            double score = sum / (_hz.Length * _target.Length) + 0.04 * peak * peak;
            if (score < best_score)
            {
                best = rounded;
                best_score = score;
                best_peak = peak;
            }
        }

        private void refine(double[] p, ref double[] best, ref double best_score, ref double best_peak, double bias = 0)
        {
            double damping = 0.1;
            double[] trial = new double[p.Length];
            for (int step = 0; step < 28 && damping < 10000; step++)
            {
                double cost = evaluate(p, true, out double peak, bias);
                if (peak < 0.05) break;
                solve(damping);
                for (int j = 0; j < p.Length; j++) trial[j] = p[j] + _rhs[j];
                constrain(trial, false);
                if (evaluate(trial, false, out _, bias) < cost)
                {
                    double[] old = p;
                    p = trial;
                    trial = old;
                    damping = Math.Max(0.0001, damping * 0.5);
                }
                else damping *= 5;
            }
            consider(p, ref best, ref best_score, ref best_peak);
        }
    }
}
