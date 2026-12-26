/*  DisplayD3DTiming.cs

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

// MW0LGE(ai) Sample GPU frame time asynchronously only while profiling.
namespace Thetis
{
    using System;
    using SharpDX;
    using SharpDX.Direct3D11;

    partial class Display
    {
        private sealed partial class ShaderRenderer
        {
            private sealed class Sample : IDisposable
            {
                internal Query Clock, Start, Stop;
                internal bool Pending;

                public void Dispose()
                {
                    Utilities.Dispose(ref Clock);
                    Utilities.Dispose(ref Start);
                    Utilities.Dispose(ref Stop);
                }
            }

            private readonly Sample[] _samples = new Sample[6];
            private int _next;
            private Sample _recording;
            private bool _timing_failed;
            internal string Timing { get; private set; } = "D3D11 GPU measuring...";

            private void releaseTiming()
            {
                foreach (Sample sample in _samples) sample?.Dispose();
            }

            internal void BeginTiming()
            {
                if (_timing_failed) return;
                try
                {
                    DeviceContext context = _device.ImmediateContext;
                    Sample slot = _samples[_next];
                    if (slot == null)
                    {
                        _samples[_next] = slot = new Sample();
                        slot.Clock = new Query(_device, new QueryDescription { Type = QueryType.TimestampDisjoint });
                        slot.Start = new Query(_device, new QueryDescription { Type = QueryType.Timestamp });
                        slot.Stop = new Query(_device, new QueryDescription { Type = QueryType.Timestamp });
                    }
                    if (slot.Pending)
                    {
                        const AsynchronousFlags flags = AsynchronousFlags.DoNotFlush;
                        if (!context.GetData(slot.Clock, flags, out QueryDataTimestampDisjoint clock) ||
                            !context.GetData(slot.Start, flags, out long start) ||
                            !context.GetData(slot.Stop, flags, out long stop)) return;
                        if (!clock.Disjoint && clock.Frequency > 0 && stop >= start)
                            Timing = $"D3D11 GPU span {(stop - start) * 1000.0 / clock.Frequency:F2} ms";
                        slot.Pending = false;
                    }
                    context.Begin(slot.Clock);
                    _recording = slot;
                    context.End(slot.Start);
                    _next = (_next + 1) % _samples.Length;
                }
                catch (SharpDXException) { timingUnavailable(); }
            }

            internal void EndTiming()
            {
                Sample slot = _recording;
                if (slot == null) return;
                _recording = null;
                try
                {
                    _device.ImmediateContext.End(slot.Stop);
                    _device.ImmediateContext.End(slot.Clock);
                    slot.Pending = true;
                }
                catch (SharpDXException) { timingUnavailable(); }
            }

            private void timingUnavailable()
            {
                _timing_failed = true;
                Timing = "D3D11 GPU timing unavailable";
            }
        }
    }
}
