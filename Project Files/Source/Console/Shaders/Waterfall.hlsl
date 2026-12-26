/*  Waterfall.hlsl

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

// MW0LGE(ai) Colour only the incoming row. Stored rows retain their original palette and AGC.
cbuffer Waterfall : register(b0)
{
    float4 row;        // width, circular origin, decimation, number of bins
    float4 settings;   // low, high, ColorScheme, correction
    float4 low_colour; // RGB, 0..255
};
Texture2D<float> bins : register(t0);
Texture2D<float4> custom : register(t1);

float4 waterfallVS(uint id : SV_VertexID) : SV_Position
{
    return float4(id == 1 ? 3 : -1, id == 2 ? 3 : -1, 0, 1);
}

float4 clearPS() : SV_Target
{
    return float4(0, 0, 0, 1);
}

// LinRad, LinLog and LinAuto use the original reversed channel order.
static const float3 lin[22] = {
    float3(0,0,0), float3(0,0,32), float3(0,0,64), float3(0,0,96),
    float3(0,40,104), float3(0,60,112), float3(0,88,116), float3(0,112,92),
    float3(0,132,80), float3(0,140,20), float3(40,160,0), float3(120,160,0),
    float3(148,140,0), float3(192,132,0), float3(200,112,0), float3(208,88,0),
    float3(232,60,0), float3(252,40,0), float3(252,80,80), float3(252,124,124),
    float3(252,172,172), float3(252,252,252)
};

float3 enhanced(float x)
{
    if (x < 2) return lerp(low_colour.rgb, float3(0,0,255), x * 0.5);
    if (x < 3) return float3(0, (x-2)*255, 255);
    if (x < 4) return float3(0, 255, (4-x)*255);
    if (x < 5) return float3((x-4)*255, 255, 0);
    if (x < 7) return float3(255, (7-x)*127.5, 0);
    if (x < 8) return float3(255, 0, (x-7)*255);
    return float3((1-(x-8)*0.25)*255, (x-8)*127.5, 255);
}

float3 palette(float db)
{
    float range = max(settings.y - settings.x, 0.00001);
    float offset = db - settings.x;
    float f = saturate(offset / range);
    int scheme = (int)settings.z;
    float3 colour = 0;
    if (scheme == 8) colour = custom.Load(int3((int)(f*100), 0, 0)).rgb * 255;
    else if (scheme == 1)
        colour = f >= 1 ? float3(192,124,255) : enhanced(f * 9);
    else if (scheme == 2)
    {
        float p = f * 100;
        float rg = floor(p - 50) * (p < 66 ? 2 : p < 77 ? 3 : p < 88 ? 4 : 5);
        colour = p < 51 ? float3(0,0,floor(p)*5) : float3(rg,rg,255);
        if (p >= 99) colour = 240;
    }
    else if (scheme == 3) colour = f * 255;
    else if (f >= 1) colour = 252;
    else if (f > 0)
    {
        float scaled = (offset + settings.w) / range;
        if (scheme == 4) scaled = log2(max(0.001, 1024 * scaled)) * 0.1;
        colour = lin[clamp((int)(scaled*23), 0, 21)];
    }
    return colour;
}

float4 waterfallPS(float4 position : SV_Position) : SV_Target
{
    int x = (int)position.x - (int)row.y;
    if (x < 0) x += (int)row.x;
    uint bin = min((uint)x / (uint)row.z, (uint)row.w - 1);
    float db = bins.Load(int3(bin, 0, 0));
    return float4(floor(palette(db) + 0.0001) / 255, 1);
}
