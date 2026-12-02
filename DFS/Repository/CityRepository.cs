using DFS.Model;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DFS.Repository
{
    public class CityRepository : ICityRepository
    {
        private List<CityData> _cityDataList = new List<CityData>();
        private readonly JsonSerializerOptions opt = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public CityRepository(string inputFile)
        {
            LoadFile(inputFile);
        }

        private void LoadFile(string inputFile)
        {
            try
            {   
                _cityDataList = JsonSerializer.Deserialize<List<CityData>>(File.ReadAllText(inputFile), options: opt) ?? [];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading city data from file: {ex.Message}");
            }
        }

        private static readonly Regex WordPattern = new Regex(@"[A-Za-z0-9]+", RegexOptions.Compiled);

        // Get city data based on matching all the search terms; case insensitive, whole word matches allowed
        public IEnumerable<CityData> GetCityData(string searchTerm)
        {
            // Split the search terms 
            var searchWords = SplitWords(searchTerm).ToList();
            if (searchWords.Count == 0)
            {
                return Enumerable.Empty<CityData>();
            }

            // Filter the city data list based on the terms; all terms have to match to get a hit 
            return _cityDataList.Where(cityData =>
            {
                // Hashset of all the searchable words for this city, case insensitive
                var cityWords = new HashSet<string>(GetSearchableText(cityData).SelectMany(SplitWords), StringComparer.OrdinalIgnoreCase);

                // Check if all search words are contained in the city words
                return searchWords.All(cityWords.Contains);
            });
        }


        // Split the search terms inta list
        private static IEnumerable<string> SplitWords(string? text)
        {
            return string.IsNullOrEmpty(text)
                ? Enumerable.Empty<string>()
                : WordPattern.Matches(text).Select(match => match.Value);
        }

        // Turn CityData into a list of searchable text fields
        private static IEnumerable<string?> GetSearchableText(CityData city)
        {
            yield return city.Name;
            yield return city.OfficialName;
            yield return city.Capital;
            yield return city.Region;
            yield return city.SubRegion;
            yield return city.Description;
            foreach (var landmark in city.Landmarks ?? Enumerable.Empty<string>()) yield return landmark;
            foreach (var language in city.Languages ?? Enumerable.Empty<string>()) yield return language;
            yield return city.Currency?.Name;
            yield return city.Currency?.Code;
        }
    }
}
