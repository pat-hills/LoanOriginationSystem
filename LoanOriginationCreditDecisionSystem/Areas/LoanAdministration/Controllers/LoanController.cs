using LoanOrigination.Application.Services;
using LoanOrigination.Mvc.Models;
using System.Web.Mvc;

namespace LoanOrigination.Mvc.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanApplicationService _service;

        public LoanController(ILoanApplicationService service)
        {
            _service = service;
        }

        public ActionResult Create() => View();

        [HttpPost]
        public ActionResult Create(CreateLoanViewModel model)
        {
            var id = _service.Create(model.ApplicantName,
                                     model.MonthlyIncome,
                                     model.RequestedAmount,
                                     model.TenorMonths);
            return RedirectToAction("Details", new { id });
        }

        public ActionResult Details(int id)
        {
            var loan = _service.Get(id);
            return View(loan);
        }

        public ActionResult Assess(int id)
        {
            _service.Assess(id);
            return RedirectToAction("Details", new { id });
        }

        public ActionResult Approve(int id)
        {
            _service.Approve(id);
            return RedirectToAction("Details", new { id });
        }

        public ActionResult Reject(int id)
        {
            _service.Reject(id);
            return RedirectToAction("Details", new { id });
        }
    }
}