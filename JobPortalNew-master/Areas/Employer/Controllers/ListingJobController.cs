using JobPortalNew.DataAccess.Data;
using JobPortalNew.DataAccess.Repository.IRepository;
using JobPortalNew.Models;
using JobPortalNew.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace MyJobPortalNew.Areas.Employer.Controllers
{
  [Area("Employer")]
  [Authorize(Roles = "Employer")]
  public class ListingJobController : Controller
  {
    public readonly IUnitOfWork _unitOfWork;
    public readonly IWebHostEnvironment _hostEnvironment;
    public ListingJobController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
    {
      _unitOfWork = unitOfWork;
      _hostEnvironment = hostEnvironment;
    }

    public IActionResult Index()
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      var listJob = _unitOfWork.JobCandidate.GetAll(includeProperties: "CompanyJob,CompanyJob.Category,CompanyJob.Company")
          .Where(x => x.SoftDeletes == 0 && x.CandidateId == userId)
          .ToList();

      return View(listJob);
    }

    public IActionResult Detail()
    {
      return View();
    }

    public IActionResult Detail2(int id)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      var candidateData = _unitOfWork.JobCandidate.Get(x => x.SoftDeletes == 0 && x.CandidateId == userId && x.Id == id, includeProperties: "CompanyJob,CompanyJob.Category,Candidate");

      return View(candidateData);
    }
  }
}
