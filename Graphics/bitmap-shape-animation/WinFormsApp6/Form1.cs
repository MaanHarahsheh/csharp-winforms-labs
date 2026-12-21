namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        Bitmap image;
        int x1, y1, x2, y2;
        int Index;
        Graphics g;
        Graphics g2;
        List<Shape> All = new List<Shape>();
        bool flag = false;
        Color[] Colors = new Color[]
        {
            Color.Blue,
            Color.Green,
            Color.Red,
            Color.Orange,
            Color.Yellow,
        };
        public Form1()
        {
            InitializeComponent();
            g = panel1.CreateGraphics();

            image = new Bitmap(panel1.Width, panel1.Height);
            g2 = Graphics.FromImage(image);
            g.Clear(Color.White);
            g2.Clear(Color.White);
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            x1 = e.X; y1 = e.Y;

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
            x2 = e.X; y2 = e.Y;
            Shape S;
            
            int dx = x2 - x1;
            int dy = y2 - y1;
            if (flag)
            {
                All[Index].Move(dx, dy);

                Redraw();
                flag = false;
            }
            else
            {

                if (e.Button == MouseButtons.Left)
                    S = new Shape(x1, y1, x2, y2, ShapeType.Rectangle);
                else
                    S = new Shape(x1, y1, x2, y2, ShapeType.triangle);
                S.Draw(g);
                S.Draw(g2);
                All.Add(S);
            }

        }
        public void Redraw()
        {
            g.Clear(Color.White);
            g.DrawImage(image, 0, 0);

            foreach (Shape S in All)
            {
                S.Draw(g);
                S.Draw(g2);
                
            }

            g2.DrawImage(image, 0, 0);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Redraw();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random R = new Random();
            int x = R.Next(0, 3);
            if (x == 0)
            {
                foreach (Shape S in All)
                    S.C1 = Color.Blue;

            }
            if (x == 1)
            {
                foreach (Shape S in All)
                    S.C1 = Color.Red;

            }
            if (x == 2)
            {
                foreach (Shape S in All)
                    S.C1 = Color.Yellow;

            }
            Redraw();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "PngImage|*.png|GifImage|*.gif";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (dlg.FilterIndex == 1)
                {
                    image.Save(dlg.FileName, System.Drawing.Imaging.ImageFormat.Png);

                }
                else if (dlg.FilterIndex == 2)
                {
                    image.Save(dlg.FileName, System.Drawing.Imaging.ImageFormat.Gif);
                }
               
            }
            

        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == DialogResult.OK) {
                image = new Bitmap(dlg.FileName);
                g2=Graphics.FromImage(image);
                g.DrawImage(image,0,0);
            
            }
        }
    }
}
