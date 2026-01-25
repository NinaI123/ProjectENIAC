using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ClockManager : MonoBehaviour
{
    [Header("Clock Settings")]
    public float tickInterval = 0.5f;
    public bool running = true;

    [Header("Audio")]
    public AudioSource tickSource;
    public AudioClip tickClip;

    [Header("Visuals")]
    public Bulb3D clockLamp;

    [Header("Instruction Lamps")]
    public InstructionLampPanel lampPanel;

    Queue<QueuedInstruction> instructionQueue = new Queue<QueuedInstruction>();

    void Start()
    {
        StartCoroutine(ClockLoop());
    }

    IEnumerator ClockLoop()
    {
        while (true)
        {
            if (running)
                Tick();

            yield return new WaitForSeconds(tickInterval);
        }
    }

    void Tick()
    {
        //  Tick sound
        if (tickSource && tickClip)
            tickSource.PlayOneShot(tickClip);

        //Flash clock lamp
        if (clockLamp)
        {
            clockLamp.SetLit(true, false);
            Invoke(nameof(TurnClockOff), 0.05f);
        }

        // Clear instruction lamps
        if (lampPanel)
            lampPanel.ClearAll();

        //  Execute ONE instruction
        if (instructionQueue.Count > 0)
        {
            var instr = instructionQueue.Dequeue();

            Debug.Log("CLOCK EXECUTES: " + instr.kind);

            // Light correct lamp
            if (lampPanel)
                lampPanel.ShowInstruction(instr.kind);

            // Execute logic
            instr.action.Invoke();
        }
    }

    void TurnClockOff()
    {
        if (clockLamp)
            clockLamp.SetLit(false, false);
    }

    //  Public API for buttons
    public void EnqueueInstruction(InstructionKind kind, System.Action action)
    {
        instructionQueue.Enqueue(new QueuedInstruction
        {
            kind = kind,
            action = action
        });

        Debug.Log($"Instruction queued: {kind} | Queue size = {instructionQueue.Count}");
    }

    public void SetSpeed(float interval)
    {
        tickInterval = Mathf.Clamp(interval, 0.05f, 2f);
    }
}

//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//public class ClockManager : MonoBehaviour
//{
//    public InstructionLampPanel lampPanel;

//    [Header("Clock Settings")]
//    public float tickInterval = 0.5f;
//    public bool running = true;

//    [Header("Audio")]
//    public AudioSource tickSource;
//    public AudioClip tickClip;

//    [Header("Visuals")]
//    public Bulb3D clockLamp;

//    //Queue<System.Action> instructionQueue = new Queue<System.Action>();
//    Queue<QueuedInstruction> instructionQueue = new Queue<QueuedInstruction>();


//    void Start()
//    {
//        StartCoroutine(ClockLoop());
//    }

//    IEnumerator ClockLoop()
//    {
//        while (true)
//        {
//            if (running)
//                Tick();

//            yield return new WaitForSeconds(tickInterval);
//        }
//    }
//    void Tick()
//    {
//        // Tick sound
//        if (tickSource != null && tickClip != null)
//            tickSource.PlayOneShot(tickClip);

//        // Clock lamp flash
//        if (clockLamp != null)
//        {
//            clockLamp.SetLit(true, false);
//            Invoke(nameof(TurnClockOff), 0.05f);
//        }

//        // Clear previous instruction lamp
//        if (lampPanel != null)
//            lampPanel.ClearAll();

//        // Execute ONE instruction
//        if (instructionQueue.Count > 0)
//        {
//            Debug.Log("Executing instruction");

//            var instruction = instructionQueue.Dequeue();

//            // LIGHT INSTRUCTION TYPE
//            if (lampPanel != null)
//                lampPanel.ShowInstruction(instruction.type);

//            // EXECUTE
//            ExecuteInstruction(instruction);
//        }
//    }

//    //void Tick()
//    //{
//    //    Debug.Log("CLOCK TICK");

//    //    // Tick sound every tick
//    //    if (tickSource && tickClip)
//    //        tickSource.PlayOneShot(tickClip);

//    //    //  Clock lamp flash
//    //    if (clockLamp != null)
//    //    {
//    //        clockLamp.SetLit(true, false);
//    //        Invoke(nameof(TurnClockOff), 0.05f);
//    //    }

//    //    //  Execute ONE instruction
//    //    if (instructionQueue.Count > 0)
//    //    {
//    //        Debug.Log("Executing instruction");
//    //        var action = instructionQueue.Dequeue();
//    //        action.Invoke();
//    //    }
//    //}

//    void TurnClockOff()
//    {
//        if (clockLamp != null)
//            clockLamp.SetLit(false, false);
//    }

//    public void EnqueueInstruction(System.Action action)
//    {
//        instructionQueue.Enqueue(action);
//        Debug.Log("Instruction queued. Size = " + instructionQueue.Count);
//    }

//    public void SetSpeed(float interval)
//    {
//        tickInterval = Mathf.Clamp(interval, 0.05f, 2f);
//    }
//    void ExecuteInstruction(Instruction instruction)
//    {
//        switch (instruction.type)
//        {
//            case InstructionType.Pulse:
//                instruction.target.TriggerPulse();
//                break;

//            case InstructionType.Add:
//                if (instruction.source != null)
//                {
//                    long sum = instruction.target.GetValue() + instruction.source.GetValue();
//                    instruction.target.SetValue(sum);
//                }
//                break;

//            case InstructionType.Transfer:
//                if (instruction.source != null)
//                    instruction.target.SetValue(instruction.source.GetValue());
//                break;

//            case InstructionType.Reset:
//                instruction.target.ResetAccumulator();
//                break;
//        }
//    }

//}


////using UnityEngine;
////using System.Collections;
////using System.Collections.Generic;

////public class ClockManager : MonoBehaviour
////{
////    [Header("Clock Settings")]
////    public float tickInterval = 0.5f;   // seconds per tick
////    public bool running = true;
////    public AudioSource tickSource;
////    public AudioClip tickClip;

////    [Header("Visuals")]
////    public Bulb3D clockLamp;

////    Queue<System.Action> instructionQueue = new Queue<System.Action>();

////    void Start()
////    {
////        StartCoroutine(ClockLoop());
////    }

////    IEnumerator ClockLoop()
////    {
////        while (true)
////        {
////            Debug.Log("Clock Loop Tick");
////            if (running)
////            {
////                Tick();
////            }
////            yield return new WaitForSeconds(tickInterval);
////        }
////    }

////    //void Tick()
////    //{
////    //    Debug.Log("CLOCK TICK");
////    //    // Flash clock lamp
////    //    if (clockLamp != null)
////    //    {
////    //        clockLamp.SetLit(true, false);
////    //        Invoke(nameof(TurnClockOff), 0.05f);
////    //    }

////    //    // Execute ONE instruction per tick
////    //    if (instructionQueue.Count > 0)
////    //    {
////    //        var instruction = instructionQueue.Dequeue();
////    //        instruction.Invoke();
////    //    }
////    //}
////    void Tick()
////    {
////        // Play tick sound EVERY tick
////        if (tickSource != null && tickClip != null)
////            tickSource.PlayOneShot(tickClip);

////        // Flash clock lamp
////        if (clockLamp != null)
////        {
////            clockLamp.SetLit(true, false);
////            Invoke(nameof(TurnClockOff), 0.05f);
////        }

////        // Execute one instruction
////        if (instructionQueue.Count > 0)
////        {
////            Debug.Log("Executing instruction");
////            var instruction = instructionQueue.Dequeue();
////            instruction.Invoke();
////        }
////    }

////    void TurnClockOff()
////    {
////        if (clockLamp != null)
////            clockLamp.SetLit(false, false);
////    }

////    // Public API
////    public void EnqueueInstruction(System.Action action)
////    {
////        instructionQueue.Enqueue(action);
////        Debug.Log("Instruction enqueued. Queue size = " + instructionQueue.Count);
////    }

////    public void SetSpeed(float newInterval)
////    {
////        tickInterval = Mathf.Clamp(newInterval, 0.05f, 2f);
////    }
////}

//////using UnityEngine;

//////public class ClockManager : MonoBehaviour
//////{
//////    public float tickInterval = 1f;
//////    float timer;

//////    public InstructionQueue instructionQueue;

//////    public AudioSource tickSound;
//////    public Light clockLight;

//////    void Update()
//////    {
//////        timer += Time.deltaTime;

//////        if (timer >= tickInterval)
//////        {
//////            timer = 0f;
//////            Tick();
//////        }
//////    }

//////    void Tick()
//////    {
//////        Debug.Log("CLOCK TICK");
//////        //instructionQueue.Enqueue(new Instruction
//////        //{
//////        //    type = InstructionType.Pulse,
//////        //    target = FindObjectOfType<Accumulator>()
//////        //});

//////        instructionQueue.ExecuteNext();

//////        if (tickSound) tickSound.Play();
//////        if (clockLight) StartCoroutine(FlashClock());
//////    }

//////    System.Collections.IEnumerator FlashClock()
//////    {
//////        clockLight.enabled = true;
//////        yield return new WaitForSeconds(0.1f);
//////        clockLight.enabled = false;
//////    }
//////}
