using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class ApplyVM
    {
        public CompanyJob CompanyJob { get; set; }
        public JobCandidate JobCandidate { get; set; }
    }
}
