using System;
using System.Collections.Generic;
using LoanOrigination.Domain.Entities;
using System.Collections.Generic;

namespace LoanOrigination.Application.Services
{
    public interface ILoanApplicationService
    {
        int Create(string applicantName, decimal monthlyIncome, decimal requestedAmount, int tenorMonths);
        void Assess(int id);
        void Approve(int id);
        void Reject(int id);
        LoanApplication Get(int id);
        IEnumerable<LoanApplication> GetAll();
    }
}
