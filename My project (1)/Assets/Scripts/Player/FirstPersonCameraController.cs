using UnityEngine;

/// <summary>
/// 一人称視点のカメラ操作
/// </summary>
public class FirstPersonCameraController : MonoBehaviour
{
    [Header("カメラ設定")]
    [SerializeField]
    private Transform m_CameraTransform;

    [Header("マウス感度")]
    [SerializeField]
    private float m_MouseSensitivity = 2.0f;

    [Header("上下視点の制限")]
    [SerializeField]
    private float m_MinPitch = -80.0f;

    [SerializeField]
    private float m_MaxPitch = 80.0f;

    private float m_Pitch = 0.0f;

    private void Awake()
    {
        // カメラを自動取得
        if (m_CameraTransform == null)
        {
            Camera camera = GetComponentInChildren<Camera>();

            if (camera != null)
            {
                m_CameraTransform = camera.transform;
            }
        }

        if (m_CameraTransform == null)
        {
            Debug.LogError("カメラが見つかりません。");
        }
    }

    private void Start()
    {
        // カメラの初期角度を正面にする
        if (m_CameraTransform != null)
        {
            m_Pitch = 0.0f;
            m_CameraTransform.localRotation = Quaternion.identity;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (m_CameraTransform == null)
        {
            return;
        }

        // マウス入力
        float mouseX =
            Input.GetAxis("Mouse X") * m_MouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") * m_MouseSensitivity;

        // 左右回転：Player本体
        transform.Rotate(Vector3.up * mouseX);

        // 上下回転：カメラ
        m_Pitch -= mouseY;
        m_Pitch = Mathf.Clamp(
            m_Pitch,
            m_MinPitch,
            m_MaxPitch
        );

        m_CameraTransform.localRotation =
            Quaternion.Euler(m_Pitch, 0.0f, 0.0f);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}