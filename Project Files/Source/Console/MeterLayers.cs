/*  MeterLayers.cs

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

// MW0LGE(ai) Retained UI layers. Keep the original layout and DirectWrite metrics, including input regions.
namespace Thetis
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using SharpDX;
    using D2D = SharpDX.Direct2D1;
    using ItemType = MeterManager.clsMeterItem.MeterItemType;

    internal static partial class MeterManager
    {
        private partial class DXRenderer
        {
            private sealed partial class MeterShaders
            {
                private struct Stamp
                {
                    internal object Source, State;
                    internal string Text;
                    internal long Value;
                    internal float Level;
                    internal bool Equals(Stamp other)
                    {
                        return Source == other.Source && State == other.State && Value == other.Value &&
                            Level.Equals(other.Level) && Text == other.Text;
                    }
                    internal void Add(int value) { unchecked { Value = Value * 16777619 ^ (uint)value; } }
                    internal void Add(string text) { Add(text?.GetHashCode() ?? 0); }
                    internal void Add(bool value) { Add(value ? 1 : 0); }
                }

                private sealed class CachedItem : IDisposable
                {
                    internal D2D.BitmapRenderTarget Target;
                    internal D2D.Bitmap Bitmap;
                    internal RectangleF Box;
                    internal Stamp Stamp;
                    internal int LastFrame;
                    internal bool Valid, Changing;

                    public void Dispose()
                    {
                        Utilities.Dispose(ref Bitmap);
                        Utilities.Dispose(ref Target);
                    }
                }

                private const int MaxCachePixels = 4194304;
                private readonly Dictionary<clsMeterItem, CachedItem> _cache = new Dictionary<clsMeterItem, CachedItem>();
                private readonly List<clsMeterItem> _expired = new List<clsMeterItem>();
                private CachedItem _drawing;
                private int _frame, _revision, _cache_pixels, _group;
                private bool _all_cached, _power, _mox, _anti_alias;
                private volatile bool _presented;
                private volatile bool _images_dirty;
                private int _seen_images; // MW0LGE(ai) Changes can arrive while a frame is in progress.
                private int _background, _receiver;
                private long _start;
                internal long Frames, Hits, Misses, DrawTicks;
                internal int IdleDelay => Math.Max(1, Math.Min(50, _owner._quickest_update_interval));
                internal float LayerOffset => _drawing == null ? 0 : -_drawing.Box.Y;

                private void disposeLayers()
                {
                    foreach (CachedItem item in _cache.Values) item.Dispose();
                    _cache.Clear();
                    _cache_pixels = 0;
                    _presented = false;
                }

                internal void InvalidateImages() { _images_dirty = true; } // MW0LGE(ai)

                private void beginLayers()
                {
                    int images = System.Threading.Volatile.Read(ref _image_generation);
                    if (_images_dirty || images != _seen_images)
                    {
                        // MW0LGE(ai) Icons are also baked into button, VFO and recorder layers.
                        foreach (CachedItem layer in _cache.Values) layer.Valid = layer.Changing = false;
                        _images_dirty = false;
                        _seen_images = images;
                    }
                    if (_revision != _owner._meter.RenderRevision || _anti_alias != _owner._bAntiAlias)
                    {
                        disposeLayers();
                        foreach (SurfaceLayer layer in _pool) layer.Dispose();
                        _pool.Clear();
                        _pixels = 0;
                        _revision = _owner._meter.RenderRevision;
                        _anti_alias = _owner._bAntiAlias;
                    }
                }

                // Poll only cheap state, at most every 50 ms. A slider edit can wake this immediately.
                internal bool CanSleep()
                {
                    if (!_presented || !_all_cached || _cache.Count == 0) return false;
                    if (_images_dirty || _seen_images != System.Threading.Volatile.Read(ref _image_generation)) return false; // MW0LGE(ai)
                    clsMeter meter = _owner._meter;
                    lock (meter._meterItemsLock)
                    {
                        if (_anti_alias != _owner._bAntiAlias || _receiver != _owner._rx || _revision != meter.RenderRevision || _power != meter.Power || _mox != meter.MOX ||
                            _group != meter.DisplayGroup || _background != _owner._backgroundColour.ToArgb()) return false;
                        foreach (KeyValuePair<clsMeterItem, CachedItem> pair in _cache)
                        {
                            if (!pair.Value.Valid || !stamp(pair.Key, meter, out Stamp current) ||
                                !pair.Value.Stamp.Equals(current)) return false;
                        }
                    }
                    return true;
                }

                internal void Presented(bool ok) { _presented = ok && _all_cached; }

                internal void StartItems(clsMeter meter)
                {
                    _start = Stopwatch.GetTimestamp();
                    beginLayers(); // Inspect layout revisions under the same lock as the items.
                    _frame++;
                    _presented = false;
                    _all_cached = true;
                    _receiver = _owner._rx;
                    _power = meter.Power;
                    _mox = meter.MOX;
                    _group = meter.DisplayGroup;
                    _background = _owner._backgroundColour.ToArgb();
                }

                // The sources publish immutable control snapshots. Active gestures, animation, scripts and
                // scrolling still run the original handlers. Never reuse their in-progress hit rectangles.
                private bool stamp(clsMeterItem item, clsMeter meter, out Stamp key)
                {
                    key = default(Stamp);
                    key.Add(meter.RX);
                    key.Add(meter.MOX);
                    key.Add(meter.Power);
                    key.Add(meter.DisplayGroup);
                    key.Add(item.Disabled);
                    key.Add(item.Visible);
                    key.Add(item.FadeOnRx);
                    key.Add(item.FadeOnTx);
                    key.Add(item.OnlyWhenRX);
                    key.Add(item.OnlyWhenTX);
                    key.Add(item.DisplayGroup);
                    key.Add(item.FadeValue);
                    key.Add(item.DisplayTopLeft.X.GetHashCode());
                    key.Add(item.DisplayTopLeft.Y.GetHashCode());
                    key.Add(item.Size.Width.GetHashCode());
                    key.Add(item.Size.Height.GetHashCode());
                    if (item.MouseEntered) return false;
                    if (item is clsControlRow row)
                    {
                        key.Source = row.Settings;
                        if (row is clsConsoleGroupItem group)
                        {
                            if (_owner._pressed_group == group) return false;
                            key.State = group.Source.Cells;
                            key.Add(group.Source.Lines);
                            return true;
                        }
                        if (row is clsSliderItem slider)
                        {
                            if (_owner._drag_slider == slider) return false;
                            Console.SliderSource source = slider.Source(meter);
                            if (source == null) return true;
                            key.State = source.State;
                            key.Level = source.Level;
                            key.Add(source.ZoomEnabled);
                            key.Add(source.ZoomSelected);
                            key.Add(slider.Available(meter, source));
                        }
                        else
                        {
                            if (_owner._pressed_profile == row) return false;
                            key.Text = meter.TXProfile;
                            key.Add(_owner._console.ContainerTXActive);
                        }
                        return row.FadeValue == (row.Disabled ? 48 : 255);
                    }
                    if (item is clsButtonBox buttons)
                    {
                        if (buttons.ClickHighlight || buttons.DraggingIndex >= 0) return false;
                        clsVoiceRecordPlay voice = buttons as clsVoiceRecordPlay;
                        if (voice != null)
                        {
                            if (voice.IsARPbusy) return false;
                            key.Add(voice.WDSP);
                            key.Add(voice.IsRecordMode);
                        }
                        if (buttons.Dragable) key.State = buttons.MapCopy;
                        key.Add(buttons.Buttons);
                        for (int i = 0; i < buttons.Buttons; i++)
                        {
                            if (voice != null)
                            {
                                if (voice.GetRepeatEnabled(i)) return false;
                                key.Add(voice.GetSlotLocked(i));
                                key.Add(voice.GetCanRepeat(i));
                                key.Add(voice.SlotDuration(i).GetHashCode());
                            }
                            key.Add(buttons.GetVisible(1, i));
                            key.Add(buttons.GetOn(1, i));
                            key.Add(buttons.GetText(1, i));
                            key.Add(buttons.GetFillColour(1, i).ToArgb());
                            key.Add(buttons.GetFontColour(1, i).ToArgb());
                            key.Add(buttons.GetOnColour(1, i).ToArgb());
                            key.Add(buttons.GetOffColour(1, i).ToArgb());
                            key.Add(buttons.GetIconOn(1, i));
                            key.Add(buttons.GetIconOff(1, i));
                        }
                        return true;
                    }
                    switch (item.ItemType)
                    {
                        case ItemType.IMAGE:
                            clsImage image = (clsImage)item;
                            key.Text = image.ImageName;
                            key.Add(image.DarkMode);
                            return true;
                        case ItemType.WEB_IMAGE:
                            clsWebImage web = (clsWebImage)item;
                            key.Source = web.Bitmap;
                            key.Add(web.BitmapGuid.GetHashCode());
                            key.Add(web.FetcherGuid.GetHashCode());
                            return item.FadeValue == 255;
                        case ItemType.SPACER:
                            return item.FadeValue == 255;
                        case ItemType.ROTATOR:
                            clsRotatorItem rotator = (clsRotatorItem)item;
                            if (rotator.MouseButtonDown || _owner._rotator_was_dragging) return false;
                            key.Level = rotator.Value;
                            key.Add((int)rotator.ViewMode);
                            key.Add(rotator.ShowCardinals);
                            key.Add(rotator.BeamWidth.GetHashCode());
                            key.Add(rotator.AllowControl);
                            return true;
                        case ItemType.DIAL_DISPLAY:
                            clsDialDisplay dial = (clsDialDisplay)item;
                            if (dial.Pressed || dial.MouseButtonDown) return false;
                            key.Level = dial.Degrees;
                            key.Add(dial.Accelerate);
                            key.Add(dial.Lock);
                            key.Add(dial.VFOA);
                            key.Add(meter.RX2Enabled);
                            return true;
                        case ItemType.NEEDLE:
                            clsNeedleItem needle = (clsNeedleItem)item;
                            if (needle.Setup || (needle.PeakHold && needle.Shadow)) return false;
                            if (needle.ShowHistory || needle.PeakHold) key.Add(needle.SampleRevision);
                            key.Level = needle.Value;
                            key.Add(needle.MaxPower.GetHashCode());
                            key.Add(IsAboveS9Frequency(_owner._rx)); // MW0LGE(ai)
                            return true;
                        case ItemType.MAGIC_EYE:
                            key.Add(IsAboveS9Frequency(_owner._rx)); // MW0LGE(ai)
                            key.Level = item.Value;
                            return true;
                        case ItemType.SOLID_COLOUR:
                            key.Add(((clsSolidColour)item).Colour.ToArgb());
                            key.Add(item.Visible);
                            return true;
                        case ItemType.FADE_COVER:
                            key.Add(_owner.BackgroundColour.ToArgb());
                            return item.FadeValue == (item.Disabled || (meter.MOX ? item.FadeOnTx : item.FadeOnRx) ? 48 : 255);
                        case ItemType.CLOCK:
                            key.Add((int)(DateTime.Now.Ticks / TimeSpan.TicksPerSecond));
                            return true;
                        case ItemType.TEXT:
                            key.Text = ((clsText)item).Text;
                            key.Add(meter.DisplayGroupText);
                            return true;
                        case ItemType.NEEDLE_SCALE_PWR:
                        case ItemType.H_SCALE:
                        case ItemType.V_SCALE:
                            key.Level = item.MaxPower;
                            key.Add(item.ReadingName);
                            key.Add(_rx1VHForAbove);
                            key.Add(_rx2VHForAbove);
                            return true;
                        case ItemType.WAVE_RECORD:
                            clsWaveRecord wave = (clsWaveRecord)item;
                            if (wave.DraggingIndex >= 0 || wave.ScrollDragging) return false;
                            key.State = wave.EntriesSnapshot;
                            key.Text = wave.ActivePlayFilename;
                            key.Level = wave.ScrollOffset;
                            key.Add(wave.GlobalPlaying);
                            key.Add(wave.GlobalRecording);
                            return true;
                        case ItemType.VFO_DISPLAY:
                            clsVfoDisplay vfo = (clsVfoDisplay)item;
                            if (vfo.MouseButtonDown || vfo.MouseDownLong ||
                                vfo.VFOARenderState != clsVfoDisplay.renderState.VFO ||
                                vfo.VFOBRenderState != clsVfoDisplay.renderState.VFO) return false;
                            key.Add(meter.VfoA.GetHashCode());
                            key.Add(meter.VfoB.GetHashCode());
                            key.Add(meter.VfoSub.GetHashCode());
                            key.Add((int)meter.ModeVfoA);
                            key.Add((int)meter.ModeVfoB);
                            key.Add((int)meter.BandVfoA);
                            key.Add((int)meter.BandVfoASub);
                            key.Add((int)meter.BandVfoB);
                            key.Add(meter.FilterVfoAName);
                            key.Add(meter.FilterVfoBName);
                            key.Add(meter.VFOABandText);
                            key.Add(meter.VFOBBandText);
                            key.Add(meter.VFOALock);
                            key.Add(meter.VFOBLock);
                            key.Add(meter.VFOSync);
                            key.Add(meter.Split);
                            key.Add(meter.QuickSplitEnabled);
                            key.Add(meter.TXVFOb);
                            key.Add(meter.RX2Enabled);
                            key.Add(meter.MultiRxEnabled);
                            key.Add(meter.IsVfoASub);
                            return true;
                        case ItemType.TEXT_OVERLAY:
                            clsTextOverlay overlay = (clsTextOverlay)item;
                            if (overlay.ScrollX != 0 || item.FadeValue != 255) return false;
                            key.Text = meter.MOX ? overlay.ParsedText2 : overlay.ParsedText1;
                            return true;
                        case ItemType.H_BAR:
                            clsBarItem bar = (clsBarItem)item;
                            key.Add((int)bar.Unit);
                            if (bar.PostDrawItem != null)
                            {
                                key.Add(bar.PostDrawItem.Value.GetHashCode());
                                key.Add(bar.PostDrawItem.SampleRevision);
                            }
                            key.Level = bar.Value;
                            key.Add(bar.MaxPower.GetHashCode());
                            if (bar.PeakHold || bar.ShowHistory || bar.ShowPeakValue) key.Add(bar.SampleRevision);
                            key.Add(_rx1VHForAbove);
                            key.Add(_rx2VHForAbove);
                            return true;
                        case ItemType.HISTORY:
                        case ItemType.SIGNAL_TEXT_DISPLAY:
                            key.Add(IsAboveS9Frequency(_owner._rx)); // MW0LGE(ai)
                            if (item.FadeValue != 255 || item.UpdateInterval <= _owner._quickest_update_interval) return false;
                            key.Add(item.SampleRevision);
                            return true;
                    }
                    return false;
                }

                private void composite(CachedItem layer)
                {
                    RectangleF area = layer.Box;
                    area.X -= .5f;
                    area.Y -= .5f;
                    _screen.DrawBitmap(layer.Bitmap, area, 1, D2D.BitmapInterpolationMode.NearestNeighbor);
                }

                // Only the dial markings are cached. Keep the heading, beam, stop and drag logic live.
                internal bool DrawRotatorScale(clsMeterItem item) =>
                    !_cache.TryGetValue(item, out CachedItem layer) || !layer.Valid;

                internal bool Replay(clsMeterItem item, clsMeter meter, bool overlay = false)
                {
                    if (item.ItemType == ItemType.ITEM_GROUP || item.ItemType == ItemType.CLICKBOX ||
                        item.ItemType == ItemType.DATA_OUT) return false;
                    if (item.ItemType == ItemType.TEXT_OVERLAY && !overlay) return false;
                    if (!stamp(item, meter, out Stamp key))
                    {
                        if (_cache.TryGetValue(item, out CachedItem stale)) stale.Valid = stale.Changing = false;
                        _all_cached = false;
                        return false;
                    }
                    if (!_cache.TryGetValue(item, out CachedItem layer))
                    {
                        // Images already have a Direct2D bitmap. Track changes for idle sleep without copying it.
                        if (item.ItemType == ItemType.IMAGE || item.ItemType == ItemType.WEB_IMAGE)
                        {
                            _cache.Add(item, new CachedItem { Valid = true, Stamp = key, LastFrame = _frame });
                            return false;
                        }
                        // Crop by row, allowing for overhanging labels. Scales can extend outside their item.
                        float w = _owner.targetWidth - 1;
                        float pad = Math.Max(6, w * .035f);
                        int y = (int)Math.Max(0, Math.Floor((item.DisplayTopLeft.Y * w - pad) * _scale));
                        int end = (int)Math.Min(_owner.targetHeight, Math.Ceiling(((item.DisplayTopLeft.Y + item.Size.Height) * w + pad) * _scale));
                        if (item.ItemType == ItemType.NEEDLE_SCALE_PWR || item.ItemType == ItemType.NEEDLE ||
                            item.ItemType == ItemType.TEXT_OVERLAY)
                        {
                            y = 0;
                            end = _owner.targetHeight;
                        }
                        int width = _owner.targetWidth;
                        int height = end - y;
                        if (height < 1 || width < 1 || _cache_pixels + (long)width * height > MaxCachePixels)
                        {
                            _all_cached = false;
                            return false;
                        }
                        layer = new CachedItem();
                        _cache.Add(item, layer);
                        layer.Box = new RectangleF(0, y / _scale, width / _scale, height / _scale);
                        layer.Target = new D2D.BitmapRenderTarget(_screen, D2D.CompatibleRenderTargetOptions.None,
                            new Size2F(layer.Box.Width, layer.Box.Height), new Size2(width, height), null);
                        layer.Bitmap = layer.Target.Bitmap;
                        _cache_pixels += width * height;
                    }
                    layer.LastFrame = _frame;
                    if (layer.Target == null)
                    {
                        layer.Stamp = key;
                        layer.Valid = true;
                        return false;
                    }
                    bool rotator = item.ItemType == ItemType.ROTATOR;
                    if (rotator) layer.Stamp.Level = key.Level;
                    if (layer.Valid && layer.Stamp.Equals(key))
                    {
                        Hits++;
                        composite(layer);
                        return !rotator;
                    }
                    // Back-to-back changes go straight to the live layer. Re-cache once the value settles.
                    if ((layer.Valid || layer.Changing) && !layer.Stamp.Equals(key))
                    {
                        layer.Valid = false;
                        layer.Changing = true;
                        layer.Stamp = key;
                        _all_cached = false;
                        return false;
                    }
                    layer.Changing = false;
                    Misses++;
                    layer.Stamp = key;
                    _drawing = layer;
                    _owner._renderTarget = layer.Target;
                    layer.Target.BeginDraw();
                    layer.Target.Transform = Matrix3x2.Translation(.5f, .5f + LayerOffset);
                    layer.Target.AntialiasMode = _screen.AntialiasMode;
                    layer.Target.Clear(new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0, 0));
                    return false;
                }

                internal void FinishItem()
                {
                    Flush();
                    if (_drawing == null) return;
                    CachedItem layer = _drawing;
                    _owner._renderTarget = _screen;
                    _drawing = null;
                    layer.Target.EndDraw();
                    layer.Valid = true;
                    composite(layer);
                }

                internal void CancelLayer()
                {
                    _owner._renderTarget = _screen;
                    if (_drawing != null)
                    {
                        try { _drawing.Target.EndDraw(); } catch (SharpDXException) { }
                        _drawing = null;
                    }
                }

                internal void EndItems()
                {
                    _expired.Clear();
                    foreach (KeyValuePair<clsMeterItem, CachedItem> pair in _cache)
                        if (pair.Value.LastFrame != _frame) _expired.Add(pair.Key);
                    foreach (clsMeterItem item in _expired)
                    {
                        CachedItem layer = _cache[item];
                        if (layer.Target != null) _cache_pixels -= layer.Target.PixelSize.Width * layer.Target.PixelSize.Height;
                        layer.Dispose();
                        _cache.Remove(item);
                    }
                    Frames++;
                    DrawTicks += Stopwatch.GetTimestamp() - _start;
                }
            }
        }
    }
}
