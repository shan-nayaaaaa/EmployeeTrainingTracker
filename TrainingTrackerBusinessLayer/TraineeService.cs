using System;
using System.Collections.Generic;
using System.Text;
using TrainingTrackerDataLogic.Interfaces;
using TrainingTrackerDataLogic.Models;


namespace TrainingTrackerBusinessLogic
{
    public class TraineeService
    {
        private readonly ITraineeRepository _trainees;

        public TraineeService(ITraineeRepository trainees)
        {
            _trainees = trainees;
        }

        public Trainee AddTrainee(string? name, string? position)
        {
            name = name?.Trim();
            position = position?.Trim();

            if (string.IsNullOrEmpty(name))
                throw new BusinessRuleException("Trainee Name is Required.");
            if (string.IsNullOrEmpty(position))
                throw new BusinessRuleException("Trainee Position is required");
            if (_trainees.GetByName(name) != null)
                throw new BusinessRuleException($"A Trainee named'{name}' already exists.");

            return _trainees.Add(new Trainee { Name = name, Position = position });
        }

        public IReadOnlyList<Trainee> GetAllTrainees() => _trainees.GetAll();
    }
}
