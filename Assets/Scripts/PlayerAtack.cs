using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Configurações")]
    public GameObject bulletPrefab;
    public float fireRate = 1.5f;
    private float nextFireTime;

    [Header("Ataque em leque")]
    public int bulletCount = 5;      // Quantidade de projéteis
    public float spreadAngle = 40f;  // Ângulo total do leque

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Atacar();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Atacar()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closestEnemy = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
        {
            Vector2 direction = (closestEnemy.transform.position - transform.position).normalized;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Calcula o espaçamento entre os projéteis
            float angleStep = (bulletCount > 1) ? spreadAngle / (bulletCount - 1) : 0;
            float startAngle = baseAngle - (spreadAngle / 2);

            for (int i = 0; i < bulletCount; i++)
            {
                float currentAngle = startAngle + (angleStep * i);
                Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);

                Instantiate(bulletPrefab, transform.position, rotation);
            }
        }
    }
}

