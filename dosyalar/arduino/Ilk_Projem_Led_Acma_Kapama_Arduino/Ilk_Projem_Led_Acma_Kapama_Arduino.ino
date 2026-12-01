void setup() {
  // 10 numaralı pini çıkış olarak ayarlıyoruz
  pinMode(10, OUTPUT);
}

void loop() {
  digitalWrite(10, HIGH); // LED'e güç ver (Yansın)
  delay(1000);            // 1 saniye (1000 milisaniye) bekle
  digitalWrite(10, LOW);  // LED'in gücünü kes (Sönsün)
  delay(1000);            // 1 saniye bekle
}