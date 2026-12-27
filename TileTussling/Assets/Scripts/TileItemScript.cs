using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileItemScript : MonoBehaviour
{
    [SerializeField] int hp = 1;
    public Animator animator;
    public static bool obsticalRunningAnimation;
    
    public void AttackItem()
    {
        hp--;

        if(hp <= 0)
            DestroyItem();
    }

    public void DestroyItem()
    {
        transform.parent.gameObject.GetComponent<TileScript>().RelinquishItem();
        StartCoroutine(RunDeathAnimation());
    }

    public IEnumerator RunDeathAnimation()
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

    public void UpdateSpriteOrder(int layer)
    {
        animator.gameObject.GetComponent<SpriteRenderer>().sortingOrder = -layer;
    }
}
