using Kapsolah.Core.Model;
using Kapsolah.Core.Model.Medication;
using Kapsolah.Core.Model.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.IRepository
{
    public interface IUnitOfWork : IAsyncDisposable 
    {

        IGenericRepository<T> Repository<T>() where T : BaseEntity;
        Task<int> CompleteAsync();
    }
}
