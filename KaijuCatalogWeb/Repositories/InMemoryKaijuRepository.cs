using KaijuCatalogWeb.Domain;

namespace KaijuCatalogWeb.Repositories;

public class InMemoryKaijuRepository : IKaijuRepository
{
    private readonly List<Kaiju> _kaijus = new();

    public void Add(Kaiju kaiju)
    {
        _kaijus.Add(kaiju);
    }

    public Kaiju? GetById(int id)
    {
        return _kaijus.FirstOrDefault(k => k.Id == id);
    }

    public IEnumerable<Kaiju> GetAll()
    {
        return _kaijus;
    }

    public void Update(Kaiju kaiju)
    {
        var index = _kaijus.FindIndex(k => k.Id == kaiju.Id);

        if (index >= 0)
            _kaijus[index] = kaiju;
    }

    public void Delete(int id)
    {
        var kaiju = GetById(id);

        if (kaiju is not null)
            _kaijus.Remove(kaiju);
    }
}