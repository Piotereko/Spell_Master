using System.Drawing;

namespace potion_master
{
    public class ColorPreset
    {
        public Color Background { get; }
        public Color Button { get; }
        public Color Text { get; }
        public Color Accent { get; }

        public ColorPreset(Color background, Color button, Color text, Color accent)
        {
            Background = background;
            Button = button;
            Text = text;
            Accent = accent;
        }
    }
}
