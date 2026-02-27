using System;

namespace LoanOrigination.Domain
{
    public class Loan
    {
        public enum LoanState { Draft, Assessed, Approved, Rejected }
        public enum CreditResult { NotAssessed, Pass, Fail }

    }
}
