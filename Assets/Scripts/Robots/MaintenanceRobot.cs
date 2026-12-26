using UnityEngine;

// Inheritance
public class MaintenanceRobot : Robot
{
    protected override int TaskEnergyCost => 8;

    protected override bool ExecuteTask(GardenBed bed)
    {
        Debug.Log("Bu görev henüz geliştirilmedi.");
        return false;
    }
}
