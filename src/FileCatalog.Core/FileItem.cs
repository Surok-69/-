using System.Globalization;

namespace FileCatalog.Core;

/// <summary>Файл с размером в байтах. Нулевой размер допустим.</summary>
public sealed class FileItem : CatalogItem
{
    /// <summary>Неотрицательное целое число байт, включая файлы больше 2 ГиБ.</summary>
    public long SizeBytes { get; }

    /// <summary>Создаёт описание файла и проверяет размер.</summary>
    public FileItem(string name, DateOnly createdOn, long sizeBytes) : base(name, createdOn)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sizeBytes);
        SizeBytes = sizeBytes;
    }

    /// <inheritdoc />
    public override string ToRecord() =>
        $"{RecordPrefix("F")} {SizeBytes.ToString(CultureInfo.InvariantCulture)}";
}
