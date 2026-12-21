namespace lap_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                point start = new point(int.Parse(textBox1.Text), int.Parse(textBox2.Text));
                point end = new point(int.Parse(textBox3.Text), int.Parse(textBox4.Text));

                line line1 = new line(start, end);

                Program.Lines.Add(line1);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f= new Form2();
            f.Show();

        }
    }
}
