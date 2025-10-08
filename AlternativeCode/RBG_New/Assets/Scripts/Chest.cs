using UnityEngine;

public class Chest : MonoBehaviour, IDamagable
{
    private Animator animator_ => GetComponentInChildren<Animator>();
    private Entity_VFX entityVFX_ => GetComponent<Entity_VFX>();
    public bool TakeDamage(float damage, Transform damageDealer)
    {
        animator_.SetBool("isChestOpen", true);
        entityVFX_?.PlayOnDamagedVFX();
        return true;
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
