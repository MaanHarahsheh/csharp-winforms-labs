using System.IO;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        List<circle> circles = new List<circle>();
        public Form1()
        {
            InitializeComponent();

        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog og = new OpenFileDialog();
            og.Filter = "text|*.txt|xml|*.xml";
            if (og.ShowDialog() == DialogResult.OK)
            {
                if (og.FilterIndex == 1)
                {
                    StreamReader sr = new StreamReader(og.FileName);
                    string line;
                    while (/*line != null*/!sr.EndOfStream)
                    {

                        line = sr.ReadLine();
                        string[] items = line.Split(new char[] { ' ', '\t', '(', ')', ',' }, StringSplitOptions.RemoveEmptyEntries);

                        point p = new point(int.Parse(items[1]), int.Parse(items[2]));
                        circle c = new circle(double.Parse(items[0]), p);
                        circles.Add(c);
                        //circles.Insert(0, c);

                    }
                    sr.Close();
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = circles;
                }
                else if (og.FilterIndex == 2)
                {

                }
            }

        }

        private void sortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            circles.Sort();
            dataGridView1.DataSource = null;
            circles.Reverse();
            dataGridView1.DataSource = circles;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sg = new SaveFileDialog();
            sg.Filter = "text|*.txt";
            if (sg.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(sg.FileName);
                foreach (circle c in circles)
                {
                    sw.WriteLine(c.ToString());
                }
                sw.Close();
            }
        }       
    }
}
