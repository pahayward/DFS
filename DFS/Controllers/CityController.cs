using DFS.Repository;
using DFS.Model;
using Microsoft.AspNetCore.Mvc;

namespace DFS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CityController(ICityRepository cityRepository) : ControllerBase
    {
        private ICityRepository _cityRepository = cityRepository;

        [HttpGet(Name = "GetCityData")]
        public IEnumerable<CityData> Get(string searchTerm) => _cityRepository.GetCityData(searchTerm);
    }
}
