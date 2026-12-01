const int buzzerPin = 2;
const unsigned int frekansHz = 440;
const unsigned int zamanBirimiMs = 250;

// Pozitif değer ses, negatif değer sessizlik.
// Örneğin 2 = 500 ms ses, -2 = 500 ms sessizlik.
const int ritimler[][8] = {
  {2, -2, 2, -2},
  {1, -1, 1, -1, 2, -2},
  {2, -1, 1, -1, 2, -1},
  {1, -1, 1, -1, 1, -1, 1, -1},
  {1, -1, 2, -1, 1, -2},
  {3, -1, 1, -1, 1, -1},
  {2, -2, 1, -3},
  {1, -1, 1, -1, 4}  // Son vuruş 1 saniye
};

const int calisSirasi[] = {
  0, 1, 0, 2, 6, 1, 2, 6,  // Giriş
  3, 4, 3, 5, 1, 4, 3, 6,  // Hareketli bölüm
  0, 1, 2, 6, 1, 5, 6, 7   // Dönüş ve final
};

void setup() {
  pinMode(buzzerPin, OUTPUT);
}

void loop() {
  for (int ritim : calisSirasi) {
    for (int sure : ritimler[ritim]) {
      if (sure == 0) {
        break;
      }

      if (sure > 0) {
        tone(buzzerPin, frekansHz);
        delay(sure * zamanBirimiMs);
      } else {
        noTone(buzzerPin);
        delay(-sure * zamanBirimiMs);
      }
    }
  }

  noTone(buzzerPin);
  delay(500);
}