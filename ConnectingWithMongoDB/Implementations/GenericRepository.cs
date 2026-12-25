using MongoDB.Bson;
using MongoDB.Driver;

namespace ConnectingWithMongoDB.Implementations;

/*
? Notes
    - collection = Table (dbSet) 
*/

// في EF Core كان شكلها:
// public class GenericRepository<T>(AppDbContext _context) : IGenericRepository<T> where T : class
// الفرق: هنا بنحقن IMongoDatabase (مقابل AppDbContext) ومتسجلة Singleton مش Scoped

public class GenericRepository<T>(IMongoDatabase _db, string collectionName) : IGenericRepository<T> where T : class
{
    // في EF Core: protected DbSet<T> _dbSet = _context.Set<T>();
    // _collection هي نفس فكرة الجدول (DbSet) بالظبط، وكل أوامر الـ CRUD بتتعمل عليها مباشرةً

    private readonly IMongoCollection<T> _collection = _db.GetCollection<T>(collectionName);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
    {
        // في EF Core: return await _dbSet.AsNoTracking().ToListAsync(ct);
        // الفرق: Builders<T>.Filter.Empty (أو _ => true) معناها "هات الكل بدون WHERE"
        // ومفيش AsNoTracking هنا لأن MongoDB.Driver مش بيتتبع التغييرات في الميموري أصلاً

        return await _collection
            .Find(Builders<T>.Filter.Empty)
            .ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        // خطوة حماية زيادة مش موجودة في FindAsync: بنتأكد الأول إن النص فعلاً ObjectId (24 حرف Hex)
        if (!ObjectId.TryParse(id, out var objectId))
            return null;

        // في EF Core: return await _dbSet.FindAsync([id], ct);
        // الفرق: في MongoDB مفيش FindAsync(id) جاهزة؛ بتبني شرط WHERE _id = objectId بنفسك

        var filter = Builders<T>.Filter.Eq("_id", objectId);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    public async Task CreateAsync(T entity, CancellationToken ct = default)
    {
        // في EF Core: await _dbSet.AddAsync(entity, ct);  +  SaveChangesAsync() في الآخر
        // الفرق: InsertOneAsync بتحفظ فوراً في الداتابيز وبتملّي خاصية Id تلقائي في نفس السطر

        await _collection.InsertOneAsync(entity, cancellationToken: ct);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return false;

        // في EF Core: _dbSet.Remove(entity);  +  SaveChangesAsync()
        // الفرق: بتحذف بشرط مباشر في الداتابيز من غير ما تضطر تجيب الـ entity الأول، وبترجّع اتحذفت ولا لأ

        var filter = Builders<T>.Filter.Eq("_id", objectId);
        var result = await _collection.DeleteOneAsync(filter, ct);
        return result.DeletedCount > 0;
    }

    public async Task<bool> UpdateAsync(string id, T entity, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return false;

        // في EF Core: _dbSet.Update(entity);  +  SaveChangesAsync()
        // الفرق: ReplaceOneAsync بتستبدل الـ Document كلها بالجديدة فوراً (ولو عايز تعدل حقل واحد استخدم UpdateOneAsync)
        // ⚠️ تأكد إن entity.Id جوه الـ body نفس قيمة id، وإلا MongoDB هترمي Error إن _id ثابت مينفعش يتغير

        var filter = Builders<T>.Filter.Eq("_id", objectId);
        var result = await _collection.ReplaceOneAsync(filter, entity, cancellationToken: ct);
        return result.MatchedCount > 0;
    }
}

/* Mine
public class GenericRepository<T>(IMongoDatabase _db) : IGenericRepository<T> where T : class
{
    private readonly IMongoCollection<T> _collection = _db.GetCollection<T>(typeof(T).Name);
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<T> GetById(string id)
    {
        var objectId = new ObjectId(id);
        return await _collection.Find(Builders<T>.Filter.Eq("_id", objectId)).FirstOrDefaultAsync();
    }

    public async Task CreateAsync(T entity)
    {
        await _collection.InsertOneAsync(entity);
    }

    public async Task DeleteAsync(string id)
    {
        var objectId = new ObjectId(id);
        await _collection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", objectId));
    }

    public async Task UpdateAsync(string id, T entity)
    {
        var objectId = new ObjectId(id);
        await _collection.ReplaceOneAsync(Builders<T>.Filter.Eq("_id", objectId), entity);
    }
} */
