namespace ConnectingWithMongoDB.Implementations;

public interface IUnitOfWork
{
    IProductRepository ProductRepository { get; }
}
