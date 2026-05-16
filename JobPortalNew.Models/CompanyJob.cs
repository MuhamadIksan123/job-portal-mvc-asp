using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models
{
    public class CompanyJob
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Slug { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        [Required(ErrorMessage = "The Skill Level Is Required")]
        public string SkillLabel { get; set; }
        public int? Salary { get; set; } = 0;
        public string? Thumbnail { get; set; }
        public string About { get; set; }
        public bool IsOpen { get; set; } = true;
        public int CompanyId { get; set; }
        [ForeignKey("CompanyId")]
        [ValidateNever]
        public Company Company { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        [ValidateNever]
        public Category? Category { get; set; }
        public int? SoftDeletes { get; set; } = 0;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        [ValidateNever]
        public ICollection<JobCandidate> JobCandidates { get; set; }
        = new List<JobCandidate>();
    }
}
