using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl;

        // Authors controls
        private DataGridView dgvAuthors;
        private TextBox txtAuthorFirstName, txtAuthorLastName, txtAuthorCountry;
        private Button btnAuthorAdd, btnAuthorUpdate, btnAuthorDelete, btnAuthorRefresh;

        // Books controls
        private DataGridView dgvBooks;
        private TextBox txtBookTitle, txtBookISBN;
        private ComboBox cmbBookAuthor;
        private NumericUpDown numBookYear, numBookStock;
        private Button btnBookAdd, btnBookUpdate, btnBookDelete;

        // Members controls
        private DataGridView dgvMembers;
        private TextBox txtMemberName, txtMemberEmail, txtMemberPhone;
        private Button btnMemberAdd, btnMemberUpdate, btnMemberDelete;

        // Loans controls
        private DataGridView dgvLoans;
        private ComboBox cmbLoanBook, cmbLoanMember;
        private DateTimePicker dtpLoanDate, dtpDueDate, dtpReturnDate;
        private CheckBox chkReturned;
        private Button btnLoanAdd, btnLoanUpdate, btnLoanDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();

            // --- Müəlliflər (Authors) ---
            var pageAuthors = new TabPage("Müəlliflər");
            var panelAuthors = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            panelAuthors.Controls.Add(new Label { Text = "Ad:", Location = new Point(15, 21), AutoSize = true });
            txtAuthorFirstName = new TextBox { Location = new Point(55, 18), Width = 170 };
            panelAuthors.Controls.Add(new Label { Text = "Soyad:", Location = new Point(260, 21), AutoSize = true });
            txtAuthorLastName = new TextBox { Location = new Point(315, 18), Width = 170 };
            panelAuthors.Controls.Add(new Label { Text = "Ölkə:", Location = new Point(510, 21), AutoSize = true });
            txtAuthorCountry = new TextBox { Location = new Point(555, 18), Width = 170 };

            btnAuthorAdd = new Button { Text = "Əlavə et", Location = new Point(15, 65), Width = 105, Height = 32 };
            btnAuthorUpdate = new Button { Text = "Yenilə", Location = new Point(130, 65), Width = 105, Height = 32 };
            btnAuthorDelete = new Button { Text = "Sil", Location = new Point(245, 65), Width = 105, Height = 32 };
            btnAuthorRefresh = new Button { Text = "Yenilə (Siyahı)", Location = new Point(360, 65), Width = 120, Height = 32 };

            panelAuthors.Controls.AddRange(new Control[]
            {
                txtAuthorFirstName, txtAuthorLastName, txtAuthorCountry,
                btnAuthorAdd, btnAuthorUpdate, btnAuthorDelete, btnAuthorRefresh
            });

            dgvAuthors = CreateDataGridView();
            pageAuthors.Controls.Add(dgvAuthors);
            pageAuthors.Controls.Add(panelAuthors);

            // --- Kitablar (Books) ---
            var pageBooks = new TabPage("Kitablar");
            var panelBooks = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(10) };

            panelBooks.Controls.Add(new Label { Text = "Kitab adı:", Location = new Point(15, 21), AutoSize = true });
            txtBookTitle = new TextBox { Location = new Point(85, 18), Width = 220 };
            panelBooks.Controls.Add(new Label { Text = "Müəllif:", Location = new Point(320, 21), AutoSize = true });
            cmbBookAuthor = new ComboBox { Location = new Point(385, 18), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            panelBooks.Controls.Add(new Label { Text = "ISBN:", Location = new Point(15, 61), AutoSize = true });
            txtBookISBN = new TextBox { Location = new Point(65, 58), Width = 160 };
            panelBooks.Controls.Add(new Label { Text = "İl:", Location = new Point(260, 61), AutoSize = true });
            numBookYear = new NumericUpDown { Location = new Point(290, 58), Width = 90, Minimum = 1000, Maximum = 2100, Value = 2024 };
            panelBooks.Controls.Add(new Label { Text = "Stok:", Location = new Point(400, 61), AutoSize = true });
            numBookStock = new NumericUpDown { Location = new Point(450, 58), Width = 80, Minimum = 0, Maximum = 10000, Value = 1 };

            btnBookAdd = new Button { Text = "Əlavə et", Location = new Point(15, 100), Width = 105, Height = 32 };
            btnBookUpdate = new Button { Text = "Yenilə", Location = new Point(130, 100), Width = 105, Height = 32 };
            btnBookDelete = new Button { Text = "Sil", Location = new Point(245, 100), Width = 105, Height = 32 };

            panelBooks.Controls.AddRange(new Control[]
            {
                txtBookTitle, cmbBookAuthor, txtBookISBN, numBookYear, numBookStock,
                btnBookAdd, btnBookUpdate, btnBookDelete
            });

            dgvBooks = CreateDataGridView();
            pageBooks.Controls.Add(dgvBooks);
            pageBooks.Controls.Add(panelBooks);

            // --- Üzvlər (Members) ---
            var pageMembers = new TabPage("Üzvlər");
            var panelMembers = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            panelMembers.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(15, 21), AutoSize = true });
            txtMemberName = new TextBox { Location = new Point(90, 18), Width = 200 };
            panelMembers.Controls.Add(new Label { Text = "Email:", Location = new Point(310, 21), AutoSize = true });
            txtMemberEmail = new TextBox { Location = new Point(360, 18), Width = 210 };
            panelMembers.Controls.Add(new Label { Text = "Telefon:", Location = new Point(590, 21), AutoSize = true });
            txtMemberPhone = new TextBox { Location = new Point(650, 18), Width = 170 };

            btnMemberAdd = new Button { Text = "Əlavə et", Location = new Point(15, 65), Width = 105, Height = 32 };
            btnMemberUpdate = new Button { Text = "Yenilə", Location = new Point(130, 65), Width = 105, Height = 32 };
            btnMemberDelete = new Button { Text = "Sil", Location = new Point(245, 65), Width = 105, Height = 32 };

            panelMembers.Controls.AddRange(new Control[]
            {
                txtMemberName, txtMemberEmail, txtMemberPhone,
                btnMemberAdd, btnMemberUpdate, btnMemberDelete
            });

            dgvMembers = CreateDataGridView();
            pageMembers.Controls.Add(dgvMembers);
            pageMembers.Controls.Add(panelMembers);

            // --- İcarələr (Loans) ---
            var pageLoans = new TabPage("İcarələr (Loans)");
            var panelLoans = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(10) };

            panelLoans.Controls.Add(new Label { Text = "Kitab:", Location = new Point(15, 21), AutoSize = true });
            cmbLoanBook = new ComboBox { Location = new Point(70, 18), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            panelLoans.Controls.Add(new Label { Text = "Üzv:", Location = new Point(320, 21), AutoSize = true });
            cmbLoanMember = new ComboBox { Location = new Point(365, 18), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            panelLoans.Controls.Add(new Label { Text = "Verilmə:", Location = new Point(15, 61), AutoSize = true });
            dtpLoanDate = new DateTimePicker { Location = new Point(80, 58), Width = 140, Format = DateTimePickerFormat.Short };
            panelLoans.Controls.Add(new Label { Text = "Son tarix:", Location = new Point(240, 61), AutoSize = true });
            dtpDueDate = new DateTimePicker { Location = new Point(315, 58), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(14) };

            chkReturned = new CheckBox { Text = "Qaytarılıb:", Location = new Point(480, 60), AutoSize = true };
            dtpReturnDate = new DateTimePicker { Location = new Point(580, 58), Width = 140, Format = DateTimePickerFormat.Short, Enabled = false };

            btnLoanAdd = new Button { Text = "Əlavə et", Location = new Point(15, 100), Width = 105, Height = 32 };
            btnLoanUpdate = new Button { Text = "Yenilə", Location = new Point(130, 100), Width = 105, Height = 32 };
            btnLoanDelete = new Button { Text = "Sil", Location = new Point(245, 100), Width = 105, Height = 32 };

            panelLoans.Controls.AddRange(new Control[]
            {
                cmbLoanBook, cmbLoanMember, dtpLoanDate, dtpDueDate,
                chkReturned, dtpReturnDate, btnLoanAdd, btnLoanUpdate, btnLoanDelete
            });

            dgvLoans = CreateDataGridView();
            pageLoans.Controls.Add(dgvLoans);
            pageLoans.Controls.Add(panelLoans);

            tabControl.Dock = DockStyle.Fill;
            tabControl.TabPages.AddRange(new TabPage[] { pageAuthors, pageBooks, pageMembers, pageLoans });

            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 601);
            Controls.Add(tabControl);
            Font = new Font("Segoe UI", 9.5F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LibraryApp - Kitabxana İdarəetmə Sistemi";
        }

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
        }
    }
}
