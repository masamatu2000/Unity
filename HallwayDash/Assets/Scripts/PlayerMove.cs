using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    CharacterController controller;

    Vector3 velocity;

    public float moveSpeed = 5f;
    public float gravity = -9.8f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 入力
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // 移動方向
        Vector3 move = new Vector3(x, 0, z);

        // 正規化（斜め移動高速化防止）
        move = move.normalized;

        // 移動
        controller.Move(move * moveSpeed * Time.deltaTime);

        // 重力
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        // 地面にいるなら落下速度リセット
        if (controller.isGrounded)
        {
            velocity.y = -1f;
        }
    }
}
