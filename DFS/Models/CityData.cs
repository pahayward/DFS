namespace DFS.Model
{
    public class Currency
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
    }

    public class CityData
    {
        // Sample record for a city data object
        //{
        //  "id": 1,
        //  "name": "France",
        //  "officialName": "French Republic",
        //  "capital": "Paris",
        //  "region": "Europe",
        //  "subregion": "Western Europe",
        //  "languages": [
        //    "French"
        //  ],
        //  "currency": {
        //    "name": "Euro",
        //    "code": "EUR"
        //  },
        //  "landmarks": [
        //    "Eiffel Tower",
        //    "Mont Blanc"
        //  ],
        //  "description": "Known for its wine, cheese and art galleries. Paris sits on the River Seine."
        //},

        public int id { get; set; }
        public string? Name { get; set; }
        public string? OfficialName { get; set; }
        public string? Capital { get; set; }
        public string? Region { get; set; }
        public string? SubRegion { get; set; }
        public List<string>? Languages { get; set; }
        public Currency? Currency { get; set; }
        public List<string>? Landmarks { get; set; }
        public string? Description { get; set; }


    }
}
