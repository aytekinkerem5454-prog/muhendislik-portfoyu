const int butonPin = 2;   // Butondan gelen yeşil kablonun bağlı olduğu pin
const int ledPin = 13;    // LED'e giden pin

void setup() {
  // LED pini çıkış olarak ayarlanıyor
  pinMode(ledPin, OUTPUT);
  
  // INPUT_PULLUP: Arduino'nun dahili direnci devreye girer.
  // Butona basılmadığında Pin 2 HIGH (5V) okur.
  // Butona basıldığında GND tamamlanır ve Pin 2 LOW (0V) okur.
  pinMode(butonPin, INPUT_PULLUP);
}

void loop() {
  // Butonun durumunu oku (HIGH veya LOW)
  int butonDurumu = digitalRead(butonPin);

  // Butona basıldığında sinyal LOW olacağı için:
  if (butonDurumu == LOW) {
    digitalWrite(ledPin, HIGH); // Butona basılınca LED yansın
  } else {
    digitalWrite(ledPin, LOW);  // Butondan elini çekince LED sönsün
  }
}