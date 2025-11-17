using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataPersistence.Controct
{
    public interface IUnitOfWork: IAsyncDisposable
    {
        IProductRepository Repository();
        Task<int> CompleteAsync();
    }
}
