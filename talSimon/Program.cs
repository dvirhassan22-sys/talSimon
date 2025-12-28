
using talSimon;

waterHeater myHeater = new waterHeater();
//
displayUnit display = new displayUnit();
AlarmSystem alarm = new AlarmSystem();

myHeater.TemperatureChanged += display.OnTemperatureChanged;
myHeater.TargetReached += alarm.OnTargetReached;
//
myHeater.StartBoiler(30);

Console.WriteLine("Process finished. Press any key to exit.");
Console.ReadKey();