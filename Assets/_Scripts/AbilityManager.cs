using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerResources))]
public class AbilityManager : MonoBehaviour
{
    [Header("Known Abilities")]
    public List<AbilityData> learnedAbilities = new List<AbilityData>();

    [Header("Casting")]
    [SerializeField] private Transform castOrigin;
    [SerializeField] private float defaultCastHeight = 1f;

    private readonly Dictionary<AbilityData, float> cooldowns = new Dictionary<AbilityData, float>();
    private readonly List<AbilityData> cooldownKeys = new List<AbilityData>();
    private PlayerResources resources;

    public event Action AbilitiesChanged;

    public IReadOnlyList<AbilityData> LearnedAbilities => learnedAbilities;
    public PlayerResources Resources => resources;

    private void Awake()
    {
        resources = GetComponent<PlayerResources>();
        InitializeCooldowns();
    }

    private void Update()
    {
        UpdateCooldowns();
    }

    public void InitializeCooldowns()
    {
        cooldowns.Clear();

        for (int i = 0; i < learnedAbilities.Count; i++)
        {
            AbilityData ability = learnedAbilities[i];
            if (ability == null || cooldowns.ContainsKey(ability))
                continue;

            cooldowns.Add(ability, 0f);
        }
    }

    public bool LearnAbility(AbilityData ability)
    {
        if (ability == null || learnedAbilities.Contains(ability))
            return false;

        learnedAbilities.Add(ability);
        cooldowns[ability] = 0f;
        AbilitiesChanged?.Invoke();
        return true;
    }

    public bool ForgetAbility(AbilityData ability)
    {
        if (ability == null || !learnedAbilities.Remove(ability))
            return false;

        cooldowns.Remove(ability);
        AbilitiesChanged?.Invoke();
        return true;
    }

    public AbilityData GetAbilityAtSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= learnedAbilities.Count)
            return null;

        return learnedAbilities[slotIndex];
    }

    public bool CanCast(AbilityData ability)
    {
        if (ability == null || !learnedAbilities.Contains(ability))
            return false;

        EnsureCooldownEntry(ability);

        if (GetCooldownRemaining(ability) > 0f)
            return false;

        if (resources != null && !resources.HasMana(ability.manaCost))
            return false;

        return true;
    }

    public bool CastAbility(AbilityData ability, Vector3 targetPosition)
    {
        if (!CanCast(ability))
            return false;

        if (resources != null && !resources.SpendMana(ability.manaCost))
            return false;

        cooldowns[ability] = Mathf.Max(0f, ability.cooldown);
        SpawnAbilityEffect(ability, targetPosition);
        PlayCastSound(ability);
        return true;
    }

    public float GetCooldownRemaining(AbilityData ability)
    {
        if (ability == null)
            return 0f;

        EnsureCooldownEntry(ability);

        float remaining;
        return cooldowns.TryGetValue(ability, out remaining) ? Mathf.Max(0f, remaining) : 0f;
    }

    public float GetCooldownNormalized(AbilityData ability)
    {
        if (ability == null || ability.cooldown <= 0f)
            return 0f;

        return Mathf.Clamp01(GetCooldownRemaining(ability) / ability.cooldown);
    }

    public void ResetCooldown(AbilityData ability)
    {
        if (ability == null)
            return;

        cooldowns[ability] = 0f;
    }

    public Vector3 GetCastOriginPosition()
    {
        if (castOrigin != null)
            return castOrigin.position;

        return transform.position + Vector3.up * Mathf.Max(0f, defaultCastHeight);
    }

    public Vector3 GetDefaultTargetPoint(AbilityData ability)
    {
        float range = ability != null ? ability.range : 10f;
        return GetCastOriginPosition() + transform.forward * range;
    }

    private void UpdateCooldowns()
    {
        if (cooldowns.Count == 0)
            return;

        cooldownKeys.Clear();
        cooldownKeys.AddRange(cooldowns.Keys);

        for (int i = 0; i < cooldownKeys.Count; i++)
        {
            AbilityData ability = cooldownKeys[i];
            float remaining = cooldowns[ability];

            if (remaining <= 0f)
                continue;

            cooldowns[ability] = Mathf.Max(0f, remaining - Time.deltaTime);
        }
    }

    private void EnsureCooldownEntry(AbilityData ability)
    {
        if (ability == null || !learnedAbilities.Contains(ability) || cooldowns.ContainsKey(ability))
            return;

        cooldowns.Add(ability, 0f);
    }

    private void SpawnAbilityEffect(AbilityData ability, Vector3 targetPosition)
    {
        if (ability.effectPrefab == null)
        {
            ApplyDirectDamage(ability, targetPosition);
            return;
        }

        GameObject effect = Instantiate(ability.effectPrefab, GetCastOriginPosition(), Quaternion.identity);
        AbilityEffect effectScript = effect.GetComponent<AbilityEffect>();

        if (effectScript != null)
        {
            effectScript.Initialize(ability, targetPosition, gameObject);
        }
        else
        {
            Debug.LogWarning($"Ability prefab '{ability.effectPrefab.name}' has no AbilityEffect component.", effect);
        }
    }

    private void ApplyDirectDamage(AbilityData ability, Vector3 targetPosition)
    {
        Vector3 origin = GetCastOriginPosition();
        Vector3 direction = targetPosition - origin;

        if (direction.sqrMagnitude <= 0.001f)
            direction = transform.forward;

        RaycastHit hit;
        if (!Physics.Raycast(origin, direction.normalized, out hit, ability.range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        EnemyTarget enemy = hit.collider.GetComponentInParent<EnemyTarget>();
        if (enemy != null)
            enemy.TakeDamage(ability.damage);
    }

    private void PlayCastSound(AbilityData ability)
    {
        if (ability.castSound == null)
            return;

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.PlayOneShot(ability.castSound);
        }
        else
        {
            AudioSource.PlayClipAtPoint(ability.castSound, GetCastOriginPosition());
        }
    }

    private void OnValidate()
    {
        defaultCastHeight = Mathf.Max(0f, defaultCastHeight);
    }
}
