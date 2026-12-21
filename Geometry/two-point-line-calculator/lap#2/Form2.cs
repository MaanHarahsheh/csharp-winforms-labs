using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lap_2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Program.Lines;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var R = from Item in Program.Lines where Item.Ishorizantal == true select Item;
                dataGridView1.DataSource = R.ToList();
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
