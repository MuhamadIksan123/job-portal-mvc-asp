using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobPortalNew.Models.ViewModels
{
    public class CompanyJobVM
    {
        public CompanyJob CompanyJob { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> CategoryList { get; set; }
        public IEnumerable<SelectListItem> JobCandidates { get; set; }

        public List<string> Responsibilites { get; set; }
        public List<string> Qualifications { get; set; }

    }
}
