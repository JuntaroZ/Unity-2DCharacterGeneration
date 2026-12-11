using UnityEngine;

public class aneController : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        Debug.Log("aneController Awake");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space pressed");
        }
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            animator.SetTrigger("attack01");
            Debug.Log("attack01 triggered");
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            animator.SetTrigger("attack02");
            Debug.Log("attack02 triggered");
        }
    }
}