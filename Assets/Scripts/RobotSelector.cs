using TMPro;
using UnityEngine;

public class RobotSelector : MonoBehaviour
{
    [SerializeField]
    private TMP_Text energyText;

    [SerializeField]
    private Robots[] robots;
    
    private Robots selectedRobot;

    // 
    [SerializeField] private Transform testPoint;

    //
    public void MoveSelectedRobot()
    {
        if (selectedRobot != null && testPoint != null)
        {
            selectedRobot.MoveTo(testPoint.position);
        }
    }

    public void SelectRobot(int index)
    {
        if (index < 0 && index >= robots.Length)
        {
            return;
        }

        selectedRobot = robots[index];
        selectedRobot.Identify();
        UpdateEnergyUI();
    }

    public void PerformSelectedTask()
    {
        if (selectedRobot != null)
        {
            // POLYMORPHISM
            selectedRobot.PerformTask();
            UpdateEnergyUI(); 
        }
    }

    // Seçili robotu yeniden sarj etme:
    public void RechargeSelectedRobot()
    {
        if (selectedRobot != null)
        {
            selectedRobot.Recharge();
            UpdateEnergyUI();
        }
    }


    private void UpdateEnergyUI()
    {
        energyText.text = "Energy: " + selectedRobot.Energy + "/100";
    }
}
