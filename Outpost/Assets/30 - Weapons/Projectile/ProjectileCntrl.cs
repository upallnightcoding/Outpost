using System.Collections;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.UIElements;

public class ProjectileCntrl : MonoBehaviour
{
    private bool isColliding = false;

    private AmmoSO ammo = null;

    private GameObject projectile = null;

    private Rigidbody rigidBody = null;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    /**
     * FireAmmo() - 
     */
    public void FireAmmo(AmmoSO ammo)
    {
        this.ammo = ammo;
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
            impact.transform.position = gameObject.transform.position;

            if (collision.gameObject.TryGetComponent<DamageCntrl>(out DamageCntrl damageCntrl))
            {
                Debug.Log("Update Damage Cntrl ...");

                damageCntrl.ApplyDamage(15.0f);
            } 

            Destroy(gameObject, 1.0f);

            Destroy(impact, 1.0f);
        }
    }
}
