namespace COE.AI.Flow.Models.Data
{
    public class DataSource
    {
        public string? Key { get; set; }

        /// <summary>
        /// The ID of the step definition that is used as the source.
        /// This property is used in conjunction with the
        /// PreviousStepData of the StepDataSourceType enum.
        /// </summary>
        public string? PreviousStepDefinitionId { get; set; }

        /// <summary>
        /// This property should be set for SourceType == Constant.
        /// The specified value will be taken as the source data.
        /// </summary>
        public object? ConstantValue { get; set; }

        /// <summary>
        /// This property is used to know if the source object is to be used entirely
        /// or if any value from the source object is required. In case of the former
        /// the Key is entirely disregarded and the object from the source is used as is.
        /// </summary>
        public bool UseSourceObject { get; set; }

        public DataSourceType SourceType { get; set; }

        public DataSourceDataType DataType { get; set; }

        public DataTransformConfiguration? TransformConfiguration { get; set; }

        // TODO: Need to add a SourceDataType to let the system be able to assign complex objects from sources as well. - Done
    }
}
