using System.Globalization;

namespace FileCatalog.Core;

/// <summary>Общие свойства объекта каталога. Это описание, а не файл на диске.</summary>
public abstract class CatalogItem
{
    /// <summary>Имя объекта без пробелов по краям.</summary>
    public string Name { get; }
    /// <summary>Дата создания, заданная пользователем.</summary>
    public DateOnly CreatedOn { get; }

    /// <summary>Создаёт объект с обязательным именем и датой.</summary>
    protected CatalogItem(string name, DateOnly createdOn)
    {
        Name = ValidateText(name, nameof(name));
        CreatedOn = createdOn;
    }

    /// <summary>Возвращает запись, которую можно снова передать парсеру.</summary>
    public abstract string ToRecord();

    /// <summary>Возвращает текстовое представление объекта.</summary>
    public override string ToString() => ToRecord();

    /// <summary>Общая часть записи: тип, имя в кавычках и дата.</summary>
    protected string RecordPrefix(string kind) =>
        $"{kind} \"{Name}\" {CreatedOn.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture)}";

    internal static string ValidateText(string value, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameter);
        if (value.Contains('"') || value.Contains('\r') || value.Contains('\n'))
            throw new ArgumentException("Текст не должен содержать кавычки или перевод строки.", parameter);
        return value.Trim();
    }
}
