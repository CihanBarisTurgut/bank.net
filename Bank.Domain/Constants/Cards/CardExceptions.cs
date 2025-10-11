namespace Bank.Domain.Constants.Cards;

public class CardExceptions
{
    public static string NotFound = "Kart bulunamadı!";
    public static string AlreadyDeleted = "Bu kart silinmiş!";
    public static string StatusIdNotActive = "Bu kart aktif değil!";
    public static string AlreadyExists = "Bu kart numarasına sahip bir kart zaten var!";
    public static string AlreadyDeletedCustomer = "Bu müşteri silinmiş!";
    public static string CustomerStatusIdNotActive = "Bu müşteri aktif durumda değil!";
    public static string CustomerNotFound = "Kart eklemek istediğiniz müşteri bulunamadı!";
    public static string AccountNotFound = "Kart eklemek istediğiniz hesap bulunamadı!";
    public static string AlreadyDeletedAccount = "Bu hesap silinmiş!";
    public static string AccountStatusIdNotActive = "Bu hesap aktif durumda değil!";
    public static string InvalidCardType = "Böyle bir kart tipi bulunmamaktadır!";
    public static string CreditCardNotLinkedAccount = "Hesaba bağlı kredi kartı oluşturulamaz!";
    public static string AccountCardNotLinkedAccount = "Hesaba bağlı olmayan hesap kartı oluşturulamaz!";
    public static string CannotChangeCardType = "Kart tipi güncellenemez!";
    public static string CantDepositCreditCard = "Kredi kartına para yatırılamaz!";
    public static string AccountBalanceNotNegative = "Hesabınızda yeterli para yok!";
    public static string CantWithdrawCreditCard = "Kredi kartından para çekilemez!";
    public static string CreditCardLimitNotMoreThanRiskLimit = "Kredi kartı limiti risk limitinden fazla olamaz!";
    public static string CreditCardBalanceNotNegative = "Kredi kartı limiti yetersiz!";

    public static string NotExistsActiveAccountCardMoreThanOne = "Birden fazla aktif hesap kartı olamaz!";

    //TransferExceptions
    public static string AlreadyDeletedSenderAccount = "Gönderici hesabı silinmiş!";
    public static string SenderAccountStatusIdNotActive = "Gönderici hesabı aktif değil! ";
    public static string AlreadyDeletedSender = "Gönderici müşteri silinmiş!";
    public static string SenderStatusIdNotActive = "Gönderici müşteri aktif değil!";
    public static string AlreadyDeletedSenderCard = "Gönderici kartı silinmiş!";
    public static string SenderCardNotFound = "Gönderici kartı bulunamadı!";
    public static string AlreadyDeletedReceiverAccount = "Alıcı hesabı silinmiş!";
    public static string ReceiverAccountStatusIdNotActive = "Alıcı hesabı aktif değil! ";
    public static string AlreadyDeletedReceiver = "Alıcı müşteri silinmiş!";
    public static string ReceiverStatusIdNotActive = "Alıcı müşteri aktif değil!";
    public static string AlreadyDeletedReceiverCard = "Alıcı kartı silinmiş!";

    public static string ReceiverCardNotFound = "Alıcı kartı bulunamadı!";

    //PaymentExceptions
    public static string PaidCardMustBeCreditCard = "Sadece kredi kartına borç ödenebilir!";
    public static string MaxPayment = "Lütfen en fazla borcunuz kadar ödeme yapınız!";


    public static class ValidationExceptions
    {
        public static string CardNumberEmpty = "Kart numarası boş olamaz!";
    }
}