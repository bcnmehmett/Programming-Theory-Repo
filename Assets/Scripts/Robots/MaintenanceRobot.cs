using UnityEngine;

// Inheritance
public class MaintenanceRobot : Robots
{
    // POLYMORPHISM
    public override void PerformTask()
    {
        Debug.Log("Yabani otlar temizleniyor...");
    }
}
