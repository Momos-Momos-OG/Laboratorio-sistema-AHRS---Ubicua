#include <Arduino_LSM6DS3.h>

void setup() {
  Serial.begin(9600);
  unsigned long inicio = millis();
  while (!Serial && millis() - inicio < 5000); 
  if (!IMU.begin()) { Serial.println("Error: no se pudo iniciar la IMU"); while (1); }
}

void loop() {
  float ax, ay, az, gx, gy, gz;
  if (IMU.accelerationAvailable() && IMU.gyroscopeAvailable()) {
    IMU.readAcceleration(ax, ay, az); 
    IMU.readGyroscope(gx, gy, gz);  
    Serial.print(ax); Serial.print(","); Serial.print(ay); Serial.print(",");
    Serial.print(az); Serial.print(","); Serial.print(gx); Serial.print(",");
    Serial.print(gy); Serial.print(","); Serial.println(gz); 
  }
  delay(20);
}
