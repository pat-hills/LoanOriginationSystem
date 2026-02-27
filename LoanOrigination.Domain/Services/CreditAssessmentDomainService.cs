using LoanOrigination.Domain.Entities;
using System;
using static LoanOrigination.Domain.Loan;

namespace LoanOrigination.Domain
{
    public class CreditAssessmentDomainService : ICreditAssessmentDomainService
    {
        public CreditResult Evaluate(LoanApplication application)
        {
            return (application.MonthlyIncome >= 3 * application.MonthlyInstallment())
                ? CreditResult.Pass
                : CreditResult.Fail;
        }
    }
}
