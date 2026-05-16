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
    public class JobCandidateRepository : Repository<JobCandidate>, IJobCandidateRepository
    {
        public readonly ApplicationDbContext _db;
        public JobCandidateRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }   
        public void Save()
        {
            _db.SaveChanges();
        }

        public void Update(JobCandidate jobCandidate)
        {
            _db.JobCandidates.Update(jobCandidate);
        }
    }
}
