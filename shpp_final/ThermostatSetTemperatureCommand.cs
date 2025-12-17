namespace shpp_final;

public class ThermostatSetTemperatureCommand : ICommand
{
    private Thermostat _thermostat;
    private int _newTemperature;
    private int _previousTemperature;

    public ThermostatSetTemperatureCommand(
        Thermostat thermostat,
        int newTemperature)
    {
        _thermostat = thermostat;
        _newTemperature = newTemperature;
    }

    public void Execute()
    {
        _previousTemperature = _thermostat.GetTemperature();
        _thermostat.SetTemperature(_newTemperature);
    }

    public void Undo()
    {
        _thermostat.SetTemperature(_previousTemperature);
    }
}
