using UnityEngine;

/// <summary>
/// マイク録音の動作確認用クラス
/// </summary>
public class MicrophoneRecorderTest : MonoBehaviour
{
    [Header("録音設定")]
    [SerializeField]
    [Min(1)]
    private int m_MaxRecordingSeconds = 10;

    [SerializeField]
    [Min(8000)]
    private int m_RequestedFrequency = 16000;

    // 録音中の音声
    private AudioClip m_CurrentRecordingClip;

    // 録音開始時刻
    private float m_RecordingStartTime;

    // 録音結果
    public AudioClip RecordedClip { get; private set; }

    public int RecordedSamples { get; private set; }

    public int RecordingFrequency { get; private set; }

    private void Start()
    {
        string[] devices = Microphone.devices;

        if (devices == null || devices.Length == 0)
        {
            Debug.LogWarning("使用可能なマイクが見つかりません。");
            return;
        }

        Debug.Log(
            "使用可能なマイク: " +
            string.Join(", ", devices)
        );
    }

    private void Update()
    {
        // Vキー：録音開始
        if (Input.GetKeyDown(KeyCode.V))
        {
            StartRecording();
        }

        // Bキー：録音終了
        if (Input.GetKeyDown(KeyCode.B))
        {
            StopRecording();
        }

        // 最大録音時間に達する前に自動停止
        if (m_CurrentRecordingClip != null &&
            Time.unscaledTime - m_RecordingStartTime >=
            Mathf.Max(0.1f, m_MaxRecordingSeconds - 0.1f))
        {
            StopRecording();
        }
    }

    /// <summary>
    /// 録音を開始
    /// </summary>
    public void StartRecording()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("マイクが接続されていません。");
            return;
        }

        if (m_CurrentRecordingClip != null)
        {
            Debug.LogWarning("すでに録音中です。");
            return;
        }

        if (RecordedClip != null)
        {
            Destroy(RecordedClip);
            RecordedClip = null;
        }

        RecordedSamples = 0;
        RecordingFrequency = 0;

        // マイクが対応している周波数を取得
        Microphone.GetDeviceCaps(
            null,
            out int minFrequency,
            out int maxFrequency
        );

        int frequency = m_RequestedFrequency;

        if (maxFrequency > 0)
        {
            int min = minFrequency > 0
                ? minFrequency
                : m_RequestedFrequency;

            frequency = Mathf.Clamp(
                m_RequestedFrequency,
                min,
                maxFrequency
            );
        }

        // 録音開始（nullはWindowsの既定マイク）
        m_CurrentRecordingClip = Microphone.Start(
            null,
            false,
            m_MaxRecordingSeconds,
            frequency
        );

        if (m_CurrentRecordingClip == null)
        {
            Debug.LogError("マイク録音を開始できませんでした。");
            return;
        }

        m_RecordingStartTime = Time.unscaledTime;

        Debug.Log(
            $"録音開始：{m_CurrentRecordingClip.frequency}Hz"
        );
    }

    /// <summary>
    /// 録音を終了
    /// </summary>
    public void StopRecording()
    {
        if (m_CurrentRecordingClip == null)
        {
            Debug.LogWarning("録音されていません。");
            return;
        }

        // 録音終了前に現在のサンプル位置を取得
        int position = Microphone.GetPosition(null);

        Microphone.End(null);

        if (position <= 0)
        {
            Debug.LogWarning("録音データがありません。");

            Destroy(m_CurrentRecordingClip);
            m_CurrentRecordingClip = null;

            return;
        }

        // 録音結果を保存
        RecordedClip = m_CurrentRecordingClip;

        RecordedSamples = Mathf.Clamp(
            position,
            0,
            RecordedClip.samples
        );

        RecordingFrequency = RecordedClip.frequency;

        m_CurrentRecordingClip = null;

        float duration =
            RecordedSamples / (float)RecordingFrequency;

        Debug.Log(
            $"録音終了：{duration:F2}秒 / " +
            $"{RecordingFrequency}Hz / " +
            $"{RecordedClip.channels}チャンネル"
        );

        Debug.Log("音声データを取得しました。");
    }

    private void OnDisable()
    {
        if (m_CurrentRecordingClip != null)
        {
            StopRecording();
        }
    }
}