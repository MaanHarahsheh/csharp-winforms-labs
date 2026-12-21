namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        MyText obj;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog p = new OpenFileDialog();
            p.Filter = "Text File|*.txt";
            p.ShowDialog();
            StreamReader sr = new StreamReader(p.FileName);
            string x = sr.ReadToEnd();

            sr.Close();
            textBox1.Text = p.FileName;
            obj = new MyText(x);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = obj.numOfLines + "";
        }

        private void button3_Click(object sender, EventArgs e)
        {

            textBox3.Text = obj.numberofLetters + "";
        }
        private void button4_Click(object sender, EventArgs e)
        {

            textBox4.Text = obj.numberofUpperLetters + "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox5.Text = obj.numberofIntegers + "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox6.Text = obj.numberofDoubles + "";
        }
    }
}
