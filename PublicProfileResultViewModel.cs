namespace ProfileTrust.Models.ViewModels
{
    public class PublicProfileResultViewModel
    {
        public required ApplicationUser User { get; set; } // Added 'required' modifier
        public required Profile Profile { get; set; } // 'required' modifier already present
        public List<Study> Studies { get; set; } = new();
        public List<Qualification> Qualifications { get; set; } = new();
        public List<Review> Reviews { get; set; } = new(); // For step 2
        public bool IsPublic { get; set; }
    }
}