using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        public ICategoryRepository Category { get; }
        public ICompanyJobRepository CompanyJob { get; }
        public ICompanyRepository Company { get; }
        public IJobCandidateRepository JobCandidate { get; }
        public IJobQualificationRepository JobQualification { get; }
        public IJobResponsibilityRepository JobResponsibility { get; }
        public IApplicationUserRepository ApplicationUser { get; }
        public IBookmarkRepository Bookmark { get; }
        public IContactRepository Contact { get; }



        void Save();
    }
}
