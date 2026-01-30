using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public Coin coinPrefab;
    public RectTransform coinTargetUI;
    public TextMeshProUGUI coinText;

    int coins;
    float displayCoins;

    void Awake() => Instance = this;

    void Update()
    {
        displayCoins = Mathf.Lerp(displayCoins, coins, Time.deltaTime * 5f);
        coinText.text = Mathf.FloorToInt(displayCoins).ToString();
    }

    public void SpawnCoins(Vector3 pos)
    {
        Coin c = Instantiate(coinPrefab, pos, Quaternion.identity);
        c.Init(coinTargetUI);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
    }
}
