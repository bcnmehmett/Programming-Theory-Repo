// INHERITANCE
public class SeederRobot : Robot
{
    public override string RobotName => "Seeder";
    protected override int TaskEnergyCost => 10;
    protected override bool CanExecuteTask(GardenBed bed) => bed.CanPlant;
    // POLYMORPHISM
    protected override bool ExecuteTask(GardenBed bed) => bed.TryPlant();
}
