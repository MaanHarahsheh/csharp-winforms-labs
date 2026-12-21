using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace assignment1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button7.Enabled = false;
            button5.Enabled = false;
        }

        private void saveImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(pictureBox1.Image == null)
    {
                MessageBox.Show("There is no result image to save. Perform a calculation first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Save Result Image";
            sfd.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";

            
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string path = sfd.FileName;
                ImageFormat format;

                
                switch (sfd.FilterIndex)
                {
                    case 1: format = ImageFormat.Jpeg; break;
                    case 2: format = ImageFormat.Png; break;
                    case 3: format = ImageFormat.Bmp; break;
                    default: format = ImageFormat.Jpeg; break;
                }

                try
                {
                    
                    pictureBox1.Image.Save(path, format);
                    MessageBox.Show("Result image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving image: " + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void aboutMeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string name = "Maan harahsheh";
            string ID = "900001";
            string message = $"Student Name: {name} \n Student ID: {ID}";
            string title = "About Me";
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void goPage2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void printPointsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == string.Empty || textBox2.Text == string.Empty || textBox4.Text == string.Empty || textBox1.Text == string.Empty) {
                MessageBox.Show("Missing value", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
            }
            double x1, y1, x2, y2;
            bool isX1Valid = double.TryParse(textBox1.Text, out x1);
            bool isX2Valid = double.TryParse(textBox2.Text, out x2);
            bool isY1Valid = double.TryParse(textBox3.Text, out y1);
            bool isY2Valid = double.TryParse(textBox4.Text, out y2);

            if(!isX1Valid || !isX2Valid || !isY1Valid || !isY2Valid)
            {
                    MessageBox.Show("Incorrect Format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            button3.Enabled = true;
            button7.Enabled = true;
            button5.Enabled=true;
            textBox5.Text = $"Start Point is: ({x1},{y1}){Environment.NewLine}End point is:({x2},{y2})";
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;

            textBox5.Text = string.Empty;

            button3.Enabled = false;
            button7.Enabled = false;
            button5.Enabled = false;

            pictureBox1.BackgroundImage = null;
            pictureBox1.Image = Properties.Resources.cartesian_plane;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double x1=double.Parse(textBox1.Text);
            double y1=double.Parse(textBox3.Text);
            double x2=double.Parse(textBox2.Text);
            double y2=double.Parse(textBox4.Text);

            double distance = Math.Sqrt(Math.Pow(x2-x1,2) + Math.Pow(y2-y1,2));

            textBox5.AppendText($"{Environment.NewLine}Distance between the tow points is: {Math.Round(distance, 2)}");

        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Font currentFonnt = textBox5.Font;
            FontStyle newStyle = currentFonnt.Style;
            if (checkBox2.Checked)
            {
                newStyle = newStyle | FontStyle.Italic;


            }
            else
            {
                newStyle = newStyle & ~FontStyle.Italic;
            }
            textBox5.Font = new Font(currentFonnt, newStyle);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            double x1 = double.Parse(textBox1.Text);
            double y1 = double.Parse(textBox3.Text);
            double x2 = double.Parse(textBox2.Text);
            double y2 = double.Parse(textBox4.Text);

            double midX = (x1+x2) / 2;
            double midY = (y1+y2) / 2;

            textBox5.AppendText($"{Environment.NewLine}Mid point is: ({midX}, {midY})");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            double x1 = double.Parse(textBox1.Text);
            double y1 = double.Parse(textBox3.Text);
            double x2 = double.Parse(textBox2.Text);
            double y2 = double.Parse(textBox4.Text);

            double dx = x2 - x1;
            double dy = y2 - y1;

            if (dx == 0) {
                textBox5.AppendText($"{Environment.NewLine}the line is vertical");
                pictureBox1.BackgroundImage = null;
                pictureBox1.Image = Properties.Resources.verticallll;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else {
                double m = dy / dx;
                if (dy == 0) {
                    textBox5.AppendText($"{Environment.NewLine}the line is horizontal");
                    pictureBox1.BackgroundImage = null;
                    pictureBox1.Image = Properties.Resources.horizontal;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else if (m > 0)
                {
                    textBox5.AppendText($"{Environment.NewLine}the slope is: {Math.Round(m,2)}");
                    textBox5.AppendText($"{Environment.NewLine}Right side of the line is higher than the left side");
                    pictureBox1.BackgroundImage = null;
                    pictureBox1.Image = Properties.Resources.positive3;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else if (m < 0)
                {
                    textBox5.AppendText($"{Environment.NewLine}the slope is: {Math.Round(m, 2)}");
                    textBox5.AppendText($"{Environment.NewLine}Line goes down and right");
                    pictureBox1.BackgroundImage = null;
                    pictureBox1.Image = Properties.Resources.negative1;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }


            }
            
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Font currentFonnt = textBox5.Font;
            FontStyle newStyle = currentFonnt.Style;
            if (checkBox1.Checked)
            {
                newStyle = newStyle | FontStyle.Bold;


            }
            else { 
                newStyle = newStyle & ~FontStyle.Bold;
            }
            textBox5.Font = new Font(currentFonnt, newStyle);
        }
    }
}
