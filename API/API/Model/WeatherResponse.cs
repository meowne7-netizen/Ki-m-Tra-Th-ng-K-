namespace API.Model
{
    public class WeatherResponse
    {
        public City city { get; set; }
        public List<WeatherItem> list { get; set; }
    }

    public class City
    {
        public string name { get; set; }
    }

    public class WeatherItem
    {
        public long dt { get; set; }
        public Main main { get; set; }
        public List<WeatherDescription> weather { get; set; }
    }

    public class Main
    {
        public double temp { get; set; }
    }

    public class WeatherDescription
    {
        public string main { get; set; }
        public string description { get; set; }
    }
}

