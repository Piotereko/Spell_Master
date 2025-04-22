using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potion_master
{
    public static class ThemePresets
    {
        public static ColorPreset Light = new ColorPreset(
            background: Color.White,
            button: Color.FromKnownColor(KnownColor.Control),
            text: Color.Black,
            accent: Color.Pink
        );

        public static ColorPreset Dark = new ColorPreset(
            background: Color.FromArgb(60, 60, 60),
            button: Color.FromArgb(100, 100, 100),
            text: Color.White,
            accent: Color.Pink
        );
    }
}
