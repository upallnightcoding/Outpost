using System.Collections;
using UnityEngine;

public class ProjectileCntrl : MonoBehaviour
{
    private bool isColliding = false;

    private Rigidbody rigidBody = null;

    private AmmoSO ammo = null;

    private GameObject projectile = null;

    public void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    /**
     * FireAmmo() - 
     */
    public void FireAmmo(AmmoSO ammo, Vector3 position, Vector3 direction)
    {
        this.ammo = ammo;

        GameObject muzzle = Instantiate(ammo.muzzlePrefab, position, Quaternion.LookRotation(-direction));

        projectile = Instantiate(ammo.projectilePrefab, gameObject.transform);
        projectile.transform.position = position;
        rigidBody.AddForce(direction * ammo.speed, ForceMode.Impulse);

        // NOTE: This Destroy is not removing all of the projectile
        Destroy(muzzle, 3.0f);
        Destroy(projectile, 3.0f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isColliding && (!collision.gameObject.CompareTag("GUN")))
        {
            Debug.Log($"On Collision Enter ... {collision.gameObject.tag}");

            isColliding = true;

            rigidBody.linearVelocity = Vector3.zero;
            rigidBody.angularVelocity = Vector3.zero;
            rigidBody.isKinematic = true;

            GameObject impact = Instantiate(ammo.impactPrefab, gameObject.transform);

            Destroy(projectile);

            Destroy(gameObject, 1.0f);
        }
    }
}
