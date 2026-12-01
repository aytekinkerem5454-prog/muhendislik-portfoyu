const int buzzerPin = 6;

void setup() {
  pinMode(buzzerPin, OUTPUT);
}

void loop() {

  tone(buzzerPin, 1000);  // 1000 Hz ses
  delay(1000);

  noTone(buzzerPin);
  delay(1000);

}