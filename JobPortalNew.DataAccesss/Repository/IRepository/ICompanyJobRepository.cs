using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface ICompanyJobRepository: IRepository<CompanyJob>
    {
        public void Update(CompanyJob companyJob);
        public void Save();
    }
}
