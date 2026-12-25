using System.Text.Json;
using System.Text.RegularExpressions;
namespace Feedback.Core;
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string vocabularyPath)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(vocabularyPath))
            ?? throw new InvalidDataException("Словарь отсутствует.");
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct(StringComparer.Ordinal).Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь не соответствует подготовленной модели.");
    }
    public PreparedText Prepare(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Введите текст отзыва.");

        string lowered = text.ToLowerInvariant().Replace('ё', 'е');
        string[] words = Regex.Matches(lowered, "[a-zа-я]+")
            .Select(match => match.Value).ToArray();

        float[] features = new float[vocabulary.Length];
        List<string> known = new List<string>();
        for (int i = 0; i < vocabulary.Length; i++)
        {
            if (words.Contains(vocabulary[i]))
            {
                features[i] = 1f;
                known.Add(vocabulary[i]);
            }
        }

        if (known.Count == 0)
            throw new ArgumentException("В отзыве нет известных модели слов.");

        return new PreparedText
        {
            Normalized = lowered,
            Words = words,
            KnownWords = known.ToArray(),
            Features = features
        };
    }
}
