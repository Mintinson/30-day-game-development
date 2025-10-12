using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Buf
{
    public StatType type;
    public float value;
}

public class FloatingObj : MonoBehaviour
{
    private bool canBeUsed_;
    private SpriteRenderer spriteRenderer_;
    private Entity_Stats modifier_;

    [SerializeField]
    private Buf[] statbuffs_;

    //[SerializeField]
    //private float buffValue_ = 1.0f;

    [SerializeField]
    private string buffName_;

    [SerializeField]
    private float fadeDuration_ = 0.5f;

    [SerializeField]
    private float floatSpeed_ = 1.0f;

    [SerializeField]
    private float floatRange_ = 0.1f;
    private Vector3 startPosition_;

    // Start is called before the first frame update
    void Start() { }

    private void Awake()
    {
        startPosition_ = transform.position;
        spriteRenderer_ = GetComponentInChildren<SpriteRenderer>();
        canBeUsed_ = true;
    }

    // Update is called once per frame
    void Update()
    {
        // you can change whatever you like
        float yOffset = Mathf.Sin(Time.time * floatSpeed_) * floatRange_;
        transform.position = startPosition_ + new Vector3(0, yOffset, 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canBeUsed_)
            return;
        modifier_ = other.GetComponent<Entity_Stats>();
        StartCoroutine(PickingCo(fadeDuration_));
    }

    private IEnumerator PickingCo(float duration)
    {
        canBeUsed_ = false;
        spriteRenderer_.color = Color.clear;
        Debug.Log("Picking up");
        foreach (var buff in statbuffs_)
            modifier_.GetStatByStatType(buff.type)?.AddModifier(buff.value, buffName_);
        yield return new WaitForSeconds(duration);

        foreach (var buff in statbuffs_)
            modifier_.GetStatByStatType(buff.type)?.RemoveModifier(buffName_);
        Debug.Log("Picked up");
        Destroy(gameObject);
    }
}
