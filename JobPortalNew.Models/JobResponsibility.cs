using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models
{
    public class JobResponsibility
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int CompanyJobId { get; set; }
        [ForeignKey("CompanyJobId")]
        [ValidateNever]
        public CompanyJob? CompanyJob { get; set; }
        public int? SoftDeletes {  get; set; } = 0;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
