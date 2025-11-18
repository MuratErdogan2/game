namespace WindowsApp
{
    partial class FrmOyun
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnYakala = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnYakala
            // 
            btnYakala.Location = new Point(348, 183);
            btnYakala.Name = "btnYakala";
            btnYakala.Size = new Size(50, 50);
            btnYakala.TabIndex = 0;
            btnYakala.Text = "Yakala";
            btnYakala.UseVisualStyleBackColor = true;
            btnYakala.Click += btnYakala_Click;
            btnYakala.MouseEnter += btnYakala_MouseEnter;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(192, 0, 192);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(901, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 638);
            panel1.TabIndex = 1;
            panel1.MouseMove += panel1_MouseMove;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 51);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 1;
            label2.Text = "Cordinates :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 21);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Score :";
            // 
            // FrmOyun
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1101, 636);
            Controls.Add(panel1);
            Controls.Add(btnYakala);
            Name = "FrmOyun";
            Text = "Buton Yakalama Oyunu";
            Load += FrmOyun_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnYakala;
        private Panel panel1;
        private Label label1;
        private Label label2;
    }
}