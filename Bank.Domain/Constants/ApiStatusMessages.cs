namespace Bank.Domain.Constants;

public static class ApiStatusMessages
{
    public const string Ok = "İşlem başarılı!"; // 200
    public const string Created = "Kayıt oluşturuldu!"; // 201
    public const string BadRequest = "Hatalı istek!"; // 400
    public const string Unauthorized = "Yetkisiz erişim!"; // 401
    public const string NotFound = "Kayıt bulunamadı!"; // 404
    public const string InternalServerError = "Sunucu hatası!"; // 500
    public const string Unknown = "Beklenmeyen durum!"; // default
}