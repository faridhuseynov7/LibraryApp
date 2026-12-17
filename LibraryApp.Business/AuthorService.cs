using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private readonly IBaseRepository<Author> _authorRepository;

        public AuthorService()
        {
            _authorRepository = new AuthorRepository();
        }

        public List<Author> GetAll() => _authorRepository.GetAll();
        public Author GetById(int id) => _authorRepository.GetById(id);

        public void Add(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new ArgumentException("Müəllifin adı və soyadı boş ola bilməz.");
            _authorRepository.Add(author);
        }

        public void Update(Author author)
        {
            if (author.AuthorId <= 0)
                throw new ArgumentException("Yeniləmək üçün müəllif seçin.");
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new ArgumentException("Müəllifin adı və soyadı boş ola bilməz.");
            _authorRepository.Update(author);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Silmək üçün müəllif seçin.");
            _authorRepository.Delete(id);
        }
    }
}
