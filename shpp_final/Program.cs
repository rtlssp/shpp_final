namespace shpp_final;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Light light = new Light();
        Thermostat thermostat = new Thermostat();
        Shutter shutter = new Shutter();
        AirConditioner airConditioner = new AirConditioner();

        CommandManager commandManager = new CommandManager();

        ICommand lightOn = new LightOnCommand(light);
        ICommand lightOff = new LightOffCommand(light);
        ICommand setTemperature = new ThermostatSetTemperatureCommand(thermostat, 25);
        ICommand openShutter = new ShutterOpenCommand(shutter);
        ICommand closeShutter = new ShutterCloseCommand(shutter);
        ICommand airConditionerOn = new AirConditionerOnCommand(airConditioner);

        commandManager.ExecuteCommand(lightOn);
        commandManager.ExecuteCommand(setTemperature);

        commandManager.Undo();
        commandManager.Redo();

        List<ICommand> eveningCommands = new List<ICommand>();
        eveningCommands.Add(lightOff);
        eveningCommands.Add(closeShutter);
        eveningCommands.Add(
            new ThermostatSetTemperatureCommand(thermostat, 18)
        );

        ICommand eveningRoutine = new MacroCommand(eveningCommands);

        commandManager.ExecuteCommand(eveningRoutine);
        commandManager.Undo();

        Console.ReadLine();
    }
}
