using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        VideoCapture kamera;
        CascadeClassifier yuzBulucu;
        System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();

            zamanlayici.Interval = 30;
            zamanlayici.Tick += zamanlayici_Tick;
            btnKameraDurdur.Enabled = false;

            ModeliYukle();
        }

        void ModeliYukle()
        {
            string dosyaYolu = Application.StartupPath + "\\Models\\haarcascade_frontalface_default.xml";

            if (File.Exists(dosyaYolu) == false)
            {
                lblDurum.Text = "Durum : Model dosyası bulunamadı!";
                MessageBox.Show("Model dosyası bulunamadı: " + dosyaYolu);
                return;
            }

            yuzBulucu = new CascadeClassifier(dosyaYolu);
        }

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            if (yuzBulucu == null)
            {
                MessageBox.Show("Model yüklenmediği için kamera başlatılamaz.");
                return;
            }

            kamera = new VideoCapture(0);

            if (kamera.IsOpened() == false)
            {
                lblDurum.Text = "Durum : Kamera açılamadı!";
                MessageBox.Show("Kamera bulunamadı veya başka program kullanıyor.");
                return;
            }

            zamanlayici.Start();
            btnKameraBaslat.Enabled = false;
            btnKameraDurdur.Enabled = true;
            lblDurum.Text = "Durum : Kamera çalışıyor";
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KameraDurdur();
        }

        void KameraDurdur()
        {
            zamanlayici.Stop();

            if (kamera != null)
            {
                kamera.Release();
                kamera = null;
            }

            btnKameraBaslat.Enabled = true;
            btnKameraDurdur.Enabled = false;
            lblDurum.Text = "Durum : Kamera durdu";
        }

        void zamanlayici_Tick(object sender, EventArgs e)
        {
            Mat kare = new Mat();
            kamera.Read(kare);

            if (kare.Empty())
            {
                kare.Dispose();
                return;
            }

            Mat gri = new Mat();
            Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);

            Rect[] yuzler = yuzBulucu.DetectMultiScale(gri, 1.1, 5);

            foreach (Rect yuz in yuzler)
            {
                Cv2.Rectangle(kare, yuz, Scalar.LimeGreen, 2);
            }

            pictureBox1.Image = BitmapConverter.ToBitmap(kare);

            kare.Dispose();
            gri.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KameraDurdur();
        }

        private void btnOrnekEkle_Click(object sender, EventArgs e)
        {
            string kisiAdi = txtEtiket.Text.Trim();

            if (kisiAdi == "")
            {
                MessageBox.Show("Önce kişi adını yazın.");
                return;
            }

            if (kamera == null)
            {
                MessageBox.Show("Önce kamerayı başlatın.");
                return;
            }

            Mat kare = new Mat();
            kamera.Read(kare);

            if (kare.Empty())
            {
                kare.Dispose();
                return;
            }

            Mat gri = new Mat();
            Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);

            Rect[] yuzler = yuzBulucu.DetectMultiScale(gri, 1.1, 5);

            if (yuzler.Length != 1)
            {
                lblDurum.Text = "Durum : Karede tam 1 yüz olmalı!";
                MessageBox.Show("Karede tam 1 yüz olmalı. Bulunan yüz sayısı: " + yuzler.Length);
                kare.Dispose();
                gri.Dispose();
                return;
            }

            Mat yuz = new Mat(gri, yuzler[0]);
            Mat kucukYuz = new Mat();
            Cv2.Resize(yuz, kucukYuz, new OpenCvSharp.Size(200, 200));

            string klasor = Application.StartupPath + "\\Yuzler";
            Directory.CreateDirectory(klasor);

            int sayi = Directory.GetFiles(klasor, kisiAdi + "_*.jpg").Length + 1;
            string dosyaYolu = klasor + "\\" + kisiAdi + "_" + sayi + ".jpg";

            Cv2.ImWrite(dosyaYolu, kucukYuz);

            lblDurum.Text = "Durum : " + kisiAdi + " için örnek " + sayi + " kaydedildi";

            kare.Dispose();
            gri.Dispose();
            yuz.Dispose();
            kucukYuz.Dispose();
        }
    }
}