using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace WinFormsApp6
{
    public enum ShapeType
    { Rectangle,triangle,Ellipse};
     class Shape
    {
        Point topLeft;
        Point bottomRight;
        int width;
        int height;
        Color C;
        ShapeType type;

        public Point TopLeft { get => topLeft; set => topLeft = value; }
        public Point BottomRight { get => bottomRight; set => bottomRight = value; }
        public int Width { get => width; set => width = value; }
        public int Height { get => height; set => height = value; }
        public ShapeType Type { get => type; set => type = value; }
        public Color C1 { get => C; set => C = value; }
        

        public Shape(int x1,int y1,int x2,int y2,ShapeType T) 
        {
            C=Color.Red;
            type = T;
            topLeft = new Point(Math.Min(x1, x2),
                Math.Min(y1, y2));
            bottomRight= new Point(Math.Max(x1, x2),
                Math.Max(y1, y2));
            width=Math.Abs(x2-x1);//absolute value means positive value
            height =Math.Abs(y2-y1);
        }
        public void select(Graphics g)
        {
            g.DrawRectangle(new Pen(Color.Blue,5),
                topLeft.X-10, 
                topLeft.Y-10,
                width+20, height+20);
        }
        public void Move(int dx,int dy)
        {
            topLeft.X += dx;
            topLeft.Y += dy;
            bottomRight.X += dx;
            bottomRight.Y += dy;
        }
        public bool IsInside(int x,int y)
        {
            if(x>topLeft.X && x<bottomRight.X &&
                y>topLeft.Y && y<bottomRight.Y)
                return true;
            return false;
        }
        
        
        public void Draw(Graphics g)
        { 
            Pen pen=new Pen(C, 6);
            Brush brush = new SolidBrush(C);
            if (type == ShapeType.Rectangle)   
            {
                g.DrawRectangle(pen,topLeft.X,topLeft.Y,width,height);
               // g.FillRectangle(brush, topLeft.X, topLeft.Y, width, height);
            }
            else if(type==ShapeType.triangle)
            {
                Point[] tri = new Point[]
                {
                    topLeft,
                    bottomRight,
                    new Point(topLeft.X,bottomRight.Y),
                };
                g.DrawPolygon(pen,tri);
            }
        }
        
    }
}
