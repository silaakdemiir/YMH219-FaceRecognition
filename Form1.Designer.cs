namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            btnKameraBaslat = new Button();
            btnGoruntuSec = new Button();
            btnKameraDurdur = new Button();
            txtEtiket = new TextBox();
            btnOrnekEkle = new Button();
            btnEgit = new Button();
            lblSonuc = new Label();
            lblDurum = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlText;
            pictureBox1.Location = new Point(55, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(497, 351);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnKameraBaslat
            // 
            btnKameraBaslat.Location = new Point(580, 39);
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(176, 29);
            btnKameraBaslat.TabIndex = 1;
            btnKameraBaslat.Text = "Kamerayı Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            // 
            // btnGoruntuSec
            // 
            btnGoruntuSec.Location = new Point(580, 138);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(176, 29);
            btnGoruntuSec.TabIndex = 3;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            // 
            // btnKameraDurdur
            // 
            btnKameraDurdur.Location = new Point(580, 84);
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(176, 29);
            btnKameraDurdur.TabIndex = 4;
            btnKameraDurdur.Text = "Kamerayı Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            // 
            // txtEtiket
            // 
            txtEtiket.Location = new Point(580, 189);
            txtEtiket.Name = "txtEtiket";
            txtEtiket.PlaceholderText = "Kişi adı";
            txtEtiket.Size = new Size(176, 27);
            txtEtiket.TabIndex = 5;
            // 
            // btnOrnekEkle
            // 
            btnOrnekEkle.Location = new Point(580, 242);
            btnOrnekEkle.Name = "btnOrnekEkle";
            btnOrnekEkle.Size = new Size(176, 29);
            btnOrnekEkle.TabIndex = 6;
            btnOrnekEkle.Text = "Örnek Yüz Ekle";
            btnOrnekEkle.UseVisualStyleBackColor = true;
            btnOrnekEkle.Click += btnOrnekEkle_Click;
            // 
            // btnEgit
            // 
            btnEgit.Location = new Point(580, 290);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(176, 29);
            btnEgit.TabIndex = 7;
            btnEgit.Text = "Modeli Eğit";
            btnEgit.UseVisualStyleBackColor = true;
            btnEgit.Click += btnModelEgit_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(55, 412);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(66, 20);
            lblSonuc.TabIndex = 8;
            lblSonuc.Text = "Sonuç : -";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(452, 412);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(100, 20);
            lblDurum.TabIndex = 9;
            lblDurum.Text = "Durum : Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(lblSonuc);
            Controls.Add(btnEgit);
            Controls.Add(btnOrnekEkle);
            Controls.Add(txtEtiket);
            Controls.Add(btnKameraDurdur);
            Controls.Add(btnGoruntuSec);
            Controls.Add(btnKameraBaslat);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Yüz Tanıma";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnKameraBaslat;
        private Button btnGoruntuSec;
        private Button btnKameraDurdur;
        private TextBox txtEtiket;
        private Button btnOrnekEkle;
        private Button btnEgit;
        private Label lblSonuc;
        private Label lblDurum;
    }
}
