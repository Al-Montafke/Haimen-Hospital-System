using HaimenHospital.Core.Data;

namespace HaimenHospital.Tests
{
    public class JsonNationalRegistryTests
    {
        [Fact]
        public void Find_ReadsOnePersonFromTheFile()
        {
            var path = Path.GetTempFileName();
            File.WriteAllText(path, """
                [ { "nationalId": "2001-0130-0005", "name": "Sara Ahmed", "gender": "Female",
                    "birthday": "2001-01-30", "ethnicity": "Emirati" } ]
                """);
            var registry = new JsonNationalRegistry(path);

            var found = registry.Find(" 2001-0130-0005 ");   // spaces are trimmed
            var missing = registry.Find("1111-1111-1111");
            File.Delete(path);

            Assert.Equal(new DateOnly(2001, 1, 30), found!.Birthday);
            Assert.Null(missing);
        }
    }
}
