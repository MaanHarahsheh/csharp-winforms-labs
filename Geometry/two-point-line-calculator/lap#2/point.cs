using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lap_2
{
    internal class point
    {
        int x;
        int y;

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public point(int x,int y) { 
            this.x = x;
            this.y = y;
        }
        public double Distance(point p) {
            int dx = p.x - this.x;
            int dy = p.y - this.y;
            return Math.Sqrt(dx*dx + dy*dy);
            
        }
        public override string ToString() {
            return $"({x},{y})" + Environment.NewLine;
        }

    }
}
