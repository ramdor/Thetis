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
