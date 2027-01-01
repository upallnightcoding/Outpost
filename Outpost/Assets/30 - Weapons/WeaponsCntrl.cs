using System.Collections;
using UnityEngine;

public class WeaponsCntrl : MonoBehaviour
{
    [SerializeField] private AmmoSO ammo;
    [SerializeField] private GunCntrl gun;
    [SerializeField] private GameObject projectilePrefab;

    private bool alreadyFiring = false;

    private bool isAimingSw = false;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        
    }

    /**
     * isAiming() - 
     */
    public bool isAiming()
    {
        return (isAimingSw);
    }

    /** 
     * SetIsAiming() - Set the aiming mode to make sure the firing is allowed.  
     * This makes sure that firing can be started and stopped correctly.  It 
     * possible for the player to release the attack button before actual
     * firing has begun.
     */
    public void SetIsAiming()
    {
        isAimingSw = true;

        animator.SetBool("IsAiming", true);
    }

    /**
     * StartWeaponsAttackLite() - Starts the actual projection of the ammo.
     * This routine is only run when the player is aiming and is not already
     * firing.  
     */
    public void StartWeaponsAttackLite()
    {
        if (isAimingSw && !alreadyFiring)
        {
            alreadyFiring = true;

            StartCoroutine(AutomaticFirer(ammo));
        }
    }

    /**
     * StopWeaponsAttackLite() - Will immediatly stop firing when the player
     * has released the attack button.  All states are reset and ready for
     * another round of attacking.
     */
    public void StopWeaponsAttackLite()
    {
        animator.SetBool("IsAiming", false);
        alreadyFiring = false;
        isAimingSw = false;
     }

    /**
     * AutomaticFirer() - 
     */
    private IEnumerator AutomaticFirer(AmmoSO ammo)
    {
        int count = 0;

        while ((count < ammo.bulletsPerAround) && (alreadyFiring))
        {
            Vector3 position = gun.GetFirePoint();
            Vector3 direction = gameObject.transform.forward;

            ammo.Fire(position, direction);

            yield return new WaitForSeconds(ammo.fireInterval);

            count++;
        }

        StopWeaponsAttackLite();
    }
}
