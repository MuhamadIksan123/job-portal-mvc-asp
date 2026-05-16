using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class CompanyJobDetailVM2
    {
        public CompanyJob CompanyJob { get; set; }

        public List<JobCandidate> JobCandidates { get; set; } = new();
        public List<JobResponsibility> JobResponsibilities { get; set; } = new();
        public List<JobQualification> JobQualifications { get; set; } = new();

    }
}
