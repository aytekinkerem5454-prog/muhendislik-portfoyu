# Mesafeye göre buzzer uyarısı

[Eskiz](Buzzer_Sensor.ino), ultrasonik sensörden yankı süresini okur, sonucu santimetreye çevirir ve seri monitöre 9600 baud ile yazar. Trigger D6, Echo D7 ve buzzer D5 pinini kullanır.

| Ölçülen tam santimetre | D5 çıkışı |
| --- | --- |
| 1–10 | Sürekli açık |
| 11–25 | 80 ms açık, 80 ms kapalı |
| 26–45 | 150 ms açık, 300 ms kapalı |
| 0 veya 46 ve üzeri | Kapalı |

Arduino IDE’de `Buzzer_Sensor.ino` dosyasını aç. Özgün `Buzzer_sens_r.ino` dosyası, IDE klasör adıyla eşleşmesi için bu adla kaydedildi.

**Yazılım kontrolü.** Bilgisayarda yankı süresi taklit edilerek 0, 1, 10, 11, 25, 26, 45 ve 46 cm için çıkış seviyeleri ve bekleme süreleri kontrol edildi. Sekiz durum da beklenen sonucu verdi. Uno derlemesinde Windows, AVR derleyicisini DLL yerleşim hatası nedeniyle başlatamadı. Fiziksel devrede ölçüm yapılmadı.
