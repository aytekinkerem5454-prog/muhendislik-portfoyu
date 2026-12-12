# C# Windows Forms uygulamaları

Her satır bağımsız bir Visual Studio çözümüdür. Çalıştırmak için proje klasörünü kaynaklarıyla birlikte indir, Windows’ta .NET Framework 4.7.2 hedefleme paketi yüklü Visual Studio ile `.sln` dosyasını aç ve F5’e bas.

| Çözüm | Uygulama |
| --- | --- |
| [Sınıf ve tema seçimi](03.12.2026-Uygulama/03.12.2026-Uygulama.sln) | Seçilen sınıfa göre eğitim kademesini gösterir, açık veya koyu renkleri uygular. |
| [Donanım sınıflandırma](03.12.2026-Uygulama2/03.12.2026-Uygulama2.sln) | Listeden seçilen bilgisayar bileşenini iç veya dış donanım olarak sınıflandırır. |
| [Sayı sayacı](03.12.2026-Uygulama3/03.12.2026-Uygulama3.sln) | Metin kutusundaki tam sayıyı iki düğmeyle bir artırır veya azaltır. |
| [Hareket hızları](03.12.2026-Uygulama4/03.12.2026-Uygulama4.sln) | Timer ve PictureBox ile at görselini üç farklı hızda hareket ettirir. |
| [At yarışı simülasyonu](At_Yarışı/At_Yarışı.sln) | Üç yarışçının rastgele ilerlemesini, lideri ve oyun içi bakiyeyi gösterir. |
| [Beşin katları](Perf_Soru/Perf_Soru.sln) | Girilen iki tam sayı arasındaki beşin katlarını uç değerler dahil listeler. |
| [Donanım listesini ayırma](10.12.2026-Uygulama5/10.12.2026-Uygulama5.sln) | On bileşeni iç ve dış donanım listelerine ayırır. |
| [1’den 10’a sayılar](10.12.2026-Uygulama6/10.12.2026-Uygulama6.sln) | Yazdır düğmesi bir while döngüsüyle 1’den 10’a kadar olan sayıları listeler. |
| [Sayı toplama](10.12.2026-Uygulama7/10.12.2026-Uygulama7.sln) | En fazla üç sayı ekler, toplamı gösterir ve listeyi sıfırlar. |
| [Kişi rehberi](10.12.2026-Uygulama8/10.12.2026-Uygulama8.sln) | Ad ve soyadları sıralar, yazarken filtreler ve seçilen kaydı siler. Kayıtlar bellekte tutulur. |
| [Cyber-Matrix](Random/Random.sln) | Fareyle parçacıkları hareket ettirir. R tuşu temayı değiştirir, boşluk tuşu parçacıkları yeniden dağıtır. |
| [Cyber-Shooter](Oyun_2/Oyun_2.sln) | WASD veya yön tuşlarıyla hareket edilen bir arcade oyunu. R tuşu oyunu yeniden başlatır. |
| [Cyber-Arena Roguelite](Oyun_3/Oyun_3.sln) | Enter ile başlar. Oyuncu kristal toplar ve seviye atladıkça güçlendirme seçer. |

Hareket ve yarış örneklerindeki üç at çizimi bu portföy için geometrik şekillerden üretildi ve form kaynaklarına gömüldü.

**İlk altı çözüm.** Bu çözümler, seçilen kaynaklardan MSBuild ile `Release | Any CPU` yapılandırmasında derlendi. `Perf_Soru` iki kullanılmayan alan için CS0169 uyarısı verdi. Form etkileşimleri ilk derleme kontrolünün kapsamı dışındaydı.

**10 Aralık tarihli yedi çözüm.** MSBuild ile .NET Framework 4.7.2 için Release modunda derlendi. Windows’ta formlar oluşturularak tekrarlı listeleme, toplama ve sıfırlama, rehberde arama ve silme, parçacık teması, oyun başlangıcı, hareket ve çizim kontrolleri çalıştırıldı. Oyun kontrolleri ilk kareler ve temel etkileşimlerle sınırlı.

**Portföy kopyalarındaki düzeltmeler.** Uygulama 5’te anakartın yazımı düzeltildi. Uygulama 5 ve 6’da düğmeye yeniden basıldığında liste önce temizleniyor.

**3 Aralık tarihli Donanım sınıflandırma örneği.** Bu örnekte iki bağımsız `if` kullanıldığı için dış donanım seçildiğinde sınıflandırmayı “Hatalı Seçim” mesajı da izler. Listede seçim yapılmadan düğmeye basılması da kodda ele alınmamıştır.
