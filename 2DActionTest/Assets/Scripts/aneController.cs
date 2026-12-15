using UnityEngine;

public class aneController : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private float moveSpeed = 3f;
    private int previousStateHash;
    private bool hasPreviousState;

    [SerializeField] private Transform characterObject; // キャラクターのTransformをInspectorで設定

    private void Awake()
    {
        animator = GetComponent<Animator>();
        Debug.Log("aneController Awake");
    }

    private void Update()
    {

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        if (!hasPreviousState || state.shortNameHash != previousStateHash)
        {
            Debug.Log($"現在のステート: {GetStateName(state)}");

            previousStateHash = state.shortNameHash;
            hasPreviousState = true;
        }
        
        float direction = 0f;
        if (state.IsName("idle"))
        {
            // idle中だけ左右キーで移動
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                direction -= 1f;
                Debug.Log("LeftArrow triggered");
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {
                direction += 1f;
                Debug.Log("RightArrow triggered");
            }
        }
        if (characterObject != null)
        {
            characterObject.position +=
                Vector3.right * direction * moveSpeed * Time.deltaTime;
        }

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
        animator.SetBool("guard", Input.GetKey(KeyCode.G));
    }
    private string GetStateName(AnimatorStateInfo state)
    {
        if (state.shortNameHash == Animator.StringToHash("idle"))
            return "idle";
        if (state.shortNameHash == Animator.StringToHash("attack01"))
            return "attack01";
        if (state.shortNameHash == Animator.StringToHash("attack02"))
            return "attack02";
        if (state.shortNameHash == Animator.StringToHash("guard"))
            return "guard";

        return $"未登録のステート（Hash: {state.shortNameHash}）";
    }
}