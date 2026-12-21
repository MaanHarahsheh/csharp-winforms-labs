using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class circle:IComparable<circle>
    {   
        double radiaus;
        point center;

        public circle(double radiaus, point center) {
            this.Radiaus = radiaus;
            this.Center = center;
        }

        
        public double Area { 
            get {
                return Math.PI * Radiaus * Radiaus;  
            }
        } 
        public double circumference { 
            get {
                return Math.PI * Radiaus * 2; 
            } 
        }

        public double Radiaus { get => radiaus; set => radiaus = value; }
        public point Center { get => center; set => center = value; }

        public override string ToString()
        {
            return $"Radius :{Radiaus}, Center:{Center.ToString}";
        }

        public int CompareTo(circle other)
        {
            return this.radiaus.CompareTo(other.radiaus);
        }
    }
}
