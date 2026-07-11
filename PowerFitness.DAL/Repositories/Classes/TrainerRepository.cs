using GymSystem.DAL.Data.Contexts;
using GymSystem.DAL.Entities;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllWithDetailsAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .Include(t => t.Address)
                .ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .Include(t => t.Address)
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }
    }
}
