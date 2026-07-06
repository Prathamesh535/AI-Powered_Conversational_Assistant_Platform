namespace COE.AI.Infra.Models.Core
{
    public class SentimentalAnaylysis
    {
        public string Label { get; set; }
        
        public double? Score { get; set; }

        public SentimentalAnaylysis(string Label, double? Score)
        {
            this.Label = Label;
            this.Score = Score;
        }
    }
}
