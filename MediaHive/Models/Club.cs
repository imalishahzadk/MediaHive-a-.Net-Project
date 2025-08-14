using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediaHive.Models
{
    public class Club
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = "";
        public DateTime? JoinedOn { get; set; }

        [Required] public int CreatedBy { get; set; }   // selected from dropdown

        [ValidateNever] public User? Creator { get; set; }
        [ValidateNever] public ICollection<ClubMember> ClubMembers { get; set; } = new List<ClubMember>();
        [ValidateNever] public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
