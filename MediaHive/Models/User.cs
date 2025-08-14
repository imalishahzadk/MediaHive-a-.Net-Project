using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? ApplicationUserId { get; set; }  // FK to Identity (optional on create)

        [Required] public string Name { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        [Required] public string Role { get; set; } = "";
        public string? ProfilePic { get; set; }

        // Navigation properties – exclude from validation and initialize
        [ValidateNever] public ApplicationUser? ApplicationUser { get; set; }

        [ValidateNever] public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        [ValidateNever] public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        [ValidateNever] public ICollection<Discussion> Discussions { get; set; } = new List<Discussion>();
        [ValidateNever] public ICollection<ClubMember> ClubMemberships { get; set; } = new List<ClubMember>();
    }
}
