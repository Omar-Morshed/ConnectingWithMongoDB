using ConnectingWithMongoDB.Models;
using MongoDB.Driver;

namespace ConnectingWithMongoDB.Implementations;

public class ProductRepository(IMongoDatabase _db)
    : GenericRepository<Product>(_db, "Products"), IProductRepository
{
}
