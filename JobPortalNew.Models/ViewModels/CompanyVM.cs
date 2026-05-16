using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class CompanyVM
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Logo { get; set; }
        public string About { get; set; }
    }
}
