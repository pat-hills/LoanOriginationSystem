using LoanOrigination.Application.Services;
using System;
using System.Collections.Generic;

namespace LoanOrigination.Application
{
    public class LoanApplicationService : ILoanApplicationService
    {
        private readonly ILoanApplicationRepository _repository;
        private readonly ICreditAssessmentDomainService _creditService;

        public LoanApplicationService(ILoanApplicationRepository repository, ICreditAssessmentDomainService creditService)
        {
            _repository = repository;
            _creditService = creditService;
        }

        public int Create(string applicantName, decimal monthlyIncome, decimal requestedAmount, int tenorMonths)
        {
            var loan = new LoanApplication(applicantName, monthlyIncome, requestedAmount, tenorMonths);
            _repository.Add(loan);
            return loan.Id;
        }

        public void Assess(int id)
        {
            var loan = _repository.GetById(id);
            var result = _creditService.Evaluate(loan);
            loan.ApplyCreditAssessment(result);
            _repository.Update(loan);
        }

        public void Approve(int id)
        {
            var loan = _repository.GetById(id);
            loan.Approve();
            _repository.Update(loan);
        }

        public void Reject(int id)
        {
            var loan = _repository.GetById(id);
            loan.Reject();
            _repository.Update(loan);
        }

        public LoanApplication Get(int id) => _repository.GetById(id);

        public IEnumerable<LoanApplication> GetAll() => _repository.GetAll();
    }
}
