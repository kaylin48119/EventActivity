using System;

namespace EventActivity
{

    public delegate void AlarmHandler();

    public class Alarm
    {
        
        public event AlarmHandler OnAlarmTriggered;

    
        public void TriggerAlarm()
        {
          
            Console.WriteLine("Alarm is triggered!");

            OnAlarmTriggered?.Invoke();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Alarm myAlarm = new Alarm();

            myAlarm.OnAlarmTriggered += RespondToAlarm;

          
            myAlarm.TriggerAlarm();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void RespondToAlarm()
        {
            Console.WriteLine("Warning! Take action immediately!");
        }
    }
}