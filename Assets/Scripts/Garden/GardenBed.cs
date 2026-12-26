using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GardenBed : MonoBehaviour
{
    [SerializeField] private string bedName = "Garden bed";
    [SerializeField] private Transform taskPoint;
    [SerializeField] private Transform[] plantPoints;
    [SerializeField] private GameObject seedPrefab;
    [SerializeField] private GameObject sproutPrefab;
    [SerializeField] private GameObject growingPrefab;
    [SerializeField] private GameObject readyPrefab;
    [SerializeField] private GameObject weedPrefab;
    [SerializeField] private float growDuration = 2f;

    private readonly List<GameObject> spawnedPlants = new List<GameObject>();
    private GameObject weed;
    private LineRenderer selectionLine;
    private Material selectionMaterial;

    // ENCAPSULATION: only GardenBed can change its state.
    public PlantStage Stage { get; private set; } = PlantStage.Empty;
    public bool IsGrowing { get; private set; }
    public bool HasWeeds { get; private set; }
    public string BedName => bedName;
    public Transform TaskPoint => taskPoint;
    public string Summary => IsGrowing ? "Growing..." :
        HasWeeds ? Stage + " | WEEDS: use Maintenance" :
        Stage == PlantStage.Empty ? "Empty: use Seeder" :
        Stage == PlantStage.Ready ? "Ready: use Harvester" : Stage + ": use Irrigator";

    public bool CanPlant => Stage == PlantStage.Empty && !HasWeeds && !IsGrowing;
    public bool CanWater => Stage != PlantStage.Empty && Stage != PlantStage.Ready && !HasWeeds && !IsGrowing;
    public bool CanHarvest => Stage == PlantStage.Ready && !HasWeeds && !IsGrowing;
    public bool CanRemoveWeeds => HasWeeds && !IsGrowing;

    public bool TryPlant()
    {
        if (!CanPlant || seedPrefab == null || plantPoints == null || plantPoints.Length == 0)
            return false;
        foreach (Transform point in plantPoints)
            if (point == null) return false;
        ChangePlantVisual(seedPrefab);
        Stage = PlantStage.Seed;
        return true;
    }

    public bool TryWater()
    {
        if (!CanWater) return false;
        PlantStage next = (PlantStage)((int)Stage + 1);
        GameObject nextPrefab = GetPlantPrefab(next);
        if (nextPrefab == null) return false;
        IsGrowing = true;
        StartCoroutine(GrowPlant(next, nextPrefab));
        return true;
    }

    private IEnumerator GrowPlant(PlantStage next, GameObject prefab)
    {
        yield return new WaitForSeconds(growDuration);
        ChangePlantVisual(prefab);
        Stage = next;
        // A predictable weed after the first watering introduces the fourth robot.
        if (Stage == PlantStage.Sprout && weedPrefab != null)
        {
            weed = Instantiate(weedPrefab, transform);
            weed.transform.localPosition = new Vector3(0.58f, 0.46f, 0.40f);
            HasWeeds = true;
        }
        IsGrowing = false;
    }

    public bool TryRemoveWeeds()
    {
        if (!CanRemoveWeeds) return false;
        if (weed != null) Destroy(weed);
        weed = null;
        HasWeeds = false;
        return true;
    }

    public bool TryHarvest(out int harvestedCount)
    {
        harvestedCount = 0;
        if (!CanHarvest) return false;
        harvestedCount = spawnedPlants.Count;
        ClearPlants();
        Stage = PlantStage.Empty;
        return harvestedCount > 0;
    }

    private GameObject GetPlantPrefab(PlantStage stage)
    {
        switch (stage)
        {
            case PlantStage.Seed: return seedPrefab;
            case PlantStage.Sprout: return sproutPrefab;
            case PlantStage.Growing: return growingPrefab;
            case PlantStage.Ready: return readyPrefab;
            default: return null;
        }
    }

    // ABSTRACTION: creation and removal are shared between all growth stages.
    private void ChangePlantVisual(GameObject prefab)
    {
        ClearPlants();
        foreach (Transform point in plantPoints)
        {
            if (point == null) continue;
            spawnedPlants.Add(Instantiate(prefab, point.position, point.rotation, point));
        }
    }

    private void ClearPlants()
    {
        foreach (GameObject plant in spawnedPlants)
            if (plant != null) Destroy(plant);
        spawnedPlants.Clear();
    }

    public void SetSelected(bool selected)
    {
        if (!selected)
        {
            if (selectionLine != null) selectionLine.enabled = false;
            return;
        }
        if (selectionLine == null)
        {
            GameObject outline = new GameObject("Selected bed outline");
            outline.transform.SetParent(transform, false);
            selectionLine = outline.AddComponent<LineRenderer>();
            selectionLine.useWorldSpace = false;
            selectionLine.loop = true;
            selectionLine.positionCount = 4;
            selectionLine.SetPositions(new[] {
                new Vector3(-1.02f, .55f, -1.48f), new Vector3(1.02f, .55f, -1.48f),
                new Vector3(1.02f, .55f, 1.48f), new Vector3(-1.02f, .55f, 1.48f)
            });
            selectionLine.startWidth = selectionLine.endWidth = .06f;
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader != null)
            {
                selectionMaterial = new Material(shader);
                selectionLine.sharedMaterial = selectionMaterial;
            }
            selectionLine.startColor = selectionLine.endColor = new Color(1f, .76f, .18f);
        }
        selectionLine.enabled = true;
    }

    private void OnDestroy()
    {
        if (selectionMaterial != null) Destroy(selectionMaterial);
    }
}
