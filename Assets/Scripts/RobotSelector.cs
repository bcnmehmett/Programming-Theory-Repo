using UnityEngine;

public class RobotSelector : MonoBehaviour
{
    [SerializeField]
    private Robots[] robots;
    
    private Robots selectedRobot;

    public void SelectRobot(int index)
    {
        if (index < 0 && index >= robots.Length)
        {
            return;
        }

        selectedRobot = robots[index];
        selectedRobot.Identify();
    }

    public void PerformSelectedTask()
    {
        if (selectedRobot != null)
        {
            // POLYMORPHISM
            selectedRobot.PerformTask();
        }
    }
}
