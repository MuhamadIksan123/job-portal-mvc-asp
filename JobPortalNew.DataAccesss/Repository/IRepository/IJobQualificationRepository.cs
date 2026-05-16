using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IJobQualificationRepository: IRepository<JobQualification>
    {
        public void Update(JobQualification jobQualification);
        public void Save();
    }
}
