using System.Globalization;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
{
    public class TrainingService
    {
        private const string DateFormat = "MM/dd/yyyy";
        private readonly ITrainingRepository _trainings;
        private readonly ITrainingStatusRepository _statuses;

        public TrainingService(ITrainingRepository trainings, ITrainingStatusRepository statuses)
        {
            _trainings = trainings;
            _statuses = statuses;
        }

        // Console version: the date arrives as typed text.
        public Training AddTraining(string? name, string? dateText) =>
            AddTraining(name, ParseDate(dateText));

        // Forms version: the DateTimePicker already gives us a DateTime.
        public Training AddTraining(string? name, DateTime date)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name))
                throw new BusinessRuleException("Training name is required.");

            if (_trainings.GetByName(name) != null)
                throw new BusinessRuleException($"A training named '{name}' already exists.");

            return _trainings.Add(new Training { Name = name, Date = date.Date });
        }

        public Training UpdateTraining(int id, string? name, DateTime date)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name))
                throw new BusinessRuleException("Training name is required.");

            Training training = _trainings.GetById(id)
                ?? throw new BusinessRuleException("That training no longer exists.");

            Training? sameName = _trainings.GetByName(name);
            if (sameName != null && sameName.Id != id)
                throw new BusinessRuleException($"A training named '{name}' already exists.");

            training.Name = name;
            training.Date = date.Date;
            _trainings.Update(training);
            return training;
        }

        // Rule: deleting a training also deletes the statuses that point to it.
        public void DeleteTraining(int id)
        {
            if (!_trainings.Remove(id))
                throw new BusinessRuleException("That training no longer exists.");
            _statuses.RemoveByTrainingId(id);
        }

        public IReadOnlyList<Training> GetAllTrainings() => _trainings.GetAll();

        private static DateTime ParseDate(string? dateText)
        {
            if (!DateTime.TryParseExact(dateText?.Trim(), DateFormat, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime date))
                throw new BusinessRuleException("Invalid date. Please use MM/dd/yyyy (e.g. 10/26/2026).");
            return date;
        }
    }
}
