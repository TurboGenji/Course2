using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace lab8.Filters
{
    public class InfoAsyncActionFilter : Attribute, IAsyncActionFilter
    {
        public readonly static string Wikipedia = "WIKI";
        public static readonly string Facebook = "FACE";
        string infotype;
        public InfoAsyncActionFilter(string infotype = "WIKI")
        {
            this.infotype = infotype.ToUpper();
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            IRepository? repo = context.HttpContext.RequestServices.GetService<IRepository>();
            int id = (int)(context.ActionArguments["id"] ?? -1);
            Celebrity? celebrity = repo?.GetCelebrityById(id);
            if (infotype.Contains(Wikipedia) && celebrity != null)
                context.HttpContext.Items.Add(Wikipedia, await WikiInfoCelebrity.GetReferences(celebrity.FullName));
            if (infotype.Contains(Facebook) && celebrity != null)
                context.HttpContext.Items.Add(Facebook, getFromFace(celebrity.FullName));
            await next();
        }
        string getFromFace(string faceName) { return "Info from Face"; }
    }
    public class WikiInfoCelebrity
    {
        HttpClient client;
        Dictionary<string, string> wikiReferences {  get; set; }
        string wikiURI;
        private WikiInfoCelebrity(string fullname)
        {
            this.client = new HttpClient();
            this.wikiReferences = new Dictionary<string, string>();
            this.wikiURI = string.Format("https://en.wikipedia.org/w/api.php?action=opensearch&search=\"{0}\"&prop=info&format=json", fullname);
        }
        public static async Task<Dictionary<string, string>> GetReferences(string FullName)
        {
            WikiInfoCelebrity info = new WikiInfoCelebrity(FullName);
            HttpResponseMessage message = await info.client.GetAsync(info.wikiURI);
            if (message.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<dynamic>? result = await message.Content.ReadFromJsonAsync<List<dynamic>>() ?? default(List<dynamic>);
                List<string>? ls1 = JsonSerializer.Deserialize<List<string>>(result[1]);
                List<string>? ls3 = JsonSerializer.Deserialize<List<string>>(result[3]);
                for (int i = 0; i < ls1.Count; i++)
                {
                    info.wikiReferences.Add(ls1[i], ls3[i]);
                }
            }
            return info.wikiReferences;
        }
    }
}
