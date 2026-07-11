using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.TrainerViewModel;
using GymSystem.DAL.Entities;
using GymSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.TrainerRepository.GetAllWithDetailsAsync(ct);
            return trainers.Select(MapToViewModel);
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.TrainerRepository.GetByIdWithDetailsAsync(id, ct);
            if (trainer == null) return null;
            return MapToViewModel(trainer);
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.TrainerRepository.GetByIdWithDetailsAsync(id, ct);
            if (trainer == null) return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.TrainerRepository;

            if (await repo.AnyAsync(t => t.Email == model.Email, ct))
                return Result.Fail("Email already exists", ResultKind.Conflict);

            if (await repo.AnyAsync(t => t.Phone == model.Phone, ct))
                return Result.Fail("Phone already exists", ResultKind.Conflict);

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HiringDate = DateTime.Now;
            trainer.CreatedAt = DateTime.Now;

            repo.Add(trainer);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Ok();
        }

        public async Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.TrainerRepository;
            var trainer = await repo.GetByIdWithDetailsAsync(id, ct);

            if (trainer == null)
                return Result.NotFound("Trainer not found");

            if (await repo.AnyAsync(t => t.Email == model.Email && t.Id != id, ct))
                return Result.Fail("Email already exists", ResultKind.Conflict);

            if (await repo.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
                return Result.Fail("Phone already exists", ResultKind.Conflict);

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            repo.Update(trainer);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Ok();
        }

        public async Task<Result> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var repo = _unitOfWork.TrainerRepository;
            var trainer = await repo.GetByIdWithDetailsAsync(id, ct);

            if (trainer == null)
                return Result.NotFound("Trainer not found");

            repo.Delete(trainer);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Ok();
        }

        private static TrainerViewModel MapToViewModel(Trainer trainer)
        {
            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString("yyyy-MM-dd"),
                Gender = trainer.Gender.ToString(),
                Address = trainer.Address != null
                    ? $"{trainer.Address.BuildingNumber} {trainer.Address.Street}, {trainer.Address.City}"
                    : string.Empty,
                Specialties = trainer.Specialize.ToString(),
               // Photo = trainer.Photo
            };
        }
    }
}
