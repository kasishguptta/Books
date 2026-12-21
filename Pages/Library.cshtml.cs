using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Books.Pages
{
    public class LibraryModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public LibraryModel(IConfiguration configuration)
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

        public DataTable Book2 { get; set; } = new DataTable();

        public void OnGet()
        {
            string? connectionString =
                HttpContext.Session.GetString("BooksConnectionString"); // 10/12/26

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Book ORDER BY ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(Book2);
                    }
                }
            }

            //            return Page();
        }

        //public IActionResult OnPost()
        //{

        //}
        // Delete student
        public IActionResult OnPostDelete(int No)
        {
            string? connectionString =
                HttpContext.Session.GetString("BooksConnectionString"); // 10/12/26

            if (string.IsNullOrEmpty(connectionString))
            {
                return RedirectToPage("/Connection");
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                    "DELETE FROM Book WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Library");
        }

    }
}
