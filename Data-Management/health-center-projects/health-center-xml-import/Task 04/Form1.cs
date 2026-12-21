using System.Xml.Serialization;

namespace Task_04
{
    public partial class Form1 : Form
    {
        static int id = 1;
        List<HealthCenter> HealthCenters = new List<HealthCenter>();
        List<Person> All = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }

        private void importInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HealthCenter HC;
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "TextFile|*.txt|XmlFile|*.xml";
            dlg.Multiselect = true;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (dlg.FilterIndex == 1)
                {
                    foreach (string file in dlg.FileNames)
                    {
                        id = 1;
                        using var reader = new StreamReader(file);
                        HC = new HealthCenter(Path.GetFileNameWithoutExtension(file));
                        string line = reader.ReadLine(); 
                        while (!reader.EndOfStream)
                        {
                            line = reader.ReadLine();
                            string[] Parts = line.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            Person P = new Person(Parts[0], double.Parse(Parts[1]), double.Parse(Parts[2]), int.Parse(Parts[4]), (GENDER)Enum.Parse(typeof(GENDER), Parts[3]), id);
                            HC.AddPerson(P);
                            id++;

                        }
                        HealthCenters.Add(HC);
                        comboBox1.Items.Add(HC.Name);
                    }








                }
                ///////////////////////////////////////////////////////////////////////////////////////////
                else if (dlg.FilterIndex == 2)
                {
                    using var reader = new StreamReader(dlg.FileName);
                    ImportXml(reader);
                }
            }





        }

        private void ImportXml(TextReader reader)
        {
            var serializer = new XmlSerializer(typeof(List<HealthCenter>));
            if (serializer.Deserialize(reader) is not List<HealthCenter> centers)
                return;
            foreach (var center in centers)
            {
                if (center == null) continue;
                HealthCenters.Add(center);
                comboBox1.Items.Add(center.Name);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var center = HealthCenters.FirstOrDefault(item => item.Name == comboBox1.SelectedItem as string);
            dataGridView1.DataSource = comboBox1.SelectedIndex >= 0 ? center?.GetPersons() : null;
        }


     

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var R = from Item in HealthCenters
                    from Item2 in Item.GetPersons()
                    where Item2.BMILevel == LEVEL.OverWeight
                    select Item2;
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "TextFile|*.txt|XmlFile|*.xml";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                StreamWriter writer = new StreamWriter(dlg.FileName);
                if (dlg.FilterIndex == 1)
                {

                    foreach (Person P in R)
                    {
                        writer.WriteLine(P.ToString());
                    }
                }
                else
                {
                  XmlSerializer serializer = new XmlSerializer(typeof(List<HealthCenter>));
                    serializer.Serialize(writer, HealthCenters);


                }
                writer.Close();
            }
        }

        private void viewAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Collect all persons from every health center using explicit loops
                All.Clear();
                foreach (var hc in HealthCenters)
                {
                    foreach (var p in hc.GetPersons())
                    {
                        All.Add(p);
                    }
                }

                // Rebind the grid to show aggregated list
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = All;
            }
            catch { }
        }
    }
}
