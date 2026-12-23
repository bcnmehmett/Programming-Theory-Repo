using UnityEngine;

// Inheritance:
public class SeederRobot : Robots
{
    protected override int TaskEnergyCost => 10;

    protected override void ExecuteTask()
    {
        Debug.Log("Tohum ekiliyor.");
    }
}
