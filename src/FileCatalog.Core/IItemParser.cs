namespace FileCatalog.Core;

/// <summary>Контракт разбора одной записи, используемый импортёром.</summary>
public interface IItemParser
{
    /// <summary>Создаёт объект или сообщает об ошибке через ItemFormatException.</summary>
    CatalogItem Parse(string? line);
}
