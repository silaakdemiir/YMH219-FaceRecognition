using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        VideoCapture kamera;
        CascadeClassifier yuzBulucu;
        YuzTanimaci tanimaci = new YuzTanimaci();
        System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer();
        string klasor = Application.StartupPath + "\\Yuzler";

        public Form1()
        {
            InitializeComponent();

            zamanlayici.Interval = 30;
            zamanlayici.Tick += zamanlayici_Tick;
            btnKameraDurdur.Enabled = false;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            ModeliYukle();
            YuzleriEgit();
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

        void YuzleriEgit()
        {
            try
            {
                tanimaci.Egit(klasor);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Eğitim hatası: " + hata.Message);
            }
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
                kamera.Dispose();
                kamera = null;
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
                kamera.Dispose();
                kamera = null;
            }

            btnKameraBaslat.Enabled = true;
            btnKameraDurdur.Enabled = false;
            lblDurum.Text = "Durum : Kamera durdu";
        }

        void zamanlayici_Tick(object sender, EventArgs e)
        {
            if (kamera == null)
            {
                return;
            }

            Mat kare = new Mat();
            kamera.Read(kare);

            if (kare.Empty() == false)
            {
                YuzleriGoster(kare);
            }

            kare.Dispose();
        }

        void YuzleriGoster(Mat kare)
        {
            Mat gri = new Mat();
            Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);

            Rect[] yuzler = yuzBulucu.DetectMultiScale(gri, 1.1, 5);
            lblSonuc.Text = "Sonuç : -";

            foreach (Rect yuz in yuzler)
            {
                Mat yuzResmi = new Mat(gri, yuz);
                string sonuc = tanimaci.Tani(yuzResmi);

                Cv2.Rectangle(kare, yuz, Scalar.LimeGreen, 2);
                OpenCvSharp.Point konum = new OpenCvSharp.Point(yuz.X, yuz.Y - 10);
                Cv2.PutText(kare, sonuc, konum, HersheyFonts.HersheySimplex, 0.8, Scalar.LimeGreen, 2);
                lblSonuc.Text = "Sonuç : " + sonuc;

                yuzResmi.Dispose();
            }

            Image eskiResim = pictureBox1.Image;
            pictureBox1.Image = BitmapConverter.ToBitmap(kare);

            if (eskiResim != null)
            {
                eskiResim.Dispose();
            }

            gri.Dispose();
        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            if (yuzBulucu == null)
            {
                MessageBox.Show("Model yüklenmedi.");
                return;
            }

            OpenFileDialog pencere = new OpenFileDialog();
            pencere.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (pencere.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            KameraDurdur();

            try
            {
                byte[] veri = File.ReadAllBytes(pencere.FileName);
                Mat resim = Cv2.ImDecode(veri, ImreadModes.Color);
                YuzleriGoster(resim);
                resim.Dispose();
                lblDurum.Text = "Durum : Resim işlendi";
            }
            catch (Exception hata)
            {
                MessageBox.Show("Resim açılamadı: " + hata.Message);
            }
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
                MessageBox.Show("Karede tam 1 yüz olmalı. Bulunan yüz sayısı: " + yuzler.Length);
                kare.Dispose();
                gri.Dispose();
                return;
            }

            Mat yuz = new Mat(gri, yuzler[0]);
            Mat kucukYuz = new Mat();
            Cv2.Resize(yuz, kucukYuz, new OpenCvSharp.Size(200, 200));

            Directory.CreateDirectory(klasor);

            int sayi = Directory.GetFiles(klasor, kisiAdi + "_*.jpg").Length + 1;
            string dosyaYolu = klasor + "\\" + kisiAdi + "_" + sayi + ".jpg";

            byte[] resimVerisi;
            Cv2.ImEncode(".jpg", kucukYuz, out resimVerisi);
            File.WriteAllBytes(dosyaYolu, resimVerisi);

            lblDurum.Text = "Durum : " + kisiAdi + " için örnek " + sayi + " kaydedildi";

            kare.Dispose();
            gri.Dispose();
            yuz.Dispose();
            kucukYuz.Dispose();
        }

        private void btnModelEgit_Click(object sender, EventArgs e)
        {
            YuzleriEgit();

            if (tanimaci.KisiSayisi >= 2)
            {
                lblDurum.Text = "Durum : Model eğitildi";
            }
            else
            {
                lblDurum.Text = "Durum : En az 2 kişi için örnek ekleyin";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KameraDurdur();
        }
    }
}