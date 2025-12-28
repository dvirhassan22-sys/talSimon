using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace talSimon
{
    internal class temperatureChangedEventArgs : EventArgs
    {
        public double CurrentTemperature { get; }
        public DateTime Timestamp { get; }

        public temperatureChangedEventArgs(double temp, DateTime time)
        {
            CurrentTemperature = temp;
            Timestamp = time;
        }

    {
    }
}
