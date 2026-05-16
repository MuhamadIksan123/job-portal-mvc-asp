using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.Models.ViewModels
{
    public class CompanyJobDetailVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Thumbnail { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public string SkillLabel { get; set; }
        public int Salary { get; set; }
        public bool IsOpen { get; set; }

        // Category
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        // Statistik kandidat
        public int TotalCandidates { get; set; }
        public bool IsHired { get; set; } = false;

        public DateTime? CreatedAt { get; set; }
    }
}
