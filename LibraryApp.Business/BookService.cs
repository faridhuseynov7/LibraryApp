using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class BookService
    {
        private readonly IBaseRepository<Book> _bookRepository;

        public BookService()
        {
            _bookRepository = new BookRepository();
        }

        public List<Book> GetAll() => _bookRepository.GetAll();
        public Book GetById(int id) => _bookRepository.GetById(id);

        public void Add(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Kitabın adı boş ola bilməz.");
            if (book.AuthorId <= 0)
                throw new ArgumentException("Zəhmət olmasa müəllif seçin.");
            if (book.Stock < 0)
                throw new ArgumentException("Stok sayı mənfi ola bilməz.");
            _bookRepository.Add(book);
        }

        public void Update(Book book)
        {
            if (book.BookId <= 0)
                throw new ArgumentException("Yeniləmək üçün kitab seçin.");
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Kitabın adı boş ola bilməz.");
            _bookRepository.Update(book);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Silmək üçün kitab seçin.");
            _bookRepository.Delete(id);
        }
    }
}
