namespace TrainingTrackerBusinessLayer
{
    // Thrown when the user's input breaks a rule. The UI catches it and shows the message.
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
