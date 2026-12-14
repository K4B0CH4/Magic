
using UnityEngine;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

public class WhisperController : MonoBehaviour
{
    [Header("Whisper設定")]
    [SerializeField]
    private string m_WhisperExePath =
        "LocalAI/Whisper/whisper-bin-x64/Release/whisper-cli.exe";

    [SerializeField]
    private string m_ModelPath =
        "LocalAI/Whisper/models/ggml-medium.bin";

    [SerializeField]
    private string m_AudioPath =
        "LocalAI/Whisper/input.wav";

    public async Task<string> TranscribeAsync()
    {
        string projectRoot =
            Directory.GetParent(Application.dataPath).FullName;

        string exePath = Path.Combine(projectRoot, m_WhisperExePath);
        string modelPath = Path.Combine(projectRoot, m_ModelPath);
        string audioPath = Path.Combine(projectRoot, m_AudioPath);

        if (!File.Exists(exePath) ||
            !File.Exists(modelPath) ||
            !File.Exists(audioPath))
        {
            UnityEngine.Debug.LogError("Whisperに必要なファイルがありません。");
            return null;
        }

        string outputPrefix = Path.Combine(
            Path.GetDirectoryName(audioPath),
            "result"
        );

        string outputPath = outputPrefix + ".txt";

        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments =
                $"-m \"{modelPath}\" " +
                $"-f \"{audioPath}\" " +
                "-l ja -t 8 -nt -otxt " +
                "--prompt \"これは日本語の魔法の詠唱です。、炎よ、火よ、水よ、雷よ、土よ、風よ、光よ、闇よ。ファイア、ウォーター、ライトニング、魔法、魔力、詠唱。\" " +
                $"-of \"{outputPrefix}\"",
            WorkingDirectory = Path.GetDirectoryName(exePath),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8
        };

        using (Process process = new Process())
        {
            process.StartInfo = startInfo;

            try
            {
                process.Start();

                Task<string> stdout =
                    process.StandardOutput.ReadToEndAsync();

                Task<string> stderr =
                    process.StandardError.ReadToEndAsync();

                await Task.Run(() => process.WaitForExit());

                string error = await stderr;
                await stdout;

                if (process.ExitCode != 0)
                {
                    UnityEngine.Debug.LogError(
                        $"Whisper実行失敗：{error}"
                    );
                    return null;
                }

                if (!File.Exists(outputPath))
                {
                    UnityEngine.Debug.LogError(
                        "Whisperの出力ファイルがありません。"
                    );
                    return null;
                }

                string result = File.ReadAllText(
                    outputPath,
                    System.Text.Encoding.UTF8
                ).Trim();

                UnityEngine.Debug.Log("認識結果：" + result);

                return result;
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogException(exception);
                return null;
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            _ = TranscribeAsync();
        }
    }
}
