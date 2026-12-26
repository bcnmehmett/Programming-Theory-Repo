// INHERITANCE
public class MaintenanceRobot : Robot
{
    public override string RobotName => "Maintenance";
    protected override int TaskEnergyCost => 8;
    protected override bool CanExecuteTask(GardenBed bed) => bed.CanRemoveWeeds;
    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed) => bed.TryRemoveWeeds();
}
