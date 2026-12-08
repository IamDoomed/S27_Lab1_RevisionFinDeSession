using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        [StringLength(64, MinimumLength = 4, ErrorMessage = "RangeValidation")]
        [Required(ErrorMessage = "RequiredName")]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "RangeValidation")]
        [Required(ErrorMessage = "RequiredComments")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        [Required(ErrorMessage = "RequiredProjectId")]
        public int ProjectId { get; set; }
        public Project Project { get; set; }
    }
}
