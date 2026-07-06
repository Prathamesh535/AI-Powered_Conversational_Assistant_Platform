using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace C360.AI.Bot.Models.AdaptiveCards
{
    public class AdaptiveCard
    {
        public List<AdaptiveCardBodyItem> Body { get; set; }

        [JsonIgnore]
        public string Text
        {
            get
            {
                return this.Body?.FirstOrDefault()?.Text;
            }
        }
    }
}
