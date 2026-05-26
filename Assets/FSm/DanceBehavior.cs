using UnityEngine;
using UnityEngine.AI;

public class DanceBehavior : StateMachineBehaviour
{
    private NavMeshAgent agent;
    private FSMControler controller;
    private Animator anim;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        controller = animator.GetComponentInParent<FSMControler>();
        agent = controller.agent;
        anim= controller.anim;
        agent.isStopped = true;
        anim.SetTrigger("isSleeping");
    }


    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsInSafeHouse", controller.CanSeePlayer());
        if (stateInfo.normalizedTime >= 1f)
        {
            animator.SetBool("IdleToPatrol", true);
        }
        else
        {
            animator.SetBool("IdleToPatrol", false);
        }

    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        anim.ResetTrigger("isSleeping");
        animator.SetBool("IdleToPatrol", false);
    }
}