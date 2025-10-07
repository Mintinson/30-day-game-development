using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IDamagable
{
    private Animator animator_ => GetComponentInChildren<Animator>();
    private Entity_VFX entityVFX_ => GetComponent<Entity_VFX>();
    public void TakeDamage(int damage, Transform damageDealer)
    {
        animator_.SetBool("isChestOpen", true);
        entityVFX_?.PlayOnDamagedVFX();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
