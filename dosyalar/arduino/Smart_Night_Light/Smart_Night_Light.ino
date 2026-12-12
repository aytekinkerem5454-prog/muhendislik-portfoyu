const int ldrPin = A0;      // Foto direnç pini
const int ledPin = 2;       // LED pini
const int esikDegeri = 500; // Karanlık sınır değeri

void setup() {
  pinMode(ledPin, OUTPUT);
  Serial.begin(9600);
}

void loop() {
  int isikDegeri = analogRead(ldrPin);
  Serial.println(isikDegeri);

  if (isikDegeri < esikDegeri) {
    digitalWrite(ledPin, HIGH); // Karanlıkta yak
  } else {
    digitalWrite(ledPin, LOW);  // Aydınlıkta söndür
  }

  delay(100);
}
