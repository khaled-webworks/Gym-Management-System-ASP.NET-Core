using GymSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();

        public Task<int> SaveChangesAsync(CancellationToken ct);
        public ISessionRepository SessionRepository { get; }
        public ITrainerRepository TrainerRepository { get; }
        public IPlanRepository PlanRepository { get; }
        public IMembershipRepository MembershipRepository { get; }
        IBookingRepository BookingRepository { get; }
    }
}
