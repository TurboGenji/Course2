using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DAL_Celebrity_MSSQL;

namespace lab7.Pages
{
    public class CelebrityModel : PageModel
    {
        public Celebrity celebrity;
        private readonly IRepository _repository;
        public CelebrityModel(IRepository repository)
        {
            _repository = repository;
        }
        public void OnGet(int id)
        {
            celebrity = _repository.GetCelebrityById(id);
        }
    }
}
