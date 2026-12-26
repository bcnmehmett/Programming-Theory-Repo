using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using GardenBots.Assets;

public abstract class Robot : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 2f;

    private NavMeshAgent agent;
    private GardenBotVisuals visuals;

    private int energy = 100;

    public bool IsBusy { get; private set; }

    // ENCAPSULATION
    public int Energy
    {
        get { return energy; }
        private set
        {
            energy = Mathf.Clamp(value, 0, 100);
        }
    }

    protected abstract int TaskEnergyCost { get; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        visuals = GetComponent<GardenBotVisuals>();

        agent.speed = movementSpeed;
    }

    private void Update()
    {
        if (visuals != null && agent.isOnNavMesh)
        {
            visuals.SetMoving(
                agent.velocity.sqrMagnitude > 0.01f
            );
        }
    }

    public void Identify()
    {
        Debug.Log(gameObject.name);
    }

    // ABSTRACTION
    public void PerformTask(GardenBed bed)
    {
        if (IsBusy || bed == null || bed.TaskPoint == null)
            return;

        if (Energy < TaskEnergyCost)
        {
            Debug.Log("Yetersiz enerji!");
            return;
        }

        if (!agent.isOnNavMesh)
            return;

        IsBusy = true;

        StartCoroutine(MoveAndPerformTask(bed));
    }

    private IEnumerator MoveAndPerformTask(GardenBed bed)
    {
        if (!agent.SetDestination(bed.TaskPoint.position))
        {
            IsBusy = false;
            yield break;
        }

        yield return null;

        float elapsed = 0f;

        while (agent.pathPending ||
               agent.remainingDistance >
               agent.stoppingDistance + 0.1f)
        {
            elapsed += Time.deltaTime;

            if (!agent.isOnNavMesh || elapsed > 20f)
            {
                if (agent.isOnNavMesh)
                    agent.ResetPath();

                IsBusy = false;

                Debug.Log("Hedefe ulaşılamadı.");

                yield break;
            }

            yield return null;
        }

        if (agent.pathStatus == NavMeshPathStatus.PathComplete &&
            Vector3.Distance(transform.position,
                bed.TaskPoint.position) < 0.5f)
        {
            agent.ResetPath();

            if (ExecuteTask(bed))
            {
                Energy -= TaskEnergyCost;

                if (visuals != null)
                    visuals.PlayWork();
            }
        }

        IsBusy = false;
    }

    public void Recharge()
    {
        if (!IsBusy)
            Energy = 100;
    }

    protected abstract bool ExecuteTask(GardenBed bed);
}