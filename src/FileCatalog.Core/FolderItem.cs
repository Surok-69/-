using System.Globalization;

namespace FileCatalog.Core;

/// <summary>Дополнительный тип: папка с количеством элементов.</summary>
public sealed class FolderItem : CatalogItem
{
    /// <summary>Неотрицательное количество элементов, указанное пользователем.</summary>
    public int ItemCount { get; }

    /// <summary>Создаёт описание папки и проверяет количество элементов.</summary>
    public FolderItem(string name, DateOnly createdOn, int itemCount) : base(name, createdOn)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(itemCount);
        ItemCount = itemCount;
    }

    /// <inheritdoc />
    public override string ToRecord() =>
        $"{RecordPrefix("D")} {ItemCount.ToString(CultureInfo.InvariantCulture)}";
}
