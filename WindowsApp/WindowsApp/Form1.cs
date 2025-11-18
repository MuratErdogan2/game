using System.Runtime.Intrinsics.Arm;

namespace WindowsApp
{
    public partial class Form1 : Form
    {
        int toplam = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int x = 20;
            int y = 80;

            for (int i = 1; i <= Convert.ToInt32(textBox1.Text); i++)
            {
                Button btn = new Button();
                btn.Text = "Buton " + i;
                btn.Width = 80;
                btn.Height = 30;
                btn.Left = x;
                btn.Top = y;

                this.Controls.Add(btn);
                x += 90;

                if (x > this.Width - 50)
                {
                    x = 20;
                    y += 40;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            toplam += int.Parse(button2.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            toplam += int.Parse(button3.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            toplam += int.Parse(button4.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Toplam : {toplam}");
        }

       

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void button6_Click(object sender, EventArgs e)
        {
            var rdm = new Random();
            foreach (Control item in this.Controls)
            {
                if (item is Button && item.Tag != null && item.Tag.ToString() == "1")
                {
                    item.Text = rdm.Next(int.Parse(textBox1.Text), int.Parse(textBox2.Text)).ToString();
                }
            }
        }
    }
}