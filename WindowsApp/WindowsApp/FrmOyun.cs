using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsApp
{
    public partial class FrmOyun : Form
    {
        public FrmOyun()
        {
            InitializeComponent();
        }

        Random rnd = new Random();
        int sayi = 0;

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            this.btnYakala.MouseEnter += new System.EventHandler(this.btnYakala_MouseEnter);
        }

        private void btnYakala_MouseEnter(object sender, EventArgs e)
        {

            btnYakala.Text = "Yakala" + sayi;
            label1.Text = "Score : " + sayi;
            sayi++;

            int maxX = 300;
            int maxY = 400;

            int newX = rnd.Next(0, maxX);
            int newY = rnd.Next(0, maxY);

            btnYakala.Location = new Point(newX, newY);

        }

        private void btnYakala_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yakaladın");
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            label2.Text = $"X={e.X} Y={e.Y}";
        }
    }
}