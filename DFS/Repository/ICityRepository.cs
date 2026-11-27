using DFS.Model;

namespace DFS.Repository
{
    public interface ICityRepository
    {
        IEnumerable<CityData> GetCityData(string searchTerm);
    }
}