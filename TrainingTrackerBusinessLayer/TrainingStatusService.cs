using System;
using System.Collections.Generic;
using System.Text;
using TrainingTrackerDataLogic.Models;
using TrainingTrackerDataLogic.Interfaces;

namespace TrainingTrackerBusinessLogic
{
    public class TrainingStatusService
    {
        private readonly ITraineeRepository _trainees;
        private readonly ITrainingRepository _trainings;
        private readonly ITrainingStatusRepository _statuses;

        public TrainingStatusService(
            ITraineeRepository trainees,
            ITrainingRepository trainings,
            ITrainingStatusRepository statuses)
        {
            _trainees = trainees;
            _trainings = trainings;
            _statuses = statuses;
        }

        public TrainingStatusView AddStatus(string? traineeName, string? trainingName, string? statusText)
        {
            traineeName = traineeName?.Trim();
            traineeName = trainingName?.Trim();

            if (string.IsNullOrEmpty(traineeName))
                throw new BusinessRuleException("Trainee Name is Required");
            if (string.IsNullOrEmpty(trainingName))
                throw new BusinessRuleException("Training Name is Required");

            // Rule: Trainees and trainings must already exist before activitation
            Trainee trainee = _trainees.GetByName(traineeName)
                ?? throw new BusinessRuleException($"Trainee '{traineeName}' was not found, add them in the trainees Tab first");
            Training training = _trainings.GetByName(trainingName)
                ?? throw new BusinessRuleException($"Training '{trainingName}' was not found, add them in the trainings Tab first");

            TrainingStatusType status = ParseStatus(statusText);

            // rule number 1: one status per trainee and training
            if (_statuses.GetByTraineeAndTraining(trainee.Id, training.Id) != null)
                throw new BusinessRuleException($"'{trainee.Name}' already has a status for '{training.Name}'.");

            _statuses.Add(new TrainingStatus
            {
                TraineeId = trainee.Id,
                TrainingId = training.Id,
                Status = status
            });

            return new TrainingStatusView
            {
                TraineeName = trainee.Name,
                TrainingName = training.Name,
                Status = status
            };
        }

        public IReadOnlyList<TrainingStatusView> GetAllStatuses()
        {
            var views = new List<TrainingStatusView>();
            foreach (TrainingStatus s in _statuses.GetAll())
            {
                Trainee? trainee = _trainees.GetById(s.TraineeId);
                Training? training = _trainings.GetById(s.TrainingId);
                if (trainee == null || training == null) continue;

                views.Add(new TrainingStatusView
                {
                    TraineeName = trainee.Name,
                    TrainingName = training.Name,
                    Status = s.Status
                });
            }
            return views;
        }

        private static TrainingStatusType ParseStatus(string? text)
        {
            string key = (text ?? "").Replace(" ", "").Replace("-", "").Replace("_", "");
            if (!int.TryParse(key, out _) && Enum.TryParse(key, ignoreCase: true, out TrainingStatusType status))
                return status;

            throw new BusinessRuleException("Invalid status. Use: Not Started, In Progress, or Completed.");
        }

    }
}
