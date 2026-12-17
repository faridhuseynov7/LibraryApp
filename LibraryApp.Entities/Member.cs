namespace LibraryApp.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return FullName;
        }
    }
}
