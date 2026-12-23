using UnityEngine;

// Inheritance
public class MaintenanceRobot : Robots
{
    protected override int TaskEnergyCost => 8;

    protected override void ExecuteTask()
    {
        Debug.Log("Yabani otlar temizleniyor.");
    }
}
