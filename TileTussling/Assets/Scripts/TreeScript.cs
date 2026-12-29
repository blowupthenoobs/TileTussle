using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : TileItemScript
{
    [SerializeField] Animator secondAnimator;
    [SerializeField] Sprite cutTop;
    [SerializeField] Sprite cutBottom;

    public override IEnumerator RunHurtAnimation()
    {
        obsticalRunningAnimation = true;
        animator.SetTrigger("Hurt");
        secondAnimator.SetTrigger("Hurt");
        yield return null;

        while(animator.GetCurrentAnimatorStateInfo(0).IsName("HurtAnimation"))
        {
            yield return null;
        }

        animator.gameObject.GetComponent<SpriteRenderer>().sprite = cutBottom;
        secondAnimator.gameObject.GetComponent<SpriteRenderer>().sprite = cutTop;

        secondAnimator.SetTrigger("Die");
        yield return null;

        while(secondAnimator.GetCurrentAnimatorStateInfo(0).IsName("DeathAnimation"))
        {
            yield return null;
        }

        obsticalRunningAnimation = false;
        Destroy(secondAnimator.gameObject);
    }
}
