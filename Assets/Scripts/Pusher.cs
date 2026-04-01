using System.Collections;
using UnityEngine;

public class Pusher : TileLogic
{
    Animator animator;
    public bool isPushing = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AnimatePusher(GameObject player)
    {
        StartCoroutine(AnimateCo(player));
    }

    IEnumerator AnimateCo(GameObject player)
    {
        isPushing = true;
        animator.SetBool("isPushed", true);

        yield return new WaitForSeconds(0.1f);
        
        animator.SetBool("isPushed", false);

        yield return new WaitForSeconds(1.1f);

        player.GetComponent<BoxMovement>().isPushing = false;
        isPushing = false;
        
    }
}
