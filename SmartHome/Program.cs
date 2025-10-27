using static Class1;

namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var tempSensor = new TemperatureSensor();
            //var motionSensor = new MotionSensor();
            //tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            //motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            //Console.WriteLine("=== Симуляция умного дома ===");
            //tempSensor.CheckTemperature(15);
            //tempSensor.CheckTemperature(35);
            //motionSensor.DetectMotion(false);
            //motionSensor.DetectMotion(true);
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            var smartLight = new SmartLight();

            tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += smartLight.TurnOn;

            Console.WriteLine("=== Симуляция умного дома ===");

            motionSensor.DetectMotion(true);
            smartLight.TurnOn("Обнаружение движение");
            Thread.Sleep(3000);
            smartLight.TurnOff();
        }
    }
}
