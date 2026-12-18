using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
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

        // Console version: everything arrives as typed text.
        public TrainingStatusView AddStatus(string? traineeName, string? trainingName, string? statusText)
        {
            traineeName = traineeName?.Trim();
            trainingName = trainingName?.Trim();   // (the old code assigned this to traineeName by mistake)

            if (string.IsNullOrEmpty(traineeName))
                throw new BusinessRuleException("Trainee name is required.");
            if (string.IsNullOrEmpty(trainingName))
                throw new BusinessRuleException("Training name is required.");

            // Rule: the trainee and the training must already exist.
            Trainee trainee = _trainees.GetByName(traineeName)
                ?? throw new BusinessRuleException($"Trainee '{traineeName}' was not found. Add them in the Trainees tab first.");
            Training training = _trainings.GetByName(trainingName)
                ?? throw new BusinessRuleException($"Training '{trainingName}' was not found. Add it in the Trainings tab first.");

            return AddStatus(trainee.Id, training.Id, ParseStatus(statusText));
        }

        // Forms version: the ComboBoxes give us ids and the RadioButtons give us the enum.
        public TrainingStatusView AddStatus(int traineeId, int trainingId, TrainingStatusType status)
        {
            Trainee trainee = _trainees.GetById(traineeId)
                ?? throw new BusinessRuleException("Please choose a trainee.");
            Training training = _trainings.GetById(trainingId)
                ?? throw new BusinessRuleException("Please choose a training.");

            // Rule: one status per trainee and training.
            if (_statuses.GetByTraineeAndTraining(trainee.Id, training.Id) != null)
                throw new BusinessRuleException($"'{trainee.Name}' already has a status for '{training.Name}'. Edit it instead.");

            TrainingStatus saved = _statuses.Add(new TrainingStatus
            {
                TraineeId = trainee.Id,
                TrainingId = training.Id,
                Status = status
            });

            return ToView(saved, trainee, training);
        }

        public TrainingStatusView UpdateStatus(int id, TrainingStatusType status)
        {
            TrainingStatus entry = _statuses.GetById(id)
                ?? throw new BusinessRuleException("That status record no longer exists.");
            Trainee trainee = _trainees.GetById(entry.TraineeId)
                ?? throw new BusinessRuleException("The trainee for this record no longer exists.");
            Training training = _trainings.GetById(entry.TrainingId)
                ?? throw new BusinessRuleException("The training for this record no longer exists.");

            entry.Status = status;
            _statuses.Update(entry);
            return ToView(entry, trainee, training);
        }

        public void DeleteStatus(int id)
        {
            if (!_statuses.Remove(id))
                throw new BusinessRuleException("That status record no longer exists.");
        }

        public IReadOnlyList<TrainingStatusView> GetAllStatuses()
        {
            var views = new List<TrainingStatusView>();
            foreach (TrainingStatus s in _statuses.GetAll())
            {
                Trainee? trainee = _trainees.GetById(s.TraineeId);
                Training? training = _trainings.GetById(s.TrainingId);
                if (trainee == null || training == null) continue;

                views.Add(ToView(s, trainee, training));
            }
            return views;
        }

        public StatusSummary GetSummary()
        {
            IReadOnlyList<TrainingStatusView> all = GetAllStatuses();
            return new StatusSummary
            {
                Total = all.Count,
                NotStarted = all.Count(s => s.Status == TrainingStatusType.NotStarted),
                InProgress = all.Count(s => s.Status == TrainingStatusType.InProgress),
                Completed = all.Count(s => s.Status == TrainingStatusType.Completed)
            };
        }

        private static TrainingStatusView ToView(TrainingStatus s, Trainee trainee, Training training) => new()
        {
            Id = s.Id,
            TraineeId = trainee.Id,
            TrainingId = training.Id,
            TraineeName = trainee.Name,
            TrainingName = training.Name,
            Status = s.Status
        };

        private static TrainingStatusType ParseStatus(string? text)
        {
            string key = (text ?? "").Replace(" ", "").Replace("-", "").Replace("_", "");
            if (!int.TryParse(key, out _) && Enum.TryParse(key, ignoreCase: true, out TrainingStatusType status))
                return status;

            throw new BusinessRuleException("Invalid status. Use: Not Started, In Progress, or Completed.");
        }
    }
}
