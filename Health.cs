using UnityEngine;

public class Health : MonoBehaviour
{
    public Animator animator;
    public float Time;
    public float DrainTime;
    void Start()
    {
        animator.speed = Time / DrainTime;
        animator.Play("Drain");


    }
}

