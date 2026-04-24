namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            BookNameTxt = new TextBox();
            UpdateBookBt = new Button();
            ClearBookBt = new Button();
            AddBookBt = new Button();
            DeleteBookBt = new Button();
            BookDGV = new DataGridView();
            SearchBookTxt = new TextBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            BookID = new TextBox();
            label2 = new Label();
            label1 = new Label();
            Search = new Label();
            tabPage2 = new TabPage();
            label5 = new Label();
            SearchMbTxt = new TextBox();
            label3 = new Label();
            MemberID = new TextBox();
            MbDGV = new DataGridView();
            ClearMbBt = new Button();
            UpdateMbBt = new Button();
            DeleteMdBt = new Button();
            AddMbBt = new Button();
            Email = new Label();
            Phone = new Label();
            MemberName = new Label();
            EmailTxt = new TextBox();
            PhoneTxt = new TextBox();
            MbNameTxt = new TextBox();
            tabPage3 = new TabPage();
            BorrowID = new TextBox();
            label4 = new Label();
            DGVBorrow = new DataGridView();
            ReturnBookBt = new Button();
            BorrowBookBt = new Button();
            ReturnDateLable = new Label();
            BorrowDateLable = new Label();
            SelectMbLable = new Label();
            SelectBookLable = new Label();
            ReturnDate = new DateTimePicker();
            BorrowDate = new DateTimePicker();
            SelectMb = new ComboBox();
            SelectBook = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)BookDGV).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MbDGV).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGVBorrow).BeginInit();
            SuspendLayout();
            // 
            // BookNameTxt
            // 
            BookNameTxt.BorderStyle = BorderStyle.FixedSingle;
            BookNameTxt.Font = new Font("Segoe UI", 10.125F);
            BookNameTxt.Location = new Point(247, 33);
            BookNameTxt.Name = "BookNameTxt";
            BookNameTxt.Size = new Size(342, 43);
            BookNameTxt.TabIndex = 0;
            // 
            // UpdateBookBt
            // 
            UpdateBookBt.BackColor = Color.FromArgb(255, 128, 0);
            UpdateBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            UpdateBookBt.ForeColor = Color.White;
            UpdateBookBt.Location = new Point(9, 433);
            UpdateBookBt.Name = "UpdateBookBt";
            UpdateBookBt.Size = new Size(218, 110);
            UpdateBookBt.TabIndex = 2;
            UpdateBookBt.Text = "Update";
            UpdateBookBt.UseVisualStyleBackColor = false;
            UpdateBookBt.Click += UpdateBookBt_Click;
            // 
            // ClearBookBt
            // 
            ClearBookBt.BackColor = Color.Gray;
            ClearBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ClearBookBt.ForeColor = Color.White;
            ClearBookBt.Location = new Point(9, 665);
            ClearBookBt.Name = "ClearBookBt";
            ClearBookBt.Size = new Size(218, 110);
            ClearBookBt.TabIndex = 3;
            ClearBookBt.Text = "Clear";
            ClearBookBt.UseVisualStyleBackColor = false;
            ClearBookBt.Click += ClearBookBt_Click;
            // 
            // AddBookBt
            // 
            AddBookBt.BackColor = Color.Lime;
            AddBookBt.FlatStyle = FlatStyle.Flat;
            AddBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AddBookBt.ForeColor = Color.White;
            AddBookBt.Location = new Point(9, 317);
            AddBookBt.Name = "AddBookBt";
            AddBookBt.Size = new Size(218, 110);
            AddBookBt.TabIndex = 4;
            AddBookBt.Text = "Add";
            AddBookBt.UseVisualStyleBackColor = false;
            AddBookBt.Click += AddBookBt_Click;
            // 
            // DeleteBookBt
            // 
            DeleteBookBt.BackColor = Color.Red;
            DeleteBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DeleteBookBt.ForeColor = Color.White;
            DeleteBookBt.Location = new Point(9, 549);
            DeleteBookBt.Name = "DeleteBookBt";
            DeleteBookBt.Size = new Size(218, 110);
            DeleteBookBt.TabIndex = 5;
            DeleteBookBt.Text = "Delete";
            DeleteBookBt.UseVisualStyleBackColor = false;
            DeleteBookBt.Click += DeleteBookBt_Click;
            // 
            // BookDGV
            // 
            BookDGV.AllowUserToAddRows = false;
            BookDGV.AllowUserToDeleteRows = false;
            dataGridViewCellStyle10.BackColor = Color.WhiteSmoke;
            BookDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            BookDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BookDGV.BackgroundColor = Color.White;
            BookDGV.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            BookDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            BookDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Window;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            BookDGV.DefaultCellStyle = dataGridViewCellStyle12;
            BookDGV.Location = new Point(704, 21);
            BookDGV.MultiSelect = false;
            BookDGV.Name = "BookDGV";
            BookDGV.ReadOnly = true;
            BookDGV.RowHeadersVisible = false;
            BookDGV.RowHeadersWidth = 82;
            BookDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BookDGV.Size = new Size(735, 472);
            BookDGV.TabIndex = 6;
            BookDGV.CellClick += BookDGV_CellClick;
            // 
            // SearchBookTxt
            // 
            SearchBookTxt.BorderStyle = BorderStyle.FixedSingle;
            SearchBookTxt.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SearchBookTxt.Location = new Point(878, 520);
            SearchBookTxt.Name = "SearchBookTxt";
            SearchBookTxt.Size = new Size(342, 43);
            SearchBookTxt.TabIndex = 7;
            SearchBookTxt.TextChanged += SearchBookTxt_TextChanged;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(20, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1520, 878);
            tabControl1.TabIndex = 8;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(224, 224, 224);
            tabPage1.Controls.Add(BookID);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(Search);
            tabPage1.Controls.Add(AddBookBt);
            tabPage1.Controls.Add(BookDGV);
            tabPage1.Controls.Add(SearchBookTxt);
            tabPage1.Controls.Add(UpdateBookBt);
            tabPage1.Controls.Add(DeleteBookBt);
            tabPage1.Controls.Add(BookNameTxt);
            tabPage1.Controls.Add(ClearBookBt);
            tabPage1.Location = new Point(8, 64);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1504, 806);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Books";
            // 
            // BookID
            // 
            BookID.BorderStyle = BorderStyle.FixedSingle;
            BookID.Font = new Font("Segoe UI", 10.125F);
            BookID.Location = new Point(247, 102);
            BookID.Name = "BookID";
            BookID.Size = new Size(342, 43);
            BookID.TabIndex = 11;
            BookID.KeyPress += BookID_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 10.875F);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(41, 102);
            label2.Name = "label2";
            label2.Size = new Size(118, 40);
            label2.TabIndex = 10;
            label2.Text = "Book ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 10.875F);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(41, 41);
            label1.Name = "label1";
            label1.Size = new Size(167, 40);
            label1.TabIndex = 9;
            label1.Text = "Book Name";
            // 
            // Search
            // 
            Search.AutoSize = true;
            Search.FlatStyle = FlatStyle.Flat;
            Search.Font = new Font("Segoe UI", 10.875F);
            Search.ForeColor = SystemColors.ActiveCaptionText;
            Search.Location = new Point(738, 520);
            Search.Name = "Search";
            Search.Size = new Size(101, 40);
            Search.TabIndex = 8;
            Search.Text = "Search";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(224, 224, 224);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(SearchMbTxt);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(MemberID);
            tabPage2.Controls.Add(MbDGV);
            tabPage2.Controls.Add(ClearMbBt);
            tabPage2.Controls.Add(UpdateMbBt);
            tabPage2.Controls.Add(DeleteMdBt);
            tabPage2.Controls.Add(AddMbBt);
            tabPage2.Controls.Add(Email);
            tabPage2.Controls.Add(Phone);
            tabPage2.Controls.Add(MemberName);
            tabPage2.Controls.Add(EmailTxt);
            tabPage2.Controls.Add(PhoneTxt);
            tabPage2.Controls.Add(MbNameTxt);
            tabPage2.ForeColor = Color.Black;
            tabPage2.Location = new Point(8, 64);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1504, 806);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Members";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.Flat;
            label5.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(737, 492);
            label5.Name = "label5";
            label5.Size = new Size(101, 40);
            label5.TabIndex = 14;
            label5.Text = "Search";
            // 
            // SearchMbTxt
            // 
            SearchMbTxt.BorderStyle = BorderStyle.FixedSingle;
            SearchMbTxt.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SearchMbTxt.Location = new Point(866, 492);
            SearchMbTxt.Name = "SearchMbTxt";
            SearchMbTxt.Size = new Size(380, 43);
            SearchMbTxt.TabIndex = 13;
            SearchMbTxt.TextChanged += SearchMbTxt_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 10.875F);
            label3.Location = new Point(42, 218);
            label3.Name = "label3";
            label3.Size = new Size(161, 40);
            label3.TabIndex = 12;
            label3.Text = "Member ID";
            // 
            // MemberID
            // 
            MemberID.BorderStyle = BorderStyle.FixedSingle;
            MemberID.Font = new Font("Segoe UI", 10.125F);
            MemberID.Location = new Point(244, 218);
            MemberID.Name = "MemberID";
            MemberID.Size = new Size(266, 43);
            MemberID.TabIndex = 11;
            // 
            // MbDGV
            // 
            MbDGV.AllowUserToAddRows = false;
            MbDGV.AllowUserToDeleteRows = false;
            dataGridViewCellStyle13.BackColor = Color.WhiteSmoke;
            MbDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            MbDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MbDGV.BackgroundColor = Color.White;
            MbDGV.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = Color.White;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            MbDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            MbDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = SystemColors.Window;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            MbDGV.DefaultCellStyle = dataGridViewCellStyle15;
            MbDGV.Location = new Point(737, 19);
            MbDGV.MultiSelect = false;
            MbDGV.Name = "MbDGV";
            MbDGV.ReadOnly = true;
            MbDGV.RowHeadersVisible = false;
            MbDGV.RowHeadersWidth = 82;
            MbDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            MbDGV.Size = new Size(611, 397);
            MbDGV.TabIndex = 10;
            MbDGV.CellClick += MbDGV_CellClick;
            // 
            // ClearMbBt
            // 
            ClearMbBt.BackColor = Color.Gray;
            ClearMbBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ClearMbBt.ForeColor = Color.White;
            ClearMbBt.Location = new Point(17, 666);
            ClearMbBt.Name = "ClearMbBt";
            ClearMbBt.Size = new Size(214, 102);
            ClearMbBt.TabIndex = 9;
            ClearMbBt.Text = "Clear";
            ClearMbBt.UseVisualStyleBackColor = false;
            ClearMbBt.Click += ClearMbBt_Click;
            // 
            // UpdateMbBt
            // 
            UpdateMbBt.BackColor = Color.FromArgb(255, 128, 0);
            UpdateMbBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            UpdateMbBt.ForeColor = Color.White;
            UpdateMbBt.Location = new Point(17, 450);
            UpdateMbBt.Name = "UpdateMbBt";
            UpdateMbBt.Size = new Size(214, 102);
            UpdateMbBt.TabIndex = 8;
            UpdateMbBt.Text = "Update";
            UpdateMbBt.UseVisualStyleBackColor = false;
            UpdateMbBt.Click += UpdateMbBt_Click;
            // 
            // DeleteMdBt
            // 
            DeleteMdBt.BackColor = Color.Red;
            DeleteMdBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DeleteMdBt.ForeColor = Color.White;
            DeleteMdBt.Location = new Point(17, 558);
            DeleteMdBt.Name = "DeleteMdBt";
            DeleteMdBt.Size = new Size(214, 102);
            DeleteMdBt.TabIndex = 7;
            DeleteMdBt.Text = "Delete";
            DeleteMdBt.UseVisualStyleBackColor = false;
            DeleteMdBt.Click += DeleteMdBt_Click;
            // 
            // AddMbBt
            // 
            AddMbBt.BackColor = Color.Lime;
            AddMbBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AddMbBt.ForeColor = Color.White;
            AddMbBt.Location = new Point(17, 342);
            AddMbBt.Name = "AddMbBt";
            AddMbBt.Size = new Size(214, 102);
            AddMbBt.TabIndex = 6;
            AddMbBt.Text = "Add";
            AddMbBt.UseVisualStyleBackColor = false;
            AddMbBt.Click += AddMbBt_Click;
            // 
            // Email
            // 
            Email.AutoSize = true;
            Email.FlatStyle = FlatStyle.Flat;
            Email.Font = new Font("Segoe UI", 10.875F);
            Email.Location = new Point(77, 162);
            Email.Name = "Email";
            Email.Size = new Size(86, 40);
            Email.TabIndex = 5;
            Email.Text = "Email";
            // 
            // Phone
            // 
            Phone.AutoSize = true;
            Phone.FlatStyle = FlatStyle.Flat;
            Phone.Font = new Font("Segoe UI", 10.875F);
            Phone.Location = new Point(77, 98);
            Phone.Name = "Phone";
            Phone.Size = new Size(97, 40);
            Phone.TabIndex = 4;
            Phone.Text = "Phone";
            // 
            // MemberName
            // 
            MemberName.AutoSize = true;
            MemberName.FlatStyle = FlatStyle.Flat;
            MemberName.Font = new Font("Segoe UI", 10.875F);
            MemberName.Location = new Point(17, 39);
            MemberName.Name = "MemberName";
            MemberName.Size = new Size(210, 40);
            MemberName.TabIndex = 3;
            MemberName.Text = "Member Name";
            // 
            // EmailTxt
            // 
            EmailTxt.BorderStyle = BorderStyle.FixedSingle;
            EmailTxt.Font = new Font("Segoe UI", 10.125F);
            EmailTxt.Location = new Point(244, 162);
            EmailTxt.Name = "EmailTxt";
            EmailTxt.Size = new Size(266, 43);
            EmailTxt.TabIndex = 2;
            // 
            // PhoneTxt
            // 
            PhoneTxt.BorderStyle = BorderStyle.FixedSingle;
            PhoneTxt.Font = new Font("Segoe UI", 10.125F);
            PhoneTxt.Location = new Point(244, 98);
            PhoneTxt.Name = "PhoneTxt";
            PhoneTxt.Size = new Size(266, 43);
            PhoneTxt.TabIndex = 1;
            // 
            // MbNameTxt
            // 
            MbNameTxt.BorderStyle = BorderStyle.FixedSingle;
            MbNameTxt.Font = new Font("Segoe UI", 10.125F);
            MbNameTxt.Location = new Point(244, 36);
            MbNameTxt.Name = "MbNameTxt";
            MbNameTxt.Size = new Size(277, 43);
            MbNameTxt.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(224, 224, 224);
            tabPage3.Controls.Add(BorrowID);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(DGVBorrow);
            tabPage3.Controls.Add(ReturnBookBt);
            tabPage3.Controls.Add(BorrowBookBt);
            tabPage3.Controls.Add(ReturnDateLable);
            tabPage3.Controls.Add(BorrowDateLable);
            tabPage3.Controls.Add(SelectMbLable);
            tabPage3.Controls.Add(SelectBookLable);
            tabPage3.Controls.Add(ReturnDate);
            tabPage3.Controls.Add(BorrowDate);
            tabPage3.Controls.Add(SelectMb);
            tabPage3.Controls.Add(SelectBook);
            tabPage3.Location = new Point(8, 64);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1504, 806);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Borrow & Return";
            // 
            // BorrowID
            // 
            BorrowID.BorderStyle = BorderStyle.FixedSingle;
            BorrowID.Font = new Font("Segoe UI", 10.125F);
            BorrowID.Location = new Point(276, 167);
            BorrowID.Name = "BorrowID";
            BorrowID.Size = new Size(400, 43);
            BorrowID.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 10.875F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(33, 170);
            label4.Name = "label4";
            label4.Size = new Size(145, 40);
            label4.TabIndex = 11;
            label4.Text = "Borrow ID";
            // 
            // DGVBorrow
            // 
            DGVBorrow.AllowUserToAddRows = false;
            DGVBorrow.AllowUserToDeleteRows = false;
            dataGridViewCellStyle16.BackColor = Color.WhiteSmoke;
            DGVBorrow.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            DGVBorrow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVBorrow.BackgroundColor = Color.White;
            DGVBorrow.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            DGVBorrow.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            DGVBorrow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = SystemColors.Window;
            dataGridViewCellStyle18.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle18.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle18.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            DGVBorrow.DefaultCellStyle = dataGridViewCellStyle18;
            DGVBorrow.Location = new Point(851, 17);
            DGVBorrow.MultiSelect = false;
            DGVBorrow.Name = "DGVBorrow";
            DGVBorrow.ReadOnly = true;
            DGVBorrow.RowHeadersVisible = false;
            DGVBorrow.RowHeadersWidth = 82;
            DGVBorrow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVBorrow.Size = new Size(585, 365);
            DGVBorrow.TabIndex = 10;
            // 
            // ReturnBookBt
            // 
            ReturnBookBt.BackColor = Color.FromArgb(128, 255, 255);
            ReturnBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReturnBookBt.ForeColor = Color.White;
            ReturnBookBt.Location = new Point(19, 577);
            ReturnBookBt.Name = "ReturnBookBt";
            ReturnBookBt.Size = new Size(231, 108);
            ReturnBookBt.TabIndex = 9;
            ReturnBookBt.Text = "Return Book";
            ReturnBookBt.UseVisualStyleBackColor = false;
            ReturnBookBt.Click += ReturnBookBt_Click;
            // 
            // BorrowBookBt
            // 
            BorrowBookBt.BackColor = Color.Lime;
            BorrowBookBt.FlatStyle = FlatStyle.Flat;
            BorrowBookBt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BorrowBookBt.ForeColor = Color.White;
            BorrowBookBt.Location = new Point(19, 453);
            BorrowBookBt.Name = "BorrowBookBt";
            BorrowBookBt.Size = new Size(231, 108);
            BorrowBookBt.TabIndex = 8;
            BorrowBookBt.Text = "Borrow Book";
            BorrowBookBt.UseVisualStyleBackColor = false;
            BorrowBookBt.Click += BorrowBookBt_Click;
            // 
            // ReturnDateLable
            // 
            ReturnDateLable.AutoSize = true;
            ReturnDateLable.BackColor = Color.Transparent;
            ReturnDateLable.FlatStyle = FlatStyle.Flat;
            ReturnDateLable.Font = new Font("Segoe UI", 10.875F);
            ReturnDateLable.Location = new Point(19, 342);
            ReturnDateLable.Name = "ReturnDateLable";
            ReturnDateLable.Size = new Size(168, 40);
            ReturnDateLable.TabIndex = 7;
            ReturnDateLable.Text = "Return Date";
            // 
            // BorrowDateLable
            // 
            BorrowDateLable.AutoSize = true;
            BorrowDateLable.BackColor = Color.Transparent;
            BorrowDateLable.FlatStyle = FlatStyle.Flat;
            BorrowDateLable.Font = new Font("Segoe UI", 10.875F);
            BorrowDateLable.Location = new Point(19, 259);
            BorrowDateLable.Name = "BorrowDateLable";
            BorrowDateLable.Size = new Size(177, 40);
            BorrowDateLable.TabIndex = 6;
            BorrowDateLable.Text = "Borrow Date";
            // 
            // SelectMbLable
            // 
            SelectMbLable.AutoSize = true;
            SelectMbLable.BackColor = Color.Transparent;
            SelectMbLable.FlatStyle = FlatStyle.Flat;
            SelectMbLable.Font = new Font("Segoe UI", 10.875F);
            SelectMbLable.ForeColor = Color.Black;
            SelectMbLable.Location = new Point(9, 88);
            SelectMbLable.Name = "SelectMbLable";
            SelectMbLable.Size = new Size(208, 40);
            SelectMbLable.TabIndex = 5;
            SelectMbLable.Text = "Select Member";
            // 
            // SelectBookLable
            // 
            SelectBookLable.AutoSize = true;
            SelectBookLable.BackColor = Color.Transparent;
            SelectBookLable.FlatStyle = FlatStyle.Flat;
            SelectBookLable.Font = new Font("Segoe UI", 10.875F);
            SelectBookLable.ForeColor = Color.Black;
            SelectBookLable.Location = new Point(33, 29);
            SelectBookLable.Name = "SelectBookLable";
            SelectBookLable.Size = new Size(165, 40);
            SelectBookLable.TabIndex = 4;
            SelectBookLable.Text = "Select Book";
            // 
            // ReturnDate
            // 
            ReturnDate.Location = new Point(213, 343);
            ReturnDate.Name = "ReturnDate";
            ReturnDate.Size = new Size(400, 57);
            ReturnDate.TabIndex = 3;
            // 
            // BorrowDate
            // 
            BorrowDate.Location = new Point(213, 259);
            BorrowDate.Name = "BorrowDate";
            BorrowDate.Size = new Size(400, 57);
            BorrowDate.TabIndex = 2;
            // 
            // SelectMb
            // 
            SelectMb.Font = new Font("Segoe UI", 10.125F);
            SelectMb.FormattingEnabled = true;
            SelectMb.Location = new Point(276, 87);
            SelectMb.Name = "SelectMb";
            SelectMb.Size = new Size(412, 45);
            SelectMb.TabIndex = 1;
            // 
            // SelectBook
            // 
            SelectBook.Font = new Font("Segoe UI", 10.125F);
            SelectBook.FormattingEnabled = true;
            SelectBook.Location = new Point(276, 29);
            SelectBook.Name = "SelectBook";
            SelectBook.Size = new Size(400, 45);
            SelectBook.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1542, 895);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)BookDGV).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MbDGV).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGVBorrow).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox BookNameTxt;
        private Button UpdateBookBt;
        private Button ClearBookBt;
        private Button AddBookBt;
        private Button DeleteBookBt;
        private DataGridView BookDGV;
        private TextBox SearchBookTxt;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Label Search;
        private Label Email;
        private Label Phone;
        private Label MemberName;
        private TextBox EmailTxt;
        private TextBox PhoneTxt;
        private TextBox MbNameTxt;
        private DataGridView MbDGV;
        private Button ClearMbBt;
        private Button UpdateMbBt;
        private Button DeleteMdBt;
        private Button AddMbBt;
        private ComboBox SelectMb;
        private ComboBox SelectBook;
        private Button ReturnBookBt;
        private Button BorrowBookBt;
        private Label ReturnDateLable;
        private Label BorrowDateLable;
        private Label SelectMbLable;
        private Label SelectBookLable;
        private DateTimePicker ReturnDate;
        private DateTimePicker BorrowDate;
        private DataGridView DGVBorrow;
        private Label label1;
        private Label label3;
        private TextBox MemberID;
        private TextBox BorrowID;
        private Label label4;
        private TextBox BookID;
        private Label label2;
        private Label label5;
        private TextBox SearchMbTxt;
    }
}
