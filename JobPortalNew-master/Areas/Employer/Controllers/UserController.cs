using JobPortalNew.DataAccess.Repository;
using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace MyJobPortalNew.Areas.Employer.Controllers
{
  [Authorize(Roles = "SuperAdmin,Manager,Employer")]
  [Area("Employer")]
  public class UserController : Controller
  {

    public readonly IUnitOfWork _unitOfWork;
    public readonly IWebHostEnvironment _hostEnvironment;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserController( IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
      _unitOfWork = unitOfWork;
      _hostEnvironment = hostEnvironment;
      _userManager = userManager;
      _roleManager = roleManager;
    }

    // GET
    public IActionResult Update()
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      var user = _unitOfWork.ApplicationUser.Get(x => x.Id == userId);
      if (user == null) return NotFound();

      var vm = new ProfileVM
      {
        Id = user.Id,
        Email = user.Email,
        Name = user.Name,
        Occupation = user.Occupation,
        Experience = user.Experience,
        Avatar = user.Avatar,
        PhoneNumber = user.PhoneNumber,

        RoleList = _roleManager.Roles
              .Select(r => new SelectListItem
              {
                Text = r.Name,
                Value = r.Name
              })
      };

      vm.Role = _userManager
                      .GetRolesAsync(user)
                      .GetAwaiter()
                      .GetResult()
                      .FirstOrDefault();


      return View(vm);
    }

    // POST
    [HttpPost]
    public IActionResult Update(ProfileVM vm, IFormFile? file)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var user = _unitOfWork.ApplicationUser.Get(x => x.Id == userId);
      if (user == null) return NotFound();

      // ❗ Email & Role disabled → buang dari validasi
      ModelState.Remove(nameof(vm.Email));
      ModelState.Remove(nameof(vm.Role));
      ModelState.Remove(nameof(vm.Id));


      if (!ModelState.IsValid)
        goto Reload;

      // ===== Password OPTIONAL =====
      if (!string.IsNullOrWhiteSpace(vm.Password))
      {
        var token = _userManager.GeneratePasswordResetTokenAsync(user)
                                .GetAwaiter()
                                .GetResult();

        var result = _userManager.ResetPasswordAsync(user, token, vm.Password)
                                 .GetAwaiter()
                                 .GetResult();

        if (!result.Succeeded)
        {
          foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

          goto Reload;
        }
      }

      var wwwRootPath = _hostEnvironment.WebRootPath;


      // ===== Avatar Upload =====
      if (file != null && file.Length > 0)
      {
        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

        string uploadDir = Path.Combine(wwwRootPath, "images/avatars");
        Directory.CreateDirectory(uploadDir);

        string path = Path.Combine(uploadDir, fileName);

        if (!string.IsNullOrEmpty(user.Avatar))
        {
          var oldPath = Path.Combine(wwwRootPath, user.Avatar.TrimStart('/'));
          if (System.IO.File.Exists(oldPath))
            System.IO.File.Delete(oldPath);
        }

        using var fs = new FileStream(path, FileMode.Create);
        file.CopyTo(fs);

        user.Avatar = "/images/avatars/" + fileName;
      }

      // ===== Update Data =====
      user.PhoneNumber = vm.PhoneNumber;
      user.Name = vm.Name;
      user.Occupation = vm.Occupation;
      user.Experience = vm.Experience ?? 0;
      user.UpdatedAt = DateTime.Now;

      _userManager.UpdateAsync(user)
                  .GetAwaiter()
                  .GetResult();

      TempData["success"] = "Profile updated successfully";
      return RedirectToAction(nameof(Update));

    Reload:
      vm.Avatar = user.Avatar;
      return View(vm);
    }
  }
}
