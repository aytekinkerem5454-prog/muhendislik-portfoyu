const int buzzerPin = 5;
const int trigPin = 6;
const int echoPin = 7;

long sure;
int mesafe;

void setup() {
  pinMode(buzzerPin, OUTPUT);
  pinMode(trigPin, OUTPUT);
  pinMode(echoPin, INPUT);
  Serial.begin(9600);
}

void loop() {
  // Sensörü doğru şekilde (10 mikrosaniye) tetikle
  digitalWrite(trigPin, LOW);
  delayMicroseconds(2);
  digitalWrite(trigPin, HIGH);
  delayMicroseconds(10);
  digitalWrite(trigPin, LOW);

  // Yankı süresini ölç ve santimetreye çevir
  sure = pulseIn(echoPin, HIGH);
  mesafe = (sure / 2) / 29.1;

  // Seri monitöre alt alta düzenli yazdır
  Serial.print("Mesafe: ");
  Serial.print(mesafe);
  Serial.println(" cm");

  // Park sensörü gibi mesafeye göre uyarı ver
  if (mesafe > 0 && mesafe <= 10) {
    // Çok yakın: Sürekli ses
    digitalWrite(buzzerPin, HIGH);
  } 
  else if (mesafe > 10 && mesafe <= 25) {
    // Yakın: Hızlı bip sesi
    digitalWrite(buzzerPin, HIGH);
    delay(80);
    digitalWrite(buzzerPin, LOW);
    delay(80);
  } 
  else if (mesafe > 25 && mesafe <= 45) {
    // Orta mesafe: Yavaş bip sesi
    digitalWrite(buzzerPin, HIGH);
    delay(150);
    digitalWrite(buzzerPin, LOW);
    delay(300);
  } 
  else {
    // Güvenli mesafe veya okuma dışı: Sessiz
    digitalWrite(buzzerPin, LOW);
    delay(100);
  }
}
