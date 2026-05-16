using JobPortalNew.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalNew.DataAccess.Repository.IRepository
{
    public interface IBookmarkRepository: IRepository<Bookmark>
    {
        public void Update(Bookmark bookmark);
        public void Save();
    }
}
