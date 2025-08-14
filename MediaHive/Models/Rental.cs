using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class Rental
    {
        public int RentalId { get; set; }

        [Required] public int UserId { get; set; }
        [Required] public int MediaId { get; set; }

        [DataType(DataType.Date)] public DateTime? DueDate { get; set; }
        [DataType(DataType.Date)] public DateTime? ReturnedOn { get; set; }

        // Navs: not posted, so make nullable + skip validation
        [ValidateNever] public User? User { get; set; }
        [ValidateNever] public Media? Media { get; set; }
    }
}
