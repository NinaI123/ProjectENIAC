//using System.Collections.Generic;
//using UnityEngine;

//public class InstructionQueue : MonoBehaviour
//{
//    Queue<Instruction> queue = new Queue<Instruction>();

//    public void Enqueue(Instruction inst)
//    {
//        queue.Enqueue(inst);
//        Debug.Log($"Instruction queued: {inst.type} -> {inst.target.name}");
//    }

//    public void ExecuteNext()
//    {
//        if (queue.Count == 0)
//        {
//            Debug.Log("InstructionQueue empty");

//            return;
//        }

//        Instruction inst = queue.Dequeue();
//        Debug.Log($"Executing {inst.type} on {inst.target.name}");
//        switch (inst.type)
//        {
//            case InstructionType.Pulse:
//                inst.target.TriggerPulse();
//                break;

//            case InstructionType.Reset:
//                inst.target.ResetAccumulator();
//                break;
//        }
//    }
//}
