using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Tienda : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private TwinBee player;

    [Header("UI Texts")]
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text speedBtnText;
    [SerializeField] private TMP_Text fireRateBtnText;
    [SerializeField] private TMP_Text bombBtnText;
    [SerializeField] private TMP_Text lifeBtnText;

    [Header("Buttons")]
    [SerializeField] private Button speedButton;
    [SerializeField] private Button fireRateButton;
    [SerializeField] private Button bombButton;
    [SerializeField] private Button lifeButton;
    [SerializeField] private Button continueButton;

    [Header("Upgrade Settings")]
    [SerializeField] private int speedCost = 300;
    [SerializeField] private int fireRateCost = 400;
    [SerializeField] private int bombCost = 250;
    [SerializeField] private int lifeCost = 500;
    [SerializeField] private int maxLevel = 5;

    private int speedLevel;
    private int fireRateLevel;

    private void OnEnable()
    {
        BossFinal.OnBossDefeated += OpenShop;
    }

    private void OnDisable()
    {
        BossFinal.OnBossDefeated -= OpenShop;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    public void OpenShop()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        shopPanel.SetActive(true);
        Time.timeScale = 0f;
        RefreshUI();
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(speedButton.interactable ? speedButton.gameObject : continueButton.gameObject);
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void BuySpeed()
    {
        if (speedLevel >= maxLevel || GameManager.Instance == null) return;
        if (!GameManager.Instance.TrySpendScore(speedCost)) return;

        speedLevel++;
        speedCost += 150;
        if (player != null) player.UpgradeSpeed(1.5f);
        RefreshUI();
    }

    public void BuyFireRate()
    {
        if (fireRateLevel >= maxLevel || GameManager.Instance == null) return;
        if (!GameManager.Instance.TrySpendScore(fireRateCost)) return;

        fireRateLevel++;
        fireRateCost += 200;
        if (player != null) player.UpgradeFireRate(0.025f);
        RefreshUI();
    }

    public void BuyBomb()
    {
        if (GameManager.Instance == null || !GameManager.Instance.TrySpendScore(bombCost)) return;

        GameManager.Instance.AddBomb();
        RefreshUI();
    }

    public void BuyLife()
    {
        if (GameManager.Instance == null || !GameManager.Instance.TrySpendScore(lifeCost)) return;

        GameManager.Instance.AddLife();
        RefreshUI();
    }
    private void RefreshUI()
    {
        int currentScore = GameManager.Instance != null ? GameManager.Instance.Score : 0;

        if (pointsText != null) pointsText.text = $"Puntos disponibles: {currentScore}";

        if (speedBtnText != null)
            speedBtnText.text = speedLevel >= maxLevel ? "Velocidad (MAX)" : $"Velocidad Nv.{speedLevel + 1} ({speedCost} pts)";

        if (fireRateBtnText != null)
            fireRateBtnText.text = fireRateLevel >= maxLevel ? "Cadencia (MAX)" : $"Cadencia Nv.{fireRateLevel + 1} ({fireRateCost} pts)";

        if (bombBtnText != null) bombBtnText.text = $"+1 Bomba ({bombCost} pts)";
        if (lifeBtnText != null) lifeBtnText.text = $"+1 Vida ({lifeCost} pts)";

        if (speedButton != null) speedButton.interactable = speedLevel < maxLevel && currentScore >= speedCost;
        if (fireRateButton != null) fireRateButton.interactable = fireRateLevel < maxLevel && currentScore >= fireRateCost;
        if (bombButton != null) bombButton.interactable = currentScore >= bombCost;
        if (lifeButton != null) lifeButton.interactable = currentScore >= lifeCost;

        if (EventSystem.current != null)
        {
            GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
            Selectable selectedSelectable = currentSelected != null ? currentSelected.GetComponent<Selectable>() : null;

            if (selectedSelectable == null || !selectedSelectable.interactable)
            {
                GameObject nextTarget = continueButton != null ? continueButton.gameObject : null;

                if (speedButton != null && speedButton.interactable) nextTarget = speedButton.gameObject;
                else if (fireRateButton != null && fireRateButton.interactable) nextTarget = fireRateButton.gameObject;
                else if (bombButton != null && bombButton.interactable) nextTarget = bombButton.gameObject;
                else if (lifeButton != null && lifeButton.interactable) nextTarget = lifeButton.gameObject;

                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(nextTarget);
            }
        }
    }
}
