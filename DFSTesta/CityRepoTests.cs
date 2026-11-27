using DFS.Repository;

namespace DFS.Tests
{
    public class CityRepoTests
    {

        private CityRepository _cityRepository;

        public CityRepoTests ()
        {
            _cityRepository = new CityRepository("countries.json");
        }

        [Fact]
        public void Test_Frenchy()
        {   
            var results = _cityRepository.GetCityData("france");
            Assert.True(results != null);
            Assert.True(results.Count() == 1);
            Assert.True(string.Compare(results.ElementAt(0).Capital, "paris", StringComparison.OrdinalIgnoreCase) == 0);
        }

        [Theory]
        [InlineData("Paris", new int[] { 1 })]
        [InlineData("PARIS", new int[] { 1 })]
        [InlineData("Spanish", new int[] { 3, 14, 16, 17, 18 })]
        [InlineData("EUR", new int[] { 1, 2, 3, 4, 5, 6, 11 })]
        [InlineData("Rupee", new int[] { 21, 22 })]
        [InlineData("landlocked", new int[] { 10, 11, 22 })]
        [InlineData("Northern Europe", new int[] { 6, 7, 8, 9 })]
        [InlineData("active volcano", new int[] { 4, 8, 19, 24, 30 })]
        [InlineData("island nation", new int[] { 7, 8, 19, 24, 30 })]
        [InlineData("Iguazu Falls", new int[] { 15, 16 })]
        [InlineData("machu picchu", new int[] { 17 })]
        [InlineData("Amazon River", new int[] { 15 })]
        [InlineData("English French", new int[] { 12 })]
        [InlineData("ancient pyramids", new int[] { 14, 25 })]
        [InlineData("Atlantis", new int[] { })]
        public void Search_ReturnsExpectedIds(string searchTerm, int[] expectedIds)
        {
            var results = _cityRepository.GetCityData(searchTerm);

            Assert.NotNull(results);
            Assert.Equal(expectedIds.OrderBy(id => id), results.Select(city => city.id).OrderBy(id => id));
        }

    }

   

}
