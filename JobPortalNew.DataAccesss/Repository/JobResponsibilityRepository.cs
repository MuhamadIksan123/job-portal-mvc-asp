using JobPortalNew.DataAccess.Data;
using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository
{
    public class JobResponsibilityRepository : Repository<JobResponsibility>, IJobResponsibilityRepository
    {
        public readonly ApplicationDbContext _db;
        public JobResponsibilityRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }   
        public void Save()
        {
            _db.SaveChanges();
        }

        public void Update(JobResponsibility jobResponsibility)
        {
            _db.JobResponsibilities.Update(jobResponsibility);
        }
    }
}
