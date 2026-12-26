using UnityEngine;

// Inheritance
public class HarvesterRobot : Robot
{
    protected override int TaskEnergyCost => 15;

    protected override bool ExecuteTask(GardenBed bed)
    {
        Debug.Log("Bu görev henüz geliştirilmedi.");
        return false;
    }
}
