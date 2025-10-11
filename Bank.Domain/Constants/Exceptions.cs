namespace Bank.Domain.Exceptions
{
    public static class ExceptionMessages
    {
        public const string UnexpectedError = "Beklenmeyen bir hata oluştu";
    }

    // Genel iş mantığı hataları (400 Bad Request)
    public class BusinessException : Exception
    {
        public int StatusCode { get; } = 400;

        public BusinessException(string message = "İşlem sırasında bir iş mantığı hatası oluştu")
            : base(message)
        {
        }

        public BusinessException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    // Doğrulama hataları (400 Bad Request)
    public class ValidationException : Exception
    {
        public int StatusCode { get; } = 400;

        public ValidationException(string message = "Geçersiz veri veya doğrulama hatası")
            : base(message)
        {
        }
    }

    // Kayıt bulunamadığında (404 Not Found)
    public class NotFoundException : Exception
    {
        public int StatusCode { get; } = 404;

        public NotFoundException(string message = "Kayıt bulunamadı")
            : base(message)
        {
        }
    }

    // Yetkisiz erişim (401 Unauthorized)
    public class UnauthorizedException : Exception
    {
        public int StatusCode { get; } = 401;

        public UnauthorizedException(string message = "Yetkisiz erişim")
            : base(message)
        {
        }
    }

    // Beklenmeyen hatalar (500 Internal Server Error)
    public class UnexpectedException : Exception
    {
        public int StatusCode { get; } = 500;

        public UnexpectedException(string message = ExceptionMessages.UnexpectedError)
            : base(message)
        {
        }

        public UnexpectedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}