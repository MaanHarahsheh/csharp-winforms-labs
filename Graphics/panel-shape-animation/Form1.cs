namespace iiiiiiiiiiiiiiiiiiiiiiiiiieeee
{
    public partial class Form1 : Form
    {
        int x1, x2;
        int y1, y2;

        int Index;

        bool flag = false;

        Graphics g;

        List<Shape> All = new List<Shape>();

        Color[] colors = new Color[] {
            Color.Blue,
            Color.Green,
            Color.Red,
            Color.Yellow,
            Color.Orange,

        };

        public Form1()
        {
            InitializeComponent();
            g = panel1.CreateGraphics();
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            x1 = e.X;
            y1 = e.Y;

            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].IsInside(x1, y1))
                {
                    All[i].select(g);
                    Index = i;
                    flag = true;
                    break;

                }
            }

        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            x2 = e.X;
            y2 = e.Y;
            redraw();
            int dx = x2 - x1;
            int dy = y2 - y1;

            if (flag)
            {
                All[Index].Move(dx, dy);
                redraw();
                flag = false;
            }
            else
            {
                Shape s;
                if (e.Button == MouseButtons.Left)
                    s = new Shape(x1, y1, x2, y2, ShapeType.Rectangle);
                else
                    s = new Shape(x1, y1, x2, y2, ShapeType.Triangle);
                s.Drow(g);
                All.Add(s);
            }







        }
        public void redraw()
        {
            g.Clear(panel1.BackColor);
            foreach (Shape s in All)
            {
                s.Drow(g);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            redraw();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random R = new Random();
            int x = R.Next(0, 3);

            if (x == 0)
            {
                foreach (Shape s in All)
                    s.C = Color.Red;

            }
            if (x == 1)
            {
                foreach (Shape s in All)
                    s.C = Color.Yellow;

            }
            if (x == 2)
            {
                foreach (Shape s in All)
                    s.C = Color.Blue;

            }
            redraw();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled=!timer1.Enabled;
        }
    }
}
