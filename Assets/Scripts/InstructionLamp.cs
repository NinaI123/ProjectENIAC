using UnityEngine;

public class InstructionLamp : MonoBehaviour
{
    public InstructionType type;
    public Bulb3D bulb;

    public void TurnOn()
    {
        if (bulb != null)
            bulb.SetLit(true, true);
    }

    public void TurnOff()
    {
        if (bulb != null)
            bulb.SetLit(false, false);
    }
}
