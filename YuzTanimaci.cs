using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    public class YuzTanimaci
    {
        LBPHFaceRecognizer model;
        List<string> isimler = new List<string>();

        public int KisiSayisi
        {
            get { return isimler.Count; }
        }

        public void Egit(string klasor)
        {
            model = null;
            isimler.Clear();

            if (Directory.Exists(klasor) == false)
            {
                return;
            }

            List<Mat> resimler = new List<Mat>();
            List<int> etiketler = new List<int>();
            string[] dosyalar = Directory.GetFiles(klasor, "*.jpg");

            foreach (string dosya in dosyalar)
            {
                string dosyaAdi = Path.GetFileNameWithoutExtension(dosya);
                int altCizgi = dosyaAdi.LastIndexOf('_');
                string kisi = dosyaAdi.Substring(0, altCizgi);

                if (isimler.Contains(kisi) == false)
                {
                    isimler.Add(kisi);
                }

                byte[] veri = File.ReadAllBytes(dosya);
                Mat resim = Cv2.ImDecode(veri, ImreadModes.Grayscale);

                resimler.Add(resim);
                etiketler.Add(isimler.IndexOf(kisi));
            }

            if (isimler.Count >= 2)
            {
                model = LBPHFaceRecognizer.Create();
                model.Train(resimler, etiketler);
            }
        }

        public string Tani(Mat yuz)
        {
            if (model == null)
            {
                return "Egitim yok";
            }

            Mat kucukYuz = new Mat();
            Cv2.Resize(yuz, kucukYuz, new OpenCvSharp.Size(200, 200));

            int etiket;
            double mesafe;
            model.Predict(kucukYuz, out etiket, out mesafe);
            kucukYuz.Dispose();

            if (etiket < 0 || mesafe > 80)
            {
                return "Bilinmiyor";
            }

            return isimler[etiket] + " (" + (int)mesafe + ")";
        }
    }
}