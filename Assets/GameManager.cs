using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerHealth Player;
    public GameObject failUI;
    public bool GameOver;

    void Awake() => Instance = this;

    public void Fail()
    {
        GameOver = true;
        failUI.SetActive(true);
    }
}


