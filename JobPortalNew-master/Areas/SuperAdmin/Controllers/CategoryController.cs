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
  public class CategoryController : Controller
  {
    public readonly IUnitOfWork _unitOfWork;
    public readonly IWebHostEnvironment _hostEnvironment;
    public CategoryController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
    {
      _unitOfWork = unitOfWork;
      _hostEnvironment = hostEnvironment;
    }
    public IActionResult Index()
    {
      IEnumerable<Category> objCategoryList = _unitOfWork.Category.GetAll().Where(x => x.SoftDeletes == 0).ToList();

      return View(objCategoryList);
    }

    public IActionResult Upsert(int? id)
    {
      CategoryVM vm = new CategoryVM();
      if (id == null || id == 0)
      {
        return View(vm);
      }

      Category categoryobj = _unitOfWork.Category.Get(x => x.Id == id);

      if (categoryobj == null)
      {
        return NotFound();
      }

      vm.Id = categoryobj.Id;
      vm.Name = categoryobj.Name;
      vm.Icon = categoryobj.Icon;

      return View(vm);
    }

    [HttpPost]
    public IActionResult Upsert(CategoryVM vm, IFormFile? file)
    {

      bool companyNameUsed = _unitOfWork.Category.Any(x => x.Name == vm.Name && x.Id != vm.Id && x.SoftDeletes == 0);
      var datacategory = _unitOfWork.Category.Get(x => x.Id != vm.Id && x.SoftDeletes == 0);

      if (companyNameUsed)
      {
        ModelState.AddModelError("Name", "Category Name is already exist");
      }

      if (file == null && (datacategory == null || string.IsNullOrEmpty(datacategory.Icon)))
      {
        ModelState.AddModelError("Icon", "The Icon is required");
      }

      if (ModelState.IsValid)
      {
        var wwwRootPath = _hostEnvironment.WebRootPath;
        if (file != null)
        {
          var filename = Guid.NewGuid().ToString();
          var uploads = Path.Combine(wwwRootPath, @"images\categories");
          var extension = Path.GetExtension(file.FileName);

          if (vm.Icon != null)
          {
            var oldImageUrl = Path.Combine(wwwRootPath, vm.Icon.TrimStart('\\'));
            if (System.IO.File.Exists(oldImageUrl))
            {
              System.IO.File.Delete(oldImageUrl);
            }
          }

          using (var fileStreams = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
          {
            file.CopyTo(fileStreams);
          }

          vm.Icon = @"\images\categories\" + filename + extension;
        }

        string action = "added";
        if (vm.Id == null || vm.Id == 0)
        {
          Category category = new Category
          {
            Name = vm.Name,
            Icon = vm.Icon,
            //Slug = vm.Name.Trim().ToLowerInvariant().Replace(" ", "_"),
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
          };

          _unitOfWork.Category.Add(category);
        }
        else
        {
          action = "updated";
          var category = _unitOfWork.Category.Get(x => x.Id == vm.Id);
          if (category == null)
          {
            return NotFound();
          }
          category.Name = vm.Name;
          category.Icon = vm.Icon;
          category.CreatedAt = category.CreatedAt;
          category.UpdatedAt = DateTime.Now;
          _unitOfWork.Category.Update(category);
        }
        TempData["success"] = $"Company {action} successfully";
        _unitOfWork.Save();
        return RedirectToAction("Index");
      }
      return View(vm);
    }

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public IActionResult Delete(int? id)
    //{
    //    Category objCategory = _unitOfWork.Category.Get(x => x.Id == id);
    //    if(objCategory == null)
    //    {
    //        return NotFound();
    //    }

    //    _unitOfWork.Category.Remove(objCategory);
    //    _unitOfWork.Save();
    //    return RedirectToAction("Index");
    //}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int? id)
    {
      Category category = _unitOfWork.Category.Get(x => x.Id == id);
      if (category == null)
      {
        return NotFound();
      }

      var wwwRootPath = _hostEnvironment.WebRootPath;
      if (category.Icon != null)
      {
        var oldImagePath = Path.Combine(wwwRootPath, category.Icon.TrimStart('\\'));
        if (System.IO.File.Exists(oldImagePath))
        {
          System.IO.File.Delete(oldImagePath);
        }
      }

      category.SoftDeletes = 1;
      category.UpdatedAt = DateTime.Now;

      TempData["success"] = $"Category deleted successfully";
      _unitOfWork.Category.Update(category);
      _unitOfWork.Save();
      return RedirectToAction("Index");
    }

  }
}
