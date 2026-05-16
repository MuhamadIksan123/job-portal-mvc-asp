using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IJobCandidateRepository: IRepository<JobCandidate>
    {
        public void Update(JobCandidate jobCandidate);
        public void Save();
    }
}
