/*  vacroute.h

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

// MW0LGE(ai) Source order is shared with VacRouter.cs.
#pragma once
enum vac_source
{
	VAC_MAIN, VAC_SUB, VAC_RX2, VAC_MON, VAC_MIC, VAC_TX, VAC_SPEAKERS, VAC_CW,
	VAC_IQ1, VAC_IQ2, VAC_SOURCES
};

extern volatile LONG vac_sources[VAC_SOURCES];
extern volatile LONG vac_matrix;
extern volatile LONG vac_inputs;
extern volatile LONG vac_tx;
extern volatile LONG vac_bypass;

void vac_feed(int source, int size, double* data);
void vac_pair(int first, int second, int size, double* a, double* b);
void vac_refresh(void);
void vac_adjust(int id, int setting, double value);
int vac_control_flag(int id, int* flag); // MW0LGE(ai)
int vac_diagnostics(int id, int* under, int* over, double* var, int* ring, int* fill, int reset);
void vac_shutdown(void);
void vac_input(int selected, int size, double* data);
void vac_callback(int id, double* input, double* output, int size);
void vac_detach(int id);
#define VAC_FEED(source, size, data) do { if (vac_sources[source]) vac_feed(source, size, data); } while (0)
