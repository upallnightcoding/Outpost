using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ProjectileCntrl : MonoBehaviour
{
    private bool isColliding = false;

    private AmmoSO ammo = null;

    private GameObject projectile = null;

    private Rigidbody rigidBody = null;

    /**
     * FireAmmo() - 
     */
    public void FireAmmo(AmmoSO ammo, Vector3 position, Vector3 direction)
    {
        this.ammo = ammo;

        GameObject muzzle = Instantiate(ammo.muzzlePrefab, position, Quaternion.LookRotation(-direction));
        Destroy(muzzle, 0.1f);

        projectile = Instantiate(ammo.projectilePrefab, gameObject.transform);
        projectile.transform.position = position;
        projectile.transform.rotation = Quaternion.LookRotation(direction);

        rigidBody = GetComponent<Rigidbody>();

        // NOTE: This Destroy is not removing all of the projectile
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isColliding && (!collision.gameObject.CompareTag("GUN")))
        {
            isColliding = true;

            rigidBody.linearVelocity = Vector3.zero;
            rigidBody.angularVelocity = Vector3.zero;
            rigidBody.isKinematic = true;

            GameObject impact = Instantiate(ammo.impactPrefab, gameObject.transform);
            impact.transform.position = projectile.transform.position;

            Destroy(projectile);

            Destroy(gameObject, 1.0f);
        }
    }
}
