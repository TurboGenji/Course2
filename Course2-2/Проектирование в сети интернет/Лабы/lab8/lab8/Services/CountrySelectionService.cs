using lab8.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Reflection.PortableExecutable;

namespace lab8.Services
{
    public class CountrySelectionService
    {
        public CountrySelectionService(IConfiguration configuration)
        {
            this._configuration = configuration;
        }
        public IConfiguration _configuration;
        public SelectList Select { get
        {
                string codesPath = _configuration["Celebrities:countryCodes"];
                List<CountryCode> codes;
                using (StreamReader reader = new StreamReader(codesPath))
                {
                    string json = reader.ReadToEnd();
                    codes = JsonConvert.DeserializeObject<List<CountryCode>>(json);
                }
                var selectEnum = (from code in codes
                                  select new SelectListItem { Text = code.countryLabel, Value = code.code });
                return new SelectList(selectEnum, "Value", "Text");
            } 
        }
    }
}
