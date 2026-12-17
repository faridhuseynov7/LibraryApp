using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly IBaseRepository<Loan> _loanRepository;

        public LoanService()
        {
            _loanRepository = new LoanRepository();
        }

        public List<Loan> GetAll() => _loanRepository.GetAll();
        public Loan GetById(int id) => _loanRepository.GetById(id);

        public void Add(Loan loan)
        {
            if (loan.BookId <= 0)
                throw new ArgumentException("Zəhmət olmasa kitab seçin.");
            if (loan.MemberId <= 0)
                throw new ArgumentException("Zəhmət olmasa üzv seçin.");
            if (loan.DueDate < loan.LoanDate)
                throw new ArgumentException("Qaytarma tarixi verilmə tarixindən əvvəl ola bilməz.");
            _loanRepository.Add(loan);
        }

        public void Update(Loan loan)
        {
            if (loan.LoanId <= 0)
                throw new ArgumentException("Yeniləmək üçün icarə qeydi seçin.");
            _loanRepository.Update(loan);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Silmək üçün icarə qeydi seçin.");
            _loanRepository.Delete(id);
        }
    }
}
