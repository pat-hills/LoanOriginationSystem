
using LoanOrigination.Domain.Entities;
using LoanOrigination.Infrastructure.Repository;
using System.Collections.Generic;
using System.Linq;

namespace LoanOrigination.Infrastructure.Repositories
{
    public class InMemoryLoanRepository : ILoanApplicationRepository
    {
        private static List<LoanApplication> _loans = new List<LoanApplication>();
        private static int _id = 1;

        public void Add(LoanApplication loan)
        {
            loan.GetType().GetProperty("Id").SetValue(loan, _id++);
            _loans.Add(loan);
        }

        public LoanApplication GetById(int id) => _loans.FirstOrDefault(x => x.Id == id);

        public IEnumerable<LoanApplication> GetAll() => _loans;

        public void Update(LoanApplication loan)
        {
            var existing = GetById(loan.Id);
            if (existing != null)
            {
                _loans.Remove(existing);
                _loans.Add(loan);
            }
        }
    }
}