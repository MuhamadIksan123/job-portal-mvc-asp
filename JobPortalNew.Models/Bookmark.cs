using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortalNew.Models
{
    public class Bookmark
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        [ValidateNever]
        public ApplicationUser? User { get; set; }
        public int CompanyJobId { get; set; }
        [ForeignKey("CompanyJobId")]
        [ValidateNever]
        public CompanyJob? CompanyJob { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
