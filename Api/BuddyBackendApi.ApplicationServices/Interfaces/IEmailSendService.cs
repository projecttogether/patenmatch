namespace BuddyBackendApi.ApplicationServices.Interfaces;

public class EmailConfig
{
    public string FromAddress { get; set; } = null!;
}

/// <summary>
/// Provides email sending functionality
/// </summary>
public interface IEmailSendService
{
    /// <summary>
    /// Sends an email to the given email with the given content
    /// </summary>
    /// <param name="destinationEmail"></param>
    /// <param name="subject"></param>
    /// <param name="htmlContent"></param>
    /// <param name="textContent"></param>
    /// <returns></returns>
    Task Send(string destinationEmail, string subject, string htmlContent, string textContent);
}
