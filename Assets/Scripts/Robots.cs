using GardenBots.Assets;
using UnityEngine;
using UnityEngine.AI;

public abstract class Robots : MonoBehaviour
{
    [SerializeField]
    private float movementSpeed = 2f;

    private NavMeshAgent agent;
    private GardenBotVisuals visuals;


    private int energy = 100;
    // Getter - Setter
    public int Energy { get => energy; set => energy = Mathf.Clamp(value, 0, 100); }

    // Alt sınıflar için zorunlu robotun enerji maliyeti
    protected abstract int TaskEnergyCost {get;}

    private void Awake() {
        agent = GetComponent<NavMeshAgent>();
        visuals = GetComponent<GardenBotVisuals>();

        agent.speed = movementSpeed;
    }

    void Update()
    {
        if (visuals != null && agent.isOnNavMesh)
        {
            bool isMoving = agent.velocity.sqrMagnitude > 0.01;
            visuals.SetMoving(isMoving);
        }
    }

    public void MoveTo(Vector3 destination)
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("Robot NavMesh üzerinde değil!");
            return;
        }

        agent.SetDestination(destination);
    }

    public void Identify()
    {
        Debug.Log(gameObject.name);
    }

    // bu metodu abstract tanımlayarak alt sınıflarda da tanımlanmasını zorunlu hale getirdik
    public void PerformTask()
    {
        if (energy < TaskEnergyCost)
        {
            Debug.Log("Yetersiz enerji!");
            return;
        }

        // Robota özel görev fonksiyonunu çalıştırdık
        ExecuteTask();
        // Enerjiyi azalttık
        Energy -= TaskEnergyCost;
        Debug.Log("Kalan enerji: " + Energy);
    }

    public void Recharge()
    {
        Energy = 100;
    }

    protected abstract void ExecuteTask(); // Robota özel görev

}
