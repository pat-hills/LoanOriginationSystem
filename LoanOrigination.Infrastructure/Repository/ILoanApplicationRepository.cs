using LoanOrigination.Domain.Entities;
using System;
using System.Collections.Generic;

namespace LoanOrigination.Infrastructure.Repository
{
    public interface ILoanApplicationRepository
    {
        void Add(LoanApplication loan);
        LoanApplication GetById(int id);
        IEnumerable<LoanApplication> GetAll();
        void Update(LoanApplication loan);
    }
}
