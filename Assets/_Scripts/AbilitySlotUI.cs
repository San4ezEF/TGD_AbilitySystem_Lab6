using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class AbilitySlotUI : MonoBehaviour
{
    public enum CooldownFillMode
    {
        RadialCounterClockwise,
        RadialClockwise,
        VerticalTopToBottom
    }

    [Header("References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private Text cooldownText;
    [SerializeField] private Text hotkeyText;

    [Header("Display")]
    [SerializeField] private CooldownFillMode cooldownFillMode = CooldownFillMode.RadialCounterClockwise;
    [SerializeField] private Color readyIconColor = Color.white;
    [SerializeField] private Color unavailableIconColor = new Color(1f, 1f, 1f, 0.45f);

    private AbilityData ability;

    private void Awake()
    {
        AutoBindChildren();
        ConfigureOverlay();
    }

    public void Initialize(AbilityData abilityData, KeyCode hotkey)
    {
        ability = abilityData;

        if (iconImage != null)
        {
            iconImage.sprite = ability != null ? ability.icon : null;
            iconImage.enabled = ability != null && ability.icon != null;
            iconImage.color = readyIconColor;
        }

        if (hotkeyText != null)
            hotkeyText.text = FormatKey(hotkey);

        Refresh(0f, 0f, true);
    }

    public void Refresh(float cooldownRemaining, float cooldownNormalized, bool canCast)
    {
        cooldownRemaining = Mathf.Max(0f, cooldownRemaining);
        cooldownNormalized = Mathf.Clamp01(cooldownNormalized);

        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = cooldownNormalized;
            cooldownOverlay.enabled = cooldownNormalized > 0.001f;
        }

        if (cooldownText != null)
        {
            bool showCooldownText = cooldownRemaining > 0.05f;
            cooldownText.enabled = showCooldownText;
            cooldownText.text = showCooldownText ? Mathf.CeilToInt(cooldownRemaining).ToString() : string.Empty;
        }

        if (iconImage != null)
            iconImage.color = canCast || cooldownRemaining > 0.05f ? readyIconColor : unavailableIconColor;
    }

    private void AutoBindChildren()
    {
        if (iconImage == null)
            iconImage = FindChildImage("Icon");

        if (cooldownOverlay == null)
            cooldownOverlay = FindChildImage("CooldownOverlay");

        if (cooldownText == null)
            cooldownText = FindChildText("CooldownText");

        if (hotkeyText == null)
            hotkeyText = FindChildText("HotkeyText");
    }

    private Image FindChildImage(string childName)
    {
        Transform child = transform.Find(childName);
        return child != null ? child.GetComponent<Image>() : null;
    }

    private Text FindChildText(string childName)
    {
        Transform child = transform.Find(childName);
        return child != null ? child.GetComponent<Text>() : null;
    }

    private void ConfigureOverlay()
    {
        if (cooldownOverlay == null)
            return;

        cooldownOverlay.type = Image.Type.Filled;
        cooldownOverlay.raycastTarget = false;

        switch (cooldownFillMode)
        {
            case CooldownFillMode.VerticalTopToBottom:
                cooldownOverlay.fillMethod = Image.FillMethod.Vertical;
                cooldownOverlay.fillOrigin = (int)Image.OriginVertical.Top;
                cooldownOverlay.fillClockwise = false;
                break;

            case CooldownFillMode.RadialClockwise:
                cooldownOverlay.fillMethod = Image.FillMethod.Radial360;
                cooldownOverlay.fillOrigin = (int)Image.Origin360.Top;
                cooldownOverlay.fillClockwise = true;
                break;

            default:
                cooldownOverlay.fillMethod = Image.FillMethod.Radial360;
                cooldownOverlay.fillOrigin = (int)Image.Origin360.Top;
                cooldownOverlay.fillClockwise = false;
                break;
        }
    }

    private string FormatKey(KeyCode key)
    {
        int keyValue = (int)key;
        int alpha0 = (int)KeyCode.Alpha0;
        int keypad0 = (int)KeyCode.Keypad0;

        if (keyValue >= alpha0 && keyValue <= alpha0 + 9)
            return (keyValue - alpha0).ToString();

        if (keyValue >= keypad0 && keyValue <= keypad0 + 9)
            return (keyValue - keypad0).ToString();

        return key.ToString();
    }

    private void OnValidate()
    {
        AutoBindChildren();
        ConfigureOverlay();
    }
}
