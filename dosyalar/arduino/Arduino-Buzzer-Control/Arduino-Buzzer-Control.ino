const int buzzerPin = 2;

struct Vurus {
  unsigned int sesMs;
  unsigned int araMs;
};
const Vurus ritim[] = {
  {160, 140}, {160, 140}, {380, 320},  // İlk bölüm
  {300, 140}, {160, 140}, {580, 500}   // Cevap ve yarım saniye bekleme
};

void setup() {
  pinMode(buzzerPin, OUTPUT);
  digitalWrite(buzzerPin, LOW);
}

void loop() {
  for (const Vurus& vurus : ritim) {
    digitalWrite(buzzerPin, HIGH);
    delay(vurus.sesMs);

    digitalWrite(buzzerPin, LOW);
    delay(vurus.araMs);
  }
}