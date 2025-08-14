using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class Discussion
    {
        public int DiscussionId { get; set; }

        [Required] public int UserId { get; set; }
        [Required] public int MediaId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [Required, StringLength(1000)]
        public string Comment { get; set; } = "";

        // navs are NOT posted — make nullable and skip validation
        [ValidateNever] public User? User { get; set; }
        [ValidateNever] public Media? Media { get; set; }
    }
}
