using System.Collections.ObjectModel;

namespace FileCatalog.Core;

/// <summary>Хранит описания в оперативной памяти. Не изменяет реальную файловую систему.</summary>
public sealed class CatalogRepository
{
    private readonly List<CatalogItem> _items = [];
    private readonly ReadOnlyCollection<CatalogItem> _view;

    /// <summary>Создаёт пустой каталог.</summary>
    public CatalogRepository() => _view = _items.AsReadOnly();
    /// <summary>Количество объектов.</summary>
    public int Count => _items.Count;
    /// <summary>Добавляет непустой объект. Совпадающие имена разрешены.</summary>
    public void Add(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    /// <summary>Возвращает живое представление списка, запрещающее изменение извне.</summary>
    public IReadOnlyList<CatalogItem> GetAll() => _view;
    /// <summary>Удаляет все записи с точным совпадением имени; регистр учитывается.</summary>
    public int RemoveByName(string name) => _items.RemoveAll(item => string.Equals(item.Name, name, StringComparison.Ordinal));
    /// <summary>Удаляет все записи из памяти.</summary>
    public void Clear() => _items.Clear();
}
