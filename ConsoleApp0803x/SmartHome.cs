using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0803x
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
    public class Light
    {
        public void On() => Console.WriteLine("SHINE BRIGHT LIKE A LIGHT");
        public void Off() => Console.WriteLine("DARKNESS...");
    }

    public class Door
    {
        public void Open() => Console.WriteLine("OPEN the DOOR!");
        public void Close() => Console.WriteLine("DOOR is CLOSED.");
    }

    public class Thermostat
    {
        public int Temperature { get; private set; } = 20;
        public void SetTemperature(int temp)
        {
            Temperature = temp;
            Console.WriteLine($"Градусы редисы османтусы {Temperature}°C.");
        }
    }

    public class LightCommand : ICommand
    {
        private Light _light;
        private bool _previousState; 
        public LightCommand(Light light) => _light = light;
        public void Execute() { _light.On(); _previousState = true; }
        public void Undo() { _light.Off(); }
    }

    public class TemperatureCommand : ICommand
    {
        private Thermostat _thermostat;
        private int _prevTemp;
        private int _newTemp;
        public TemperatureCommand(Thermostat t, int temp) { _thermostat = t; _newTemp = temp; }
        public void Execute() { _prevTemp = _thermostat.Temperature; _thermostat.SetTemperature(_newTemp); }
        public void Undo() { _thermostat.SetTemperature(_prevTemp); }
    }

    public class Alarm
    {
        public void Activate() => Console.WriteLine("Сигнализация АКТИВИРОВАНА!");
        public void Deactivate() => Console.WriteLine("Сигнализация ДЕАКТИВИРОВАНА.");
    }
    public class AlarmCommand : ICommand
    {
        private Alarm _alarm;
        public AlarmCommand(Alarm alarm) => _alarm = alarm;
        public void Execute() => _alarm.Activate();
        public void Undo() => _alarm.Deactivate();
    }
}
