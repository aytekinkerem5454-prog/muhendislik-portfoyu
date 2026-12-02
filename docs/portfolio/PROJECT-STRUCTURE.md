# Önerilen portföy dizin planı

Bu bir hedef yerleşim önerisidir; klasörler henüz proje kaynaklarıyla doldurulmamıştır. Geçiş sırasında özgün dosyaları yerinde koru, yinelenen kopyaları birleştirme ve her taşımayı ayrı PR’da gözden geçir.

```text
docs/
  portfolio/
    README.md
    PROJECT-STRUCTURE.md
    PRE-PUBLICATION-CHECKLIST.md
projects/
  solar-pv/
    pvsyst/
    sam/
  bess/
    models/
    assumptions/
  python/
    mini-ges/
      original/
      corrected/
      tests/
  arduino-iot/
    firmware/
    circuits/
    media/
  csharp-winforms/
  excel/
    ges-operations/
  web/
    ges-atolyesi/
  cad/
    fusion360/
```

## Taşıma ilkeleri

- Python mini GES aracı için özgün kaynak ile düzeltilmiş/iyileştirilmiş sürüm ayrı tutulur. tests/ yalnızca gerçekten çalıştırılmış testler ve açıklanmış sonuçlarla doldurulur.
- PVsyst ve SAM proje girdileri, çıktı raporları ve karşılaştırma tabloları birbirinden ayırt edilir; farklı modelleme girdileri eşdeğer deney gibi sunulmaz.
- BESS senaryolarında güç, enerji, süre, dispatch ve yük varsayımları açıkça belirtilir.
- Arduino kaynakları, devre çizimleri ve fiziksel uygulama fotoğrafları ayrı tutulur. Birbiriyle eşleştiği doğrulanmamış kod ve görseller bağlanmaz.
- C# projeleri uygulama başına ayrılır; özgün proje ile düzeltilmiş kopya karıştırılmaz.
- Excel çalışma kitaplarında örnek/veri sahibi bilgisi ve makro davranışı yayın öncesi incelenir.
- GES Atölyesi için kaynak kod, dağıtım çıktısı ve gerçek tarayıcı doğrulaması ayrı kaydedilir.
- Fusion 360 kaynakları ancak tasarım dosyası, görseller ve paylaşım lisansı gözden geçirildikten sonra eklenir.

Yapı taşınırken README bağlantıları güncellenir ve dosya geçmişinin korunup korunmayacağı her değişiklikte ayrıca değerlendirilir.
