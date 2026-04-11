using UnityEngine;
using System.Collections;

public class MeleeWeapon : MonoBehaviour
{
    public Camera playerCamera;

    [Header("Damage")]
    public float damage = 30f;
    public float range = 2f;
    public float fireRate = 1f;

    [Header("Attack Type")]
    public bool useSphere = false;
    public float radius = 2f;

    public bool useCone = false;
    public float coneAngle = 45f;

    [Header("Animation")]
    public Transform weaponModel;
    public float swingSpeed = 10f;
    public float swingAngle = 60f;

    private float nextAttackTime = 0f;
    private bool isSwinging = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime && !isSwinging)
        {
            nextAttackTime = Time.time + fireRate;
            StartCoroutine(Swing());
        }
    }

    IEnumerator Swing()
    {
        isSwinging = true;

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * swingSpeed;
            float angle = Mathf.Lerp(0, swingAngle, t);
            weaponModel.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }

        Attack();

        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * swingSpeed;
            float angle = Mathf.Lerp(swingAngle, 0, t);
            weaponModel.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }

        weaponModel.localRotation = Quaternion.identity;
        isSwinging = false;
    }

    void Attack()
    {
        if (useSphere) SphereAttack();
        else if (useCone) ConeAttack();
        else SingleAttack();
    }

    void SingleAttack()
    {
        RaycastHit hit;

        if (Physics.Raycast(playerCamera.transform.position,
            playerCamera.transform.forward, out hit, range))
        {
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }
    }

    void SphereAttack()
    {
        Vector3 center = playerCamera.transform.position +
                         playerCamera.transform.forward * range;

        Collider[] hits = Physics.OverlapSphere(center, radius);

        foreach (Collider col in hits)
        {
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }
    }

    void ConeAttack()
    {
        Collider[] hits = Physics.OverlapSphere(playerCamera.transform.position, range);

        foreach (Collider col in hits)
        {
            Vector3 dir = (col.transform.position - playerCamera.transform.position).normalized;
            float angle = Vector3.Angle(playerCamera.transform.forward, dir);

            if (angle < coneAngle)
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                if (enemy != null)
                    enemy.TakeDamage(damage);
            }
        }
    }
    void OnDisable()
{
    StopAllCoroutines();
    ResetWeapon();
}

void ResetWeapon()
{
    isSwinging = false;

    if (weaponModel != null)
        weaponModel.localRotation = Quaternion.identity;
}
}
