namespace iTesterAutotests.Models.Operations
{
    public class OperationResponse
    {
        public int ClientId { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsFinished { get; set; }
        public string Name { get; set; } = string.Empty;
        public string OperationCode { get; set; } = string.Empty;
        public int RequestId { get; set; }
        public DateTime StartDate { get; set; }
        public int StepId { get; set; }
        public List<OperationStepParam> StepParams { get; set; } = new();
    }
    public class OperationStepParam
    {
        public string Identifier { get; set; } = string.Empty;
        public string? Value { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public OperationRequirements Requirements { get; set; } = new();
        public string Type { get; set; } = string.Empty;
        public List<string> Values { get; set; } = new();
    }

    public class OperationRequirements
    {
        public string? Mask { get; set; } = string.Empty;
        public int? Max { get; set; }
        public int? Min { get; set; }
        public bool Required { get; set; }
    }
}