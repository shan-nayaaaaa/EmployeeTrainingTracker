using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using TrainingTrackerDataLogic.Interfaces;
using TrainingTrackerDataLogic.Models;

namespace TrainingTrackerBusinessLogic
{
    public class TrainingService
    {
        private const string DateFormat = "MM/dd/yyyy";
        private readonly ITrainingRepository _trainings;

        public TrainingService(ITrainingRepository trainings)
        {
            _trainings = trainings;
        }
        public Training AddTraining(string? name, string? dataText)
        {
            name = name?.Trim();

            if (string.IsNullOrEmpty(name))
                throw new BusinessRuleException("Training name is Required");

            if (!DateTime.TryParseExact(dataText?.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                throw new BusinessRuleException("Invalid date. Please Use MM/dd/yyyy (e.g. 10/26/2026).");

            if (_trainings.GetByName(name) != null)
                throw new BusinessRuleException($"A training named '{name}', already exists.");

            return _trainings.Add(new Training { Name = name, Date = date });
        }

        public IReadOnlyList<Training> GetAllTrainings() => _trainings.GetAll();
    }
}
