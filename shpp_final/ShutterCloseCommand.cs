namespace shpp_final;

public class ShutterCloseCommand : ICommand
{
    private Shutter _shutter;

    public ShutterCloseCommand(Shutter shutter)
    {
        _shutter = shutter;
    }

    public void Execute()
    {
        _shutter.Close();
    }

    public void Undo()
    {
        _shutter.Open();
    }
}

