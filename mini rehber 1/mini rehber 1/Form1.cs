using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_rehber_1
{
    public partial class Form1 : Form
    {
        List<Class1> rehberim = new List<Class1>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 yeniForm = new Form2();
            if (yeniForm.ShowDialog() == DialogResult.OK)
            {
                rehberim.Add(yeniForm.YeniKisi);
                listBox1.Items.Add(yeniForm.YeniKisi.Ad + " " + yeniForm.YeniKisi.Soyad);
            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {

                Class1 secilen = rehberim[listBox1.SelectedIndex];


                Form3 detayFormu = new Form3(secilen);


                detayFormu.ShowDialog();
            }
        }

        private void listBox1_MouseDoubleClick(object sender, EventArgs e)
        {

        }
    }
}