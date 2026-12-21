using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Books.Pages
{
    public class EditBookModel : PageModel
    {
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

        public IActionResult OnGet(int ID)
        {
            string? connectionString =
                HttpContext.Session.GetString(
                    "BooksConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return RedirectToPage("/Connection");
            }

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                    "SELECT * FROM Book WHERE ID = @ID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ID = Convert.ToInt32(reader["ID"]);
                            CustNm = reader["CustName"].ToString() ?? "";
                            Gender = reader["Gender"].ToString() ?? "";
                            Book = reader["BookOrd"].ToString() ?? "";
                            Total = Convert.ToInt32(reader["BillTot"]);
                        }
                        else
                        {
                            return NotFound();
                        }
                    }
                }
            }

            return Page();
        }

        // UPDATE CUSTOMER DETAILS
        public IActionResult OnPost(int ID)
        {
            string? connectionString =
                HttpContext.Session.GetString(
                    "BooksConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return RedirectToPage("/Connection");
            }

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Book SET
                    CustName = @CustName,
                    Gender = @Gender,
                    BookOrd = @BookOrd,
                    BillTot = @BillTot
                    WHERE ID = @ID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@CustName", CustNm);
                    cmd.Parameters.AddWithValue("@Gender", Gender);
                    cmd.Parameters.AddWithValue("@BookOrd", Book);
                    cmd.Parameters.AddWithValue("@BillTot", Total);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Library");
        }

    }
}
