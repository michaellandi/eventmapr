using EventMapr.Models;

namespace EventMapr.Configuration
{
    public class Settings
    {
        public Dictionary<string, object> Map { get; set; } = new();
        public Dictionary<string, object> Types { get; set; } = new();
        public Site[] Sites { get; set; } = [];
    }
}
