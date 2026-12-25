using System.Diagnostics;
namespace Feedback.Core;
public sealed class AnalysisService : IDisposable
{
    private readonly string assets;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private TextFeatures? features;
    private IScorer? onnx;
    private IScorer? mlNet;
    private bool disposed;
    public AnalysisService(string assetsFolder) => assets = assetsFolder;
    private IScorer GetScorer(EngineKind kind)
    {
        string path = Path.Combine(assets, "Sentiment.onnx");
        if (kind == EngineKind.OnnxRuntime) return onnx ??= new OnnxScorer(path);
        return mlNet ??= new MlNetScorer(path);
    }
    public async Task<List<PredictionRecord>> AnalyzeAsync(string[] texts, EngineKind kind,
        bool observationMode, IProgress<WorkProgress>? progress, CancellationToken token)
    {
        if (texts is null || texts.Length == 0)
            throw new ArgumentException("Набор отзывов пуст.");

        await gate.WaitAsync(token);
        try
        {
            return await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                TextFeatures parser = features ??= new TextFeatures(Path.Combine(assets, "Vocabulary.json"));
                IScorer scorer = GetScorer(kind);
                string engineName = kind == EngineKind.OnnxRuntime ? "ONNX Runtime" : "ML.NET";

                List<PredictionRecord> rows = new List<PredictionRecord>();
                int total = texts.Length;
                progress?.Report(new WorkProgress { Done = 0, Total = total });

                for (int i = 0; i < total; i++)
                {
                    token.ThrowIfCancellationRequested();

                    PreparedText prepared = parser.Prepare(texts[i]);

                    Stopwatch watch = Stopwatch.StartNew();
                    float p = scorer.Predict(prepared.Features);
                    watch.Stop();
                    token.ThrowIfCancellationRequested();

                    if (!float.IsFinite(p) || p < 0f || p > 1f)
                        throw new InvalidDataException("Модель вернула некорректную вероятность.");

                    rows.Add(new PredictionRecord
                    {
                        Text = texts[i],
                        Normalized = prepared.Normalized,
                        KnownWords = string.Join(", ", prepared.KnownWords),
                        Engine = engineName,
                        Label = p >= 0.5f ? "Позитив" : "Негатив",
                        PositiveProbability = p,
                        InferenceMilliseconds = watch.Elapsed.TotalMilliseconds
                    });

                    progress?.Report(new WorkProgress { Done = i + 1, Total = total });

                    if (observationMode)
                    {
                        token.WaitHandle.WaitOne(100);
                        token.ThrowIfCancellationRequested();
                    }
                }

                token.ThrowIfCancellationRequested();
                return rows;
            }, token);
        }
        finally
        {
            gate.Release();
        }
    }
    // Вызывать только после завершения ожидаемой операции.
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        onnx?.Dispose(); mlNet?.Dispose(); gate.Dispose();
    }
}
