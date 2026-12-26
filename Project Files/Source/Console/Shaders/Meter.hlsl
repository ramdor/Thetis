/*  Meter.hlsl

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

// MW0LGE(ai) Container primitives, MiniSpec and circular RX/TX history. Premultiplied BGRA targets.
cbuffer Meter : register(b0)
{
    float4 View;       // origin and size in DIPs
    float4 Options;    // mode, greyscale, fill, active row
    float4 Grid;       // x, y, step, height
    float4 Range;      // grid maximum, pixels/dB, waterfall minimum, reciprocal span
    float4 Trace;
    float4 Fill;
};

Texture2D<float4> Values : register(t0);
Texture2D<float4> Palette : register(t1);
struct Vertex
{
    float4 pos : SV_Position;
    nointerpolation float4 bounds : TEXCOORD0;
    nointerpolation float4 colour : TEXCOORD1;
    nointerpolation float4 kind : TEXCOORD2;
};

float3 attenuate(float3 rgb, float amount)
{
    return lerp(rgb, dot(rgb, float3(.30, .59, .11)).xxx, saturate(amount));
}

Vertex meterVS(uint vertex : SV_VertexID, uint instance : SV_InstanceID)
{
    Vertex v = (Vertex)0;
    float2 uv = float2(vertex & 1, vertex >> 1);
    float2 lo, hi;
    if (Options.x == 2)
    {
        lo = View.xy;
        hi = lo + View.zw;
    }
    else if (Options.x == 1)
    {
        int i = 1 + (instance >> 1);
        float2 a = Values.Load(int3(i-1,0,0)).xy;
        float2 b = Values.Load(int3(i,0,0)).xy;
        float2 end = Grid.xy + float2(i * Grid.z, (Range.x - b.x) * Range.y);
        float2 start = Grid.xy + float2((i-1) * Grid.z, (Range.x - a.x) * Range.y);
        bool line_part = (instance & 1) != 0;
        if (!line_part) start = float2(end.x, Grid.y + Grid.w);
        v.bounds = float4(start, end);
        v.kind = float4(line_part ? 4 : 5, Grid.z, 0, 0);
        v.colour = line_part ? Trace : Fill;
        if (Options.y != 0) v.colour = float4(attenuate(v.colour.rgb, b.y),1);
        if (!line_part && Options.z == 0) v.colour = 0;
        lo = min(start, end) - Grid.z * .5 - 1;
        hi = max(start, end) + Grid.z * .5 + 1;
        if (v.colour.a == 0) hi = lo;
    }
    else
    {
        v.bounds = Values.Load(int3(0,instance,0));
        v.colour = Values.Load(int3(1,instance,0));
        v.kind = Values.Load(int3(2,instance,0));
        float pad = 1.5 + v.kind.y * .5;
        lo = min(v.bounds.xy, v.bounds.zw) - pad;
        hi = max(v.bounds.xy, v.bounds.zw) + pad;
    }
    float2 p = (lerp(lo, hi, uv) - View.xy) / View.zw;
    v.pos = float4(p * float2(2,-2) + float2(-1,1),0,1);
    return v;
}

float4 meterPS(Vertex v) : SV_Target
{
    if (Options.x == 2)
    {
        if (Options.w == 0) return 0;
        float2 bin = Values.Load(int3((int)v.pos.x,0,0)).xy;
        float level = saturate((bin.x - Range.z) * Range.w);
        // Classic custom gradients use 101 discrete entries, rounded down.
        int index = Options.z != 0 ? (int)(level * 100) : (int)(level * 1023 + .5);
        float3 rgb = Palette.Load(int3(index,0,0)).rgb;
        return float4(attenuate(rgb, bin.y * Options.y),1);
    }

    float2 p = View.xy + v.pos.xy * Options.w;
    float2 a = v.bounds.xy, b = v.bounds.zw;
    float2 delta = b-a;
    float2 r = max(abs(delta)*.5, .0001);
    float2 mid = (a+b)*.5;
    float2 t = p-mid;
    float4 colour = v.colour;
    float d;
    if (v.kind.x == 1 || v.kind.x == 4)
    {
        float len = max(length(delta),.0001);
        float2 dir = delta / len;
        float2 q = abs(float2(dot(t,dir), dot(t,float2(dir.y,-dir.x))));
        if (v.kind.x == 4) d = length(float2(max(0,q.x - len*.5),q.y)) - v.kind.y*.5;
        else
        {
            // Flat caps. Integrate both axes at the corners of short history segments.
            float2 halfSize = float2(len, v.kind.y) * .5;
            float2 edge = q - halfSize;
            if (Options.z != 0)
            {
                float2 coverage = saturate(.5 - edge / Options.w) - saturate(.5 - (q + halfSize) / Options.w);
                float alpha = colour.a * coverage.x * coverage.y;
                return float4(colour.rgb * alpha, alpha);
            }
            d = max(edge.x,edge.y);
        }
    }
    else if (v.kind.x == 2 || v.kind.x == 3)
    {
        float2 n = t/r;
        d = (length(n)-1) * min(r.x,r.y);
        if (v.kind.x == 2 && v.kind.y > 0) d = abs(d) - .5*v.kind.y;
        if (v.kind.x == 3)
        {
            float angle = abs(atan2(n.x,n.y));
            float intensity = angle < v.kind.z ? (v.kind.w > 0 ? 1 : .35) : .75;
            if (abs(n.x)/.8 + abs(n.y)/.06 < 1) intensity = .35;
            colour = float4(colour.rgb*intensity,1);
        }
    }
    else
    {
        float2 q = abs(t) - r;
        if (v.kind.x == 5) q.x = abs(t.x)-v.kind.y*.5;
        d = max(q.x,q.y);
    }
    float coverage = v.kind.x >= 4 || Options.z == 0 ? (d <= 0 ? 1 : 0) : saturate(.5 - d / Options.w);
    float alpha = colour.a * coverage;
    return float4(colour.rgb * alpha,alpha);
}
