using COE.AI.Flow.Models.Data;

namespace COE.AI.Flow.Models.Steps.Actions.TemplateGeneration
{
    /// <summary>
    /// This class represents the data that is supposed to be bound to the given
    /// template key. The purpose of this is to have simple keys in the expando
    /// object to store the data against, to avoid causing issues while generating
    /// the templates using handlebars.
    /// </summary>
    public class TemplateDataSource
    {
        public TemplateDataSource()
        {
            this.DataSource = new DataSource();
            this.IsKeySameAsSourceKey = true;
        }

        public string TemplateKey
        {
            get
            {
                if (this.IsKeySameAsSourceKey)
                {
                    return this.DataSource.Key;
                }

                return this._templateKey;
            }
            set
            {
                this._templateKey = value;
            }
        }

        public DataSource DataSource { get; set; }

        // TODO: Set this automatically when DataSource.Key == TemplateKey
        public bool IsKeySameAsSourceKey { get; set; }

        private string _templateKey;
    }
}
