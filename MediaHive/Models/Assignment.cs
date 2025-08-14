using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class Assignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AssignmentId { get; set; }

        [Required]
        public int MediaId { get; set; }

        [Required]
        public int ClubId { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReturnedOn { get; set; }

        // Navigation (do NOT validate/bind these on create/edit)
        [ValidateNever] public Media? Media { get; set; }
        [ValidateNever] public Club? Club { get; set; }
    }
}
