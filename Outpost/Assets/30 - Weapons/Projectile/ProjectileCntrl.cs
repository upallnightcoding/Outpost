using System.Collections;
using UnityEngine;

public class ProjectileCntrl : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        
    }

    public void FireAmmo(AmmoSO ammo, Vector3 position, Vector3 direction)
    {
        GameObject muzzle = Instantiate(ammo.muzzlePrefab, position, Quaternion.LookRotation(-direction));

        GameObject projectile = Instantiate(ammo.projectilePrefab, gameObject.transform);
        projectile.transform.position = position;
        GetComponent<Rigidbody>().AddForce(direction * ammo.speed, ForceMode.Impulse);

        // NOTE: This Destroy is not removing all of the projectile
        Destroy(muzzle, 3.0f);
        Destroy(projectile, 3.0f);
    }
}
