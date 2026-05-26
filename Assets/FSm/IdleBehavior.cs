using UnityEngine;
using UnityEngine.AI;


public class IdleBehavior : StateMachineBehaviour
{
    private NavMeshAgent agent;
    private FSMControler controller;
    private Animator anim;
    private float transitionDelay = 3f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        controller = animator.GetComponentInParent<FSMControler>();
        agent = controller.agent;
        anim= controller.anim;
        agent.isStopped = true;
        anim.SetTrigger("isIdle");

    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("CanSeePlayer", controller.CanSeePlayer());
        if(transitionDelay >  0)
        {
            transitionDelay -= Time.deltaTime;
            return;
        }
        else
        {
            animator.SetBool("IdleToPatrol", true);
        }

    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        anim.ResetTrigger("isIdle");
        transitionDelay = 3f;
    }
}
