using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        [StringLength(64, MinimumLength = 4, ErrorMessage = "{0} Must be between {2} and {1}")]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "{0} Must be between {2} and {1}")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        [ForeignKey("Projet")]
        public int ProjetId { get; set; }
    }
}
