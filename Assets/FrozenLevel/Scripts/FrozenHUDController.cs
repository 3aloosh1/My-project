
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FrozenHUDController : MonoBehaviour
{
    [Header("HUD Text")]
    public TMP_Text healthText;
    public TMP_Text snowflakesText;
    public TMP_Text flowerText;
    public TMP_Text guardianText;
    public TMP_Text pickupText;

    [Header("Flower Icon")]
    public Image flowerIcon;
    public Sprite frostFlowerSprite;

    private float toastUntil;
    private bool ending;
    private bool canRestart;

    void Start()
    {
        if (pickupText != null)
            pickupText.gameObject.SetActive(false);

        if (flowerIcon != null)
            flowerIcon.gameObject.SetActive(false);

        if (guardianText != null)
            guardianText.gameObject.SetActive(false);
    }

    public void ShowFlower(string flowerName, Sprite icon)
    {
        if (ending) return;

        if (flowerIcon != null)
        {
            Sprite selectedSprite = icon != null
                ? icon
                : frostFlowerSprite;

            if (selectedSprite != null)
                flowerIcon.sprite = selectedSprite;

            flowerIcon.gameObject.SetActive(true);
        }

        if (pickupText != null)
        {
            pickupText.text = flowerName + " collected";
            pickupText.gameObject.SetActive(true);
        }

        toastUntil = Time.unscaledTime + 1.15f;
    }

    public void ShowEnding(string message, bool allowRestart)
    {
        ending = true;
        canRestart = allowRestart;

        if (flowerIcon != null)
            flowerIcon.gameObject.SetActive(false);

        if (pickupText != null)
        {
            pickupText.text = canRestart
                ? message + "\nPress R to restart"
                : message;

            pickupText.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        FrozenSanctuaryManager manager =
            FrozenSanctuaryManager.Instance;

        if (manager == null) return;

        if (healthText != null)
            healthText.text = "LIVES " + manager.playerLives;

        if (snowflakesText != null)
            snowflakesText.text =
                "SNOWFLAKES " + manager.snowflakeCount;

        if (flowerText != null)
            flowerText.text =
                "FLOWERS " + manager.iceFlowerCount;

        if (guardianText != null && manager.aren != null)
        {
            bool showGuardian =
                !manager.RunEnded &&
                manager.aren.transform.position.x >= 23500f;

            guardianText.gameObject.SetActive(showGuardian);

            if (showGuardian)
            {
                guardianText.text = manager.guardianRestored
                    ? "GUARDIAN DEFEATED"
                    : "FROST GUARDIAN   " +
                      manager.guardianHealth + " / " +
                      manager.GuardianMaxHealth;
            }
        }

        if (ending)
        {
            if (canRestart &&
                Time.timeScale > 0 &&
                Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
            }
        }
        else if (pickupText != null &&
                 pickupText.gameObject.activeSelf &&
                 Time.unscaledTime >= toastUntil)
        {
            pickupText.gameObject.SetActive(false);

            if (flowerIcon != null)
                flowerIcon.gameObject.SetActive(false);
        }
    }
}
