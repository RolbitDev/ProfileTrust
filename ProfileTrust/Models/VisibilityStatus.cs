namespace ProfileTrust.Models
{

    // Enum representing visibility levels for profile sections and related entities.

    public enum VisibilityStatus
    {

        // Visible to everyone.

        Public,


        // Visible only to the owner or restricted users.

        Private,


        // Custom visibility settings, possibly user-defined groups or roles.

        Custom
    }
}
