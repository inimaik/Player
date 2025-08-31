using System.ComponentModel.DataAnnotations;

namespace Player.Models
{
    public class PlayerDetail
    {
        public int PlayerDetailId { get; set; }
        [Required]
        public string PlayerName { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Only alphabets and spaces allowed.")]
        public string PlayerCity { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be 10 digits.")]
        public string Phone { get; set; }

        [Required]
        public string PlayedIn { get; set; } // Domestic, International, National

        [Required]
        public string PlayerType { get; set; } // Batsman, Bowler, All-Rounder

        [Required]
        public string LastPlayedFor { get; set; } // Team A - Team F
    }
}
