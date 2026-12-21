using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;
using System.Net;
using System.Reflection;
using Microsoft.Data.SqlClient;


namespace Books.Pages
{
    public class Book2Model : PageModel
    {
            private readonly IConfiguration _configuration;

            public Book2Model(IConfiguration configuration)
            {
                _configuration = configuration;
            }
            [BindProperty]
            public int ID { get; set; }

            [BindProperty]
            public string CustNm { get; set; } = "";

            [BindProperty]
            public string Gender { get; set; } = "";

            [BindProperty]
            public string Book { get; set; } = "";

            [BindProperty]
            public int Total { get; set; }


            public string Message { get; set; } = "";

            public void OnGet()
        {

        }
        public void OnPost()
        {
            string? connectionString =
                HttpContext.Session.GetString("BooksConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                Message = "Session Connection String Not Found!";
                return;
            }

            Message = "Connection String Found Successfully!";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"INSERT INTO Book
                (ID, CustName, Gender, BookOrd, BillTot)
                VALUES
                (@ID, @CustName, @Gender, @BookOrd, @BillTot)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@CustName", CustNm);
                        cmd.Parameters.AddWithValue("@Gender", Gender);
                        cmd.Parameters.AddWithValue("@BookOrd", Book);
                        cmd.Parameters.AddWithValue("@BillTot", Total);

                        cmd.ExecuteNonQuery();

                        Message = "Bookorder Saved Successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = "Error: " + ex.Message;
            }
        }

    }
}
