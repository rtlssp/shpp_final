namespace shpp_final;

public class AirConditionerOnCommand : ICommand
{
    private AirConditioner _airConditioner;

    public AirConditionerOnCommand(AirConditioner airConditioner)
    {
        _airConditioner = airConditioner;
    }

    public void Execute()
    {
        _airConditioner.TurnOn();
    }

    public void Undo()
    {
        _airConditioner.TurnOff();
    }
}
