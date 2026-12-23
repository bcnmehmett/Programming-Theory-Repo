using UnityEngine;

public abstract class Robots : MonoBehaviour
{
    [SerializeField]
    private float movementSpeed = 2f;

    public void Identify()
    {
        
    }

    // bu metodu abstract tanımlayarak alt sınıflarda da tanımlanmasını zorunlu hale getirdik
    public abstract void PerformTask();

}
