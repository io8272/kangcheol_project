using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // 이동 속도

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    void Start()
    {
        // 필요한 컴포넌트들을 미리 찾아와서 변수에 저장
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. 키보드 입력 감지
        movement.x = Input.GetAxisRaw("Horizontal"); // A, D 또는 좌우 방향키
        movement.y = Input.GetAxisRaw("Vertical");   // W, S 또는 상하 방향키

        // 이동 벡터 정규화 (대각선 이동 시 속도가 빨라지는 것 방지)
        movement.Normalize();

        // 2. Animator에 현재 이동 상태 전달
        // .x와 .y 값으로 어느 방향으로 가는지, .sqrMagnitude로 움직이는지 멈췄는지 알려줌
        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude); // sqrMagnitude가 연산이 더 빠름
    }

    void FixedUpdate()
    {
        // 3. 물리적인 이동 처리 (FixedUpdate에서 하는 것이 안정적)
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}