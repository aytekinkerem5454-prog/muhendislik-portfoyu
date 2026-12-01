const int LED_PIN = 13;
const int LDR_PIN = A0;
const int ESIK_ACIK = 30;    // bunun altına inerse LED yansın
const int ESIK_KAPAT = 40;   // bunun üstüne çıkarsa LED sönsün

void setup() {
  pinMode(LED_PIN, OUTPUT);
  Serial.begin(9600);
}

void loop() {
  int isik = analogRead(LDR_PIN);

  if (isik < ESIK_ACIK) {
    digitalWrite(LED_PIN, HIGH);   // karanlık -> LED yansın
  } else if (isik > ESIK_KAPAT) {
    digitalWrite(LED_PIN, LOW);    // aydınlık -> LED sönsün
  }

  Serial.print("Isik: ");
  Serial.print(isik);
  Serial.print("  LED: ");
  Serial.println(digitalRead(LED_PIN) ? "ACIK" : "KAPALI");

  delay(300);
}