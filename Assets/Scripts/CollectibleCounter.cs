using UnityEngine;
using TMPro;

public class CollectibleCounter : MonoBehaviour
{
    public TMP_Text counterText;

    private int collectedObjects = 0;

    private int collectedCash = 0;

    public int totalCollectibles;

    public static CollectibleCounter Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        collectedObjects = 0;
        UpdateCounter();
    }

    public void AddCollectible()
    {
        collectedObjects++;
        UpdateCounter();
    }

    public bool HasCollectedAll()
{
        Debug.Log("Recogidos: " + collectedObjects +
              " / Total: " + totalCollectibles);

    return totalCollectibles > 0 &&
           collectedObjects >= totalCollectibles;
}

    private void UpdateCounter()
    {
        Debug.Log("Billetes recogidos: " + collectedObjects + " / " + totalCollectibles);
        collectedCash = collectedObjects * 10;
        counterText.text = "PASTA: " + collectedCash + "$";
    }
}