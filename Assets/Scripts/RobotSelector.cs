using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class RobotSelector : MonoBehaviour
{
    [SerializeField] private Robot[] robots;
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private LayerMask gardenLayers;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button performButton;
    [SerializeField] private Button chargeButton;
    [SerializeField] private Button[] robotButtons;

    private Robot selectedRobot;
    private GardenBed selectedBed;
    private string notice = "Select a bed to begin.";
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private void Start()
    {
        if (gameCamera == null) gameCamera = Camera.main;
        SelectRobot(0);
        UpdateHUD();
    }

    private void Update()
    {
        UpdateHUD();
        if (gameManager != null && gameManager.GameWon) return;
        if (Mouse.current == null || gameCamera == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !PointerOverUI(Mouse.current.position.ReadValue()))
            SelectGardenBed();
    }

    public void SelectRobot(int index)
    {
        if (robots == null || index < 0 || index >= robots.Length || robots[index] == null) return;
        selectedRobot = robots[index];
        notice = "";
    }

    // ABSTRACTION: UI raycasts are excluded from world selection.
    private bool PointerOverUI(Vector2 position)
    {
        if (EventSystem.current == null) return false;
        var pointer = new PointerEventData(EventSystem.current) { position = position };
        uiHits.Clear();
        EventSystem.current.RaycastAll(pointer, uiHits);
        foreach (var hit in uiHits)
            if (hit.module is GraphicRaycaster) return true;
        return false;
    }

    private void SelectGardenBed()
    {
        Ray ray = gameCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, gardenLayers)) return;
        GardenBed bed = hit.collider.GetComponentInParent<GardenBed>();
        if (bed == null) return;
        if (selectedBed != null) selectedBed.SetSelected(false);
        selectedBed = bed;
        selectedBed.SetSelected(true);
        notice = "";
    }

    public void PerformSelectedTask()
    {
        if (gameManager != null && gameManager.GameWon) return;
        if (AnyRobotBusy()) { notice = "Wait for the current robot."; return; }
        if (selectedRobot == null || selectedBed == null) { notice = "Select a robot and a bed."; return; }
        // POLYMORPHISM: one Robot reference works for every robot subtype.
        selectedRobot.PerformTask(selectedBed);
        notice = "";
    }

    public void RechargeSelectedRobot()
    {
        if (AnyRobotBusy()) { notice = "Wait for the current robot."; return; }
        if (selectedRobot != null) { selectedRobot.Recharge(); notice = ""; }
    }

    private bool AnyRobotBusy()
    {
        if (robots == null) return false;
        foreach (Robot robot in robots)
            if (robot != null && robot.IsBusy) return true;
        return false;
    }

    // ABSTRACTION: selected robot, bed state, score and feedback in one HUD.
    private void UpdateHUD()
    {
        bool won = gameManager != null && gameManager.GameWon;
        bool busy = AnyRobotBusy();
        if (performButton != null) performButton.interactable = !won && !busy && selectedBed != null;
        if (chargeButton != null) chargeButton.interactable = !won && !busy && selectedRobot != null;
        if (robotButtons != null)
            for (int i = 0; i < robotButtons.Length; i++)
            {
                if (robotButtons[i] == null || robots == null || i >= robots.Length) continue;
                var colors = robotButtons[i].colors;
                colors.normalColor = robots[i] == selectedRobot ? new Color(.27f,.60f,.39f) : new Color(.18f,.29f,.25f);
                robotButtons[i].colors = colors;
            }
        if (energyText == null) return;
        string score = gameManager == null ? "" : $"SCORE  {gameManager.Score}/{gameManager.GoalScore}";
        string robot = selectedRobot == null ? "Select a robot" : $"{selectedRobot.RobotName}   Energy {selectedRobot.Energy}/100";
        string bed = selectedBed == null ? "Click a garden bed" : selectedBed.BedName + "  -  " + selectedBed.Summary;
        string status = notice;
        if (string.IsNullOrEmpty(status))
        {
            status = selectedRobot == null ? "Select a robot." : selectedRobot.Status;
            if (busy && robots != null)
                foreach (Robot r in robots)
                    if (r != null && r.IsBusy) { status = r.RobotName + ": " + r.Status; break; }
        }
        string text = won ? "GARDEN COMPLETE!  |  " + score + "\nMission successful. Three crops harvested.\nChoose Restart or Main Menu."
            : score + "   |   " + robot + "\n" + bed + "\n" + status;
        if (energyText.text != text) energyText.text = text;
    }
}
