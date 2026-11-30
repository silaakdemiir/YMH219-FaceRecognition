# YMH219-FaceRecognition

C# ve Windows Forms kullanılarak geliştirilmiş eğitsel bir yüz tanıma uygulaması. Uygulama, bilgisayar kamerasından veya seçilen bir görüntü dosyasından yüzleri algılar ve önceden kaydedilmiş yüz örnekleriyle karşılaştırarak kişiyi tanımaya çalışır.

Yüz algılama işlemi OpenCV ve Haar Cascade modeliyle, yüz tanıma işlemi ise LBPH Face Recognizer algoritmasıyla gerçekleştirilir. Uygulama, tanınan kişinin adını ve eşleşme mesafesini ekranda gösterir.

## Kullanılan Teknolojiler

- C# ve .NET 10 (Windows Forms)
- OpenCvSharp
- OpenCV
- Haar Cascade (Yüz Algılama)
- LBPH Face Recognizer (Yüz Tanıma)
- Visual Studio
- Git ve GitHub

## Kurulum ve Çalıştırma

1. Repoyu bilgisayarına klonla:

   `git clone https://github.com/silaakdemiir/YMH219-FaceRecognition.git`

2. `YMH219-FaceRecognition.slnx` dosyasını Visual Studio ile aç.
3. Gerekli NuGet paketlerinin yüklenmesini bekle.
4. F5 tuşuna basarak uygulamayı çalıştır.

## Temel Özellikler

- **Kamerayı Başlat:** Bilgisayarın kamerasını açar ve gerçek zamanlı görüntü üzerinden yüz algılama ve tanıma işlemini başlatır.
- **Kamerayı Durdur:** Kamera işlemini durdurur ve kamera kaynağını serbest bırakır.
- **Görüntü Seç:** Bilgisayardan JPG, JPEG, PNG veya BMP formatında bir görüntü seçerek yüz tanıma işlemi yapılmasını sağlar.
- **Örnek Yüz Ekle:** Kameradaki tek yüzü algılar, 200x200 boyutuna getirir ve girilen kişi adıyla `Yuzler` klasörüne kaydeder.
- **Modeli Eğit:** Kaydedilmiş yüz örneklerini kullanarak LBPH yüz tanıma modelini eğitir.
- **Yüz Algılama:** Görüntüde bulunan yüzleri yeşil bir dikdörtgen içine alır.
- **Yüz Tanıma:** Algılanan yüzü kayıtlı örneklerle karşılaştırır. Tanınan kişinin adını ve eşleşme mesafesini sonuç alanında gösterir. Eşleşme bulunamazsa "Bilinmiyor" yazar.

Modelin eğitilebilmesi için en az iki farklı kişiye ait yüz örneği bulunmalıdır.

## Ekran Görüntüleri

Kamera açıkken yüz tanıma:

![Kamera açık](screenshots/ekran1.png)

Dosyadan görüntü seçilerek yüz tanıma:

![Görüntü seçilerek yüz tanıma](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Notlar

- Uygulama Windows üzerinde çalışır.
- Kamera işlemi bilgisayarın varsayılan kamerası üzerinden gerçekleştirilir.
- Yüz tanıma işlemi için önceden yüz örneklerinin kaydedilmesi ve modelin eğitilmesi gerekir.
- Modelin eğitilmesi için en az iki farklı kişiye ait yüz örneği bulunmalıdır.
- Bir yüz örneği eklenirken görüntüde tam olarak bir yüz bulunmalıdır.
- Yüz örnekleri uygulamanın çalıştığı dizindeki `Yuzler` klasöründe saklanır.
- Haar Cascade model dosyasının `Models` klasöründe bulunması gerekir.
- Tanıma sonucu LBPH algoritmasının eşleşme mesafesine göre belirlenir. Mesafe 80'in üzerindeyse kişi bilinmiyor olarak değerlendirilir.
- Uygulama eğitsel amaçlı geliştirilmiştir. Güvenlik veya kimlik doğrulama sistemi olarak kullanılmak üzere tasarlanmamıştır.

## Öğrenci

Sıla Akdemir - 260541319
