using UnityEngine;

public abstract class Robots : MonoBehaviour
{
    [SerializeField]
    private float movementSpeed = 2f;

    private int energy = 100;
    // Getter - Setter
    public int Energy { get => energy; set => energy = Mathf.Clamp(value, 0, 100); }

    // Alt sınıflar için zorunlu robotun enerji maliyeti
    protected abstract int TaskEnergyCost {get;}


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
