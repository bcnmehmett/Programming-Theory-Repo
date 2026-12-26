using UnityEngine;

// INHERITANCE
public class SeederRobot : Robot
{
    protected override int TaskEnergyCost => 10;

    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed)
    {
        return bed.TryPlant();
    }
}