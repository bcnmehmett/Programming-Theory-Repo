using UnityEngine;

// Inheritance
public class IrrigatorRobot : Robots
{
    protected override int TaskEnergyCost => 5;

    protected override void ExecuteTask()
    {
        Debug.Log("Bitki sulanıyor.");
    }
}
