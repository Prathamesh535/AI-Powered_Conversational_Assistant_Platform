using System.Net.Http.Headers;

namespace COE.AI.Infra.Models.API
{
    public class ApiHeaders : HttpHeaders
    {
        public new void Add(string key, string value)
        {
            if (!this.Contains(key))
            {
                base.Add(key, value);
            }
            else
            {
                this.Remove(key);
                base.Add(key, value);
            }
        }
    }
}
