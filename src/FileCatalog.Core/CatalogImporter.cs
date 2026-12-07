using System.Text;

namespace FileCatalog.Core;

/// <summary>Ошибка отдельной строки входного файла.</summary>
/// <param name="LineNumber">Номер строки начиная с единицы.</param>
/// <param name="Message">Причина отклонения.</param>
public sealed record ImportError(int LineNumber, string Message);

/// <summary>Итог импорта; корректные записи сохраняются даже при ошибках соседних строк.</summary>
/// <param name="Added">Количество добавленных объектов.</param>
/// <param name="Errors">Список ошибок формата.</param>
public sealed record ImportResult(int Added, IReadOnlyList<ImportError> Errors);

/// <summary>Читает данные построчно, не создавая массив всех строк входного файла.</summary>
public sealed class CatalogImporter
{
    private readonly IItemParser _parser;
    /// <summary>Создаёт импортёр с переданным парсером.</summary>
    public CatalogImporter(IItemParser parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        _parser = parser;
    }

    /// <summary>Читает UTF-8-файл; файл закрывается и при возникновении исключения.</summary>
    public ImportResult ImportFile(string path, CatalogRepository repository)
    {
        using var reader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true,
            bufferSize: 64 * 1024);
        return Import(reader, repository);
    }

    /// <summary>Читает строки из потока, принадлежащего вызывающему коду; поток не закрывает.</summary>
    public ImportResult Import(TextReader reader, CatalogRepository repository)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(repository);
        var errors = new List<ImportError>();
        int added = 0, number = 0;
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            number++;
            try { repository.Add(_parser.Parse(line)); added++; }
            catch (ItemFormatException ex) { errors.Add(new ImportError(number, ex.Message)); }
        }
        return new ImportResult(added, errors.AsReadOnly());
    }
}
