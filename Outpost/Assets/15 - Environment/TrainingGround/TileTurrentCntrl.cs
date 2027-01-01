using UnityEngine;
using System.Collections;

public class TileTurrentCntrl : MonoBehaviour
{
    [SerializeField] private GameObject[] firePoint;
    [SerializeField] private AmmoSO ammo;
    [SerializeField] private GameObject turningPoint;
    [SerializeField] private GameObject projectilePrefab;

    private int nRounds = 100;

    private GameObject player = null;
    private bool canFire = true;

    private Vector3 direction = Vector3.zero;

    void Start()
    {
        player = GetComponent<TrackPlayerCntrl>().GetPlayer();

        StartCoroutine(AutomaticFirer());
    }

    void Update()
    {
        direction = player.transform.position - transform.position;
        direction.y = 0.0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        turningPoint.transform.rotation = Quaternion.Slerp(turningPoint.transform.rotation, targetRotation, 5.0f * Time.deltaTime);
    }

    public void StopFiring()
    {
        canFire = false;
    }

    private IEnumerator AutomaticFirer()
    {
        int count = 0;

        yield return new WaitForSeconds(Random.Range(0.5f, 1.5f));

        while ((count < nRounds) && (canFire))
        {
            for (int i = 0; (i < firePoint.Length) && (canFire); i++)
            {
                Vector3 position = firePoint[i].transform.position;

                //ammo.Fire(position, direction);

                count++;
            }

            //yield return new WaitForSeconds(ammo.fireInterval);
            yield return new WaitForSeconds(1.0f);
        }
    }
}
