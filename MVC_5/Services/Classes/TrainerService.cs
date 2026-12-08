using AutoMapper;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Trainers;

namespace MVC_Demo_S04.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository,
                              ISessionRepository sessionRepository,
                              IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return trainers.Select(ToViewModel);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            return trainer is null ? null : ToViewModel(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18));
            if (!isOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != trainerId, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null)
                return false;

            // A trainer with any session (past or upcoming) can not be deleted
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        private static TrainerViewModel ToViewModel(Trainer t) => new()
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Gender = t.Gender.ToString(),
            DateOfBirth = t.DateOfBirth.ToString(),
            Address = $"{t.Address.BuildingNumber} - {t.Address.Street} - {t.Address.City}",
            Specialties = t.Specialties.ToString(),
            HireDate = t.HireDate
        };
    }
}