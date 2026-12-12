# C# Windows Forms uygulamaları

Bu dizinde 23 eğitim uygulaması var. Her satır bağımsız bir Visual Studio çözümüdür. Çalıştırmak için proje klasörünü kaynaklarıyla birlikte indir, Windows’ta .NET Framework 4.7.2 hedefleme paketi yüklü Visual Studio ile `.sln` dosyasını aç ve F5’e bas.

| Çözüm | Uygulama |
| --- | --- |
| [Sınıf ve tema seçimi](03.12.2026-Uygulama/03.12.2026-Uygulama.sln) | Seçilen sınıfa göre eğitim kademesini gösterir, açık veya koyu renkleri uygular. |
| [Donanım sınıflandırma](03.12.2026-Uygulama2/03.12.2026-Uygulama2.sln) | Listeden seçilen bilgisayar bileşenini iç veya dış donanım olarak sınıflandırır. |
| [Sayı sayacı](03.12.2026-Uygulama3/03.12.2026-Uygulama3.sln) | Metin kutusundaki tam sayıyı iki düğmeyle bir artırır veya azaltır. |
| [Hareket hızları](03.12.2026-Uygulama4/03.12.2026-Uygulama4.sln) | Timer ve PictureBox ile at görselini üç farklı hızda hareket ettirir. |
| [At yarışı simülasyonu](At_Yarışı/At_Yarışı.sln) | Üç yarışçının rastgele ilerlemesini, lideri ve oyun içi bakiyeyi gösterir. |
| [Beşin katları](Perf_Soru/Perf_Soru.sln) | Girilen iki tam sayı arasındaki beşin katlarını uç değerler dahil listeler. Tek seferde en çok 10.000 sonuç gösterir. |
| [Donanım listesini ayırma](10.12.2026-Uygulama5/10.12.2026-Uygulama5.sln) | On bileşeni iç ve dış donanım listelerine ayırır. |
| [1’den 10’a sayılar](10.12.2026-Uygulama6/10.12.2026-Uygulama6.sln) | Yazdır düğmesi bir while döngüsüyle 1’den 10’a kadar olan sayıları listeler. |
| [Sayı toplama](10.12.2026-Uygulama7/10.12.2026-Uygulama7.sln) | En fazla üç sayı ekler, toplamı gösterir ve listeyi sıfırlar. |
| [Kişi rehberi](10.12.2026-Uygulama8/10.12.2026-Uygulama8.sln) | Ad ve soyadları sıralar, yazarken filtreler ve seçilen kaydı siler. Kayıtlar bellekte tutulur. |
| [Cyber-Matrix](Random/Random.sln) | Fareyle parçacıkları hareket ettirir. R tuşu temayı değiştirir, boşluk tuşu parçacıkları yeniden dağıtır. |
| [Cyber-Shooter](Oyun_2/Oyun_2.sln) | WASD veya yön tuşlarıyla hareket edilen bir arcade oyunu. R tuşu oyunu yeniden başlatır. |
| [Cyber-Arena Roguelite](Oyun_3/Oyun_3.sln) | Enter ile başlar. Oyuncu kristal toplar ve seviye atladıkça güçlendirme seçer. |
| [Akıllı ev kontrol ekranı](Ak%C4%B1ll%C4%B1_Ev/Ak%C4%B1ll%C4%B1_Ev.sln) | Anahtar değişikliklerini kaydeder, iki cihazın durumunu raporlar ve geçmişi siler. |
| [Menü ve indirim hesabı](benim%20mekan/benim%20mekan.sln) | Dört menü grubundan yapılan seçimin normal, %50 ve %10 indirimli toplamını hesaplar. |
| [Okul ve salon seçimi](OkulNo_Salon_Secimi/OkulNo_Salon_Secimi.sln) | Pozitif okul numarasına göre iki örnek salondan birini seçer. Sınır değeri 7331’dir. |
| [Sayı girişi](Proje_1/Proje_1.sln) | 0–9 tuşlarıyla son seçilen rakamı ekranda gösterir. |
| [Resim galerisi](Proje_2_Resim-Galerisi/Proje_2_Resim-Galerisi.sln) | Dört seçenekle günün farklı saatlerini gösteren çizimler arasında geçiş yapar. |
| [Lamba kontrolü](Proje_3_Lamba-Kontrol/Proje_3_Lamba-Kontrol.sln) | Salon, mutfak ve garaj için üç bağımsız durum göstergesini günceller. |
| [Dört işlem](Proje_4_DortIslem/Proje_4_DortIslem.sln) | Dört işlem, kare alma ve son iki giriş için (a + b) × 4 + 5 işlemini yapar. |
| [İndirimli ürün fiyatı](Proje_5_indirimli_urun/Proje_5_indirimli_urun.sln) | Ürün fiyatına %10, %25, %50 veya %75 indirim uygular. Sonucu kuruşa yuvarlar. |
| [Sınav neti hesabı](Proje_6-Net_Hesaplama/Proje_6-Net_Hesaplama.sln) | Türkçe ve matematik netlerini doğru sayısından yanlış sayısının üçte birini çıkararak hesaplar. |
| [Not ve devamsızlık girişi](soru/soru.sln) | %35, %45 ve %20 ağırlıklı notları, devamsızlığı ve disiplin seçimini değerlendirir. |

At çizimleri ve galeri manzaraları bu portföy için geometrik şekillerle üretildi. Ev ve lamba örnekleri yalnızca form durumunu değiştirir. Okul ve not kuralları eğitim senaryosuna aittir. Yarıştaki bakiye sanaldır. Bakiye tükenince **Başa Sar** ile yeni oturum açılır.

## Otomatik testler

Windows’ta Visual Studio veya Build Tools, .NET masaüstü geliştirme bileşenleri ve .NET Framework 4.7.2 hedefleme paketi gerekir. Depo kökünden PowerShell ile çalıştırın.

~~~powershell
.\projects\csharp-winforms\tests\run.ps1
~~~

[Çalıştırıcı](tests/run.ps1) her çözümü Release ve Any CPU ayarlarıyla yeniden derler. [Testler](tests/Checks.cs) tr-TR kültüründe formu ekran dışında açar ve kontrollerin bağlı olduğu olayları tetikler. Çözüm listesiyle test listesi uyuşmazsa veya bir kontrol başarısız olursa süreç hata koduyla çıkar. [GitHub Actions](../../.github/workflows/winforms.yml) aynı komutu Windows üzerinde çalıştırır.

| Grup | Denetlenen davranışlar |
| --- | --- |
| Sınıf, donanım ve listeler | 17 sınıf, iki tema, yedi donanım seçimi, boş seçim, her öğe için tek uyarı, tekrar basıldığında yinelenmeyen listeler |
| Sayısal formlar | Tam sayı sınırları, ters ve çok geniş aralık, boş ve geçersiz veri, sıfıra bölme, taşma, virgüllü sayılar, kota ve sıfırlama |
| Rehber ve okul | Türkçe harflerle arama, yinelenen kişi, filtreli silme, salon sınırı, ağırlıklı not, belge eşikleri, devamsızlık ve disiplin |
| Ev, galeri, tuş takımı, menü | Durum raporu, üç anahtarın sekiz durumu, dört ayrı görüntü, on tuş ve her menü grubu için seçimsiz durum dahil 625 kombinasyon |
| Hareket ve yarış | Üç hız, ekran sınırı, geçersiz tutar, ikinci kez başlatma, bitiş, üç farklı kazanan, kayıp ve yeniden oynama |
| Cyber-Matrix | Tema çevrimi, parçacıklar, fare olayları, 10.000 zamanlayıcı adımı ve çizim |
| Cyber-Shooter | Hareket, isabet, puan, oyun sonu, yeniden başlatma ve 10.000 ek zamanlayıcı adımı |
| Cyber-Arena | Menü, hızlı hareket, puan, dalga, kristal, kart seçimi, oyun sonu ile aynı ana denk gelen seviye atlama ve 10.000 ek zamanlayıcı adımı |

**Kapsam.** 23 Release formu açılır. 13 formun işlevleri bu sürümde sınanır. Diğer 10 formda ileti kutusunun testi durdurmaması için [ayrı derleme](tests/Dialogs.targets) aynı kaynaklara bir [mesaj kaydedici](tests/DialogRecorder.cs) ekler. Böylece mesajın metni ve sayısı denetlenir. Gerçek ileti kutusunun görünümü sınanmaz.

Oyunlarda zamanlayıcılar programla ilerletilir. Bazı bitiş, çarpışma ve kart senaryoları kontrollü başlangıç durumları kullanır. Bu kontroller farklı ekran ölçeklerinde görsel incelemeyi, gerçek süreli performans ölçümünü veya olası her oyun durumunu kapsamaz.
