using System.IO;
namespace oooooooooo2
{
    public partial class Form1 : Form
    {
        List<HealthCenter> hea = new List<HealthCenter>();
        public Form1()
        {
            InitializeComponent();
        }

        private void inputTxtfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog og = new OpenFileDialog();
            og.Multiselect = true;
            og.Filter = "TextFiles|*.txt|XMLFILE|*.xml|AllFiles|*.*";

            if (og.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in og.FileNames)
                {
                    if (og.FilterIndex == 1)
                    {

                        StreamReader sr = new StreamReader(file);
                        HealthCenter HC = new HealthCenter(Path.GetFileNameWithoutExtension(file));

                        string line = sr.ReadLine();

                        while (!sr.EndOfStream)
                        {
                            line = sr.ReadLine();
                            string[] i = line.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            Person person = new Person();
                            person.Name = i[0];
                            person.Weight = double.Parse(i[1]);
                            person.Height = double.Parse(i[2]);
                            person.Gender = (GENDER)Enum.Parse(typeof(GENDER), i[3]);
                            person.Age = int.Parse(i[4]);

                            HC.AddNewPerson(person);



                        }
                        dataGridView1.DataSource = HC.GetPersons();
                        hea.Add(HC);
                        comboBox1.Items.Add(HC.Name);
                        sr.Close();
                    }

                }

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var a = from item in hea
                    where item.Name == comboBox1.SelectedItem.ToString()
                    select item;
            dataGridView1.DataSource = a.First().GetPersons();
        }

        private void saveAsTxtFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var R=from item in hea
                  from item2 in item.GetPersons()
                  where item2.BMIlevel==LEVEL.Normal
                  select item2;
            SaveFileDialog sf = new SaveFileDialog();
            sf.Filter = "TextFile|*.txt";
            if (sf.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sr = new StreamWriter(sf.FileName);
                foreach (Person P in R) {
                    sr.WriteLine(P);


                }
                sr.Close();
            }

        }
    }
}
