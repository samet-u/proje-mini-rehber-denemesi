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
    public partial class Form2 : Form
    {
        public Class1 YeniKisi { get; set; }
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            YeniKisi = new Class1();
            YeniKisi.Ad = textBox1.Text;
            YeniKisi.Soyad = textBox2.Text;
            YeniKisi.TelefonNo = textBox3.Text;
            YeniKisi.Email = textBox4.Text;
            if (!string.IsNullOrEmpty(pictureBox1.ImageLocation))
            {
                YeniKisi.ResimYolu = pictureBox1.ImageLocation;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyasec = new OpenFileDialog();
            dosyasec.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.* ";
            dosyasec.Title = "Bir Profil Resmi Seçin";
            if (dosyasec.ShowDialog() == DialogResult.OK)
            {
                // Seçilen resmi kutuda göster
                pictureBox1.ImageLocation = dosyasec.FileName;
            }
        }

        public void BilgileriDoldur(Class1 kisi)
        {
            // Kutucukları mevcut kişinin bilgileriyle dolduruyoruz
            textBox1.Text = kisi.Ad;
            textBox2.Text = kisi.Soyad;
            textBox3.Text = kisi.TelefonNo;
            textBox4.Text = kisi.Email;

            // Eğer kişinin resmi varsa onu da PictureBox'a getirelim
            if (!string.IsNullOrEmpty(kisi.ResimYolu))
            {
                pictureBox1.ImageLocation = kisi.ResimYolu;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
