using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region private
    private GameInput gameInput;
    private LightBulb _lightBuld;
    private LightApp lightApp;
    #endregion

    private void Start()
    {
        gameInput = GetComponent<GameInput>();
        _lightBuld = GameObject.Find("Lamp").GetComponent<LightBulb>();
        lightApp = new LightApp();

        gameInput.OnInteractAction += GameInput_OnInteractAction;
        gameInput.OnChangeColorAction += GameInput_OnChangeColorAction;
        gameInput.OnRevertColorAction += GameInput_OnRevertColorAction;
    }

    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
        ToogleCommand lightToogleCommand = new ToogleCommand(_lightBuld);
        LightSwitch lightSwitch = new LightSwitch(lightToogleCommand);
        lightSwitch.ToogleLight();
    }

    private void GameInput_OnChangeColorAction(object sender, EventArgs e)
    {
        ChangeColorCommand change = new ChangeColorCommand(_lightBuld);
        lightApp.AddCommand(change);
    }

    private void GameInput_OnRevertColorAction(object sender, EventArgs e)
    {
        lightApp.UndoCommand();
    }


    private void OnDisable()
    {
        gameInput.OnInteractAction -= GameInput_OnInteractAction;
    }
}
