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

Hareket ve yarış örneklerindeki üç at çizimi bu portföy için geometrik şekillerden üretildi ve form kaynaklarına gömüldü.

**Derleme.** Altı çözüm, seçilen kaynaklardan MSBuild ile `Release | Any CPU` yapılandırmasında derlendi. `Perf_Soru` iki kullanılmayan alan için CS0169 uyarısı verdi. Form etkileşimleri bu kontrolde çalıştırılmadı.

**Kaynakta görülen davranış.** Donanım örneğinde iki bağımsız `if` kullanıldığı için dış donanım seçildiğinde sınıflandırmayı “Hatalı Seçim” mesajı da izler. Listede seçim yapılmadan düğmeye basılması da kodda ele alınmamıştır.
