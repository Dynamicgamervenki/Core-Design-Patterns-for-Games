using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorCommand : ICommand
{
    LightBulb lightBulb;
    Color previousColor;

    public ChangeColorCommand(LightBulb lightBulb)
    {
        this.lightBulb = lightBulb;
        if(lightBulb.transform.GetChild(0).TryGetComponent<Light>(out Light light))
        {
           previousColor = light.color;
        }
    }


    public void Execute()
    {
        lightBulb.ChangeRandomColor();
    }

    public void Undo()
    {
        lightBulb.ChangeColor(previousColor);
    }
}
