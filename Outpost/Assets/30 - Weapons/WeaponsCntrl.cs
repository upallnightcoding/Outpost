using System.Collections;
using UnityEngine;

public class WeaponsCntrl : MonoBehaviour
{
    [SerializeField] private AmmoSO ammo;
    [SerializeField] private GunCntrl gun;
    [SerializeField] private GameObject projectilePrefab;

    private bool alreadyFiring = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   public void Weapons_Attack_Lite()
    {
        if (alreadyFiring) return;

        alreadyFiring = true;

        StartCoroutine(AutomaticFirer(ammo));
    }

    private IEnumerator AutomaticFirer(AmmoSO ammo)
    {
        int count = 0;

        while (count < 10)
        {
            Vector3 position = gun.GetFirePoint();
            Vector3 direction = gameObject.transform.forward;

            GameObject projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
            projectile.GetComponent<ProjectileCntrl>().FireAmmo(ammo, position, direction);

            yield return new WaitForSeconds(0.25f);

            count++;
        }

        alreadyFiring = false;
    }
}
