using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GardenBed : MonoBehaviour
{
    [SerializeField] private Transform taskPoint;
    [SerializeField] private Transform[] plantPoints;

    [SerializeField] private GameObject seedPrefab;
    [SerializeField] private GameObject sproutPrefab;
    [SerializeField] private GameObject growingPrefab;
    [SerializeField] private GameObject readyPrefab;

    [SerializeField] private float growDuration = 5f;

    private List<GameObject> spawnedPlants =
        new List<GameObject>();

    // ENCAPSULATION
    public PlantStage Stage { get; private set; }
        = PlantStage.Empty;

    public bool IsGrowing { get; private set; }

    public Transform TaskPoint => taskPoint;

    public bool TryPlant()
    {
        if (Stage != PlantStage.Empty)
        {
            Debug.Log("Bu alanda zaten bitki var!");
            return false;
        }

        if (seedPrefab == null || plantPoints == null
            || plantPoints.Length == 0)
            return false;

        foreach (Transform point in plantPoints)
        {
            if (point == null)
                return false;
        }

        ChangePlantVisual(seedPrefab);

        Stage = PlantStage.Seed;

        return true;
    }

    public bool TryWater()
    {
        if (Stage == PlantStage.Empty)
        {
            Debug.Log("Önce tohum ekmelisin!");
            return false;
        }

        if (Stage == PlantStage.Ready || IsGrowing)
        {
            Debug.Log("Şu anda sulama yapılamaz!");
            return false;
        }

        PlantStage nextStage = Stage;

        switch (Stage)
        {
            case PlantStage.Seed:
                nextStage = PlantStage.Sprout;
                break;

            case PlantStage.Sprout:
                nextStage = PlantStage.Growing;
                break;

            case PlantStage.Growing:
                nextStage = PlantStage.Ready;
                break;
        }

        GameObject nextPrefab = GetPlantPrefab(nextStage);

        if (nextPrefab == null)
            return false;

        IsGrowing = true;

        StartCoroutine(GrowPlant(nextStage, nextPrefab));

        return true;
    }

    private IEnumerator GrowPlant(
        PlantStage nextStage, GameObject nextPrefab)
    {
        yield return new WaitForSeconds(growDuration);

        ChangePlantVisual(nextPrefab);

        Stage = nextStage;

        IsGrowing = false;

        Debug.Log("Bitkinin yeni durumu: " + Stage);
    }

    private GameObject GetPlantPrefab(PlantStage stage)
    {
        switch (stage)
        {
            case PlantStage.Seed:
                return seedPrefab;

            case PlantStage.Sprout:
                return sproutPrefab;

            case PlantStage.Growing:
                return growingPrefab;

            case PlantStage.Ready:
                return readyPrefab;

            default:
                return null;
        }
    }

    // ABSTRACTION
    private void ChangePlantVisual(GameObject prefab)
    {
        foreach (GameObject plant in spawnedPlants)
        {
            Destroy(plant);
        }

        spawnedPlants.Clear();

        foreach (Transform point in plantPoints)
        {
            GameObject plant = Instantiate(
                prefab,
                point.position,
                point.rotation,
                point
            );

            spawnedPlants.Add(plant);
        }
    }
}