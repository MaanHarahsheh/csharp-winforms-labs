namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        static int id = 1;
        List<HealthCenter> healthCenters = new List<HealthCenter>();
        List<Person> persons = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }
        private void importInfoToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            HealthCenter hc = null;
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "TextFiles|*.txt|XmlFiles|*.xml|AllFiles|*.*";
            ofd.Multiselect = true;
            StreamReader reder;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if(ofd.FilterIndex == 1){
                    foreach (string file in ofd.FileNames)
                    {
                        id = 1;
                        reder = new StreamReader(file);
                        hc = new HealthCenter(Path.GetFileNameWithoutExtension(file));
                        string line = reder.ReadLine();
                        while ((line = reder.ReadLine()) != null)
                        {
                            string[] data = line.Split(',');
                            Person p = new Person(data[0], double.Parse(data[1]), double.Parse(data[2]), (GENDER)Enum.Parse(typeof(GENDER),data[3]) , int.Parse(data[4]), id++);
                            hc.AddPerson(p);
                        }
                        healthCenters.Add(hc);
                        comboBox1.Items.Add(hc.Name);
                    }
                } 
                else if(ofd.FilterIndex ==2) {
                    reder = new StreamReader(ofd.FileName);
                    //xml
                
                
                }
            }
        }
    }
}
