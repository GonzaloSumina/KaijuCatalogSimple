using KaijuCatalogWeb.Data;
using KaijuCatalogWeb.Domain;

namespace KaijuCatalogWeb.Repositories;

public class EfCoreKaijuRepository : IKaijuRepository
{
    private readonly KaijuDbContext _context;

    public EfCoreKaijuRepository(KaijuDbContext context)
    {
        _context = context;
    }

    public void Add(Kaiju kaiju)
    {
        _context.Kaijus.Add(kaiju);
        _context.SaveChanges();
    }

    public Kaiju? GetById(int id)
    {
        return _context.Kaijus.Find(id);
    }

    public IEnumerable<Kaiju> GetAll()
    {
        return _context.Kaijus
            .OrderBy(k => k.Id)
            .ToList();
    }

    public void Update(Kaiju kaiju)
    {
        _context.Kaijus.Update(kaiju);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var kaiju = GetById(id);

        if (kaiju is not null)
        {
            _context.Kaijus.Remove(kaiju);
            _context.SaveChanges();
        }
    }
}