//using UnityEngine;

//public class InstructionLampPanel : MonoBehaviour
//{
//    public InstructionLamp[] lamps;

//    public void ShowInstruction(InstructionType type)
//    {
//        foreach (var lamp in lamps)
//        {
//            if (lamp == null) continue;

//            if (lamp.type == type)
//                lamp.TurnOn();
//            else
//                lamp.TurnOff();
//        }
//    }

//    public void ClearAll()
//    {
//        foreach (var lamp in lamps)
//            lamp?.TurnOff();
//    }
//}

using UnityEngine;

public class InstructionLampPanel : MonoBehaviour
{
    public Bulb3D pulseLamp;
    public Bulb3D addLamp;
    public Bulb3D resetLamp;

    public void ClearAll()
    {
        if (pulseLamp) pulseLamp.SetLit(false);
        if (addLamp) addLamp.SetLit(false);
        if (resetLamp) resetLamp.SetLit(false);
    }

    public void ShowInstruction(InstructionKind kind)
    {
        ClearAll();

        switch (kind)
        {
            case InstructionKind.Pulse:
                if (pulseLamp) pulseLamp.SetLit(true);
                break;

            case InstructionKind.Add:
                if (addLamp) addLamp.SetLit(true);
                break;

            case InstructionKind.Reset:
                if (resetLamp) resetLamp.SetLit(true);
                break;
        }
    }
}
