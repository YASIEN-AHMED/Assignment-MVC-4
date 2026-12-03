namespace C48GYM_System_FrontRepo.Services
{
    public enum ServiceResultStatus
    {
        Success,
        NotFound,
        Invalid
    }

    public class ServiceResult
    {
        private ServiceResult(ServiceResultStatus status, string? message)
        {
            Status = status;
            Message = message;
        }

        public ServiceResultStatus Status { get; }
        public string? Message { get; }
        public bool Succeeded => Status == ServiceResultStatus.Success;

        public static ServiceResult Success(string? message = null)
            => new(ServiceResultStatus.Success, message);

        public static ServiceResult NotFound()
            => new(ServiceResultStatus.NotFound, null);

        public static ServiceResult Invalid(string message)
            => new(ServiceResultStatus.Invalid, message);
    }
}
