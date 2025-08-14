using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class Media
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Media Code is required")]
        public string MediaId { get; set; } = "";

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = "";

        [Required(ErrorMessage = "Genre is required")]
        public string Genre { get; set; } = "";

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Cover Image URL is required")]
        [Url(ErrorMessage = "Enter a valid URL")]
        public string CoverImage { get; set; } = "";

        // Navigation — initialized and excluded from validation/binding
        [ValidateNever] public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        [ValidateNever] public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        [ValidateNever] public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        [ValidateNever] public ICollection<Discussion> Discussions { get; set; } = new List<Discussion>();
    }
}
