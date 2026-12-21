using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class point
    {
        int x;
        int y;
        public point(int x,int y) {
            this.X = x;
            this.Y = y;
        }

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }

        public override string ToString() {
            return $"({X},{Y})";
        }
    }
}
