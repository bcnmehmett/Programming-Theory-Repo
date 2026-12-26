using UnityEngine;

// INHERITANCE
public class IrrigatorRobot : Robot
{
    protected override int TaskEnergyCost => 5;

    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed)
    {
        return bed.TryWater();
    }
}