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
    public class JobQualificationRepository : Repository<JobQualification>, IJobQualificationRepository
    {
        public readonly ApplicationDbContext _db;
        public JobQualificationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }   
        public void Save()
        {
            _db.SaveChanges();
        }

        public void Update(JobQualification jobQualification)
        {
            _db.JobQualifications.Update(jobQualification);
        }
    }
}
