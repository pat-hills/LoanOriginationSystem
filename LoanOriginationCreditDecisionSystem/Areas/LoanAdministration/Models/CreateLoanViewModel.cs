using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LoanOriginationCreditDecisionSystem.Areas.LoanAdministration.Controllers
{
    public class CreateLoanViewModel
    {
        public string ApplicantName { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal RequestedAmount { get; set; }
        public int TenorMonths { get; set; }
    }
}