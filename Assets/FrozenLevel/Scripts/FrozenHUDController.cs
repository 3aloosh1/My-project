using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FrozenHUDController : MonoBehaviour
{
    public TMP_Text healthText;
    public TMP_Text snowflakesText;
    public TMP_Text flowerText;
    public TMP_Text guardianText;
    public TMP_Text pickupText;
    public Sprite frostFlowerSprite;

    private Image flowerIcon;
    private float toastUntil;
    private bool ending;
    private bool canRestart;

    void Start()
    {
        pickupText.gameObject.SetActive(false);
        GameObject icon = new GameObject("Frost Flower pickup icon", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(pickupText.transform, false);
        flowerIcon = icon.GetComponent<Image>();
        flowerIcon.sprite = frostFlowerSprite;
        flowerIcon.preserveAspect = true;
        flowerIcon.raycastTarget = false;
        RectTransform iconRect = flowerIcon.rectTransform;
        iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 1f);
        iconRect.anchoredPosition = new Vector2(0f, 18f);
        iconRect.sizeDelta = new Vector2(115f, 115f);
        icon.SetActive(false);
    }

    public void ShowFlower(string flowerName, Sprite icon)
    {
        if (ending) return;
        flowerIcon.sprite = icon != null ? icon : frostFlowerSprite;
        pickupText.text = flowerName + " collected";
        pickupText.gameObject.SetActive(true);
        flowerIcon.gameObject.SetActive(true);
        toastUntil = Time.unscaledTime + 1.15f;
    }

    public void ShowEnding(string message, bool allowRestart)
    {
        ending = true;
        canRestart = allowRestart;
        flowerIcon.gameObject.SetActive(false);
        pickupText.text = canRestart ? message + "\nPress R to restart" : message;
        pickupText.gameObject.SetActive(true);
    }

    void Update()
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null) return;

        healthText.text = $"LIVES {manager.playerLives}";
        snowflakesText.text = $"SNOWFLAKES {manager.snowflakeCount}";
        flowerText.text = $"FLOWERS {manager.iceFlowerCount}  ·  {manager.iceFlowerCount * manager.flowerScoreValue} PTS";
        bool showGuardian = !manager.RunEnded && manager.aren.transform.position.x >= 23500f;
        guardianText.gameObject.SetActive(showGuardian);
        if (showGuardian)
            guardianText.text = manager.guardianRestored
                ? "GUARDIAN DEFEATED"
                : $"FROST GUARDIAN   {manager.guardianHealth} / {manager.GuardianMaxHealth}";

        if (ending)
        {
            if (canRestart && Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (pickupText.gameObject.activeSelf && Time.unscaledTime >= toastUntil)
        {
            pickupText.gameObject.SetActive(false);
        }
    }
}
