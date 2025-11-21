using UnityEngine;

public class LightSwitch 
{
    ICommand lightOnCommand;

    public LightSwitch(ICommand lightOnCommand)
    {
        this.lightOnCommand = lightOnCommand;
    }

    public void ToogleLight()
    {
        lightOnCommand.Execute();
    }
}
