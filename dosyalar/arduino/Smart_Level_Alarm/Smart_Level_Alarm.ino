// Pin tanımlamaları
const int potPin = A0;
const int kirmiziLed = 4;
const int sariLed = 3;
const int yesilLed = 2;
const int buzzerPin = 5;

// RGB LED PWM pinleri
const int rgbKirmizi = 9;
const int rgbMavi = 10;
const int rgbYesil = 11;

// Zaman takibi için değişkenler
unsigned long kirmiziBaslangic = 0;
bool kirmizidaMi = false;
int renkAdimi = 0;

void setup() {
  pinMode(kirmiziLed, OUTPUT);
  pinMode(sariLed, OUTPUT);
  pinMode(yesilLed, OUTPUT);
  pinMode(buzzerPin, OUTPUT);

  pinMode(rgbKirmizi, OUTPUT);
  pinMode(rgbMavi, OUTPUT);
  pinMode(rgbYesil, OUTPUT);

  Serial.begin(9600);
}

void loop() {
  int potDegeri = analogRead(potPin);
  Serial.println(potDegeri);

  if (potDegeri < 340) {
    // Kırmızı bölge aktif
    digitalWrite(kirmiziLed, HIGH);
    digitalWrite(sariLed, LOW);
    digitalWrite(yesilLed, LOW);
    tone(buzzerPin, 1000);

    // Kırmızı bölgeye ilk girildiği anı kaydet
    if (!kirmizidaMi) {
      kirmizidaMi = true;
      kirmiziBaslangic = millis();
    }

    // 5 saniye (5000 ms) dolduysa hızlı renk geçişi yap
    if (millis() - kirmiziBaslangic >= 5000) {
      renkGecisiYap();
    }
  } else {
    // Kırmızı bölgeden çıkıldı, sayacı ve RGB LED'i sıfırla
    kirmizidaMi = false;
    analogWrite(rgbKirmizi, 0);
    analogWrite(rgbMavi, 0);
    analogWrite(rgbYesil, 0);
    noTone(buzzerPin);

    if (potDegeri < 680) {
      // Sarı bölge
      digitalWrite(kirmiziLed, LOW);
      digitalWrite(sariLed, HIGH);
      digitalWrite(yesilLed, LOW);
    } else {
      // Yeşil bölge
      digitalWrite(kirmiziLed, LOW);
      digitalWrite(sariLed, LOW);
      digitalWrite(yesilLed, HIGH);
    }
  }

  delay(15); // Hızlı tepki için kısa bekleme
}

// Hızlı ve canlı gökkuşağı renk geçişi fonksiyonu
void renkGecisiYap() {
  renkAdimi = (renkAdimi + 15) % 765; // Hız 3 katına çıkarıldı

  if (renkAdimi < 255) {
    // Kırmızıdan Yeşile hızlı geçiş
    analogWrite(rgbKirmizi, 255 - renkAdimi);
    analogWrite(rgbYesil, renkAdimi);
    analogWrite(rgbMavi, 0);
  } else if (renkAdimi < 510) {
    // Yeşilden Maviye hızlı geçiş
    int adim = renkAdimi - 255;
    analogWrite(rgbKirmizi, 0);
    analogWrite(rgbYesil, 255 - adim);
    analogWrite(rgbMavi, adim);
  } else {
    // Maviden Kırmızıya hızlı geçiş
    int adim = renkAdimi - 510;
    analogWrite(rgbKirmizi, adim);
    analogWrite(rgbYesil, 0);
    analogWrite(rgbMavi, 255 - adim);
  }
}
