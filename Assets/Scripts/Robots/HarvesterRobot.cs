using UnityEngine;

// INHERITANCE
public class HarvesterRobot : Robot
{
    [SerializeField] private GameManager gameManager;
    public override string RobotName => "Harvester";
    protected override int TaskEnergyCost => 15;
    protected override bool CanExecuteTask(GardenBed bed) => bed.CanHarvest && gameManager != null;
    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed)
    {
        if (gameManager == null || !bed.TryHarvest(out int harvestedCount)) return false;
        gameManager.AddScore(harvestedCount * 10);
        return true;
    }
}
