using UnityEngine;
using System.Collections;

public class Shotgun : MonoBehaviour
{
    public Camera playerCamera;

    [Header("Shotgun Settings")]
    public float damage = 10f;
    public float range = 50f;
    public float fireRate = 1f;
    public int pelletCount = 8;
    public float spread = 5f;

    [Header("Laser")]
    public LineRenderer linePrefab;
    public float laserDuration = 0.05f;

    private float nextShotTime = 0f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextShotTime)
        {
            nextShotTime = Time.time + fireRate;
            ShootShotgun();
        }
    }

    void ShootShotgun()
    {
        for (int i = 0; i < pelletCount; i++)
        {
            ShootPellet();
        }
    }

    void ShootPellet()
    {
        Vector3 start = playerCamera.transform.position;

        Vector3 direction = playerCamera.transform.forward;
        direction = Quaternion.Euler(
            Random.Range(-spread, spread),
            Random.Range(-spread, spread),
            0
        ) * direction;

        RaycastHit hit;
        Vector3 end = start + direction * range;

        if (Physics.Raycast(start, direction, out hit, range))
        {
            end = hit.point;

            EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
            if (health != null)
                health.TakeDamage(damage);
        }

        StartCoroutine(ShowLaser(start, end));
    }

    IEnumerator ShowLaser(Vector3 start, Vector3 end)
    {
        LineRenderer lr = Instantiate(linePrefab);
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        yield return new WaitForSeconds(laserDuration);

        Destroy(lr.gameObject);
    }
}
