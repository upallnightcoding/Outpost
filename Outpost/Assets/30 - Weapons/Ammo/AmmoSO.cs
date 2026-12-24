using UnityEngine;

[CreateAssetMenu(fileName = "AmmoSO", menuName = "Scriptable Objects/AmmoSO")]
public class AmmoSO : ScriptableObject
{
    [Header("Ammo Action Prefabs ...")]
    public GameObject muzzlePrefab;
    public GameObject projectilePrefab;
    public GameObject impactPrefab;

    public float speed = 200.0f;
}
 