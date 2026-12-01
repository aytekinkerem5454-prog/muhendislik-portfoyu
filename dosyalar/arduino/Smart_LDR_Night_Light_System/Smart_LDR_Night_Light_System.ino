const int trigPin = 9;
const int echoPin = 10;
const int greenLED = 4;   // Kablo düzenine göre yeşil LED D4'te
const int yellowLED = 3;  // Kablo düzenine göre sarı LED D3'te
const int redLED = 5;     // Kırmızı LED D5'te

long duration;
float distance;

void setup() {
  pinMode(trigPin, OUTPUT);
  pinMode(echoPin, INPUT);

  pinMode(greenLED, OUTPUT);
  pinMode(yellowLED, OUTPUT);
  pinMode(redLED, OUTPUT);

  Serial.begin(9600);
}

void loop() {
  digitalWrite(trigPin, LOW);
  delayMicroseconds(2);

  digitalWrite(trigPin, HIGH);
  delayMicroseconds(10);
  digitalWrite(trigPin, LOW);

  duration = pulseIn(echoPin, HIGH, 30000);

  if (duration == 0) {
    digitalWrite(greenLED, LOW);
    digitalWrite(yellowLED, LOW);
    digitalWrite(redLED, LOW);
    Serial.println("Olcum alinamadi");
    delay(200);
    return;
  }

  distance = duration * 0.0343 / 2.0;

  Serial.print("Mesafe: ");
  Serial.print(distance);
  Serial.println(" cm");

  digitalWrite(greenLED, LOW);
  digitalWrite(yellowLED, LOW);
  digitalWrite(redLED, LOW);

  // İstediğin mesafe mantığı:
  if (distance <= 10) {
    digitalWrite(redLED, HIGH);     // 10 cm ve altı -> Kırmızı
  } else if (distance <= 30) {
    digitalWrite(yellowLED, HIGH);  // 30 cm ve altı -> Sarı
  } else if (distance <= 60) {
    digitalWrite(greenLED, HIGH);   // 60 cm ve altı -> Yeşil
  }

  delay(200);
}