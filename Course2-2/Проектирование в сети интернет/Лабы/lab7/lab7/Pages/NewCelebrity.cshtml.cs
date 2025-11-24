using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab7.Pages
{
    public class NewCelebrityModel : PageModel
    {
        public Celebrity celebrity;
        public NewCelebrityModel() {
            celebrity = new Celebrity();
        }
    }
}
