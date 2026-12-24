using UnityEngine;

public class ProjectileCntrl : MonoBehaviour
{
    [SerializeField] private AmmoSO ammo;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FireAmmo(Vector3 position, Vector3 direction)
    {
        GameObject muzzle = Instantiate(ammo.muzzlePrefab, position, Quaternion.identity);

        GameObject projectile = Instantiate(ammo.projectilePrefab, position, Quaternion.identity);


    }
}
