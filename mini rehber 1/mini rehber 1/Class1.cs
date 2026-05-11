using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mini_rehber_1
{
    public class Class1
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string TelefonNo { get; set; }
        public string ResimYolu { get; set; }


        public Class1() { }



        public Class1(string Ad, string Soyad, string Email, string TelefonNo)
        {
            this.Ad = Ad;
            this.Soyad = Soyad;
            this.Email = Email;
            this.TelefonNo = TelefonNo;
        }
    }
}
