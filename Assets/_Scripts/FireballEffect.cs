using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FireballEffect : AbilityEffect
{
    [Header("Movement")]
    [Min(0.1f)] public float speed = 15f;
    [Min(0.1f)] public float lifetime = 5f;

    private Vector3 direction;
    private float distanceTravelled;

    protected override void Execute()
    {
        Vector3 toTarget = targetPosition - transform.position;

        if (toTarget.sqrMagnitude <= 0.001f && caster != null)
            toTarget = caster.transform.forward;

        direction = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : transform.forward;

        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (!IsInitialized)
            return;

        float step = speed * Time.deltaTime;
        transform.position += direction * step;
        distanceTravelled += step;

        if (data != null && distanceTravelled >= data.range)
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsInitialized || other == null)
            return;

        if (caster != null && (other.gameObject == caster || other.transform.IsChildOf(caster.transform)))
            return;

        EnemyTarget enemy = other.GetComponentInParent<EnemyTarget>();
        if (enemy != null)
            enemy.TakeDamage(data != null ? data.damage : 0f);

        Destroy(gameObject);
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0.1f, speed);
        lifetime = Mathf.Max(0.1f, lifetime);
    }
}
