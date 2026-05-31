using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PlayerResources : MonoBehaviour
{
    [Header("Mana")]
    [Min(0f)] public float maxMana = 100f;
    [Min(0f)] public float currentMana = 100f;
    [Min(0f)] public float manaRegenerationPerSecond;

    [Header("Optional UI")]
    public Text manaText;
    public Image manaFillImage;

    public float CurrentMana => currentMana;
    public float MaxMana => maxMana;

    private void Awake()
    {
        maxMana = Mathf.Max(0f, maxMana);

        if (currentMana <= 0f && maxMana > 0f)
            currentMana = maxMana;

        currentMana = Mathf.Clamp(currentMana, 0f, maxMana);
        UpdateUI();
    }

    private void Update()
    {
        if (manaRegenerationPerSecond > 0f && currentMana < maxMana)
            RestoreMana(manaRegenerationPerSecond * Time.deltaTime);
    }

    public bool HasMana(float amount)
    {
        return currentMana >= Mathf.Max(0f, amount);
    }

    public bool SpendMana(float amount)
    {
        amount = Mathf.Max(0f, amount);

        if (!HasMana(amount))
            return false;

        currentMana = Mathf.Clamp(currentMana - amount, 0f, maxMana);
        UpdateUI();
        return true;
    }

    public void RestoreMana(float amount)
    {
        amount = Mathf.Max(0f, amount);
        currentMana = Mathf.Clamp(currentMana + amount, 0f, maxMana);
        UpdateUI();
    }

    public void SetMana(float amount)
    {
        currentMana = Mathf.Clamp(amount, 0f, maxMana);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (manaText != null)
            manaText.text = $"Mana: {currentMana:F0}/{maxMana:F0}";

        if (manaFillImage != null)
            manaFillImage.fillAmount = maxMana > 0f ? currentMana / maxMana : 0f;
    }

    private void OnValidate()
    {
        maxMana = Mathf.Max(0f, maxMana);
        currentMana = Mathf.Clamp(currentMana, 0f, maxMana);
        manaRegenerationPerSecond = Mathf.Max(0f, manaRegenerationPerSecond);
    }
}
