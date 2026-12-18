using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
{
    public class TraineeService
    {
        private readonly ITraineeRepository _trainees;
        private readonly ITrainingStatusRepository _statuses;

        public TraineeService(ITraineeRepository trainees, ITrainingStatusRepository statuses)
        {
            _trainees = trainees;
            _statuses = statuses;
        }

        public Trainee AddTrainee(string? name, string? position)
        {
            name = name?.Trim();
            position = position?.Trim();
            Validate(name, position);

            if (_trainees.GetByName(name!) != null)
                throw new BusinessRuleException($"A trainee named '{name}' already exists.");

            return _trainees.Add(new Trainee { Name = name!, Position = position! });
        }

        public Trainee UpdateTrainee(int id, string? name, string? position)
        {
            name = name?.Trim();
            position = position?.Trim();
            Validate(name, position);

            Trainee trainee = _trainees.GetById(id)
                ?? throw new BusinessRuleException("That trainee no longer exists.");

            // Same name is fine if it is the trainee being edited.
            Trainee? sameName = _trainees.GetByName(name!);
            if (sameName != null && sameName.Id != id)
                throw new BusinessRuleException($"A trainee named '{name}' already exists.");

            trainee.Name = name!;
            trainee.Position = position!;
            _trainees.Update(trainee);
            return trainee;
        }

        // Rule: deleting a trainee also deletes that trainee's training statuses.
        public void DeleteTrainee(int id)
        {
            if (!_trainees.Remove(id))
                throw new BusinessRuleException("That trainee no longer exists.");
            _statuses.RemoveByTraineeId(id);
        }

        public IReadOnlyList<Trainee> GetAllTrainees() => _trainees.GetAll();

        private static void Validate(string? name, string? position)
        {
            if (string.IsNullOrEmpty(name))
                throw new BusinessRuleException("Trainee name is required.");
            if (string.IsNullOrEmpty(position))
                throw new BusinessRuleException("Trainee position is required.");
        }
    }
}
