using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace lab7
{
    public class indexModel : PageModel
    {
        private readonly IRepository _repository;
        public List<Celebrity> celebrities;
        public indexModel(IRepository repository)
        {
            _repository = repository;
            celebrities = _repository.GetAllCelebrities();
        }
    }
}
