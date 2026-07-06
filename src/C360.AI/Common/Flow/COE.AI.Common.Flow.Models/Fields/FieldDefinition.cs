using System.Collections.Generic;

namespace COE.AI.Flow.Models.Fields
{
    public class FieldDefinition : IFieldBase
    {
        public string Id { get; set; }

        public string Key { get; set; }

        public LocaleText Title { get; set; }

        public FieldType Type { get; set; }

        public FieldValueType ValueType { get; set; }

        public List<FieldDefinition>? Subfields { get; set; }

        public bool IsDifferentiator { get; set; } = false;
    }
}
