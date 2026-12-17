using System;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class MainForm : Form
    {
        private readonly AuthorService _authorService = new();
        private readonly BookService _bookService = new();
        private readonly MemberService _memberService = new();
        private readonly LoanService _loanService = new();

        private int selectedAuthorId;
        private int selectedBookId;
        private int selectedMemberId;
        private int selectedLoanId;

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            Load += (s, e) => LoadAllData();
        }

        private void WireEvents()
        {
            // Authors
            btnAuthorAdd.Click += (s, e) => RunSafe(() =>
            {
                _authorService.Add(new Author
                {
                    FirstName = txtAuthorFirstName.Text.Trim(),
                    LastName = txtAuthorLastName.Text.Trim(),
                    Country = txtAuthorCountry.Text.Trim()
                });
                ClearAuthorFields();
                LoadAllData();
            });

            btnAuthorUpdate.Click += (s, e) => RunSafe(() =>
            {
                _authorService.Update(new Author
                {
                    AuthorId = selectedAuthorId,
                    FirstName = txtAuthorFirstName.Text.Trim(),
                    LastName = txtAuthorLastName.Text.Trim(),
                    Country = txtAuthorCountry.Text.Trim()
                });
                ClearAuthorFields();
                LoadAllData();
            });

            btnAuthorDelete.Click += (s, e) => RunSafe(() =>
            {
                _authorService.Delete(selectedAuthorId);
                ClearAuthorFields();
                LoadAllData();
            });

            btnAuthorRefresh.Click += (s, e) => RunSafe(LoadAllData);

            dgvAuthors.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvAuthors.Rows[e.RowIndex].DataBoundItem is Author a)
                {
                    selectedAuthorId = a.AuthorId;
                    txtAuthorFirstName.Text = a.FirstName;
                    txtAuthorLastName.Text = a.LastName;
                    txtAuthorCountry.Text = a.Country;
                }
            };

            // Books
            btnBookAdd.Click += (s, e) => RunSafe(() =>
            {
                _bookService.Add(new Book
                {
                    Title = txtBookTitle.Text.Trim(),
                    AuthorId = cmbBookAuthor.SelectedValue is int aid ? aid : 0,
                    ISBN = txtBookISBN.Text.Trim(),
                    PublishYear = (int)numBookYear.Value,
                    Stock = (int)numBookStock.Value
                });
                ClearBookFields();
                LoadAllData();
            });

            btnBookUpdate.Click += (s, e) => RunSafe(() =>
            {
                _bookService.Update(new Book
                {
                    BookId = selectedBookId,
                    Title = txtBookTitle.Text.Trim(),
                    AuthorId = cmbBookAuthor.SelectedValue is int aid ? aid : 0,
                    ISBN = txtBookISBN.Text.Trim(),
                    PublishYear = (int)numBookYear.Value,
                    Stock = (int)numBookStock.Value
                });
                ClearBookFields();
                LoadAllData();
            });

            btnBookDelete.Click += (s, e) => RunSafe(() =>
            {
                _bookService.Delete(selectedBookId);
                ClearBookFields();
                LoadAllData();
            });

            dgvBooks.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvBooks.Rows[e.RowIndex].DataBoundItem is Book b)
                {
                    selectedBookId = b.BookId;
                    txtBookTitle.Text = b.Title;
                    cmbBookAuthor.SelectedValue = b.AuthorId;
                    txtBookISBN.Text = b.ISBN;
                    numBookYear.Value = Math.Clamp(b.PublishYear, 1000, 2100);
                    numBookStock.Value = Math.Clamp(b.Stock, 0, 10000);
                }
            };

            // Members
            btnMemberAdd.Click += (s, e) => RunSafe(() =>
            {
                _memberService.Add(new Member
                {
                    FullName = txtMemberName.Text.Trim(),
                    Email = txtMemberEmail.Text.Trim(),
                    Phone = txtMemberPhone.Text.Trim()
                });
                ClearMemberFields();
                LoadAllData();
            });

            btnMemberUpdate.Click += (s, e) => RunSafe(() =>
            {
                _memberService.Update(new Member
                {
                    MemberId = selectedMemberId,
                    FullName = txtMemberName.Text.Trim(),
                    Email = txtMemberEmail.Text.Trim(),
                    Phone = txtMemberPhone.Text.Trim()
                });
                ClearMemberFields();
                LoadAllData();
            });

            btnMemberDelete.Click += (s, e) => RunSafe(() =>
            {
                _memberService.Delete(selectedMemberId);
                ClearMemberFields();
                LoadAllData();
            });

            dgvMembers.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvMembers.Rows[e.RowIndex].DataBoundItem is Member m)
                {
                    selectedMemberId = m.MemberId;
                    txtMemberName.Text = m.FullName;
                    txtMemberEmail.Text = m.Email;
                    txtMemberPhone.Text = m.Phone;
                }
            };

            // Loans
            chkReturned.CheckedChanged += (s, e) => dtpReturnDate.Enabled = chkReturned.Checked;

            btnLoanAdd.Click += (s, e) => RunSafe(() =>
            {
                _loanService.Add(new Loan
                {
                    BookId = cmbLoanBook.SelectedValue is int bid ? bid : 0,
                    MemberId = cmbLoanMember.SelectedValue is int mid ? mid : 0,
                    LoanDate = dtpLoanDate.Value.Date,
                    DueDate = dtpDueDate.Value.Date,
                    ReturnDate = chkReturned.Checked ? dtpReturnDate.Value.Date : null
                });
                ClearLoanFields();
                LoadAllData();
            });

            btnLoanUpdate.Click += (s, e) => RunSafe(() =>
            {
                _loanService.Update(new Loan
                {
                    LoanId = selectedLoanId,
                    BookId = cmbLoanBook.SelectedValue is int bid ? bid : 0,
                    MemberId = cmbLoanMember.SelectedValue is int mid ? mid : 0,
                    LoanDate = dtpLoanDate.Value.Date,
                    DueDate = dtpDueDate.Value.Date,
                    ReturnDate = chkReturned.Checked ? dtpReturnDate.Value.Date : null
                });
                ClearLoanFields();
                LoadAllData();
            });

            btnLoanDelete.Click += (s, e) => RunSafe(() =>
            {
                _loanService.Delete(selectedLoanId);
                ClearLoanFields();
                LoadAllData();
            });

            dgvLoans.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvLoans.Rows[e.RowIndex].DataBoundItem is Loan l)
                {
                    selectedLoanId = l.LoanId;
                    cmbLoanBook.SelectedValue = l.BookId;
                    cmbLoanMember.SelectedValue = l.MemberId;
                    dtpLoanDate.Value = l.LoanDate;
                    dtpDueDate.Value = l.DueDate;
                    chkReturned.Checked = l.ReturnDate.HasValue;
                    if (l.ReturnDate.HasValue) dtpReturnDate.Value = l.ReturnDate.Value;
                }
            };
        }

        private void LoadAllData()
        {
            var authors = _authorService.GetAll();
            dgvAuthors.DataSource = authors;

            cmbBookAuthor.DataSource = null;
            cmbBookAuthor.DataSource = authors;
            cmbBookAuthor.DisplayMember = "FullName";
            cmbBookAuthor.ValueMember = "AuthorId";

            var books = _bookService.GetAll();
            dgvBooks.DataSource = books;

            var members = _memberService.GetAll();
            dgvMembers.DataSource = members;

            cmbLoanBook.DataSource = null;
            cmbLoanBook.DataSource = books;
            cmbLoanBook.DisplayMember = "Title";
            cmbLoanBook.ValueMember = "BookId";

            cmbLoanMember.DataSource = null;
            cmbLoanMember.DataSource = members;
            cmbLoanMember.DisplayMember = "FullName";
            cmbLoanMember.ValueMember = "MemberId";

            dgvLoans.DataSource = _loanService.GetAll();
        }

        private void ClearAuthorFields()
        {
            selectedAuthorId = 0;
            txtAuthorFirstName.Clear();
            txtAuthorLastName.Clear();
            txtAuthorCountry.Clear();
        }

        private void ClearBookFields()
        {
            selectedBookId = 0;
            txtBookTitle.Clear();
            txtBookISBN.Clear();
            numBookYear.Value = 2024;
            numBookStock.Value = 1;
        }

        private void ClearMemberFields()
        {
            selectedMemberId = 0;
            txtMemberName.Clear();
            txtMemberEmail.Clear();
            txtMemberPhone.Clear();
        }

        private void ClearLoanFields()
        {
            selectedLoanId = 0;
            chkReturned.Checked = false;
            dtpLoanDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
        }

        private void RunSafe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
