/*  Density.hlsl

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

// MW0LGE(ai) Persistent spectrum density. A fresh column contributes only where it was measured.
// The floating point hit map stays on the GPU. Alpha zero adds, non-zero alpha attenuates.
cbuffer Density : register(b0)
{
    float4 pane;     // width, height, number of samples, pixel step
    float4 stamp;    // spread, hit weight, occasional rescale factor, glow
    float4 display;  // exposure / weighted number of spectra, cut-off, opacity, palette row
};

Texture2D<float2> levels : register(t0);
Texture2D<float> hits : register(t1);
Texture2D<float4> ramp : register(t2);
SamplerState linear_clamp : register(s0);

struct Stamp
{
    float4 position : SV_Position;
    nointerpolation float centre : TEXCOORD0;
};

Stamp dpxVS(uint corner : SV_VertexID, uint i : SV_InstanceID)
{
    Stamp v = (Stamp)0;
    float y = levels.Load(int3(i, 0, 0)).x;
    if (!(y >= 0 && y < pane.y)) return v;

    // Nearest sample across a decimated column. Never join two unrelated levels vertically.
    float left = i * pane.w - floor((pane.w - 1) * 0.5);
    float right = i + 1 == (uint)pane.z ? pane.x : left + pane.w;
    float2 p = float2((corner & 1) ? right : left, y + ((corner & 2) ? stamp.x + 1 : -stamp.x));
    v.position = float4(p / pane.xy * float2(2, -2) + float2(-1, 1), 0, 1);
    v.centre = y + 0.5;
    return v;
}

float4 dpxPS(Stamp v) : SV_Target
{
    float weight = saturate(1 - abs(v.position.y - v.centre) / (1 + stamp.x));
    return float4(stamp.y * weight * weight, 0, 0, 0);
}

float4 dpxFadePS() : SV_Target
{
    return float4(0, 0, 0, 1 - stamp.z);
}

float4 dpxColourPS(float4 position : SV_Position) : SV_Target
{
    float density = hits.Load(int3(position.xy, 0)) * display.x - display.y;
    // Optical halo only. The hit map and its decay are unchanged when Glow is toggled.
    float visibility = 1;
    [branch] if (stamp.w != 0)
    {
        float2 uv = position.xy / pane.xy;
        // Four half-texel reads give a symmetric 3 x 3 kernel, including single-pixel hits.
        float2 d = 0.5 / pane.xy;
        float light = hits.SampleLevel(linear_clamp, uv + d, 0)
                    + hits.SampleLevel(linear_clamp, uv - d, 0)
                    + hits.SampleLevel(linear_clamp, uv + float2(d.x, -d.y), 0)
                    + hits.SampleLevel(linear_clamp, uv - float2(d.x, -d.y), 0);
        float halo = (0.25 * light * display.x - display.y) * 0.43;
        if (density < halo)
        {
            visibility = 0.62 + 0.38 * saturate(density / max(halo, 1e-8));
            density = halo;
        }
    }
    if (density <= 0) return 0;
    // Keep infrequent bursts visible alongside a nearly continuous carrier.
    float value = log2(1 + 127 * saturate(density)) / 7;
    float3 colour = ramp.SampleLevel(linear_clamp, float2((0.5 + value * 7) / 8, display.w), 0).rgb;
    float alpha = display.z * visibility * saturate(sqrt(density * 400));
    return float4(colour * alpha, alpha);
}

// MW0LGE(ai) One sample per column of the peak buffer. Lower Y wins in the blend unit.
float dpxPeakPS(float4 position : SV_Position) : SV_Target
{
    return levels.Load(int3((int)position.x, 0, 0)).x;
}
