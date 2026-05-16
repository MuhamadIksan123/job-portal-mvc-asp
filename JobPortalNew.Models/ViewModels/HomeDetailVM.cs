using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class HomeDetailVM
    {
        public CompanyJob CompanyJob { get; set; }
        public List<CompanyJob> CompanyJobs { get; set; } = new();
        public List<JobResponsibility> JobResponsibilities { get; set; } = new();
        public List<JobQualification> JobQualifications { get; set; } = new();
        public bool IsApplied { get; set; }
        public bool IsBookmark { get; set; }

    }
}
