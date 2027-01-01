using UnityEngine;

public class DamageCntrl : MonoBehaviour
{
    [SerializeField] private float health = 30.0f;

    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyDamage(float damage)
    {
        health -= damage;

        if ((health < 0) && (!isDead))
        {
            isDead = true;

            Destroy(gameObject);
        }
    }
}
