using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Books.Pages
{
    public class ConnectionModel : PageModel
    {

        [BindProperty]
        public string ServerName { get; set; } = "";

        [BindProperty]
        public string DatabaseName { get; set; } = "";

        public string Message { get; set; } = "";

        private string CreateConnectionString()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder();

            builder.DataSource = ServerName;
            builder.InitialCatalog = DatabaseName;
            builder.IntegratedSecurity = true;
            builder.TrustServerCertificate = true;
            builder.ConnectTimeout = 5;

            return builder.ConnectionString;
        }


        public void OnGet()
        {
            ServerName =
                HttpContext.Session.GetString("BooksServer") ?? "";

            DatabaseName =
                HttpContext.Session.GetString("BooksDatabase") ?? "";
        }
        public void OnPostTest()
        {
            try
            {
                string cs = CreateConnectionString();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    Message = "Database Connected Successfully!";
                }
            }
            catch (Exception ex)
            {
                Message = "Connection Failed: " + ex.Message;
            }
        }
        public IActionResult OnPostSave()
        {
            try
            {
                string cs = CreateConnectionString();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                }

                // Save connection string in Session
                HttpContext.Session.SetString(
                    "BooksConnectionString", cs);

                HttpContext.Session.SetString(
                    "BooksServer", ServerName);

                HttpContext.Session.SetString(
                    "BooksDatabase", DatabaseName);

                TempData["Message"] =
                    "Books Database Connection Saved Successfully!";

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Message = "Connection Failed: " + ex.Message;
                return Page();
            }
        }

    }
}