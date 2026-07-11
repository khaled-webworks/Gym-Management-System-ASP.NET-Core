using GymSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllWithDetailsAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    }
}
