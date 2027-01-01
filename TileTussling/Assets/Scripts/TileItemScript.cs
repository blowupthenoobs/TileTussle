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
            int seed = TileManagerScript.Instance.GetSeedNumber();

            if(seed != -1)
                animator.gameObject.GetComponent<SpriteRenderer>().sprite = spriteVarients[seed % spriteVarients.Length];           
            else
                animator.gameObject.GetComponent<SpriteRenderer>().sprite = spriteVarients[Random.Range(0, spriteVarients.Length)];
            animator.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        }
    }
    
    public void AttackItem()
    {
        hp--;

        if(hp <= 0)
            DestroyItem();
        else
            HurtItem();
    }

    public virtual void HurtItem()
    {
        StartCoroutine(RunHurtAnimation());
    }

    public virtual IEnumerator RunHurtAnimation()
    {
        obsticalRunningAnimation = true;
        animator.SetTrigger("Hurt");
        yield return null;

        while(animator.GetCurrentAnimatorStateInfo(0).IsName("HurtAnimation"))
        {
            yield return null;
        }

        obsticalRunningAnimation = false;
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

    public virtual int MovableSpaces()
    {
        return 0;
    }
}
