// INHERITANCE
public class IrrigatorRobot : Robot
{
    public override string RobotName => "Irrigator";
    protected override int TaskEnergyCost => 5;
    protected override bool CanExecuteTask(GardenBed bed) => bed.CanWater;
    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed) => bed.TryWater();
}
