namespace PosBackendAPI.Models
{
    public class PosSettings
    {
        public int Id { get; set; }

        public string TermsAndConditions { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
