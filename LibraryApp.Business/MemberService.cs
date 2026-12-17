using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private readonly IBaseRepository<Member> _memberRepository;

        public MemberService()
        {
            _memberRepository = new MemberRepository();
        }

        public List<Member> GetAll() => _memberRepository.GetAll();
        public Member GetById(int id) => _memberRepository.GetById(id);

        public void Add(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new ArgumentException("Üzvün adı boş ola bilməz.");
            if (string.IsNullOrWhiteSpace(member.Email) || !member.Email.Contains("@"))
                throw new ArgumentException("Düzgün email ünvanı daxil edin.");
            _memberRepository.Add(member);
        }

        public void Update(Member member)
        {
            if (member.MemberId <= 0)
                throw new ArgumentException("Yeniləmək üçün üzv seçin.");
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new ArgumentException("Üzvün adı boş ola bilməz.");
            if (string.IsNullOrWhiteSpace(member.Email) || !member.Email.Contains("@"))
                throw new ArgumentException("Düzgün email ünvanı daxil edin.");
            _memberRepository.Update(member);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Silmək üçün üzv seçin.");
            _memberRepository.Delete(id);
        }
    }
}
