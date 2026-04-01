namespace ProfileTrust.Models;


/// ViewModel for representing error information in the application.

public class ErrorViewModel
{

    /// Gets or sets the unique identifier for the current request.
    /// Used to help trace errors in logs.

    public string? RequestId { get; set; }


    /// Indicates whether the RequestId should be shown.
    /// Returns true if RequestId is not null or empty.

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
