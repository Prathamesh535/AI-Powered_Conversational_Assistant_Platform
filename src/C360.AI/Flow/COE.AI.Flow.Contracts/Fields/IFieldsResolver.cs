using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Data;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using System.Collections.Generic;

namespace COE.AI.Flow.Contracts.Fields
{
    public interface IFieldsResolver
    {
        /// <summary>
        /// Maps the entities retrieved from the language understanding service into the corresponding data fields of conversation flow
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="conversationData"></param>
        /// <returns>
        /// Conversation data which contains the list of data fields for a conversation flow
        /// </returns>
        List<Field> MapEntitiesToFields(Dictionary<string, string> entities, List<Field> conversationData);

        object? GetValueFromSource(DataSource source, ConversationFlow conversationFlow, Step step, string? overrideKey = null);
        
        void SetValueInTarget(DataTarget target, object? value, ConversationFlow conversationFlow, Step step);

        object? GetValueFromObject(object source, string key);

        object? GetValueFromArray(object source, int index);

        object? SetValueInObject(object data, string key, object sourceValue);

        bool EvaluateBinaryComparison(object? sourceValue, object? targetValue, FieldValueType fieldDataType, ComparisonType comparisonType);

        int GetCollectionCount(dynamic? sourceValue);

        object? GetValueFromField(List<Field> fields, string key);

        void SetValueInField(List<Field> fields, string key, object? value);

        T GetValue<T>(object? source);

        Field GetField(List<Field> fields, string key);

        List<Field> GetFieldsFromDefinitions(List<FieldDefinition> fieldDefinitions);

        List<object?>? GetSourceValues(DataSource source, ConversationFlow conversationFlow, Step step);

        List<string>? GetSourceKeys(object? sourceObject, string key);

        object? GetSourceObject(DataSource source, ConversationFlow conversationFlow, Step step);
    }
}
