using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class Style
    {
        public string Font { get; }
        public int Size { get; }
        public string Color { get; }

        public Style(string font, int size, string color)
        {
            Font = font;
            Size = size;
            Color = color;
        }

        public Style Clone()
        {
            return new Style(Font, Size, Color);
        }
    }

}
