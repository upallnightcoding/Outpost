using TMPro.Examples;
using UnityEngine;

public class WeaponsCntrl : MonoBehaviour
{
    [SerializeField] private GameObject ammoPrefab;
    [SerializeField] private GunCntrl gun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   public void Weapons_Attack_Lite()
    {
        Vector3 position = Vector3.zero;

        GameObject go = Instantiate(ammoPrefab, gun.GetFirePoint(), Quaternion.identity);

    }
}
