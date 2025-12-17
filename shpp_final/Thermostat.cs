namespace shpp_final;

using System;

public class Thermostat
{
    private int _currentTemperature;

    public Thermostat()
    {
        _currentTemperature = 20;
    }

    public void SetTemperature(int temperature)
    {
        _currentTemperature = temperature;
        Console.WriteLine($"Температура установлена на {_currentTemperature} градусов");
    }

    public int GetTemperature()
    {
        return _currentTemperature;
    }
}
