# Mühendislik portföyü

Güneş enerjisi sistemleri, elektronik ve yazılım üzerine yaptığım çalışmaları burada topluyorum. PVsyst ve SAM ile çatı, arazi ve bataryalı GES seçeneklerini modelliyorum. Arduino çalışmalarımda ise bir sensör ölçümünün nasıl okunup bir karar kuralına dönüştürüldüğünü inceliyorum.

## Çalışmaları incele

| Alan | Portföydeki kaynak |
| --- | --- |
| Arduino | [Mesafeye göre buzzer uyarısı](dosyalar/arduino/Buzzer_Sensor/README.md) · [Ritim eskizi](dosyalar/arduino/Arduino-Buzzer-Control/Arduino-Buzzer-Control.ino) · [440 Hz melodi](dosyalar/arduino/Arduino-Button-Led-Buzzer/Arduino-Button-Led-Buzzer.ino) |
| C# | [23 Windows Forms uygulaması](projects/csharp-winforms/README.md) · [İşlev testleri](projects/csharp-winforms/README.md#otomatik-testler) |
| Fusion | [Altı tasarımın görsel galerisi](projects/cad/fusion360/README.md) · [Çift yüzlü panel, STEP](projects/cad/fusion360/cift-yuzlu-panel/Cift-Yuzlu-Panel.step) |
| Python | [Mini GES mühendislik aracı](projects/python/mini-ges/README.md) |

## Portföy yapısı ve yayın süreci

Proje dizinindeki her satır bu depoda tüm kaynak dosyalarının bulunduğu anlamına gelmez. Yeni içerik eklerken önerilen yerleşim ve yayın öncesi inceleme adımları için [portföy rehberine](docs/portfolio/README.md), [dizin planına](docs/portfolio/PROJECT-STRUCTURE.md) ve [yayın kontrol listesine](docs/portfolio/PRE-PUBLICATION-CHECKLIST.md) bak.

## Bir çalışmanın içinden · Ultrasonik park göstergesi

HC-SR04 sensöründen gelen yankı süresini santimetreye çevirip sonucu üç LED ile gösteriyorum. Eskiz, 60 cm içindeki bir nesne için yeşil LED’i seçiyor. Nesne 30 cm’ye yaklaştığında sarıya, 10 cm’ye yaklaştığında kırmızıya geçiyor. Ölçüm alınamadığında veya mesafe 60 cm’yi geçtiğinde üç LED’i de söndürüyor.

![Arduino Uno, HC-SR04 sensörü ve üç mesafe LED’inin Tinkercad bağlantı şeması](dosyalar/arduino/Ultrasonic_Park_Pilot_Prototype.png)

[Arduino eskizini incele](dosyalar/arduino/Smart_LDR_Night_Light_System/Smart_LDR_Night_Light_System.ino) · [Devreyi tam boy aç](dosyalar/arduino/Ultrasonic_Park_Pilot_Prototype.png)

## Proje dizini

Bağlantılı satırlar bu depodaki kodu veya devre çizimini açar. Diğer satırlarda projenin kapsamı ve çalışma arşivimdeki dosya türleri bulunur. Aynı çalışmanın çizimi ve eskizi dizinde ayrı satırlar alabilir.

| Çalışma | Kapsam ve materyal |
| --- | --- |
| Doğu–Batı GES karşılaştırması · PVsyst ve SAM | 110 kWp Doğu–Batı sisteminin iki yazılımdaki üretim sonuçlarının karşılaştırması. Proje, varyant, rapor ve hesap tablosu. |
| Sakarya çatı GES ve yakın gölgeleme | Çatı yerleşimi ve yakın gölgeleme varyantları. Hava verileri ve panel eğimleri de değiştiğinden iki varyant arasındaki üretim farkı birden fazla etkene bağlı. |
| Sakarya hibrit çatı GES ve batarya | PVsyst hibrit çatı modeli, batarya varyantı ve simülasyon raporu. |
| Sakarya arazi GES | PVsyst arazi sistemi için yerleşim, simülasyon varyantı ve üretim raporu. |
| Adapazarı GES · SAM | Adapazarı için şebekeye bağlı GES model dosyası. |
| Adapazarı PV ve batarya · SAM | Bataryalı sistemin gölgeli ve gölgesiz SAM modelleri ile sonuç özeti. |
| Sabit sistem ve tek eksenli tracker | SAM tracker modeli ve sabit sistemle karşılaştırma tablosu. İki tasarımın kurulu güçleri farklı. |
| Gölgeleme ve bifacial panel · SAM | Çift yüzlü modüllerde gölgeleme senaryosu ve sonuç özeti. |
| GES tasarımı ve ikinci sürümü | PVsyst tasarımının iki sürümü, simülasyon varyantları ve proje arşivleri. |
| 5 kWh denemesi · PVsyst | PVsyst proje tanımı ve simülasyon varyantı. |
| GES operasyon takibi | Tesis, üretim ve bakım kayıtları için Excel şablonu ve günlük takip sürümü. |
| GES Atölyesi · Hard Mode | Saha senaryolarıyla pratik yapmak için çevrimdışı HTML uygulaması, web sürümü ve sunucu kaynakları. |
| Python temel programlama alıştırmaları | Koşullar, döngüler, fonksiyonlar ve veri girişi üzerine 25 kaynak dosyası. İki alıştırmanın önceki sürümleri de arşivde. |
| Akım hesabı · Python | Python hesaplama alıştırması (.py). |
| Enerji hesabı · Python | Python hesaplama alıştırması (.py). |
| Enerji raporu · Python | Python hesaplama alıştırması (.py). |
| Enerji sistemleri alıştırması · Python | Python hesaplama alıştırması (.py). |
| Gerekli akü kapasitesi · Python | Python hesaplama alıştırması (.py). |
| GES hesaplayıcı · Python | Python hesaplama alıştırması (.py). |
| Güç hesabı ve inverter seçimi · Python | Python hesaplama alıştırması (.py). |
| [Mini GES mühendislik aracı · Python](projects/python/mini-ges/README.md) | Özgün kaynak ve ayrı düzeltilmiş sürüm; varsayımlar ve otomatik kontrollerin kapsamı proje README’sinde. |
| Panel üretim hesabı · Python | Python hesaplama alıştırması (.py). |
| Piezo ile 440 Hz ritim · Arduino | [Eskiz](dosyalar/arduino/Arduino-Button-Led-Buzzer/Arduino-Button-Led-Buzzer.ino) · [Aynı kodun ikinci kaydı](dosyalar/arduino/Piezo_440hz_Ritim_Bestesi_Ardunio/Piezo_440hz_Ritim_Bestesi_Ardunio.ino). D2'de 440 Hz ritim çalan aynı kod iki dosya adıyla kayıtlı. Bu eskizde buton okuma veya LED sürme komutu yok. |
| Buzzer ritim denemesi · Arduino | [Eskiz](dosyalar/arduino/Arduino-Buzzer-Control/Arduino-Buzzer-Control.ino). D2 çıkışındaki altı ses ve bekleme süresini tekrarlayan ritim eskizi. |
| Butonla LED kontrolü · Arduino | [Eskiz](dosyalar/arduino/Button_LED_Controller/Button_LED_Controller.ino). D2 dijital girişi dahili pull-up kullanıyor. Butona basılınca D13 çıkışındaki tek LED yanıyor. |
| LED açma ve kapama · Arduino | [Eskiz](dosyalar/arduino/Ilk_Projem_Led_Acma_Kapama_Arduino/Ilk_Projem_Led_Acma_Kapama_Arduino.ino). D10 çıkışındaki LED bir saniye açık, bir saniye kapalı kalacak şekilde programlanmış. |
| Işığa duyarlı LED · Arduino | [Eskiz](dosyalar/arduino/Pot_LED_Brightness/Pot_LED_Brightness.ino). A0 üzerindeki LDR sinyalini iki eşikle değerlendiriyor. D13 çıkışındaki LED'i açıp kapatıyor. |
| D6 buzzer · 1 kHz · Arduino | [Eskiz](dosyalar/arduino/PotPy-Link/PotPy-Link.ino). PotPy-Link.ino D6 üzerinde bir saniyelik ses ve sessizlik üretiyor. Seri port kullanmıyor. |
| Ultrasonik park mesafesi göstergesi · Arduino | [Eskiz](dosyalar/arduino/Smart_LDR_Night_Light_System/Smart_LDR_Night_Light_System.ino). HC-SR04 ölçümünü 10, 30 ve 60 cm eşikleriyle üç LED'e aktarıyor. Tinkercad park görselinde aynı kod bölümü okunuyor. |
| Sıcaklık uyarısı · Arduino | [Eskiz](dosyalar/arduino/Smart_Temperature-Triggered_LED_Alert_System/Smart_Temperature-Triggered_LED_Alert_System.ino). D2 pinindeki DHT11 sıcaklığı 35 °C ve üzerine çıktığında kod D9 pinindeki LED'i yakıyor. |
| Potansiyometre okuma · Arduino | [Eskiz](dosyalar/arduino/Ultrasonic_Park_Pilot/Ultrasonic_Park_Pilot.ino). A0 değerini 200 ms arayla 9600 baud üzerinden gönderiyor. Çıktı biçimi Python logger ile uyumlu. |
| Seri veri logger · Arduino ve Python | Seri porttan gelen değerleri zaman damgasıyla CSV’ye kaydeden Python aracı. Yerel arşivde 36 veri satırlık bir örnek var. |
| Smart Level Alarm · Arduino ve Tinkercad | [Kod](dosyalar/arduino/Smart_Level_Alarm/Smart_Level_Alarm.ino) · [Devre çizimi](dosyalar/arduino/Smart_Level_Alarm/devre.png). Potansiyometre üç uyarı düzeyi seçer. Kırmızı bölgede 1 kHz ses başlar. Değer 5 saniye boyunca 340’ın altında kalırsa kod RGB geçişini başlatır. Uno’da `tone()` D11 üzerindeki yeşil kanalın PWM çıkışını etkileyebilir. [Arduino belgesi](https://github.com/arduino/reference-en/blob/master/Language/Functions/Advanced%20IO/tone.adoc) |
| Smart Night Light · Arduino ve Tinkercad | [Kod](dosyalar/arduino/Smart_Night_Light/Smart_Night_Light.ino) · [Devre çizimi](dosyalar/arduino/Smart_Night_Light/devre.png). Kart, LDR değerini A0 girişinden 100 ms arayla okur. Değer 500’ün altındayken D2’deki LED yanar, 500 ve üzerindeyken söner. |
| Butonla tek LED kontrolü · Tinkercad | [Devre görseli](dosyalar/arduino/Button_LED_Controller_Prototype.png) · [Eskiz](dosyalar/arduino/Button_LED_Controller/Button_LED_Controller.ino). Görselde tek LED, buton ve direnç var. D2 buton ve D13 LED bağlantıları eskizle uyumlu. |
| Potansiyometre ve LED parlaklık devresi · Tinkercad | [Devre görseli](dosyalar/arduino/Pot_LED_Brightness_Prototype.png). Görselde potansiyometre ve tek LED var. Benzer adlı eskiz LDR eşikleriyle çalışıyor. Görseldeki parlaklık denetimine ait kod eşleşmesi açık. |
| Ultrasonik park devresi · Tinkercad | [Devre görseli](dosyalar/arduino/Ultrasonic_Park_Pilot_Prototype.png) · [Eskiz](dosyalar/arduino/Smart_LDR_Night_Light_System/Smart_LDR_Night_Light_System.ino). HC-SR04 ve üç LED görünüyor. Ekrandaki pulseIn çağrısı, mesafe formülü ve üç eşik Smart_LDR_Night_Light_System.ino ile örtüşüyor. |
| Buton, LED ve buzzer devresi · Tinkercad | [Devre görseli](dosyalar/arduino/Arduino-Button-Led-Buzzer.png). Görselde buton, tek LED ve buzzer yer alıyor. Aynı adlı eskiz yalnızca D2 üzerinde ritim çalıyor. Tüm devreyi yöneten kod eşleşmesi açık. |
| Tek buzzer kontrol devresi · Tinkercad | [Devre görseli](dosyalar/arduino/Arduino-Buzzer-Control.png) · [Eskiz](dosyalar/arduino/PotPy-Link/PotPy-Link.ino). UNO üzerindeki D6 bağlantısı PotPy-Link.ino ile uyumlu. Arduino-Buzzer-Control.ino ise D2 kullanıyor. Görselden çalma ritmi belirlenemiyor. |
| Buton ve üç LED devresi · Tinkercad | [Devre görseli](dosyalar/arduino/Button_LED_Controller.png). Yeni çizimde bir buton, iki kırmızı ve bir yeşil LED var. Önceki prototip ile D13 eskizi tek LED kullanıyor. Üç LED'i yöneten kod eşleşmesi açık. |
| Kayar LED · Tinkercad | [Devre görseli](dosyalar/arduino/Kayar_Led.png). Dört kırmızı LED ve sürgülü anahtar görünüyor. Klasörde bu devreyle eşleşen bir eskiz bulunmadı. |
| Trafik ışığı · Tinkercad | [Devre görseli](dosyalar/arduino/Trafik_I%C5%9F%C4%B1%C4%9F%C4%B1.png). Kırmızı, sarı ve yeşil LED'li devre görseli. Klasörde ışıkların geçiş sırasını ve sürelerini belirleyen bir eskiz bulunmadı. |
| Akıllı ev kontrol ekranı · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Ak%C4%B1ll%C4%B1_Ev/Ak%C4%B1ll%C4%B1_Ev.sln) · Anahtar değişikliklerini kaydeder, iki cihazın durumunu raporlar ve geçmişi siler. |
| Menü ve indirim hesabı · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/benim%20mekan/benim%20mekan.sln) · Dört menü grubundan yapılan seçimin normal, %50 ve %10 indirimli toplamını hesaplar. |
| Okul ve salon seçimi · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/OkulNo_Salon_Secimi/OkulNo_Salon_Secimi.sln) · Pozitif okul numarasına göre iki örnek salondan birini seçer. Sınır değeri 7331’dir. |
| Sayı girişi · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_1/Proje_1.sln) · 0–9 tuşlarıyla son seçilen rakamı ekranda gösterir. |
| Resim galerisi · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_2_Resim-Galerisi/Proje_2_Resim-Galerisi.sln) · Dört seçenekle günün farklı saatlerini gösteren çizimler arasında geçiş yapar. |
| Lamba kontrolü · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_3_Lamba-Kontrol/Proje_3_Lamba-Kontrol.sln) · Salon, mutfak ve garaj için üç bağımsız durum göstergesini günceller. |
| Dört işlem · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_4_DortIslem/Proje_4_DortIslem.sln) · Dört işlem, kare alma ve son iki giriş için (a + b) × 4 + 5 işlemini yapar. |
| İndirimli ürün fiyatı · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_5_indirimli_urun/Proje_5_indirimli_urun.sln) · Ürün fiyatına %10, %25, %50 veya %75 indirim uygular. Sonucu kuruşa yuvarlar. |
| Sınav neti hesabı · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/Proje_6-Net_Hesaplama/Proje_6-Net_Hesaplama.sln) · Türkçe ve matematik netlerini doğru sayısından yanlış sayısının üçte birini çıkararak hesaplar. |
| Not ve devamsızlık girişi · C# WinForms | [Visual Studio çözümü](projects/csharp-winforms/soru/soru.sln) · %35, %45 ve %20 ağırlıklı notları, devamsızlığı ve disiplin seçimini değerlendirir. |
| Notion mühendislik proje ve görev kayıtları | Projeleri kaynak, doğrulama durumu ve sıradaki adımla ilişkilendirdiğim takip düzeni. |

