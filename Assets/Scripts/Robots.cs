using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using GardenBots.Assets;

// Common base for every agricultural robot.
[RequireComponent(typeof(NavMeshAgent))]
public abstract class Robot : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private Transform chargePoint;
    private NavMeshAgent agent;
    private GardenBotVisuals visuals;
    private int energy = 100;
    private bool arrived;

    // ENCAPSULATION: external classes can read energy but cannot assign it.
    public int Energy
    {
        get { return energy; }
        private set { energy = Mathf.Clamp(value, 0, 100); }
    }

    public bool IsBusy { get; private set; }
    public string Status { get; private set; } = "Ready";
    public abstract string RobotName { get; }
    protected abstract int TaskEnergyCost { get; }
    protected abstract bool CanExecuteTask(GardenBed bed);
    protected abstract bool ExecuteTask(GardenBed bed);

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        visuals = GetComponent<GardenBotVisuals>();
        agent.speed = movementSpeed;
    }

    private void Update()
    {
        if (visuals != null && agent.isOnNavMesh)
            visuals.SetMoving(agent.velocity.sqrMagnitude > 0.01f);
    }

    public void Identify() { Debug.Log(RobotName); }

    // ABSTRACTION: a single common task flow handles navigation, energy and VFX.
    public bool PerformTask(GardenBed bed)
    {
        if (IsBusy) return Reject("Robot is busy.");
        if (bed == null || bed.TaskPoint == null) return Reject("Select a garden bed.");
        if (Energy < TaskEnergyCost) return Reject("Low energy: use Charge.");
        if (!CanExecuteTask(bed)) return Reject("Wrong task for this bed: " + bed.Summary);
        if (chargePoint == null || !agent.isOnNavMesh) return Reject("Robot navigation is unavailable.");
        IsBusy = true;
        StartCoroutine(MoveAndPerformTask(bed));
        return true;
    }

    private bool Reject(string message)
    {
        Status = message;
        Debug.Log(message);
        return false;
    }

    private IEnumerator MoveAndPerformTask(GardenBed bed)
    {
        try
        {
            Status = "Moving to " + bed.BedName;
            yield return WalkTo(bed.TaskPoint.position);
            if (!arrived)
            {
                Status = "Could not reach the bed. Try again.";
                yield break;
            }

            Vector3 face = bed.transform.position - transform.position;
            face.y = 0;
            if (face.sqrMagnitude > .001f) transform.rotation = Quaternion.LookRotation(face);
            Status = "Working...";

            // POLYMORPHISM: the actual task depends on the concrete robot type.
            bool success = ExecuteTask(bed);
            if (success)
            {
                Energy -= TaskEnergyCost;
                if (visuals != null) visuals.PlayWork();
                yield return new WaitForSeconds(.9f);
                if (visuals != null) visuals.PlaySuccess();
                Status = "Task completed. Returning to station...";
            }
            else Status = "Task unavailable. Returning to station...";

            yield return WalkTo(chargePoint.position);
            Status = arrived ? (success ? "Task completed." : "Task not completed.") :
                "Could not return. Use Charge to try again.";
        }
        finally { IsBusy = false; }
    }

    public bool Recharge()
    {
        if (IsBusy) return Reject("Robot is busy.");
        if (chargePoint == null || !agent.isOnNavMesh)
            return Reject("Charging station unavailable.");
        IsBusy = true;
        StartCoroutine(ChargeRoutine());
        return true;
    }

    private IEnumerator ChargeRoutine()
    {
        try
        {
            Status = "Moving to charging station...";
            yield return WalkTo(chargePoint.position);
            if (!arrived)
            {
                Status = "Could not reach charging station.";
                yield break;
            }
            Status = "Charging...";
            yield return new WaitForSeconds(1.5f);
            Energy = 100;
            if (visuals != null) visuals.PlaySuccess();
            Status = "Fully charged.";
        }
        finally { IsBusy = false; }
    }

    // ABSTRACTION: all movement uses one path-validation routine.
    private IEnumerator WalkTo(Vector3 destination)
    {
        arrived = false;
        if (!agent.isOnNavMesh ||
            !NavMesh.SamplePosition(destination, out NavMeshHit hit, .65f, agent.areaMask))
            yield break;

        Vector3 target = hit.position;
        if (Vector3.Distance(transform.position, target) <= .32f)
        {
            arrived = true;
            agent.ResetPath();
            yield break;
        }

        NavMeshPath path = new NavMeshPath();
        if (!agent.CalculatePath(target, path) || path.status != NavMeshPathStatus.PathComplete
            || !agent.SetPath(path))
            yield break;

        float elapsed = 0;
        while (elapsed < 25f && agent.isOnNavMesh)
        {
            if (!agent.pathPending && Vector3.Distance(transform.position, target) <=
                agent.stoppingDistance + .18f)
            {
                arrived = true;
                break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (agent.isOnNavMesh) agent.ResetPath();
    }
}
