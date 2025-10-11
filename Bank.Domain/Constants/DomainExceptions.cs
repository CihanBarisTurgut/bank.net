namespace Bank.Domain.Constants;

public class DomainExceptions
{
    public static string EntityNotFound = "Entity bulunamadı!";
    public static string EntityNotCreated = "Entity oluşturulamadı";
    public static string EntityNotUpdated = "Entity güncellenemedi";
    public static string EntityNotSupportSoftDelete = "Bu entity soft delete desteklemiyor";
}