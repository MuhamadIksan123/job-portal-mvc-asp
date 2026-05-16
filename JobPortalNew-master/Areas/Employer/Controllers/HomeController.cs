using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using JobPortalNew.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace MyJobPortalNew.Areas.Employer.Controllers;
[Area("Employer")]
public class HomeController : Controller
{
  private readonly ILogger<HomeController> _logger;
  public readonly IUnitOfWork _unitOfWork;
  public readonly IWebHostEnvironment _hostEnvironment;

  public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
  {
    _logger = logger;
    _unitOfWork = unitOfWork;
    _hostEnvironment = hostEnvironment;
  }


  [Authorize(Roles = "SuperAdmin,Manager,Employer")]

  public IActionResult Index()
  {
    return View();
  }
  /////////////////////////////////
  /// DASHBOARD PAGE
  /////////////////////////////////
  public IActionResult Dashboard()
  {
    var categories = _unitOfWork.Category
        .GetAll()
        .Where(c => c.SoftDeletes == 0)
        .Select(c => new Category
        {
          Id = c.Id,
          Name = c.Name,
          Icon = c.Icon,
          TotalJobs = _unitOfWork.CompanyJob
                .GetAll()
                .Count(j => j.CategoryId == c.Id && j.SoftDeletes == 0)
        })
        .ToList();

    var companyJobs = _unitOfWork.CompanyJob.GetAll(includeProperties: "Company")
      .Where(x => x.SoftDeletes == 0)
      .OrderBy(x => x.Name)
      .Take(12)
      .ToList();

    DashboardVM dashboardVM = new DashboardVM
    {
      Categories = categories,
      CompanyJobs = companyJobs
    };

    return View(dashboardVM);
  }
  /////////////////////////////////
  /// DASHBOARD PAGE
  /////////////////////////////////


  /////////////////////////////////
  /// SEARCH PAGE
  /////////////////////////////////
  public IActionResult Search(string keyword, int page = 1)
  {
    const int pageSize = 12;

    var query = _unitOfWork.CompanyJob
        .GetAll(includeProperties: "Category,Company")

        .Where(x => x.SoftDeletes == 0 &&
            (string.IsNullOrEmpty(keyword) ||
             x.Name.Contains(keyword) ||
             x.Location.Contains(keyword) ||
             x.Company.Name.Contains(keyword)))
        .OrderBy(x => x.Name);

    int totalData = query.Count();

    var companyJobs = query
        .Skip((page - 1) * pageSize)

        .Take(pageSize)
        .ToList();

    ViewBag.CurrentPage = page;
    ViewBag.TotalPage = (int)Math.Ceiling(totalData / (double)pageSize);
    ViewBag.Keyword = keyword;

    return View(companyJobs);
  }
  /////////////////////////////////
  /// SEARCH PAGE
  /////////////////////////////////

  /////////////////////////////////
  /// CATEGORY PAGE
  /////////////////////////////////
  public IActionResult Category(int? id, int page = 1)
  {
    int pageSize = 12;

    // base query
    var query = _unitOfWork.CompanyJob
        .GetAll(includeProperties: "Category,Company")
        .Where(x => x.SoftDeletes == 0 && x.CategoryId == id);

    int totalData = query.Count();
    int totalPage = (int)Math.Ceiling(totalData / (double)pageSize);

    var companyJobs = query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    DashboardVM dashboardVM = new DashboardVM
    {
      Category = _unitOfWork.Category.Get(x => x.SoftDeletes == 0 && x.Id == id),
      CompanyJobs = companyJobs
    };

    ViewBag.CurrentPage = page;
    ViewBag.TotalPage = totalPage;
    ViewBag.CategoryId = id;

    //return Json(dashboardVM.CompanyJobs);
    return View(dashboardVM);
  }

  /////////////////////////////////
  /// CATEGORY PAGE
  /////////////////////////////////

  /////////////////////////////////
  /// DETAIL PAGE
  /////////////////////////////////
  // VIEW
  public IActionResult Detail(int? id)
  {
    var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var companyJob = _unitOfWork.CompanyJob.Get(
          x => x.Id == id && x.SoftDeletes != 1,
          includeProperties: "Category,Company"
      );

    HomeDetailVM vm = new()
    {
      CompanyJob = companyJob,
      CompanyJobs = _unitOfWork.CompanyJob
            .GetAll(includeProperties: "Category,Company")
            .Where(x => x.SoftDeletes == 0)
            .OrderBy(x => x.Name)
            .Take(6)
            .ToList(),
      JobResponsibilities = _unitOfWork.JobResponsibility
            .GetAll()
            .Where(x => x.CompanyJobId == id && x.SoftDeletes == 0)
            .ToList(),

      JobQualifications = _unitOfWork.JobQualification
            .GetAll()
            .Where(x => x.CompanyJobId == id && x.SoftDeletes == 0)
            .ToList()
    };

    bool isJobCandidate = _unitOfWork.JobCandidate.Get(
         x => x.CompanyJobId == id && x.CandidateId == UserId && x.SoftDeletes == 0
    ) != null;

    bool isBookmark = _unitOfWork.Bookmark.Get(
         x => x.CompanyJobId == id && x.UserId == UserId) != null;

    vm.IsApplied = isJobCandidate;
    vm.IsBookmark = isBookmark;

    return View(vm);
  }


  // INSERT BOOKMARK
  [HttpPost]
  public IActionResult Bookmark(int id, string page)
  {
    var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var dataBookmark = _unitOfWork.Bookmark.Get(x => x.UserId == UserId && x.CompanyJobId == id);

    string action = "added";
    if (dataBookmark == null)
    {
      Bookmark bookmark = new Bookmark
      {
        UserId = UserId,
        CompanyJobId = id,
        CreatedAt = DateTime.Now
      };

      _unitOfWork.Bookmark.Add(bookmark);
    }
    else
    {
      action = "removed";
      _unitOfWork.Bookmark.Remove(dataBookmark);
    }
    TempData["success"] = $"Bookmark {action} successfully";
    _unitOfWork.Save();

    return RedirectToAction("Detail", new { id = id });
  }

  /////////////////////////////////
  /// DETAIL PAGE
  /////////////////////////////////
  ///
  /////////////////////////////////
  /// BOOKMARK PAGE
  /////////////////////////////////
  public IActionResult Bookmark(int page = 1)
  {
    var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    int pageSize = 12;

    // base query
    var bookmarks = _unitOfWork.Bookmark
        .GetAll(includeProperties: "CompanyJob,CompanyJob.Company,CompanyJob.Category")
        .Where(x => x.CompanyJob.SoftDeletes == 0 && x.UserId == UserId).ToList();


    int totalData = bookmarks.Count();
    int totalPage = (int)Math.Ceiling(totalData / (double)pageSize);

    var bookmarksPage = bookmarks
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    ViewBag.CurrentPage = page;
    ViewBag.TotalPage = totalPage;

    return View(bookmarksPage);
  }

  /////////////////////////////////
  /// BOOKMARK PAGE
  /////////////////////////////////

  /////////////////////////////////
  /// SUCCESS PAGE
  /////////////////////////////////
  [Authorize(Roles = "Employer")]

  public IActionResult Success()
  {
    return View();
  }
  /////////////////////////////////
  /// SUCCESS PAGE
  /////////////////////////////////

  /////////////////////////////////
  /// ABOUT PAGE
  /////////////////////////////////
  public IActionResult About()
  {
    return View();
  }
  /////////////////////////////////
  /// ABOUT PAGE
  /////////////////////////////////

  /////////////////////////////////
  /// CONTACT PAGE
  /////////////////////////////////
  public IActionResult Contact()
  {
    var contact = new Contact();
    return View(contact);
  }

  [HttpPost]
  public IActionResult Contact(Contact data)
  {
    var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    ModelState.Remove("UserId");

    var contact = new Contact();
    if (ModelState.IsValid)
    {
      contact = new Contact
      {
        UserId = UserId,
        Subject = data.Subject,
        Message = data.Message
      };
      _unitOfWork.Contact.Add(contact);
      _unitOfWork.Save();
      TempData["success"] = $"Contact added successfully";
      return RedirectToAction("Contact");
    }
    return View(data);
  }
  /////////////////////////////////
  /// CONTACT PAGE
  /////////////////////////////////


  /////////////////////////////////
  /// APPLY PAGE
  /////////////////////////////////

  // VIEW
  [Authorize(Roles = "Employer")]
  public IActionResult Apply(int? id)
  {
    var companyJob = _unitOfWork.CompanyJob.Get(
        x => x.SoftDeletes == 0 && x.Id == id,
        includeProperties: "Category,Company"
    );

    if (companyJob == null)
    {
      return NotFound();
    }

    ApplyVM vm = new()
    {
      CompanyJob = companyJob,
      JobCandidate = new JobCandidate
      {
        CompanyJobId = companyJob.Id
      }
    };

    return View(vm);
  }

  // POST INSERT
  [HttpPost]
  [Authorize(Roles = "Employer")]
  public IActionResult Apply(ApplyVM data, IFormFile? file)
  {
    var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    ModelState.Remove("CompanyJob");
    if (file != null)
    {
      ModelState.Remove("JobCandidate.Resume");
    }

    if (ModelState.IsValid)
    {
      var wwwRootPath = _hostEnvironment.WebRootPath;
      if (file != null)
      {
        var filename = Guid.NewGuid().ToString();
        var uploads = Path.Combine(wwwRootPath, @"resumes\jobCandidates");
        var extension = Path.GetExtension(file.FileName);


        if (data.JobCandidate.Resume != null)
        {
          var oldResumeUrl = Path.Combine(wwwRootPath, data.JobCandidate.Resume.TrimStart('\\'));
          if (System.IO.File.Exists(oldResumeUrl))
          {
            System.IO.File.Delete(oldResumeUrl);
          }
        }

        using (var fileStreams = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
        {
          file.CopyTo(fileStreams);
        }

        data.JobCandidate.Resume = @"\resumes\jobCandidates\" + filename + extension;
      }

      string action = "added";
      JobCandidate jobCandidate = new JobCandidate
      {
        Resume = data.JobCandidate.Resume,
        Message = data.JobCandidate.Message,
        CompanyJobId = data.JobCandidate.CompanyJobId,
        CandidateId = UserId,
        CreatedAt = DateTime.Now,
        UpdatedAt = DateTime.Now
      };

      _unitOfWork.JobCandidate.Add(jobCandidate);

      TempData["success"] = $"Apply job successfully";
      _unitOfWork.Save();
      return RedirectToAction("Success");
    }
    var companyJob = _unitOfWork.CompanyJob.Get(
       x => x.SoftDeletes == 0 && x.Id == data.JobCandidate.CompanyJobId,
       includeProperties: "Category,Company"
   );

    if (companyJob == null)
    {
      return NotFound();
    }

    ApplyVM vm = new()
    {
      CompanyJob = companyJob,
      JobCandidate = new JobCandidate
      {
        CompanyJobId = companyJob.Id
      }
    };

    return View(vm);
  }
  /////////////////////////////////
  /// APPLY PAGE
  /////////////////////////////////

  [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
  public IActionResult Error()
  {
    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
  }
}
