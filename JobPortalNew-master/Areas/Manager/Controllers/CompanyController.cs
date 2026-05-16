using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using JobPortalNew.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace MyJobPortalNew.Areas.Manager.Controllers
{
  [Area("Manager")]
  [Authorize(Roles = "Manager")]
  public class CompanyController : Controller
  {
    public readonly IUnitOfWork _unitOfWork;
    public readonly IWebHostEnvironment _hostEnvironment;
    public CompanyController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
    {
      _unitOfWork = unitOfWork;
      _hostEnvironment = hostEnvironment;
    }

    public IActionResult Upsert()
    {
      var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      CompanyVM vm = new CompanyVM();

      Company companyobj = _unitOfWork.Company.Get(x => x.EmployerId == UserId);

      if (companyobj != null)
      {
        vm.Id = companyobj.Id;
        vm.Name = companyobj.Name;
        vm.Logo = companyobj.Logo;
        vm.About = companyobj.About;
      }
      return View(vm);
    }

    [HttpPost]
    public IActionResult Upsert(CompanyVM vm, IFormFile? file)
    {
      var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      bool companyNameUsed = _unitOfWork.Company.Any(x => x.Name == vm.Name && x.Id != vm.Id && x.SoftDeletes == 0);

      var datacompany = _unitOfWork.Company.Get(x => x.EmployerId == UserId && x.SoftDeletes == 0);

      if (companyNameUsed)
      {
        ModelState.AddModelError("Name", "Company Name is already exist");
      }

      if (file == null && (datacompany == null || string.IsNullOrEmpty(datacompany.Logo)))
      {
        ModelState.AddModelError("Logo", "The Logo is required");
      }

      if (ModelState.IsValid)
      {

        var wwwRootPath = _hostEnvironment.WebRootPath;
        if (file != null)
        {
          var filename = Guid.NewGuid().ToString();
          var uploads = Path.Combine(wwwRootPath, @"images\companies");
          var extension = Path.GetExtension(file.FileName);

          if (vm.Logo != null)
          {
            var oldImageUrl = Path.Combine(wwwRootPath, vm.Logo.TrimStart('\\'));
            if (System.IO.File.Exists(oldImageUrl))
            {
              System.IO.File.Delete(oldImageUrl);
            }
          }

          using (var fileStreams = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
          {
            file.CopyTo(fileStreams);
          }

          vm.Logo = @"\images\companies\" + filename + extension;
        }

        string action = "added";
        if (vm.Id == null || vm.Id == 0)
        {
          Company company = new Company
          {
            EmployerId = UserId,
            UserId = UserId,
            Name = vm.Name,
            Logo = vm.Logo,
            About = vm.About,
            Slug = vm.Name.Trim().ToLowerInvariant().Replace(" ", "_"),
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
          };

          _unitOfWork.Company.Add(company);
        }
        else
        {
          action = "updated";
          var company = _unitOfWork.Company.Get(x => x.Id == vm.Id);
          if (company == null)
          {
            return NotFound();
          }
          company.Name = vm.Name;
          company.Logo = vm.Logo;
          company.About = vm.About;
          company.Slug = vm.Name.Trim().ToLowerInvariant().Replace(" ", "_");
          company.CreatedAt = company.CreatedAt;
          company.UpdatedAt = DateTime.Now;
          _unitOfWork.Company.Update(company);
        }
        TempData["success"] = $"Company {action} successfully";
        _unitOfWork.Save();
        return RedirectToAction("Upsert");
      }
      return View(vm);
    }
  }
}
