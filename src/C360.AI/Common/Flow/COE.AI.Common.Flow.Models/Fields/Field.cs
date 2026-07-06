using COE.AI.Flow.Models.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Models.Fields
{
    public class Field : IFieldBase
    {
        public Field()
        {
            this.Id = Guid.NewGuid().ToString("N");
        }

        public string Id { get; set; }

        public string Key { get; set; }

        public object? Value { get; set; }

        public LocaleText Title { get; set; }

        public FieldType Type { get; set; }

        public FieldValueType ValueType { get; set; }

        public bool IsDifferentiator { get; set; } = false;

        // TODO: Implement mapping count of subfields from a source value
        // public DataSource CountSource { get; set; }

        public List<Field>? Subfields { get; set; }
    }
}
