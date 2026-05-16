using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class DashboardVM
    {
        public List<CompanyJob> CompanyJobs { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public Category Category { get; set; } = new();


    }
}
