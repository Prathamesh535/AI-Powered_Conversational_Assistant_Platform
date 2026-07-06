using COE.AI.Common.Exceptions.Fields;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Steps;

namespace COE.AI.Flow.Core.Steps
{
    public class StepConditionResolver : IStepConditionResolver
    {
        private IFieldsResolver FieldsResolverService { get; set; }

        public StepConditionResolver(IFieldsResolver fieldsResolverService)
        {
            this.FieldsResolverService = fieldsResolverService;
        }

        public bool Resolve(ConversationFlow conversationFlow, Step step, StepFieldCondition condition)
        {
            object? sourceValue = this.FieldsResolverService.GetValueFromSource(condition.FieldSource, conversationFlow, step);
            object? targetValue = condition.ValueToCompare;

            // TODO : Create a Documentation telling the client that the
            switch (condition.ComparisonType)
            {
                case ComparisonType.IsNotNull:
                    // Check if the source value is not null.
                    if(condition.ValueType == FieldValueType.String)
                    {
                        return !string.IsNullOrEmpty(sourceValue?.ToString());
                    }
                    return sourceValue != null;

                case ComparisonType.IsNull:
                    // Check if the source value is null
                    return sourceValue == null;

                case ComparisonType.IsTrue:
                    // Check if the source value is a boolean and is true
                    // TODO : Complete the Data Mapping functionality 
                    if (sourceValue?.GetType() == typeof(bool))
                    {
                        return (bool)sourceValue;
                    }
                    else
                    {
                        throw new InvalidDataTypeException($"The evaluated value is not a boolean type");
                    }

                case ComparisonType.IsFalse:
                    // Check if the source value is a boolean and is false
                    if (sourceValue?.GetType() == typeof(bool))
                    {
                        return !(bool)sourceValue;
                    }
                    else
                    {
                        throw new InvalidDataTypeException($"The evaluated value is not a boolean type");
                    }

                case ComparisonType.IsCollectionEmpty:
                    // Check if the source is a collection and
                    // is empty
                    var count = this.FieldsResolverService.GetCollectionCount(sourceValue);
                    return count == 0;

                case ComparisonType.IsCollectionNotEmpty:
                    // Check if the source is a collection and
                    // is NOT empty
                    count = this.FieldsResolverService.GetCollectionCount(sourceValue);
                    return count > 0;

                case ComparisonType.IsCollectionCountGreaterThan:
                    // Check if the source is a collection and
                    // its count is greater the target
                    count = this.FieldsResolverService.GetCollectionCount(sourceValue);
                    return count > (int)(targetValue ?? 0);

                case ComparisonType.IsCollectionCountLessThan:
                    // Check if the source is a collection and
                    // its count is less the target
                    count = this.FieldsResolverService.GetCollectionCount(sourceValue);
                    return count < (int)(targetValue ?? 0);

                case ComparisonType.IsEqualTo:
                case ComparisonType.IsNotEqualTo:
                case ComparisonType.IsGreaterThan:
                case ComparisonType.IsLessThan:
                case ComparisonType.IsGreaterThanOrEqual:
                case ComparisonType.IsLessThanOrEqual:
                    return this.FieldsResolverService.EvaluateBinaryComparison(sourceValue, targetValue, condition.ValueType, condition.ComparisonType);
                default:
                    throw new ComparisonTypeNotFoundException("The given comparison type is not supported");
            }
        }
    }
}
