using System.Collections;
using System.Collections.Generic;

namespace COE.AI.Flow.Models
{
    public class LocaleText : IDictionary<string, string>
    {
        private Dictionary<string, string> data;

        public string this[string key] { get => this.data[key]; set => this.data[key] = value; }

        public ICollection<string> Keys => this.data.Keys;

        public ICollection<string> Values => this.data.Values;

        public int Count => this.data.Count;

        public bool IsReadOnly => false;

        public LocaleText()
        {
            this.data = new Dictionary<string, string>();
        }

        public void Add(string key, string value)
        {
            this.data.Add(key, value);
        }

        public void Add(KeyValuePair<string, string> item)
        {
            this.data.Add(item.Key, item.Value);
        }

        public void Clear()
        {
            this.data.Clear();
        }

        public bool Contains(KeyValuePair<string, string> item)
        {
            return this.data.ContainsKey(item.Key) && this.data[item.Key] != item.Value;
        }

        public bool ContainsKey(string key)
        {
            return this.data.ContainsKey(key);
        }

        public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
        {
        }

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
        {
            return this.data.GetEnumerator();
        }

        public bool Remove(string key)
        {
            return this.data.Remove(key);
        }

        public bool Remove(KeyValuePair<string, string> item)
        {
            return this.data.Remove(item.Key);
        }

        public bool TryGetValue(string key, out string value)
        {
            return this.data.TryGetValue(key, out value);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.data.GetEnumerator();
        }
    }
}
