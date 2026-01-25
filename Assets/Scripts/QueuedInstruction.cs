using System;

[System.Serializable]
public struct QueuedInstruction
{
    public InstructionKind kind;
    public Action action;
}
