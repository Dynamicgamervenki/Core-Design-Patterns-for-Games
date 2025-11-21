using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    InputSystem_Actions action;
    public event EventHandler OnInteractAction;
    public event EventHandler OnChangeColorAction;
    public event EventHandler OnRevertColorAction;

    private void Start()
    {
        action = new InputSystem_Actions();
        action.Player.Enable();

        action.Player.Interact.performed += Interact_performed;
        action.Player.ChangeColor.performed += ChangeColor_performed;
        action.Player.RevertColor.performed += RevertColor_performed;
    }

    private void RevertColor_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnRevertColorAction?.Invoke(this, EventArgs.Empty);
    }

    private void ChangeColor_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnChangeColorAction?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }
}
