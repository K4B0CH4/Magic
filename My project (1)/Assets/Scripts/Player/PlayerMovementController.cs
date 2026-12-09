using UnityEngine;

/// <summary>
/// 一人称プレイヤーの移動制御
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField]
    private float m_MoveSpeed = 5.0f;

    [Header("重力設定")]
    [SerializeField]
    private float m_Gravity = -9.81f;

    [Header("ジャンプ設定")]
    [SerializeField]
    private float m_JumpHeight = 1.5f;

    private CharacterController m_CharacterController;

    private float m_VerticalVelocity;

    private void Awake()
    {
        m_CharacterController =
            GetComponent<CharacterController>();
    }

    private void Update()
    {
        // キー入力
        float horizontal =
            Input.GetAxisRaw("Horizontal");

        float vertical =
            Input.GetAxisRaw("Vertical");

        // Playerの向きを基準に移動方向を計算
        Vector3 moveDirection =
            transform.right * horizontal +
            transform.forward * vertical;

        // 斜め移動が速くならないようにする
        moveDirection =
            Vector3.ClampMagnitude(moveDirection, 1.0f);

        // 地面に接している場合
        if (m_CharacterController.isGrounded &&
            m_VerticalVelocity < 0.0f)
        {
            m_VerticalVelocity = -2.0f;
        }
        // 地面にいるときSpaceキーでジャンプ
        if (m_CharacterController.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            m_VerticalVelocity = Mathf.Sqrt(
                m_JumpHeight * -2.0f * m_Gravity
            );
        }

        // 重力
        m_VerticalVelocity +=
            m_Gravity * Time.deltaTime;

        // 移動
        Vector3 velocity =
            moveDirection * m_MoveSpeed +
            Vector3.up * m_VerticalVelocity;

        m_CharacterController.Move(
            velocity * Time.deltaTime
        );

        if (transform.position.y < 0.0f)
        {
            Vector3 position = transform.position;
            position.y = 0.0f;

            transform.position = position;

            // 落下速度をリセット
            m_VerticalVelocity = 0.0f;
        }

    }
}