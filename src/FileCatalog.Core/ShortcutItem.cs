namespace FileCatalog.Core;

/// <summary>Дополнительный тип: ярлык с текстовым путём назначения.</summary>
public sealed class ShortcutItem : CatalogItem
{
    /// <summary>Путь назначения. Его наличие на диске не проверяется.</summary>
    public string Target { get; }

    /// <summary>Создаёт описание ярлыка с непустым путём.</summary>
    public ShortcutItem(string name, DateOnly createdOn, string target) : base(name, createdOn)
    {
        Target = ValidateText(target, nameof(target));
    }

    /// <inheritdoc />
    public override string ToRecord() => $"{RecordPrefix("L")} \"{Target}\"";
}
