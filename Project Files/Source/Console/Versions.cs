/*  Versions.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2020-2026 Richard Samphire MW0LGE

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
// MW0LGE(ai) Licence header

// ideas from https://www.dmcinfo.com/latest-thinking/blog/id/5578/sharing-enums-and-constants-between-a-c-and-c-project

#if WIN32 
    // removes public keyword
    #define public    
#else
    // C# code
    using System;
    namespace Thetis
    {
        public class Versions
        {
            //... C# Specific class code
#endif
        // c# & c

        // Version numbers always contain exactly three digits to the right of the decimal point.
        // For easy comparison with expected version values, the value returned by this function is
        //    version_number * 1000.  E.g., Version 1.899 will return 1899.

        public const int _CMASTER_VERSION = 1050; // MW0LGE(ai)
        public const int _CMASTER_ASIO_VERSION = 1020;
        public const int _WDSP_VERSION = 2200; // MW0LGE(ai) WDSP 2.2.0
        public const int _PORTAUDIO_VERSION = 1970;  // from pa_front.c

#if WIN32
        // c specific
#else
        // c# specific
        };
#endif

#if WIN32
    //C++ code
    #undef public

#else
    //C# code
    }    // end Thetis
#endif