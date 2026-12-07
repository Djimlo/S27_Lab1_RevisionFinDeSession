using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Newtonsoft.Json;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        [StringLength(64, MinimumLength = 4, ErrorMessage ="longeur")]
        [Required(ErrorMessage = "Required")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength =10, ErrorMessage ="pratiquer")]
        [Required(ErrorMessage = "Djim")]
        [Display(Name= "Comments")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int ProjectId {  get; set; }
        [ValidateNever]
        public Project Project { get; set; }
       
    }
}
