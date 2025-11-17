using DataPersistence.Controct;
using DataPersistence.Data;
using DataPersistence.Repository;

namespace DataPersistence.Repositories
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private readonly Dictionary<string,object> _repositories = [];

        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IProductRepository Repository()
        {
            var key = nameof(ProductRepository);

            if (_repositories.TryGetValue(key, out var existingRepo))
                return (IProductRepository)existingRepo;

            var repository = new ProductRepository(_dbContext);
            _repositories.Add(key, repository);

            return repository;
        }

        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _dbContext.DisposeAsync();
        }
    }
}
