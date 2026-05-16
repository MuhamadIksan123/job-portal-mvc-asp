using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using JobPortalNew.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MyJobPortalNew.Areas.Manager.Controllers
{
  [Area("Manager")]
  [Authorize(Roles = "Manager")]
  public class CompanyJobController : Controller
  {
    public readonly IUnitOfWork _unitOfWork;
    public readonly IWebHostEnvironment _hostEnvironment;
    public CompanyJobController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
    {
      _unitOfWork = unitOfWork;
      _hostEnvironment = hostEnvironment;
    }

    public IActionResult Index()
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var jobs = _unitOfWork.CompanyJob
          .GetAll(includeProperties: "Category,JobCandidates,Company")
          .Where(x => x.SoftDeletes == 0 && x.Company.EmployerId == userId)
          .Select(x => new CompanyJobDetailVM
          {
            Id = x.Id,
            Name = x.Name,
            Thumbnail = x.Thumbnail,
            Type = x.Type,
            Location = x.Location,
            SkillLabel = x.SkillLabel,
            Salary = x.Salary ?? 0,
            IsOpen = x.IsOpen,
            CategoryId = x.CategoryId,
            CategoryName = x.Category != null ? x.Category.Name : "-",
            TotalCandidates = x.JobCandidates != null ? x.JobCandidates.Count : 0,
            CreatedAt = x.CreatedAt
          })
          .ToList();

      return View(jobs);
    }

    public IActionResult Upsert(int? id)
    {
      CompanyJobVM companyJobVM = new()
      {
        CategoryList = _unitOfWork.Category.GetAll().Where(x => x.SoftDeletes == 0).Select(u => new SelectListItem
        {
          Text = u.Name,
          Value = u.Id.ToString()
        }),
        CompanyJob = new CompanyJob(),
      };


      var responsibilites = _unitOfWork.JobResponsibility
       .GetAll()
       .Where(x => x.CompanyJobId == id && x.SoftDeletes == 0)
       .Select(x => x.Name)
       .ToList();


      companyJobVM.Responsibilites = responsibilites;

      companyJobVM.Qualifications = _unitOfWork.JobQualification
          .GetAll()
          .Where(x => x.CompanyJobId == id && x.SoftDeletes == 0)
          .Select(x => x.Name)
          .ToList();

      while (companyJobVM.Responsibilites.Count < 4)
        companyJobVM.Responsibilites.Add("");

      while (companyJobVM.Qualifications.Count < 4)
        companyJobVM.Qualifications.Add("");

      if (id == null || id == 0)
      {
        return View(companyJobVM);
      }
      else
      {
        companyJobVM.CompanyJob = _unitOfWork.CompanyJob.Get(u => u.Id == id);
        return View(companyJobVM);
      }
    }

    [HttpPost]
    public IActionResult Upsert(CompanyJobVM vm, IFormFile? file)
    {
      //return Json(vm);
      var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var company = _unitOfWork.Company.Get(x => x.EmployerId == UserId && x.SoftDeletes == 0);

      //bool jobCompanyNameUsed = _unitOfWork.CompanyJob.Any(x => x.Name == vm.CompanyJob.Name && x.Id != vm.CompanyJob.Id && x.SoftDeletes == 0);

      var datajobcompany = _unitOfWork.CompanyJob.Get(x => x.Name == vm.CompanyJob.Name && x.Id != vm.CompanyJob.Id && x.SoftDeletes == 0);


      //if (jobCompanyNameUsed)
      //{
      //  ModelState.AddModelError("Name", "CompanyJob Name is already exist");
      //}

      if (vm.CompanyJob.CategoryId <= 0)
      {
        ModelState.AddModelError("CompanyJob.CategoryId", "The Category is required");
      }

      if (vm.CompanyJob.Salary <= 0)
      {
        ModelState.AddModelError("CompanyJob.CategoryId", "The Salary cannot same or less then zero");
      }

      //if (vm.CompanyJob.Salary == "")
      //{
      //  ModelState.AddModelError("CompanyJob.CategoryId", "The Salary is required");
      //}

      // ✅ REMOVE NAVIGATION VALIDATION
      ModelState.Remove("CompanyJob.JobCandidates");
      ModelState.Remove("JobCandidates");

      var hasResponsibility = vm.Responsibilites != null &&
                        vm.Responsibilites.Any(x => !string.IsNullOrWhiteSpace(x));

      var hasQualification = vm.Qualifications != null &&
                             vm.Qualifications.Any(x => !string.IsNullOrWhiteSpace(x));

      if (!hasResponsibility)
      {
        ModelState.AddModelError("Responsibilites", "Minimal 1 responsibility harus diisi");
      }

      if (!hasQualification)
      {
        ModelState.AddModelError("Qualifications", "Minimal 1 qualification harus diisi");
      }

      if (file == null && (datajobcompany == null || string.IsNullOrEmpty(datajobcompany.Thumbnail)))
      {
        ModelState.AddModelError("CompanyJob", "The Thumbnail Is Required");
      }

      if (ModelState.IsValid)
      {
        var wwwRootPath = _hostEnvironment.WebRootPath;
        if (file != null)
        {
          var filename = Guid.NewGuid().ToString();
          var uploads = Path.Combine(wwwRootPath, @"images\companyJobs");
          var extension = Path.GetExtension(file.FileName);

          if (vm.CompanyJob.Thumbnail != null)
          {
            var oldImageUrl = Path.Combine(wwwRootPath, vm.CompanyJob.Thumbnail.TrimStart('\\'));
            if (System.IO.File.Exists(oldImageUrl))
            {
              System.IO.File.Delete(oldImageUrl);
            }
          }

          using (var fileStreams = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
          {
            file.CopyTo(fileStreams);
          }

          vm.CompanyJob.Thumbnail = @"\images\companyJobs\" + filename + extension;
        }

        string action = "added";
        if (vm.CompanyJob.Id == null || vm.CompanyJob.Id == 0)
        {
          CompanyJob job = new CompanyJob
          {
            Name = vm.CompanyJob.Name,
            Thumbnail = vm.CompanyJob.Thumbnail,
            Slug = vm.CompanyJob.Name.Trim().ToLowerInvariant().Replace(" ", "_"),
            Type = vm.CompanyJob.Type,
            SkillLabel = vm.CompanyJob.SkillLabel,
            Salary = vm.CompanyJob.Salary ?? 0,
            Location = vm.CompanyJob.Location,
            About = vm.CompanyJob.About,
            CompanyId = company.Id,
            CategoryId = vm.CompanyJob.CategoryId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
          };

          _unitOfWork.CompanyJob.Add(job);
          _unitOfWork.Save();


          if (vm.Responsibilites != null)
          {
            foreach (var rs in vm.Responsibilites.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
              _unitOfWork.JobResponsibility.Add(new JobResponsibility
              {
                Name = rs.Trim(),
                CompanyJobId = job.Id,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
              });
            }
          }

          if (vm.Qualifications != null)
          {
            foreach (var qf in vm.Qualifications.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
              _unitOfWork.JobQualification.Add(new JobQualification
              {
                Name = qf.Trim(),
                CompanyJobId = job.Id,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
              });
            }
          }

        }
        else
        {
          action = "updated";
          var companyJob = _unitOfWork.CompanyJob.Get(x => x.Id == vm.CompanyJob.Id);
          if (companyJob == null)
          {
            return NotFound();
          }
          companyJob.Name = vm.CompanyJob.Name;
          companyJob.Thumbnail = vm.CompanyJob.Thumbnail;
          companyJob.Slug = vm.CompanyJob.Name.Trim().ToLowerInvariant().Replace(" ", "_");
          companyJob.SkillLabel = vm.CompanyJob.SkillLabel;
          companyJob.Salary = vm.CompanyJob.Salary ?? 0;
          companyJob.About = vm.CompanyJob.About;
          companyJob.Location = vm.CompanyJob.Location;
          companyJob.CategoryId = vm.CompanyJob.CategoryId;
          companyJob.CompanyId = company.Id;
          companyJob.CreatedAt = companyJob.CreatedAt;
          companyJob.UpdatedAt = DateTime.Now;

          _unitOfWork.CompanyJob.Update(companyJob);

          var oldResponsibilities = _unitOfWork.JobResponsibility.GetAll().Where(x => x.CompanyJobId == companyJob.Id).ToList();

          _unitOfWork.JobResponsibility.RemoveRange(oldResponsibilities);

          if (vm.Responsibilites != null)
          {
            foreach (var rs in vm.Responsibilites.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
              _unitOfWork.JobResponsibility.Add(new JobResponsibility
              {
                Name = rs.Trim(),
                CompanyJobId = companyJob.Id,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
              });
            }
          }

          var oldQualifications = _unitOfWork.JobQualification.GetAll().Where(x => x.CompanyJobId == companyJob.Id).ToList();

          _unitOfWork.JobQualification.RemoveRange(oldQualifications);

          if (vm.Qualifications != null)
          {
            foreach (var qf in vm.Qualifications.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
              _unitOfWork.JobQualification.Add(new JobQualification
              {
                Name = qf.Trim(),
                CompanyJobId = companyJob.Id,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
              });
            }
          }
        }
        _unitOfWork.Save();
        TempData["success"] = $"Company Job {action} successfully";
        return RedirectToAction("Index");
      }

      // ModelState TIDAK valid
      vm.CategoryList = _unitOfWork.Category
          .GetAll()
          .Where(x => x.SoftDeletes != 1)
          .Select(u => new SelectListItem
          {
            Text = u.Name,
            Value = u.Id.ToString()
          });

      vm.Responsibilites ??= new List<string> { "", "", "", "" };
      vm.Qualifications ??= new List<string> { "", "", "", "" };

      return View(vm);
    }

    public IActionResult Detail(int id)
    {
      var companyJob = _unitOfWork.CompanyJob.Get(
          x => x.Id == id && x.SoftDeletes != 1,
          includeProperties: "Category"
      );

      if (companyJob == null)
        return NotFound();

      CompanyJobDetailVM2 vm = new()
      {
        CompanyJob = companyJob,

        JobResponsibilities = _unitOfWork.JobResponsibility
              .GetAll()
              .Where(x => x.CompanyJobId == id && x.SoftDeletes != 1)
              .ToList(),

        JobQualifications = _unitOfWork.JobQualification
              .GetAll()
              .Where(x => x.CompanyJobId == id && x.SoftDeletes != 1)
              .ToList(),

        JobCandidates = _unitOfWork.JobCandidate
              .GetAll(includeProperties: "Candidate,CompanyJob")
              .Where(x => x.CompanyJobId == id && x.SoftDeletes != 1)
              .ToList()
      };

      return View(vm);
    }

    public IActionResult HireCandidate(int id, string page)
    {
      var dataCandidate = _unitOfWork.JobCandidate.Get(x => x.Id == id);
      if (dataCandidate == null)
      {
        return NotFound();
      }

      var action = "Hired";
      if (dataCandidate.IsHired)
      {
        dataCandidate.IsHired = false;
        _unitOfWork.JobCandidate.Update(dataCandidate);
      }
      else
      {
        dataCandidate.IsHired = true;
        _unitOfWork.JobCandidate.Update(dataCandidate);
      }
      TempData["success"] = $"Candidate {action} Successfully";
      _unitOfWork.JobCandidate.Save();

      var idPage = page == "Detail" ? dataCandidate.CompanyJobId : id;
      return RedirectToAction(page, new { id = idPage });
    }

    public IActionResult CloasedJob(int id)
    {
      var dataJobCompany = _unitOfWork.CompanyJob.Get(x => x.Id == id);
      if (dataJobCompany == null)
      {
        return NotFound();
      }

      dataJobCompany.IsOpen = false;
       _unitOfWork.CompanyJob.Update(dataJobCompany);

      TempData["success"] = $"Company Job Closed Successfully";
      _unitOfWork.CompanyJob.Save();

      return RedirectToAction("Detail", new { id = id });
    }

    public IActionResult DetailUser(int id)
    {
      var candidateData = _unitOfWork.JobCandidate.Get(x => x.SoftDeletes == 0 && x.Id == id, includeProperties: "CompanyJob,CompanyJob.Category,Candidate");

      return View(candidateData);
    }

    public IActionResult DownloadResume(int candidateId)
    {
      var jobCandidate = _unitOfWork.JobCandidate.Get(
          x => x.Id == candidateId && x.SoftDeletes == 0,
          includeProperties: "Candidate"
      );

      if (jobCandidate == null || string.IsNullOrEmpty(jobCandidate.Resume))
        return NotFound("Resume not found");

      // 3️⃣ Normalisasi path resume dari database
      //    Contoh di DB: \resumes\jobCandidates\file.pdf
      //    - hapus slash di depan
      //    - ganti '\' menjadi separator OS (Windows/Linux aman)
      var relativePath = jobCandidate.Resume
          .TrimStart('\\', '/')
          .Replace("\\", Path.DirectorySeparatorChar.ToString());

      // 4️⃣ Bangun FULL PATH ke file fisik di server
      //    Directory.GetCurrentDirectory() → root project
      //    wwwroot → folder static file
      var fullPath = Path.Combine(
          Directory.GetCurrentDirectory(),
          "wwwroot",
          relativePath
      );

      // 5️⃣ Cek apakah file benar-benar ada di server
      if (!System.IO.File.Exists(fullPath))
        return NotFound("File not found");

      // 6️⃣ Baca file menjadi byte[] agar bisa dikirim sebagai response
      var fileBytes = System.IO.File.ReadAllBytes(fullPath);

      // ===============================
      // 🔥 SET NAMA FILE SAAT DOWNLOAD
      // ===============================
      var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
      var candidateName = jobCandidate.Candidate.Name;

      // 8️⃣ Bersihkan karakter ilegal pada nama file
      //    (/ \ : * ? " < > |)
      var safeName = string.Concat(
          candidateName.Split(Path.GetInvalidFileNameChars())
      );

      // 9️⃣ Ambil ekstensi file asli (.pdf, .docx, dll)
      var extension = Path.GetExtension(fullPath);

      // 1️⃣1️⃣ Gabungkan semuanya jadi nama file download
      //     Contoh: AndiWijaya - 20260503_142530.pdf
      var downloadFileName = $"{safeName} - {timeStamp}{extension}";

      // 1️⃣2️⃣ Kembalikan file ke browser
      //     - application/octet-stream → paksa download
      //     - downloadFileName → nama file di sisi user
      return File(
          fileBytes,
          "application/octet-stream",
          downloadFileName
      );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int? id)
    {
      CompanyJob companyJob = _unitOfWork.CompanyJob.Get(x => x.Id == id);
      if (companyJob == null)
      {
        return NotFound();
      }

      JobCandidate isJobCandidate = _unitOfWork.JobCandidate.Get(x => x.CompanyJobId == id);


      if (isJobCandidate != null)
      {
        ModelState.AddModelError("CompanyJobId", "Company job cannot be deleted because it has 1 candidate.");
      }

      if (ModelState.IsValid)
      {
        var wwwRootPath = _hostEnvironment.WebRootPath;
        if (companyJob.Thumbnail != null)
        {
          var oldImagePath = Path.Combine(wwwRootPath, companyJob.Thumbnail.TrimStart('\\'));
          if (System.IO.File.Exists(oldImagePath))
          {
            System.IO.File.Delete(oldImagePath);
          }
        }

        companyJob.SoftDeletes = 1;
        companyJob.UpdatedAt = DateTime.Now;

        TempData["success"] = $"Company deleted successfully";
        _unitOfWork.CompanyJob.Update(companyJob);
        _unitOfWork.Save();
      } else
      {
        TempData["error"] = "Company job cannot be deleted because it has candidate.";
      }

      return RedirectToAction("Index");
    }

  }
}
