using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class RobotSelector : MonoBehaviour
{
    [SerializeField] private Robot[] robots;
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private LayerMask gardenLayers;

    private Robot selectedRobot;
    private GardenBed selectedBed;

    private void Update()
    {
        UpdateEnergyUI();

        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            SelectGardenBed();
        }
    }

    public void SelectRobot(int index)
    {
        if (index < 0 || index >= robots.Length)
            return;

        selectedRobot = robots[index];
    }

    // ABSTRACTION
    private void SelectGardenBed()
    {
        Ray ray = gameCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit hit,
            100f, gardenLayers))
        {
            GardenBed bed =
                hit.collider.GetComponentInParent<GardenBed>();

            if (bed != null)
            {
                selectedBed = bed;

                Debug.Log("Yetiştirme alanı seçildi.");
            }
        }
    }

    public void PerformSelectedTask()
    {
        if (selectedRobot != null && selectedBed != null)
        {
            selectedRobot.PerformTask(selectedBed);
        }
    }

    public void RechargeSelectedRobot()
    {
        if (selectedRobot != null)
            selectedRobot.Recharge();
    }

    private void UpdateEnergyUI()
    {
        if (selectedRobot != null)
        {
            energyText.text = "Energy: "
                + selectedRobot.Energy + "/100";
        }
    }
}