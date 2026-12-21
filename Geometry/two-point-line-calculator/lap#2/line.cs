using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lap_2
{
    internal class line
    {
        point startpoint;
        point endpoint;
        int a;
        public bool Ishorizantal {
            get 
            { if (startpoint.Y==endpoint.Y)
                    return true;
                return false;
            }

        }
        
        public double length{
            get {
                return startpoint.Distance(endpoint);
            }
        }

        public point Startpoint { get => startpoint; set => startpoint = value; }
        public point Endpoint { get => endpoint; set => endpoint = value; }
        public int A { get => a; set => a = value; }

        public line(point p1, point p2) {
            this.startpoint = p1;
            this.endpoint = p2;
        }

        public override string ToString() {
            return $"Start point :{startpoint} \r\n" + $"End Point :{endpoint}\r\n" + $"Length :{length}";
        }
    }
}
