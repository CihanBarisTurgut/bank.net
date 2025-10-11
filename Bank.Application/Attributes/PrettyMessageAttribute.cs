namespace Bank.Application.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class PrettyMessageAttribute : Attribute
{
    
    public string SuccessMessage { get; set; }
    public string ErrorMessage { get; set; }

    public PrettyMessageAttribute(string successMessage,string  errorMessage)
    {
        SuccessMessage = successMessage;
        ErrorMessage = errorMessage;
    }
}