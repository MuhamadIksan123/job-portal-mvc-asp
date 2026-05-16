using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IJobResponsibilityRepository: IRepository<JobResponsibility>
    {
        public void Update(JobResponsibility jobResponsibility);
        public void Save();
    }
}
