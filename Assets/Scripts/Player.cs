using UnityEngine;

public class Player : MonoBehaviour
{
    private Animator animator;
    private PlayerController controller;

    private void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();

    }

    private void Update()
    {
        animator.SetFloat("direction_horizontal", controller.Direction.x);
        animator.SetFloat("direction_vertical", controller.Direction.y);
    }

}
