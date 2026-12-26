/*  Spectrum.hlsl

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

// MW0LGE(ai) One strip per fill column or trace segment. Coordinates are relative to the pane.
cbuffer Spectrum : register(b0)
{
    float4 pane;       // width, height, points, decimation
    float4 style;      // line width, AA, fill, peak mode (0 off, 1 line, 2 fill)
    float4 peak_colour;
};

Texture2D<float2> levels : register(t0);
Texture2D<float4> colours : register(t1);

struct Vertex
{
    float4 position : SV_Position;
    float2 local : TEXCOORD0;
    nointerpolation float2 extent : TEXCOORD1;
    nointerpolation uint layer : TEXCOORD2;
};

Vertex spectrumVS(uint corner : SV_VertexID, uint instance : SV_InstanceID)
{
    Vertex v = (Vertex)0;
    uint count = (uint)pane.z;
    // Preserve Classic's column order for wide lines, translucent fills and peaks.
    uint layer = instance % 3;
    uint i = instance / 3;
    bool fill = layer == 0 || (layer == 1 && style.w == 2);
    if ((layer == 0 && style.z == 0) || (layer == 1 && style.w == 0) ||
        (!fill && i == 0)) return v;

    float2 y = levels.Load(int3(i, 0, 0));
    float x = i * pane.w + 0.5;
    float2 a, b;
    if (fill)
    {
        a = float2(x, y.x + 0.5);
        b = float2(x, layer == 0 ? pane.y + 0.5 : y.y + 0.5);
    }
    else
    {
        float2 prev = levels.Load(int3(i - 1, 0, 0));
        a = float2(x - pane.w, (layer == 1 ? prev.y : prev.x) + 0.5);
        b = float2(x, (layer == 1 ? y.y : y.x) + 0.5);
        // MW0LGE(ai) Give each aliased vertex to the outgoing segment. Pixel-centre endpoints
        // otherwise fall on two triangle edges and can be rejected by both at a turning point.
        if (style.y == 0)
        {
            float2 bias = normalize(b - a) * (1.0 / 64.0);
            a -= bias;
            b += i + 1 == count ? bias : -bias;
        }
        // Align internal joins of flat runs to pixel boundaries, like Classic's merged segments.
        if (layer == 2 && a.y == b.y && style.y > 0)
        {
            if (i > 1 && levels.Load(int3(i - 2, 0, 0)).x == y.x) a.x += 0.5;
            if (i + 1 < count && levels.Load(int3(i + 1, 0, 0)).x == y.x) b.x += 0.5;
        }
    }

    float len = length(b - a);
    float half_width = (fill ? pane.w : style.x) * 0.5;
    if (len == 0 || half_width <= 0) return v;
    float2 axis = (b - a) / len;
    float2 normal = float2(-axis.y, axis.x);
    float2 extent = float2(len * 0.5, half_width);
    float2 sign_xy = float2(corner & 1, corner >> 1) * 2 - 1;
    float2 local = sign_xy * (extent + style.y * 0.5);
    float2 p = (a + b) * 0.5 + axis * local.x + normal * local.y;
    v.position = float4(p / pane.xy * float2(2, -2) + float2(-1, 1), 0, 1);
    v.local = local;
    v.extent = extent;
    v.layer = layer;
    return v;
}

float4 spectrumPS(Vertex v) : SV_Target
{
    float4 colour = v.layer == 1 ? peak_colour :
        colours.Load(int3((int)v.position.y, v.layer == 2 ? 1 : 0, 0));
    // MW0LGE(ai) Subpixel strips cannot cover more of a pixel than their width.
    float2 coverage = min(2 * v.extent, saturate(v.extent - abs(v.local) + 0.5));
    float alpha = colour.a * (style.y > 0 ? coverage.x * coverage.y : 1);
    return float4(colour.rgb * alpha, alpha);
}

// MW0LGE(ai) Reuse the spectrum geometry with a one-pixel white peak trace, without fill.
float4 dpxLinePS(Vertex v) : SV_Target
{
    float2 coverage = min(2 * v.extent, saturate(v.extent - abs(v.local) + 0.5));
    float alpha = style.y > 0 ? coverage.x * coverage.y : 1;
    return float4(alpha, alpha, alpha, alpha);
}
