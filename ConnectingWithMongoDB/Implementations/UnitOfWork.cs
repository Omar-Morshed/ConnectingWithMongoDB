using MongoDB.Driver;

namespace ConnectingWithMongoDB.Implementations;

public class UnitOfWork : IUnitOfWork
{
    protected IMongoDatabase _db;
    public IProductRepository ProductRepository { get; private set; }

    public UnitOfWork(IMongoDatabase db)
    {
        _db = db;
        ProductRepository = new ProductRepository(_db);
    }
}
