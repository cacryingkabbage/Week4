using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public void Hit()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public int maxHP = 20;
    public int currentHP;

    public Image hpFill;
    public Image ghostFill;
    public float ghostSpeed = 2f;

    void Start()
    {
        currentHP = maxHP;
        UpdateUI();
    }

    void Update()
    {
        // Ghost HP easing
        ghostFill.fillAmount = Mathf.Lerp(
            ghostFill.fillAmount,
            hpFill.fillAmount,
            Time.deltaTime * ghostSpeed
        );
    }

    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        UpdateUI();

        if (currentHP <= 0)
            GameManager.Instance.Fail();
    }

    void UpdateUI()
    {
        hpFill.fillAmount = (float)currentHP / maxHP;
    }
}
