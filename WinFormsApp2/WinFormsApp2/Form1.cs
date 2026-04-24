using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Windows.Forms;
namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=ZIAD\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"); public Form1()

        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBooksData();
            LoadMembersData();
            FillCombos();
            try
            {
                // ملء قائمة الكتب في التاب التالت
                SqlDataAdapter daBooks = new SqlDataAdapter("SELECT BookID, BookName FROM Books", con);
                DataTable dtBooks = new DataTable();
                daBooks.Fill(dtBooks);
                SelectBook.DataSource = dtBooks;
                SelectBook.DisplayMember = "BookName";
                SelectBook.ValueMember = "BookID";

                // ملء قائمة الأعضاء في التاب التالت
                SqlDataAdapter daMembers = new SqlDataAdapter("SELECT MemberID, MbName FROM Members", con);
                DataTable dtMembers = new DataTable();
                daMembers.Fill(dtMembers);
                SelectMb.DataSource = dtMembers;
                SelectMb.DisplayMember = "MbName";
                SelectMb.ValueMember = "MemberID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }

        void FillCombos()
        {
            try
            {
                con.Open();
                // بنجيب الكتب
                SqlDataAdapter daBooks = new SqlDataAdapter("SELECT BookID, BookName FROM Books", con);
                DataTable dtBooks = new DataTable();
                daBooks.Fill(dtBooks);
                SelectBook.DataSource = dtBooks;
                SelectBook.DisplayMember = "BookName"; // اللي هيظهر لليوزر
                SelectBook.ValueMember = "BookID";    // اللي هيتخزن في الداتابيز

                // بنجيب الأعضاء
                SqlDataAdapter daMembers = new SqlDataAdapter("SELECT MemberID, MbName FROM Members", con);
                DataTable dtMembers = new DataTable();
                daMembers.Fill(dtMembers);
                SelectMb.DataSource = dtMembers;
                SelectMb.DisplayMember = "MbName";
                SelectMb.ValueMember = "MemberID";
                con.Close();
            }
            catch (Exception ex) { if (con.State == ConnectionState.Open) con.Close(); }
        }
        void LoadBorrowingData()
        {
            // جملة سحرية بتربط التلات جداول ببعض عشان تظهر الأسماء
            string query = @"SELECT B.BorrowID, Bk.BookName, M.MbName, B.BorrowDate, B.ReturnDate 
                     FROM Borrowing B 
                     JOIN Books Bk ON B.BookID = Bk.BookID 
                     JOIN Members M ON B.MemberID = M.MemberID";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DGVBorrow.DataSource = dt;
        }
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//


        void LoadBooksData()
        {
            try
            {
                // بنفتح كونكشن جديد عشان نجيب الداتا
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Books", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                BookDGV.DataSource = dt; // هنا بنقول للجدول "حدث بياناتك"
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }
        }

        void LoadMembersData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Members", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            MbDGV.DataSource = dt; // تأكد إن ده اسم الجدول في التاب التانية
        }
        private void AddBookBt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(BookID.Text) || string.IsNullOrEmpty(BookNameTxt.Text))
            {
                MessageBox.Show("ID!");
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(BookID.Text) || string.IsNullOrEmpty(BookNameTxt.Text))
                {
                    MessageBox.Show("Write the ID and Name  !");
                    return;
                }

                con.Open();

                // عدلنا الأمر عشان ياخد العمودين (BookID و BookName)
                string query = "INSERT INTO Books (BookID, BookName) VALUES (@id, @name)";
                SqlCommand cmd = new SqlCommand(query, con);

                // بنحول النص لرقم عشان الـ SQL يقبله في الـ ID
                cmd.Parameters.AddWithValue("@id", int.Parse(BookID.Text));
                cmd.Parameters.AddWithValue("@name", BookNameTxt.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Added! " + BookID.Text + " successfully! ✅");

                LoadBooksData(); // تحديث الجدول عشان تشوف السطر الجديد

                BookID.Clear();
                BookNameTxt.Clear();
                FillCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }

        }
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//
        //------------------------------------------------------------------------------------//

        private void SearchBookTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                // بنستخدم LIKE عشان يجيب أي كتاب فيه الحروف اللي كتبناها
                string query = "SELECT * FROM Books WHERE BookName LIKE '%" + SearchBookTxt.Text + "%' OR BookID LIKE '%" + SearchBookTxt.Text + "%'";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                BookDGV.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void DeleteBookBt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(BookID.Text))
            {
                MessageBox.Show("Write the ID of the book you want to delete!");
                return;
            }

            try
            {
                // بنسأل اليوزر الأول عشان ميمسحش حاجة غلط
                var result = MessageBox.Show("Are you sure you want to delete this book?", "Deleted", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    con.Open();
                    string query = "DELETE FROM Books WHERE BookID = @id";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", int.Parse(BookID.Text));

                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Book deleted successfully! 🗑️");

                    // تحديث الجدول وتنضيف الخانات
                    LoadBooksData();
                    BookID.Clear();
                    BookNameTxt.Clear();
                    FillCombos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void ClearBookBt_Click(object sender, EventArgs e)
        {
            // بنفضي التيكست بوكس بالأسامي اللي إنت مسميها
            BookID.Clear();
            BookNameTxt.Clear();

            // بنخلي الماوس يروح يقف عند خانة الـ ID لوحده
            BookID.Focus();
        }

        private void UpdateBookBt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(BookID.Text) || string.IsNullOrEmpty(BookNameTxt.Text))
            {
                MessageBox.Show("Write the ID and the new name to update!");
                return;
            }

            try
            {
                con.Open();
                string query = "UPDATE Books SET BookName = @name WHERE BookID = @id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(BookID.Text));
                cmd.Parameters.AddWithValue("@name", BookNameTxt.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Data updated successfully! ✨");

                // تحديث الجدول
                LoadBooksData();
                FillCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void BookDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = BookDGV.Rows[e.RowIndex];
                BookID.Text = row.Cells["BookID"].Value.ToString();
                BookNameTxt.Text = row.Cells["BookName"].Value.ToString();


            }
        }

        private void BookID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }





        //-----------------------------------------------------------------------------------------------------//
        //-----------------------------------------------------------------------------------------------------//
        //-----------------------------------------------------------------------------------------------------//
        //-----------------------------------------------------------------------------------------------------//
        //-----------------------------------------------------------------------------------------------------//
        private void AddMbBt_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO Members (MemberID, MbName, Phone, Email) VALUES (@id, @name, @phone, @email)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", int.Parse(MemberID.Text));
                cmd.Parameters.AddWithValue("@name", MbNameTxt.Text);
                cmd.Parameters.AddWithValue("@phone", PhoneTxt.Text);
                cmd.Parameters.AddWithValue("@email", EmailTxt.Text);

                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Welcome! 👤");
                LoadMembersData(); // ميثود التحديث
                FillCombos();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); con.Close(); }
        }

        private void SearchMbTxt_TextChanged(object sender, EventArgs e)
        {
            con.Open();
            string query = "SELECT * FROM Members WHERE MbName LIKE '%" + SearchMbTxt.Text + "%' OR Phone LIKE '%" + SearchMbTxt.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            MbDGV.DataSource = dt;
            con.Close();
        }

        private void ClearMbBt_Click(object sender, EventArgs e)
        {
            MemberID.Clear();
            MbNameTxt.Clear();
            PhoneTxt.Clear();
            EmailTxt.Clear();
            MemberID.Focus();
        }

        private void UpdateMbBt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MemberID.Text)) { MessageBox.Show("Write the Member ID first!"); return; }

            try
            {
                con.Open();
                // بنعدل كله ماعدا الـ ID لأنه المفتاح بتاعنا
                string query = "UPDATE Members SET MbName = @name, Phone = @phone, Email = @email WHERE MemberID = @id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(MemberID.Text));
                cmd.Parameters.AddWithValue("@name", MbNameTxt.Text);
                cmd.Parameters.AddWithValue("@phone", PhoneTxt.Text);
                cmd.Parameters.AddWithValue("@email", EmailTxt.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("updated successfully! ✨");
                LoadMembersData(); // تحديث الجدول في التاب التانية
                FillCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void DeleteMdBt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MemberID.Text)) { MessageBox.Show("Write the Member ID first!"); return; }

            var result = MessageBox.Show("Are you sure you want to delete this member?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    con.Open();
                    string query = "DELETE FROM Members WHERE MemberID = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", int.Parse(MemberID.Text));
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("deleted successfully! 🗑");
                    LoadMembersData();
                    FillCombos();
                    // نمسح الخانات بعد الحذف
                    MemberID.Clear(); MbNameTxt.Clear(); PhoneTxt.Clear(); EmailTxt.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    if (con.State == ConnectionState.Open) con.Close();
                }
            }
        }

        private void MbDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = MbDGV.Rows[e.RowIndex];
                MemberID.Text = row.Cells["MemberID"].Value.ToString();
                MbNameTxt.Text = row.Cells["MbName"].Value.ToString();
                PhoneTxt.Text = row.Cells["Phone"].Value.ToString();
                EmailTxt.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void BorrowBookBt_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO Borrowing (BookID, MemberID, BorrowDate, ReturnDate) VALUES (@bid, @mid, @bdate, @rdate)";
                SqlCommand cmd = new SqlCommand(query, con);

                // بناخد الـ ValueMember اللي هو الـ ID الحقيقي
                cmd.Parameters.AddWithValue("@bid", SelectBook.SelectedValue);
                cmd.Parameters.AddWithValue("@mid", SelectMb.SelectedValue);
                cmd.Parameters.AddWithValue("@bdate", BorrowDate.Value.Date);
                cmd.Parameters.AddWithValue("@rdate", ReturnDate.Value.Date);

                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Borrowed successfully! 📖✅");
                LoadBorrowingData(); // تحديث الجدول
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); con.Close(); }
        }

        private void ReturnBookBt_Click(object sender, EventArgs e)
        {
            // هنا بنمسح بناءً على الـ ID بتاع العملية اللي اليوزر داس عليها في الجدول
            if (DGVBorrow.CurrentRow != null)
            {
                string borrowID = DGVBorrow.CurrentRow.Cells["BorrowID"].Value.ToString();
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Borrowing WHERE BorrowID = @id", con);
                    cmd.Parameters.AddWithValue("@id", borrowID);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Returned successfully! 🔙");
                    LoadBorrowingData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); con.Close(); }
            }
        }
    }
}
