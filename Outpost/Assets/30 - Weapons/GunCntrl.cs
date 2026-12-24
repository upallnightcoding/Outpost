using UnityEngine;

public class GunCntrl : MonoBehaviour
{
    [SerializeField] private Transform firePoint;

    void Start()
    {
        
    }

    public Vector3 GetFirePoint()
    {
        return (firePoint.position);
    }
}
