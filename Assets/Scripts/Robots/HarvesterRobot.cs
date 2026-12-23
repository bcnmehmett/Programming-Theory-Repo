using UnityEngine;

// Inheritance
public class HarvesterRobot : Robots
{
    protected override int TaskEnergyCost => 15;

    protected override void ExecuteTask()
    {
        Debug.Log("Ürün hasat ediliyor.");
    }
}
