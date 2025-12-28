using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace talSimon
{
    internal class displayUnit
    {
        public void OnTemperatureChanged(object? sender, temperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Display] Current Temperature: {e.CurrentTemperature:F1}°C at {e.Timestamp:HH:mm:ss}");
        }
    }

    public class AlarmSystem
    {
        public void OnTargetReached(object? sender, EventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Target temperature reached");
            Console.ResetColor();
        }
    }
}

