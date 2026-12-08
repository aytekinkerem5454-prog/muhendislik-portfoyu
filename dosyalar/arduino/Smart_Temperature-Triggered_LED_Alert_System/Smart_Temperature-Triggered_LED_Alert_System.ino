#include <DHT.h>

#define DHTPIN 2       // DHT11 veri bacağı D2 pinine bağlı
#define DHTTYPE DHT11  // Sensör tipi DHT11

DHT dht(DHTPIN, DHTTYPE);

const int ledPin = 9;  // LED direnç üzerinden D9 pinine bağlı

const unsigned long okumaAraligiMs = 2000;
const unsigned long hataIsigiMs = 200;

void setup() {
  Serial.begin(9600);
  Serial.println("DHT11 Sıcaklık Sensörü Aktif!");
  
  dht.begin();
  pinMode(ledPin, OUTPUT);
}

void loop() {
  // DHT11'den sıcaklık değerini Celsius cinsinden oku
  float temperature = dht.readTemperature();

  // Sensörden veri okunup okunmadığını kontrol et
  if (isnan(temperature)) {
    Serial.println("DHT11 sensöründen veri okunamadı, bağlantıları kontrol et!");
    // Kısa yanıp sönme geçersiz ölçümü gösterir.
    digitalWrite(ledPin, HIGH);
    delay(hataIsigiMs);
    digitalWrite(ledPin, LOW);
    delay(okumaAraligiMs - hataIsigiMs);
    return;
  }

  // Okunan sıcaklığı Seri Ekrana yazdır
  Serial.print("Sıcaklık: ");
  Serial.print(temperature);
  Serial.println(" °C");

  // 35 derece eşik kontrolü
  if (temperature >= 35) {
    digitalWrite(ledPin, HIGH); // Sıcaklık 35 derece ve üzerindeyse LED'i yak
  } else {
    digitalWrite(ledPin, LOW);  // Değilse söndür
  }

  // DHT11 için ideal okuma aralığı (2 saniye)
  delay(okumaAraligiMs);
}
