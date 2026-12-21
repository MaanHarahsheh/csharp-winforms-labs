using System.Windows.Forms;

namespace lab_3
{
    public partial class Form1 : Form
    {
        static int i = 0;
        private Book? b;
        public Form1()
        {
            InitializeComponent();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                b = new Book(textBox1.Text);
                i = 0;




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (b == null) throw new InvalidOperationException("Create a book first.");
                Chapter ch = new Chapter(textBox3.Text, i, int.Parse(textBox5.Text), int.Parse(textBox4.Text));
                b.addNewChapter(ch);
                i++;
                textBox2.Text = i.ToString();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 s = new Form2();
            s.ShowDialog();
        }
    }
}
