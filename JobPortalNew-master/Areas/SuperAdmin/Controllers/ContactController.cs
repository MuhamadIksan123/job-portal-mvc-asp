using JobPortalNew.DataAccess.Data;
using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using JobPortalNew.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace MyJobPortalNew.Areas.SuperAdmin.Controllers
{
  [Area("SuperAdmin")]
  [Authorize(Roles = "SuperAdmin")]
  public class ContactController : Controller
  {
    public readonly IUnitOfWork _unitOfWork;
    public ContactController(IUnitOfWork unitOfWork)
    {
      _unitOfWork = unitOfWork;
    }
    public IActionResult Index()
    {
      IEnumerable<Contact> objContactList = _unitOfWork.Contact.GetAll(includeProperties: "User").Where(x => x.SoftDeletes == 0).ToList();

      return View(objContactList);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int? id)
    {
      Contact contact = _unitOfWork.Contact.Get(x => x.Id == id);
      if (contact == null)
      {
        return NotFound();
      }

      contact.SoftDeletes = 1;
      contact.UpdatedAt = DateTime.Now;

      TempData["success"] = $"Contact deleted successfully";
      _unitOfWork.Contact.Update(contact);
      _unitOfWork.Save();
      return RedirectToAction("Index");
    }

  }
}
