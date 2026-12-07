namespace FileCatalog.Core;

/// <summary>Ошибка формата пользовательской записи, которую можно показать в интерфейсе.</summary>
public sealed class ItemFormatException : FormatException
{
    /// <summary>Создаёт ошибку с общим пояснением.</summary>
    public ItemFormatException() : base("Неверный формат записи.") { }
    /// <summary>Создаёт ошибку с пояснением для пользователя.</summary>
    public ItemFormatException(string message) : base(message) { }
    /// <summary>Сохраняет первоначальную причину ошибки для диагностики.</summary>
    public ItemFormatException(string message, Exception innerException) : base(message, innerException) { }
}
