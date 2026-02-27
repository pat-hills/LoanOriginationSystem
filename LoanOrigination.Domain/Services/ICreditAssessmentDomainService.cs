using LoanOrigination.Domain.Entities;
using System;
using static LoanOrigination.Domain.Loan;

namespace LoanOrigination.Domain
{
    

        public interface ICreditAssessmentDomainService
        {
            CreditResult Evaluate(LoanApplication application);
        }

    
}
