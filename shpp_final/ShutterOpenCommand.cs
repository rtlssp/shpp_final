namespace shpp_final;

public class ShutterOpenCommand : ICommand
{
    private Shutter _shutter;

    public ShutterOpenCommand(Shutter shutter)
    {
        _shutter = shutter;
    }

    public void Execute()
    {
        _shutter.Open();
    }

    public void Undo()
    {
        _shutter.Close();
    }
}
