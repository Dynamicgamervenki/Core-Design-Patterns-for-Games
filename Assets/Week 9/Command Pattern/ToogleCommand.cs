using UnityEngine;

public class ToogleCommand : ICommand
{
    LightBulb lightBulb;

    public ToogleCommand(LightBulb lightBulb)
    {
        this.lightBulb = lightBulb;
    }

    public void Execute()
    {
        lightBulb.ToogleLightBulb();
    }

    public void Undo()
    {
        lightBulb.ToogleLightBulb();
    }
}
