using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class AbilityUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private AbilitySlotUI slotPrefab;

    [Header("Input")]
    [SerializeField] private KeyCode[] hotkeys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3 };

    [Header("Aiming")]
    [SerializeField] private LayerMask aimLayerMask = Physics.DefaultRaycastLayers;
    [SerializeField] private float aimRayDistance = 100f;
    [SerializeField] private bool aimFromScreenCenterWhenCursorLocked = true;

    private readonly List<AbilitySlotUI> slots = new List<AbilitySlotUI>();
    private readonly List<AbilityData> abilities = new List<AbilityData>();
    private Camera cachedCamera;

    private void Awake()
    {
        if (abilityManager == null)
            abilityManager = FindObjectOfType<AbilityManager>();

        if (slotContainer == null)
            slotContainer = transform;

        cachedCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (abilityManager != null)
            abilityManager.AbilitiesChanged += RebuildSlots;
    }

    private void Start()
    {
        RebuildSlots();
    }

    private void OnDisable()
    {
        if (abilityManager != null)
            abilityManager.AbilitiesChanged -= RebuildSlots;
    }

    private void Update()
    {
        if (abilityManager == null)
            return;

        if (cachedCamera == null)
            cachedCamera = Camera.main;

        HandleInput();
        RefreshSlots();
    }

    public void RebuildSlots()
    {
        ClearSlots();

        if (abilityManager == null || slotContainer == null || slotPrefab == null)
            return;

        int count = Mathf.Min(abilityManager.learnedAbilities.Count, hotkeys.Length);

        for (int i = 0; i < count; i++)
        {
            AbilityData ability = abilityManager.learnedAbilities[i];
            if (ability == null)
                continue;

            AbilitySlotUI slot = Instantiate(slotPrefab, slotContainer);
            slot.Initialize(ability, hotkeys[i]);

            abilities.Add(ability);
            slots.Add(slot);
        }
    }

    private void HandleInput()
    {
        for (int i = 0; i < abilities.Count; i++)
        {
            if (i >= hotkeys.Length || !Input.GetKeyDown(hotkeys[i]))
                continue;

            AbilityData ability = abilities[i];
            Vector3 target = GetMouseWorldPosition(ability);
            abilityManager.CastAbility(ability, target);
        }
    }

    private void RefreshSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            AbilityData ability = abilities[i];
            float remaining = abilityManager.GetCooldownRemaining(ability);
            float normalized = abilityManager.GetCooldownNormalized(ability);
            bool canCast = abilityManager.CanCast(ability);

            slots[i].Refresh(remaining, normalized, canCast);
        }
    }

    private Vector3 GetMouseWorldPosition(AbilityData ability)
    {
        if (cachedCamera != null)
        {
            Vector3 screenPosition = Input.mousePosition;

            if (aimFromScreenCenterWhenCursorLocked && Cursor.lockState == CursorLockMode.Locked)
                screenPosition = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);

            Ray ray = cachedCamera.ScreenPointToRay(screenPosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, aimRayDistance, aimLayerMask, QueryTriggerInteraction.Ignore))
                return hit.point;

            return ray.GetPoint(ability != null ? ability.range : aimRayDistance);
        }

        return abilityManager.GetDefaultTargetPoint(ability);
    }

    private void ClearSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null)
                Destroy(slots[i].gameObject);
        }

        slots.Clear();
        abilities.Clear();
    }

    private void OnValidate()
    {
        aimRayDistance = Mathf.Max(0.1f, aimRayDistance);
    }
}
