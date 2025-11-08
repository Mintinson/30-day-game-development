using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Golem_Laser : MonoBehaviour
{

    private SpriteRenderer spriteRenderer_;
    private Animator animator_;

    // Start is called before the first frame update

    void Start()
    {
        
    }

    private void Awake()
    {
        animator_ = GetComponentInChildren<Animator>();
        spriteRenderer_ = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartCharge()
    {
        animator_.SetBool("isFire", false);
        animator_.SetBool("isCharge", true);
    }
    public void FireLaser()
    {
        animator_.SetBool("isCharge", false);
        animator_.SetBool("isFire", true);
    }
}
