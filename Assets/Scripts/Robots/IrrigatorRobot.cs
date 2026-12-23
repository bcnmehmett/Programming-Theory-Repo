using UnityEngine;

// Inheritance
public class IrrigatorRobot : Robots
{
    // Polymorphism
    public override void PerformTask()
    {
        Debug.Log("Bitki sulanıyor...");
    }
}
