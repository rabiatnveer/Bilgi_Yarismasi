using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilgi_Yarismasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BtnA.Enabled = false;
            BtnB.Enabled = false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonraki.Enabled = true;
        }
        int soruNo = 0,dogru=0, yanlis=0 ;

        

        private void BtnSonraki_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = true;
            BtnB.Enabled= true;
            BtnC.Enabled= true;
            BtnD.Enabled= true;
            BtnSonraki.Enabled = false;
            this.BackColor = Color.Black;
            soruNo++;
            LblSoru.Text = soruNo.ToString();
            
            if (soruNo==1)
            {
                richTextBox1.Text = "İsveç'in para birimi nedir ?";
                BtnA.Text = "DOLAR";
                BtnB.Text = "SEK";
                BtnC.Text = "TL";
                BtnD.Text = "DİRHEM";
                label4.Text = "SEK";
            }
            if (soruNo == 2) 
            {
                richTextBox1.Text = " Antalya'nın narenciye cenneti olması sebebiyle özellikle hangi reçeli meşhurdur?";
                BtnA.Text = "bergamot";
                BtnB.Text = "portakal ";
                BtnC.Text = "limon";
                BtnD.Text = "kumkuat";
                label4.Text = "bergamot";
            } 
            if (soruNo == 3) 
            {
                richTextBox1.Text = "Aşağıdakilerden hangisi dünyanın yedi harikasından değildir?";
                BtnA.Text = "Çin Seddi";
                BtnB.Text = "Kolezyum ";
                BtnC.Text = "Machu Picchu";
                BtnD.Text = "Eyfel Kulesi";
                label4.Text = "Eyfel Kulesi";
            }
            if (soruNo == 4)
            {
                richTextBox1.Text = "Youtube hangi ülkede kurulmuştur?";
                BtnA.Text = "Kanada";
                BtnB.Text = "Kaliforniya";
                BtnC.Text = "İngiltere";
                BtnD.Text = "Fransa";
                label4.Text = "Kaliforniya";
            }
            if (soruNo==5) 
            {
                richTextBox1.Text = "Telefonu kim icat etmiştir?";
                BtnA.Text = "Graham Bell ";
                BtnB.Text = "Einstein";
                BtnC.Text = "Nabeel Tanveer";
                BtnD.Text = "Michael Jordan";
                label4.Text = "Graham Bell ";
                BtnSonraki.Text = "Sonuçlar";
             }
            if (soruNo == 6)
            {
                BtnA.Enabled = false;
                BtnB.Enabled = false;
                BtnC.Enabled = false;
                BtnD.Enabled = false;
                BtnSonraki.Enabled = false;
                MessageBox.Show("Doğru :" + dogru + " " + "Yanlış :" + yanlis + "\n"+ "KATILDIĞINIZ İÇİN TEŞEKKÜRLER..");
            }
         
    }

       

        private void BtnA_Click(object sender, EventArgs e)

        {
            BtnA.Enabled= false; 
            BtnB.Enabled= false; 
            BtnC.Enabled= false; 
            BtnD.Enabled= false;
            BtnSonraki.Enabled = true;

            label5.Text = BtnA.Text;
            if(label4.Text==label5.Text) 
            {
                dogru++;
                LblDogru.Text=dogru.ToString();
                this.BackColor = Color.Green;

            }
            else
            {
                yanlis++;
                LblYanlis.Text=yanlis.ToString();
                this.BackColor = Color.Red;

            }

        }

        

        private void BtnB_Click(object sender, EventArgs e)
        {
            BtnB.Enabled= false;
            BtnA.Enabled= false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonraki.Enabled = true;
            label5.Text = BtnB.Text;
            if (label5.Text == label4.Text) 
            {
                dogru++;
                LblDogru.Text = dogru.ToString();
                this.BackColor= Color.Green;
            
            }
            else
            { 
                yanlis++;
                LblYanlis.Text= yanlis.ToString();
                this.BackColor=Color.Red;
            }

        }
        private void BtnC_Click(object sender, EventArgs e)
        {
            BtnC.Enabled= false;
            BtnD.Enabled= false;
            BtnA.Enabled = false;
            BtnB.Enabled= false;
            BtnSonraki.Enabled = true;
            label5.Text= BtnC.Text;
            if (label5.Text == label4.Text)
            {
                dogru++;
                LblDogru.Text= dogru.ToString();
                this.BackColor= Color.Green;
            } 
            else
            {
                yanlis++;
                LblYanlis.Text=yanlis.ToString();
                this.BackColor= Color.Red;
            }
        }
        private void BtnD_Click(object sender, EventArgs e)
        {
            BtnA.Enabled= false;
            BtnB.Enabled= false;
            BtnC.Enabled= false;
            BtnD.Enabled= false;
            BtnSonraki.Enabled = true;
            label5.Text = BtnD.Text;
            if (label5.Text==label4.Text)
            {
                dogru++;
                LblDogru.Text= dogru.ToString();
                this.BackColor= Color.Green;

            }
            else
            {
                yanlis++;
                LblYanlis.Text= yanlis.ToString();
                this.BackColor= Color.Red;
            }
        }
    }

}
