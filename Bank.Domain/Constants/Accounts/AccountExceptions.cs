namespace Bank.Domain.Constants.Accounts;

public class AccountExceptions
{
    public static string NotFound = "Hesap bulunamadı!";
    public static string StatusIdNotActive = "Bu hesap aktif durumda değil!";
    public static string AlreadyDeleted = "Bu hesap silinmiş!";
    public static string AlreadyExists = "Bu IBAN ile bir hesap zaten kayıtlı!";
    public static string AlreadyDeletedCustomer = "Bu hesaba bağlı müşteri silinmiş!";
    public static string CustomerStatusIdNotActive = "Bu hesaba bağlı müşteri aktif durumda değil!";
    public static string CustomerNotFound = "Hesap eklemek istediğiniz müşteri bulunamadı!";


    public static class ValidationExceptions
    {
        public static string IbanNotNull = "Iban boş olamaz!";
        public static string IbanMustBe26 = "Iban 26 karakterden oluşmalıdır!";
        public static string NameNotNull = "Hesap ismi boş olamaz!";
        public static string NameMax50 = "Hesap ismi en fazla 50 karakter olabilir!";
    }
}