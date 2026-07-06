namespace COE.AI.Flow.Models.Steps.Results.ButtonMenu
{
    public class Button
    {
        public Button()
        {
            this.Title = new LocaleText();
        }

        public object Value { get; set; }

        public LocaleText Title { get; set; }

        public FieldValueType ValueType { get; set; } = FieldValueType.String;
    }
}
