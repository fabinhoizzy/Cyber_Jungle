using UnityEngine;

public class Gun : MonoBehaviour
{
    public float speed = 5;
    public float interval = 0.5f;
    public Vector2 direction = Vector2.up;
    public string targetTag;
    public Projectile projectilePrefabs;
    public float cooldown = 0.5f;
    public bool automaticMode = true;
    private float cooldownTimer = 0;
    private bool isCoolingDown;


    private void OnEnable()
    {
        if (automaticMode)
        {
             InvokeRepeating(nameof(SpawnProjectile), interval, interval);
        }
       
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(SpawnProjectile));
    }

    private void Update()
    {
        if (automaticMode)
        {
            return;
        }

        if (isCoolingDown)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= cooldown)
            {
                isCoolingDown = false;
                cooldownTimer = 0;
            }
        }
    }

    public void Shoot()
    {
        if(!isCoolingDown)
        {
            SpawnProjectile();
            isCoolingDown = true;
        }
    }

    private void SpawnProjectile()
    {
        Projectile projectile = Instantiate(projectilePrefabs, transform.position, Quaternion.identity);
        projectile.targetTag = targetTag;
        
        AutoMovement projectileMovement = projectile.GetComponent<AutoMovement>();
        projectileMovement.speed = speed;
        projectileMovement.direction = direction;
    }
}
