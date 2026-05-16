using JobPortalNew.DataAccess.Data;
using JobPortalNew.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        public ICategoryRepository Category { get; private set; }
        public ICompanyJobRepository CompanyJob { get; private set; }
        public ICompanyRepository Company { get; private set; }
        public IJobCandidateRepository JobCandidate { get; private set; }
        public IJobQualificationRepository JobQualification { get; private set; }
        public IJobResponsibilityRepository JobResponsibility { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }
        public IBookmarkRepository Bookmark { get; private set; }
        public IContactRepository Contact { get; private set; }



        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Category = new CategoryRepository(_db);
            CompanyJob = new CompanyJobRepository(_db);
            Company = new CompanyRepository(_db);
            JobCandidate = new JobCandidateRepository(_db);
            JobQualification = new JobQualificationRepository(_db);
            JobResponsibility = new JobResponsibilityRepository(_db);
            ApplicationUser = new ApplicationUserRepository(_db);
            Bookmark = new BookmarkRepository(_db);
            Contact = new ContactRepository(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }


    }
}
