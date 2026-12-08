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
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                Specialties = t.Specialties.ToString(),
                HireDate = t.HireDate.ToShortDateString()
            });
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
    }
}