using UnityEngine;

public abstract class AbilityEffect : MonoBehaviour
{
    protected AbilityData data;
    protected Vector3 targetPosition;
    protected GameObject caster;

    public bool IsInitialized { get; private set; }

    public void Initialize(AbilityData abilityData, Vector3 target, GameObject source)
    {
        data = abilityData;
        targetPosition = target;
        caster = source;
        IsInitialized = true;

        Execute();
    }

    protected abstract void Execute();
}
