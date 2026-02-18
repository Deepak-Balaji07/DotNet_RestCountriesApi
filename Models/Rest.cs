namespace RestCountriesApi.Models
{
    public class Rest
    {
        public Name Name { get; set; }

        public List<string> Capital { get; set; }

        public string Region { get; set; }

        public string Subregion { get; set; }

        public long Population { get; set; }

        public Flags Flags { get; set; }
    }

    public class Name
    {
        public string Common { get; set; }
    }

    public class Flags
    {
        public string Png { get; set; }
    }
}
