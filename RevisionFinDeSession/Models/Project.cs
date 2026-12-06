using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        [StringLength(64, MinimumLength =4)]
        public string Name { get; set; }
        //public int MyTaskID { get; set; }
        [ValidateNever]
        public List<MyTask> MyTasks { get; set; }
       
    }
}
