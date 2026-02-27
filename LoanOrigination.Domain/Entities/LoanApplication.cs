using System;
using static LoanOrigination.Domain.Loan;

namespace LoanOrigination.Domain.Entities
{
    public class LoanApplication
    {
        public int Id { get; set; }
        public string ApplicantName { get; private set; }
        public decimal MonthlyIncome { get; private set; }
        public decimal RequestedAmount { get; private set; }
        public int TenorMonths { get; private set; }

        public LoanState State { get; private set; }
        public CreditResult CreditResult { get; private set; }

        public LoanApplication(string name, decimal income, decimal amount, int tenor)
        {
            ApplicantName = name;
            MonthlyIncome = income;
            RequestedAmount = amount;
            TenorMonths = tenor;
            State = LoanState.Draft;
            CreditResult = CreditResult.NotAssessed;
        }

        public decimal MonthlyInstallment() => RequestedAmount / TenorMonths;

        public void Assess()
        {
            if (State != LoanState.Draft) throw new Exception("Only draft can be assessed");

            CreditResult = MonthlyIncome >= 3 * MonthlyInstallment()
                ? CreditResult.Pass
                : CreditResult.Fail;

            State = CreditResult == CreditResult.Pass ? LoanState.Assessed : LoanState.Rejected;
        }

        public void Approve()
        {
            if (State != LoanState.Assessed) throw new Exception("Only assessed loans can be approved");
            State = LoanState.Approved;
        }

        public void Reject()
        {
            if (State == LoanState.Approved) throw new Exception("Approved is final");
            State = LoanState.Rejected;
        }
    }
}
