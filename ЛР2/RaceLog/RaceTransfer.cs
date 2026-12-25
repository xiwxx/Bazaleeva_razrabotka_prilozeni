using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace RaceLog;

/// <summary>
/// Копии журнала в файлах JSON и XML.
/// Методы работают только с путём и списком объектов: не открывают диалоги
/// и не обращаются к элементам формы.
/// </summary>
public static class RaceTransfer
{
    /// <summary>Сохраняет список записей в файл JSON с отступами.</summary>
    public static void SaveJson(string path, List<RaceResult> rows)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string text = JsonSerializer.Serialize(rows, options);
        File.WriteAllText(path, text);
    }

    /// <summary>Сохраняет список записей в файл XML.</summary>
    public static void SaveXml(string path, List<RaceResult> rows)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<RaceResult>));
        using FileStream stream = File.Create(path);
        serializer.Serialize(stream, rows);
    }

    /// <summary>
    /// Читает список записей из файла JSON.
    /// Возвращает null, если файл не содержит данных такого типа.
    /// </summary>
    public static List<RaceResult>? LoadJson(string path)
    {
        string text = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<RaceResult>>(text);
    }

    /// <summary>
    /// Читает список записей из файла XML.
    /// DTD и внешние ресурсы запрещены. Возвращает null при неудаче.
    /// </summary>
    public static List<RaceResult>? LoadXml(string path)
    {
        XmlReaderSettings settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using XmlReader reader = XmlReader.Create(path, settings);
        XmlSerializer serializer = new XmlSerializer(typeof(List<RaceResult>));
        return serializer.Deserialize(reader) as List<RaceResult>;
    }
}
