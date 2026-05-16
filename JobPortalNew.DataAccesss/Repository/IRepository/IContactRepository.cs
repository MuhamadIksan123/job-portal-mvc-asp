using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IContactRepository: IRepository<Contact>
    {
        public void Update(Contact contact);
        public void Save();
    }
}
