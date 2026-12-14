using UnityEngine;
using System.IO;
using System.Threading.Tasks;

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

    [Header("詠唱解析")]
    [SerializeField]
    private MagicPartDatabase m_PartDatabase;

    private MagicChantAnalyzer m_ChantAnalyzer =
        new MagicChantAnalyzer();

    private bool m_IsProcessing;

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

        SaveRecordingAsWav();

        // Whisperで文字起こしして詠唱を解析
        WhisperController whisperController =
            GetComponent<WhisperController>();

        if (whisperController != null)
        {
            _ = ProcessChantAsync(whisperController);
        }
        else
        {
            Debug.LogError(
                "WhisperControllerがPlayerに設定されていません。"
            );
        }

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

    /// <summary>
    /// 録音データをWAVファイルとして保存する
    /// </summary>
    private void SaveRecordingAsWav()
    {
        if (RecordedClip == null ||
            RecordedSamples <= 0 ||
            RecordingFrequency <= 0)
        {
            Debug.LogError("保存できる録音データがありません。");
            return;
        }

        int channels = RecordedClip.channels;
        int frames = Mathf.Clamp(
            RecordedSamples,
            0,
            RecordedClip.samples
        );

        float[] samples =
            new float[RecordedClip.samples * channels];

        if (!RecordedClip.GetData(samples, 0))
        {
            Debug.LogError("録音データの取得に失敗しました。");
            return;
        }

        float peak = 0f;
        double sumSquares = 0.0;

        int sampleCount = frames * channels;

        for (int i = 0; i < sampleCount; i++)
        {
            float value = samples[i];

            peak = Mathf.Max(peak, Mathf.Abs(value));
            sumSquares += value * value;
        }

        float rms = sampleCount > 0
            ? Mathf.Sqrt((float)(sumSquares / sampleCount))
            : 0f;

        Debug.Log($"録音音量確認：Peak={peak:F6}, RMS={rms:F6}");
        string projectRoot =
            Directory.GetParent(Application.dataPath).FullName;

        string directory = Path.Combine(
            projectRoot,
            "LocalAI",
            "Whisper"
        );

        Directory.CreateDirectory(directory);

        string path = Path.Combine(directory, "input.wav");

        int dataSize = frames * channels * 2;

        using (FileStream stream =
            new FileStream(path, FileMode.Create))
        using (BinaryWriter writer =
            new BinaryWriter(stream))
        {
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));

            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)channels);
            writer.Write(RecordingFrequency);
            writer.Write(RecordingFrequency * channels * 2);
            writer.Write((short)(channels * 2));
            writer.Write((short)16);

            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            for (int i = 0; i < frames * channels; i++)
            {
                float value = Mathf.Clamp(samples[i], -1f, 1f);

                short pcm = (short)Mathf.RoundToInt(
                    value < 0f
                        ? value * 32768f
                        : value * 32767f
                );

                writer.Write(pcm);
            }
        }

        Debug.Log("WAV保存完了: " + path);
    }

    /// <summary>
    /// 音声認識結果を魔法の構成に変換する
    /// </summary>
    private async Task ProcessChantAsync(
        WhisperController whisperController)
    {
        if (m_IsProcessing)
            return;

        m_IsProcessing = true;

        try
        {
            // Whisperで文字起こし
            string chant =
                await whisperController.TranscribeAsync();

            if (string.IsNullOrWhiteSpace(chant))
            {
                Debug.LogWarning("詠唱を認識できませんでした。");
                return;
            }

            // 詠唱文を解析
            MagicGenerationPlan plan =
                m_ChantAnalyzer.Analyze(
                    chant,
                    m_PartDatabase
                );

            if (plan == null || plan.m_Parts.Count == 0)
            {
                Debug.LogWarning("魔法生成プランを作成できませんでした。");
                return;
            }

            // 解析結果を表示
            foreach (MagicPartInstruction instruction in plan.m_Parts)
            {
                Debug.Log(
                    $"選択された魔法パーツ：{instruction.m_PartId}"
                );
            }
        }
        finally
        {
            m_IsProcessing = false;
        }
    }
}