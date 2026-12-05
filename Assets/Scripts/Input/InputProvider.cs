using UnityEngine;

public abstract class InputProvider : MonoBehaviour
{
    public abstract bool SelectPressed { get; }
    public abstract Ray PointerRay { get; }
    public abstract bool ConfirmPressed { get; }
    public abstract bool RestartPressed { get; }
    public abstract int FaultRequest { get; }   // -1 none, 0 normal, 1 warning, 2 critical
}