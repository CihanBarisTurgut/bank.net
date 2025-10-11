namespace Bank.Domain.Constants
{
    public static class CustomerExceptions
    {
        public static string NotFound = "Müşteri bulunamadı.";
        public static string AlreadyExists = "Bu TC'ye sahip müşteri zaten kayıtlı!";
        public static string AlreadyDeleted = "Bu müşteri silinmiş. İşlem yapılamaz!";
        public static string StatusIdNotActive = "Bu müşteri aktif durumda değil!";
        public static class ValidationExceptions
        {
            public static string TcNotEmpty = "TC No boş olamaz!";
            public static string TcMustBe11 = "TC No 11 karakterden oluşmalıdır!";
            public static string TcMustBeDigit = "TC No sadece rakamlardan oluşmalıdır!";
            public static string NameNotNull = "Ad Soyad boş olamaz!";
            public static string NameMaxLength = "Ad Soyad 50 karakteri geçemez!";
            public static string NameMustBeCharacter = "Ad Soyad sadece harflerden oluşmalıdır!";
            public static string BirthDateNotNull = "Doğum tarihi boş olamaz!";
            public static string BirthDateMustBeforeNow = "Doğum tarihi bugünden önce olmalıdır!";
            public static string BirthDateInvalid = "Geçersiz doğum tarihi!";
            public static string BirthPlaceNotNull = "Doğum yeri boş olamaz!";
            public static string BirthPlaceMaxLength = "Doğum yeri 50 karakteri geçemez!";
            public static string BirthPlaceMustBeLetter = "Doğum yeri harflerden oluşmalıdır!";
            public static string RiskLimitMustBePositive="Risk limiti negatif olamaz!";
            public static string RiskLimitMaxValue = "Risk limiti çok yüksek";
            public static string StatusIdInvalid = "Geçersiz status ID";
        }

        
    }
}