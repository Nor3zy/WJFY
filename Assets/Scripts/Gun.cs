using UnityEngine;

public class Gun : MonoBehaviour
{
    public Camera playerCamera;
    public float damage = 20f;
    public float range = 100f;
    public float fireRate = 0.2f;

    public LineRenderer lineRenderer;
    public float laserDuration = 0.05f;

    private float nextShotTime = 0f;

    void Start()
    {
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        lineRenderer.useWorldSpace = true;
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
        {
            nextShotTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        Vector3 start = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;
        Vector3 end = start + direction * range;

        if (Physics.Raycast(start, direction, out hit, range))
        {
            end = hit.point;

            EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
            if (health != null)
                health.TakeDamage(damage);
        }
        lineRenderer.enabled = true;
        StopAllCoroutines();
        StartCoroutine(ShowLaser(start, end));
    }

    System.Collections.IEnumerator ShowLaser(Vector3 start, Vector3 end)
    {
        

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        yield return new WaitForSeconds(laserDuration);

        lineRenderer.enabled = false;
    }
}
