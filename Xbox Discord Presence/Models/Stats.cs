using Newtonsoft.Json;

namespace Xbox_Discord_Presence.Models
{
    public partial class StatsResponse
    {
        [JsonProperty("content")]
        public StatsContent Content { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    public partial class StatsContent
    {
        [JsonProperty("groups")]
        public StatsGroup[] Groups { get; set; }

        [JsonProperty("statlistscollection")]
        public StatList[] StatListsCollection { get; set; }
    }

    public partial class StatsGroup
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("titleid")]
        public string TitleId { get; set; }

        [JsonProperty("statlistscollection")]
        public StatList[] StatListsCollection { get; set; }
    }

    public partial class StatList
    {
        [JsonProperty("stats")]
        public Stat[] Stats { get; set; }
    }

    public partial class Stat
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("groupproperties")]
        public StatGroupProperties GroupProperties { get; set; }
    }

    public partial class StatGroupProperties
    {
        [JsonProperty("DisplayFormat")]
        public string DisplayFormat { get; set; }

        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }

        [JsonProperty("DisplayUnit")]
        public string DisplayUnit { get; set; }

        [JsonProperty("Ordinal")]
        public string Ordinal { get; set; }
    }
}
