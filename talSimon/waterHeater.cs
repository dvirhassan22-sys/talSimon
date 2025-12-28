using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace talSimon
{
    internal class waterHeater
    {
            public double currentTemperature { get; private set; } = 20.0;

            public event EventHandler<temperatureChangedEventArgs>? TemperatureChanged;
            public event EventHandler? TargetReached;

            public void StartBoiler(double targetTemp)
            {
                Console.WriteLine($"[Boiler] Starting heater, the targest is: " + targetTemp);

            while (currentTemperature < targetTemp)
            {
                Thread.Sleep(500);
                currentTemperature += 2;


                OnTemperatureChanged(new temperatureChangedEventArgs(currentTemperature, DateTime.Now));

                if (currentTemperature >= targetTemp)
                {
                    OnTargetReached();
                    break;
                }
            }
        }

            protected virtual void OnTemperatureChanged(temperatureChangedEventArgs e)
            {
                TemperatureChanged?.Invoke(this, e);
            }

            protected virtual void OnTargetReached()
            {
                TargetReached?.Invoke(this, EventArgs.Empty);
            }
        }
    }

