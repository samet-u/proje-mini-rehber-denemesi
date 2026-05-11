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
    public partial class Form3 : Form
    { 
        public Class1 secilenKisi { get; set; }
        public Form3(Class1 gelenveri)
        {
            InitializeComponent();
            secilenKisi = gelenveri;
            ad.Text = secilenKisi.Ad + " " + secilenKisi.Soyad;
            tel.Text= secilenKisi.TelefonNo;
            e_posta.Text= secilenKisi.Email;
            if (!string.IsNullOrEmpty(secilenKisi.ResimYolu))
            {
                pictureBox1.ImageLocation = secilenKisi.ResimYolu;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                // İstersen buraya varsayılan bir "boş profil" ikonu koyabilirsin
                // pictureBoxProfil.Image = Properties.Resources.varsayilan_avatar;
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
       
            // 1. Form2'yi oluşturuyoruz
            Form2 frmGuncelle = new Form2();

            // 2. Form2'deki kutuları elimizdeki bilgilerle dolduruyoruz
            frmGuncelle.BilgileriDoldur(secilenKisi);

            // 3. Form2'yi açıyoruz. Kullanıcı "Kaydet"e basıp işlemi bitirirse:
            if (frmGuncelle.ShowDialog() == DialogResult.OK)
            {
                // Form2'den gelen güncel bilgileri alıyoruz
                secilenKisi = frmGuncelle.YeniKisi;

                // Form3'teki etiketleri ve resmi anında yeni bilgilerle güncelliyoruz
                ad.Text = secilenKisi.Ad + " " + secilenKisi.Soyad;
                tel.Text = secilenKisi.TelefonNo;
                e_posta.Text = secilenKisi.Email;

                if (!string.IsNullOrEmpty(secilenKisi.ResimYolu))
                {
                    pictureBox1.ImageLocation = secilenKisi.ResimYolu;
                }

                // Form1'in (ana listenin) de bu değişiklikten haberdar olması için:
                this.DialogResult = DialogResult.OK;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Show();
            // 1. Paneli görünür yap
            flowLayoutPanel1.Show();

            // 2. Çağrı ekranındaki PictureBox'a profil fotoğrafını yükle
            if (!string.IsNullOrEmpty(secilenKisi.ResimYolu))
            {
                // Kişinin resmi varsa çağrı ekranında göster
                pictureBox2.ImageLocation = secilenKisi.ResimYolu;
            }
            else
            {
                // Eğer kişinin resmi yoksa, ekranda önceki aradığın kişinin resmi kalmasın diye temizle
                pictureBox2.ImageLocation = null;

                // (İsteğe bağlı) Buraya "resim yok" anlamına gelen varsayılan bir avatar da koyabilirsin.
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Hide();

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            flowLayoutPanel2.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            flowLayoutPanel2.Hide();
        }
    }
    }

