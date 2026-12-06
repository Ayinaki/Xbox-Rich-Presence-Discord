using Newtonsoft.Json;

namespace Xbox_Discord_Presence.Models
{
    public partial class AchievementsResponse
    {
        [JsonProperty("content")]
        public AchievementsContent Content { get; set; }
    }

    public partial class AchievementsContent
    {
        [JsonProperty("achievements")]
        public Achievement[] Achievements { get; set; }

        [JsonProperty("pagingInfo")]
        public AchievementPagingInfo PagingInfo { get; set; }
    }

    public partial class Achievement
    {
        [JsonProperty("progressState")]
        public string ProgressState { get; set; }

        [JsonProperty("unlocked")]
        public bool? Unlocked { get; set; }

    }

    public partial class AchievementPagingInfo
    {
        [JsonProperty("continuationToken")]
        public string ContinuationToken { get; set; }

        [JsonProperty("totalRecords")]
        public int TotalRecords { get; set; }
    }

    public class AchievementProgress
    {
        public int Current { get; set; }

        public int Total { get; set; }

    }
}
