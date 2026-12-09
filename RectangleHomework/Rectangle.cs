using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectangleHomework
{
    internal class Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public int GetArea()
        {
            return Width * Height;
        }

        public bool Resize(int newWidth, int newHeight)
        {
            if (newWidth > 0 && newHeight > 0)
            {
                Width = newWidth;
                Height = newHeight;
                return true;
            }

            return false;
        }
    }
}
