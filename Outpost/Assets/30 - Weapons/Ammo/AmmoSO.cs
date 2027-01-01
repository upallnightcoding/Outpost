using UnityEngine;

[CreateAssetMenu(fileName = "AmmoSO", menuName = "Scriptable Objects/AmmoSO")]
public class AmmoSO : ScriptableObject
{
    [Header("Ammo Action Prefabs ...")]
    public GameObject projectilePrefab;
    public GameObject muzzlePrefab;
    public GameObject misslePrefab;
    public GameObject impactPrefab;

    public float speed = 200.0f;

    // The time between bullet firing
    public float fireInterval = 0.15f;

    public int bulletsPerAround = 10;

    /**
     * FireAmmo() - 
     */
    public void Fire(Vector3 position, Vector3 direction)
    {
        // Create the muzzle flash in the correct position and rotation
        //-------------------------------------------------------------
        Quaternion oriatation = Quaternion.Euler(Vector3.zero);

        if (direction != Vector3.zero)
        {
            oriatation = Quaternion.LookRotation(-direction);
        }

        GameObject muzzle = Instantiate(muzzlePrefab, position, oriatation);
        Destroy(muzzle, 0.3f);

        // Create the projectile container (Contains Components: Rigid Body and Box Collider)
        //-----------------------------------------------------------------------------------
        GameObject projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
        projectile.transform.position = position;
        projectile.GetComponent<ProjectileCntrl>().FireAmmo(this);
        projectile.GetComponent<Rigidbody>().AddForce(direction * speed, ForceMode.Impulse);

        if (direction != Vector3.zero)
        {
            projectile.transform.rotation = Quaternion.LookRotation(direction);
        }

        // Create the missile and make it a child of the projectile
        //---------------------------------------------------------
        GameObject missle = Instantiate(misslePrefab, position, Quaternion.identity);
        missle.transform.SetParent(projectile.transform);
    }
}
 