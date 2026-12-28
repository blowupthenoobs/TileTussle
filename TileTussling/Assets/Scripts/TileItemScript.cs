using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileItemScript : MonoBehaviour
{
    [SerializeField] int hp = 1;
    public Animator animator;
    public static bool obsticalRunningAnimation;
    [SerializeField] Sprite[] spriteVarients;

    void Start()
    {
        if(spriteVarients.Length > 0)
        {
            animator.gameObject.GetComponent<SpriteRenderer>().sprite = spriteVarients[Random.Range(0, spriteVarients.Length)];
            animator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }
    }
    
    public void AttackItem()
    {
        hp--;

        if(hp <= 0)
            DestroyItem();
    }

    public virtual void DestroyItem()
    {
        transform.parent.gameObject.GetComponent<TileScript>().RelinquishItem();
        StartCoroutine(RunDeathAnimation());
    }

    public virtual IEnumerator RunDeathAnimation()
    {
        obsticalRunningAnimation = true;
        animator.SetTrigger("Die");
        yield return null;

        while(animator.GetCurrentAnimatorStateInfo(0).IsName("DeathAnimation"))
        {
            yield return null;
        }

        obsticalRunningAnimation = false;
        Destroy(gameObject);
    }

    public virtual void UpdateSpriteOrder(int layer)
    {
        animator.gameObject.GetComponent<SpriteRenderer>().sortingOrder = -layer;
    }
}
