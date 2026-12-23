using UnityEngine;

// Inheritance
public class HarvesterRobot : Robots
{
    //POLYMORPHISM
    public override void PerformTask()
    {
        Debug.Log("Ürün hasat ediliyor...");
    }
}
