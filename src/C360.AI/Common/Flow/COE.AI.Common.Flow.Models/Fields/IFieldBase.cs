namespace COE.AI.Flow.Models.Fields
{
    public interface IFieldBase
    {
        string Id { get; set; }

        string Key { get; set; }

        LocaleText Title { get; set; }

        FieldType Type { get; set; }

        FieldValueType ValueType { get; set; }

        bool IsDifferentiator { get; set; }
    }
}
