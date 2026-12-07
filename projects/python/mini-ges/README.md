# Mini GES mühendislik aracı

Basit bir fotovoltaik dizi ön kontrolü için Python komut satırı aracı.

## Bu depodaki sürümler

- original/mini_ges_muhendislik_araci.py: kullanıcı tarafından sağlanan özgün script; düzeltilmiş sürümden ayrı tutulur.
- corrected/mini_ges_muhendislik_araci.py: soğuk Voc, MPPT pencere ve akım kontrolleri ile birim ve giriş kontrollerini içeren gözden geçirilmiş sürüm.
- tests/test_mini_ges_muhendislik_araci.py: unittest kontrolleri.

## Çalıştırma ve doğrulama

Python 3 ile düzeltilmiş aracı çalıştır: python corrected/mini_ges_muhendislik_araci.py

Proje klasöründe (`projects/python/mini-ges`) kontrolleri çalıştır: `python -m unittest discover -s tests -v`.

Test paketi **10 test** içerir. İki test, aynı STC koşullarındaki panel değerleri için Voc > Vmp ve Isc > Imp ilişkilerini ve eşitlik sınırını denetler. Testler nominal hesap, soğuk Voc sınırı, MPPT gerilim penceresi, çalışma ve kısa devre akım sınırları, sıfır string, geçersiz güç faktörü ve tek faz akım hesabını kapsar.

## Hesap varsayımları ve sınırlar

- Soğuk Voc doğrusal katsayı yaklaşımıyla, modül datasheet’indeki negatif Voc sıcaklık katsayısı ve en düşük tasarım sıcaklığından hesaplanır.
- String Vmp yalnızca STC değerinden kontrol edilir; sıcaklığa göre Vmp değişimi modellenmez.
- Paralel stringlerin aynı tek MPPT’ye bağlı olduğu varsayılır. Ayrı MPPT’ler varsa her biri ayrı hesaplanmalıdır.
- Isc, inverter MPPT kısa devre akımı sınırıyla doğrudan karşılaştırılır. Yerel mevzuatın gerektirdiği ek katsayılar burada uygulanmaz.
- Günlük enerji, eşdeğer güneşlenme saati ve kullanıcı girdisi performans oranıyla kaba tahmindir; simülasyon veya üretim garantisi değildir.
- AC akımı inverter AC aktif güç sınırı, faz, gerilim ve güç faktöründen hesaplanır. Gerçek çalışma akımını temsil etmez.
- Bu araç ön tasarım kontrolüdür; kapsamlı dizi tasarımı, koruma koordinasyonu veya mevzuat doğrulaması değildir.

## Kaynak ve lisans

Özgün dosya ile düzeltilmiş sürüm ayrı tutulmuştur. Bu depoda lisans dosyası bulunmadığından üçüncü tarafların yeniden kullanım koşulları tanımlanmamıştır. Özgün kaynak kullanıcı tarafından sağlanmıştır; proje içeriği teknik ve lisans incelemesine açıktır.
