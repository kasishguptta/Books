using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Books.Pages
{
    public class Index2Model : PageModel
    {
        [BindProperty]
        public List<int> SelectedBookIds { get; set; } = new List<int>();

        public void OnGet()
        {
        }
    }
}
