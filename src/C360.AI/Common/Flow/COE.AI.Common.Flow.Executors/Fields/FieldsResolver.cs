using COE.AI.Common.Exceptions.Data;
using COE.AI.Common.Exceptions.Fields;
using COE.AI.Common.Exceptions.Steps;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Data;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Contracts.Fields;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace COE.AI.Flow.Core.Fields
{
    public class FieldsResolver : IFieldsResolver
    {
        public IMappingService MappingService { get; set; }

        public FieldsResolver(IMappingService mappingService)
        {
            this.MappingService = mappingService;
        }

        public List<Field> MapEntitiesToFields(Dictionary<string, string> entities, List<Field> conversationData)
        {
            if (conversationData == null || !conversationData.Any())
            {
                throw new DataNotFoundException("No conversation data has been found to map the given entities with");
            }

            foreach (var entity in entities)
            {
                // Get the field whose key matches the entity key and the value is null.
                var field = conversationData.FirstOrDefault(d => string.Equals(entity.Key, d.Key) && d.Value == null);
                if (field != null)
                {
                    field.Value = field.Value ?? entity.Value;
                }
            }

            return conversationData;
        }

        public object? GetValueFromSource(DataSource source, ConversationFlow conversationFlow, Step step, string? overrideKey = null)
        {
            object? value;
            var key = overrideKey ?? source.Key;
            switch (source.SourceType)
            {
                case DataSourceType.Unknown:
                    // TODO VALIDATION: This must be taken care of by the validator.
                    throw new InvalidOperationException("This source is unknown and data cannot be fetched from it.");

                case DataSourceType.InitialData:
                    // Get from the initial data on the conversation
                    if (conversationFlow.InitialData == null)
                    {
                        throw new ArgumentNullException("Initial data cannot be empty when it is specified as the data source.");
                    }

                    value = this.GetValueFromObject(conversationFlow.InitialData, key);
                    break;

                case DataSourceType.StepInput:
                    // Check if the step or the input are null.
                    if (step == null)
                    {
                        throw new StepNotFoundException("The required step was not found");
                    }

                    if (step.Input != null && this.IsValidJson(step.Input.ToString()))
                    {
                        value = step.Input;
                        break;
                    }
                    // Check if the input is a simple type or an object.
                    // If it is a simple type, get its value and return.
                    if (step.Input == null || this.IsSimpleType(step.Input) || string.IsNullOrEmpty(key))
                    {
                        value = step.Input;
                    }
                    // Else use the key to lookup into the input object.
                    else
                    {
                        value = this.GetValueFromObject(step.Input, key);
                    }

                    break;

                case DataSourceType.StepActionResult:
                    // Get from the Result object on the step.action

                    // Check if the step or the input are null.
                    if (step == null)
                    {
                        throw new StepNotFoundException("The required step was not found");
                    }

                    if (step.Action.Result == null)
                    {
                        value = null;
                    }
                    else
                    {
                        if (this.IsSimpleType(step.Action.Result))
                        {
                            value = step.Action.Result;
                        }
                        else
                        {
                            value = this.GetValueFromObject(step.Action.Result, key);
                        }
                    }

                    break;

                case DataSourceType.PreviousStepData:
                case DataSourceType.PreviousStepActionResult:
                case DataSourceType.PreviousStepActionStatus:
                case DataSourceType.PreviousStepExecutionStatus:
                case DataSourceType.PreviousStepInput:
                    if (string.IsNullOrEmpty(source.PreviousStepDefinitionId))
                    {
                        // TODO VALIDATION
                        throw new InvalidOperationException("The source step definition ID cannot be null when PreviousStepData is specified as the data source.");
                    }

                    // Use the previous step ID to get the required field value from the step data
                    var previousStep = conversationFlow.Steps.FirstOrDefault(s => string.Equals(s.DefinitionId, source.PreviousStepDefinitionId));
                    if (previousStep == null)
                    {
                        throw new StepNotFoundException("The required previous step was not found in the conversation flow");
                    }

                    if (source.SourceType == DataSourceType.PreviousStepActionResult)
                    {
                        var actionResult = previousStep.Action?.Result;
                        if (actionResult == null)
                        {
                            value = null;
                        }
                        else
                        {
                            if (source.UseSourceObject || string.IsNullOrEmpty(key))
                            {
                                value = actionResult;
                            }
                            else
                            {
                                value = this.GetValueFromObject(actionResult, key);
                            }
                        }
                    }
                    else if (source.SourceType == DataSourceType.PreviousStepActionStatus)
                    {
                        return (int)(previousStep.Action?.Status ?? StepActionStatus.Unknown);
                    }
                    else if (source.SourceType == DataSourceType.PreviousStepExecutionStatus)
                    {
                        return (int)previousStep.ExecutionStatus;
                    }
                    else if (source.SourceType == DataSourceType.PreviousStepInput)
                    {
                        return previousStep.Input;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(key))
                        {
                            // TODO VALIDATION
                            throw new InvalidOperationException("Cannot lookup previous step data without a key");
                        }

                        if (previousStep.Data == null || !previousStep.Data.Any())
                        {
                            throw new ArgumentNullException("Step's data cannot be empty when it is specified as the data source.");
                        }

                        value = this.GetValueFromField(previousStep.Data, key);
                    }

                    break;

                case DataSourceType.LastExecutedStepInput:
                case DataSourceType.LastExecutedStepExecutionStatus:
                case DataSourceType.LastExecutedStepActionResult:
                case DataSourceType.LastExecutedStepActionStatus:
                    if (string.IsNullOrEmpty(conversationFlow.LastExecutedStepId))
                    {
                        // TODO VALIDATION
                        throw new InvalidOperationException("The last executd step ID cannot be null when LastExecutedStep is specified as the data source.");
                    }

                    var lastExecutedStep = conversationFlow?.Steps?.FirstOrDefault(s => string.Equals(s.Id, conversationFlow.LastExecutedStepId));
                    if (lastExecutedStep == null)
                    {
                        throw new StepNotFoundException("The required last executed step was not found in the conversation flow");
                    }

                    if (source.SourceType == DataSourceType.LastExecutedStepActionResult)
                    {
                        var actionResult = lastExecutedStep.Action?.Result;
                        if (actionResult == null)
                        {
                            value = null;
                        }
                        else
                        {
                            if (source.UseSourceObject || string.IsNullOrEmpty(key))
                            {
                                value = actionResult;
                            }
                            else
                            {
                                value = this.GetValueFromObject(actionResult, key);
                            }
                        }
                    }
                    else if (source.SourceType == DataSourceType.LastExecutedStepActionStatus)
                    {
                        return (int)(lastExecutedStep.Action?.Status ?? StepActionStatus.Unknown);
                    }
                    else if (source.SourceType == DataSourceType.LastExecutedStepExecutionStatus)
                    {
                        return (int)lastExecutedStep.ExecutionStatus;
                    }
                    else if (source.SourceType == DataSourceType.LastExecutedStepInput)
                    {
                        return lastExecutedStep.Input;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(key))
                        {
                            // TODO VALIDATION
                            throw new InvalidOperationException("Cannot lookup previous step data without a key");
                        }

                        if (lastExecutedStep.Data == null || !lastExecutedStep.Data.Any())
                        {
                            throw new ArgumentNullException("Step's data cannot be empty when it is specified as the data source.");
                        }

                        value = this.GetValueFromField(lastExecutedStep.Data, key);
                    }

                    break;

                case DataSourceType.ConversationData:
                    // Get from the conversation data object on the conversation
                    if (conversationFlow.Data == null)
                    {
                        throw new ArgumentNullException("Conversation data cannot be empty when it is specified as the data source");
                    }

                    value = this.GetValueFromField(conversationFlow.Data, key);
                    break;

                case DataSourceType.Intent:
                    throw new NotImplementedException("Mapping from intent isn't implemented yet.");

                case DataSourceType.Constant:
                    value = source.ConstantValue;
                    break;

                case DataSourceType.Guid:
                    value = Guid.NewGuid().ToString();
                    break;

                case DataSourceType.GuidHex:
                    value = Guid.NewGuid().ToString("N");
                    break;

                case DataSourceType.CurrentUtcDateTime:
                    value = DateTime.UtcNow;
                    break;

                case DataSourceType.StepActionStatus:
                    value = (int)(step?.Action?.Status ?? StepActionStatus.Unknown);
                    break;

                case DataSourceType.StepExecutionStatus:
                    value = (int)step.ExecutionStatus;
                    break;

                default:
                    throw new DataSourceNotFoundException("The specified data source could not be found");
            }

            if (source.TransformConfiguration != null)
            {
                value = this.GetTransformedValue(value, source.TransformConfiguration);
            }

            return value;
        }

        public void SetValueInTarget(DataTarget target, object? value, ConversationFlow conversationFlow, Step step)
        {
            if (target == null)
            {
                // TODO VALIDATION
                throw new DataTargetNotFoundException("A target to set value in couldn't be found");
            }

            // TODO: Set value in target only if the target value is null.
            switch (target.TargetType)
            {
                case DataTargetType.Unknown:
                    throw new InvalidOperationException("The given data target type is unknown and hence data cannot be mapped to it");

                case DataTargetType.StepData:
                    this.SetValueInField(step.Data, target.Key, value);
                    break;

                case DataTargetType.ConversationData:
                    this.SetValueInField(conversationFlow.Data, target.Key, value);
                    break;

                case DataTargetType.StepResultValue:
                    if (step.Result == null)
                    {
                        throw new InvalidOperationException("The result cannot be null when the step result value is specified as the target type");
                    }

                    if (step.Result.Value == null)
                    {
                        step.Result.Value = value;
                    }

                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// This method parses a given object and extracts the required value using a key specified in the dot notation.
        /// The key can also specify array indices. It throws an exception if a value is not found at the given key.
        /// </summary>
        /// <param name="data">The object containing the data to be extracted</param>
        /// <param name="key">The key to lookup in the object with</param>
        /// <returns></returns>
        /// <exception cref="FieldParsingException"></exception>
        public object? GetValueFromObject(object data, string key)
        {

            var objectString = data is string ? (string)data : JsonConvert.SerializeObject(data);
            JToken sourceJObject;

            if (objectString.StartsWith('['))
            {
                sourceJObject = JArray.Parse(objectString);
            }
            else
            {
                sourceJObject = JObject.Parse(objectString);
            }

            var keyComponents = key.Split('.');

            JToken? currentObject = sourceJObject;

            for (int i = 0; i < keyComponents.Length; i++)
            {
                var component = keyComponents[i];

                try
                {
                    JToken? result = null;
                    if (component.Contains('['))
                    {
                        var keySubComponents = component.Split('[');
                        var keySubComponent = keySubComponents[0];
                        var index = int.Parse(keySubComponents[1].Split(']')[0]);
                        if (string.IsNullOrEmpty(keySubComponent))
                        {
                            result = currentObject?[index];
                        }
                        else
                        {
                            result = currentObject?[keySubComponent]?[index];
                        }
                    }
                    else
                    {
                        result = currentObject?[component];
                    }

                    if (i < keyComponents.Length - 1)
                    {
                        currentObject = result;
                        continue;
                    }

                    if (result == null)
                    {
                        return null;
                    }

                    return this.CastAndGetValue(component, result);
                }
                catch (InvalidOperationException ex)
                {
                    throw new FieldParsingException($"An error occured while parsing the object at {component}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return null;
        }

        public object? GetValueFromArray(object source, int index)
        {
            if (index < 0)
            {
                throw new IndexOutOfRangeException("The given index cannot be less than zero");
            }

            return this.GetValueFromObject(source, $"[{index}]");
        }

        public object? SetValueInObject(object data, string key, object sourceValue)
        {
            var objectString = JsonConvert.SerializeObject(data);
            JToken sourceJObject;

            if (objectString.StartsWith('['))
            {
                sourceJObject = JArray.Parse(objectString);
            }
            else
            {
                sourceJObject = JObject.Parse(objectString);
            }

            var keyComponents = key.Split('.');

            JToken currentObject = sourceJObject;

            for (int i = 0; i < keyComponents.Length; i++)
            {
                var component = keyComponents[i];

                if (currentObject == null)
                {
                    return null;
                }

                try
                {
                    JToken? result = null;
                    if (component.Contains('['))
                    {
                        var keySubComponents = component.Split('[');
                        var keySubComponent = keySubComponents[0];
                        var index = int.Parse(keySubComponents[1].Split(']')[0]);

                        var currentObjectType = (string.IsNullOrEmpty(keySubComponent) ? currentObject?[index] : currentObject[keySubComponent]?[index])?.GetType();
                        if (currentObjectType == typeof(JValue))
                        {
                            if (i == keyComponents.Length - 1)
                            {
                                // Set the value to source value
                                if (string.IsNullOrEmpty(keySubComponent))
                                {
                                    currentObject[index] = new JValue(sourceValue);
                                }
                                else
                                {
                                    if (currentObject[keySubComponent] == null)
                                    {
                                        return null;
                                    }

                                    currentObject[keySubComponent][index] = new JValue(sourceValue);
                                }

                                break;
                            }
                            else
                            {
                                // Throw an exception because we can't go any further
                                throw new InvalidOperationException("Reached the end of the object tree without exhausting the given key");
                            }
                        }
                        else
                        {
                            if (i == keyComponents.Length - 1)
                            {
                                // Throw an exception because we reached the end and haven't yet found the value
                                throw new InvalidOperationException("Exhausted the given key but couldn't find a value at its position");
                            }

                            // Continue iteration by assigning the next item to result.
                            result = string.IsNullOrEmpty(keySubComponent) ? currentObject?[index] : currentObject[keySubComponent]?[index];
                        }
                        
                    }
                    else
                    {
                        if (currentObject[component]?.GetType() == typeof(JValue))
                        {
                            if (i == keyComponents.Length - 1)
                            {
                                currentObject[component] = new JValue(sourceValue);
                                break;
                            }
                            else
                            {
                                // Throw an exception because we can't go any further
                                throw new InvalidOperationException("Reached the end of the object tree without exhausting the given key");
                            }
                        }
                        else
                        {
                            if (i == keyComponents.Length - 1)
                            {
                                // Throw an exception because we reached the end and haven't yet found the value
                                throw new InvalidOperationException("Exhausted the given key but couldn't find a value at its position");
                            }

                            result = currentObject[component];
                        }
                    }

                    if (result == null)
                    {
                        throw new FieldParsingException($"No value was found at the given key {component}");
                    }

                    if (i < keyComponents.Length - 1)
                    {
                        currentObject = result;
                    }

                }
                catch (InvalidOperationException ex)
                {
                    throw new FieldParsingException($"An error occured while parsing the object at {component}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return sourceJObject;
        }

        public object? GetValueFromField(List<Field> fields, string key)
        {
            if (fields == null || !fields.Any())
            {
                throw new InvalidOperationException("Cannot get value from empty fields");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException("Cannot get field values using an empty key");
            }

            var field = this.GetField(fields, key);

            if (field.Type == FieldType.Simple && field.Value == null)
            {
                return null;
            }

            try
            {
                return this.GetValueOfType(field.Value, field.ValueType);
            }
            catch (Exception e)
            {
                throw e;
            }

            //switch (field.ValueType)
            //{
            //    case FieldValueType.Integer:
            //        return this.GetValue<int>(field.Value.ToString());

            //    case FieldValueType.Fraction:
            //        return this.GetValue<double>(field.Value.ToString());

            //    case FieldValueType.Boolean:
            //        return this.GetValue<bool>(field.Value.ToString());

            //    case FieldValueType.String:
            //        return (string?)field.Value;

            //    case FieldValueType.DateTime:
            //        return this.GetValue<DateTime>(field.Value);

            //    default:
            //        throw new ValueTypeNotFoundException("The given field value type is not found");
            //}

            //throw new NotImplementedException();
        }

        public void SetValueInField(List<Field> fields, string key, object? value)
        {
            if (fields == null || !fields.Any())
            {
                throw new InvalidOperationException("Cannot get value from empty fields");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException("Cannot get field values using an empty key");
            }

            try
            {
                var field = this.GetField(fields, key);
                var fieldValue = this.GetValueOfType(value, field.ValueType);
                field.Value = fieldValue;
            }
            catch (Exception e)
            {
                throw e;
            }

            //switch (field.ValueType)
            //{
            //    case FieldValueType.Integer:
            //        field.Value = this.GetValue<int>(value);
            //        break;

            //    case FieldValueType.Fraction:
            //        field.Value = this.GetValue<double>(value);
            //        break;

            //    case FieldValueType.Boolean:
            //        field.Value = this.GetValue<bool>(value);
            //        break;

            //    case FieldValueType.String:
            //        field.Value = (string)value;
            //        break;

            //    case FieldValueType.DateTime:
            //        field.Value = this.GetValue<DateTime>(value);
            //        break;

            //    default:
            //        break;
            //}
        }

        /// <summary>
        /// Checks the inequality type of the given operands.
        /// </summary>
        /// <param name="sourceValue">The left hand side operand</param>
        /// <param name="targetValue">The right hand side operand</param>
        /// <param name="fieldDataType">The data type of the operands</param>
        /// <param name="comparisonType">The type of inequality to check for</param>
        /// <returns>True if the given inequality is satisfied. False otherwise.</returns>
        public bool EvaluateBinaryComparison(object? sourceValue, object? targetValue, FieldValueType fieldDataType, ComparisonType comparisonType)
        {
            if ((sourceValue == null && targetValue != null) || (sourceValue != null && targetValue == null))
            {
                return false;
            }

            // Check if the source and target types are same.
            if (this.AreTypesEqual(sourceValue, targetValue, fieldDataType))
            {
                try
                {
                    switch (fieldDataType)
                    {
                        case FieldValueType.Integer:
                            sourceValue = this.GetValue<int>(sourceValue.ToString());
                            targetValue = this.GetValue<int>(targetValue.ToString());
                            return this.GetOperator<int>(comparisonType)((int)sourceValue, (int)targetValue);

                        case FieldValueType.Enum:
                            // This conversion is a workaround since the default conversion by NewtonSoft.Json is to Int64 on deserialization.
                            sourceValue = sourceValue.GetType() != typeof(long) ? (int)sourceValue : Convert.ToInt32(sourceValue);
                            targetValue = targetValue.GetType() != typeof(long) ? (int)targetValue : Convert.ToInt32(targetValue);
                            return this.GetOperator<int>(comparisonType)((int)sourceValue, (int)targetValue);

                        case FieldValueType.Fraction:
                            sourceValue = this.GetValue<double>(sourceValue.ToString());
                            targetValue = this.GetValue<double>(targetValue.ToString());
                            return this.GetOperator<double>(comparisonType)((double)sourceValue, (double)targetValue);

                        case FieldValueType.Boolean:
                            return this.GetOperator<bool>(comparisonType)((bool)sourceValue, (bool)targetValue);

                        case FieldValueType.String:
                            return this.GetOperator<string>(comparisonType)((string)(sourceValue ?? string.Empty), (string)(targetValue ?? string.Empty));

                        case FieldValueType.DateTime:
                            return this.GetOperator<DateTime>(comparisonType)((DateTime)sourceValue, (DateTime)targetValue);

                        default:
                            throw new ValueTypeNotFoundException("The given field value type is not found");
                    }
                }
                catch (InvalidCastException)
                {
                    throw new InvalidDataCastException("An error occurred while trying to cast the values.");
                }
                catch (Exception ex)
                {
                    throw new DataEvaluationException($"An error occurred while trying to evaluate the data: {ex.Message}");
                }
            }
            else
            {
                return false;
            }
        }

        public int GetCollectionCount(dynamic? sourceValue)
        {
            if (sourceValue == null)
            {
                return 0;
            }

            try
            {
                var sourceValueType = ((object)sourceValue).GetType();

                if (sourceValueType.GetMethod("Count") != null)
                {
                    return sourceValue.Count();
                }
                else if (sourceValueType.GetProperty("Count") != null)
                {
                    return sourceValue.Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public T GetValue<T>(object? source)
        {
            if (source != null && this.IsSimpleType(source))
            {
                var converter = TypeDescriptor.GetConverter(typeof(T));
                if (source.GetType() == typeof(string))
                {
                    try
                    {
                        return (T)converter.ConvertFromString((string)source);
                    }
                    catch (ArgumentException e)
                    {
                        throw e;
                    }
                }
                else if (source.GetType() == typeof(T))
                {
                    return (T)source;
                }
                else
                {
                    throw new InvalidCastException($"Cannot convert the given value into {typeof(T)}");
                }
            }

            throw new InvalidCastException($"The given type {typeof(T)} is not a simple value.");
        }

        public Field GetField(List<Field> fields, string key)
        {
            // Split the key into components
            var keyComponents = this.GetKeyComponents(key);
            var component = keyComponents.First();

            try
            {
                var field = fields.SingleOrDefault(field => field.Key == component);

                if (field != null)
                {
                    if (keyComponents.Count == 1)
                    {
                        if (field.Type == FieldType.Simple)
                        {
                            return field;
                        }
                        else
                        {
                            throw new DataOverflowException($"Ran out of key to parse the fields that exist beyond {key}");
                        }
                    }
                    else
                    {
                        if (field.Type != FieldType.Simple && field.Subfields != null && field.Subfields.Any())
                        {
                            // Recurse
                            var newKey = string.Join('.', keyComponents.TakeLast(keyComponents.Count - 1));
                            return this.GetField(field.Subfields, newKey);
                        }
                        else
                        {
                            throw new KeyOverflowException($"Ran out of fields to traverse at {component}");
                        }
                    }
                }
                else
                {
                    throw new FieldNotFoundException($"No field is found at the given key: {component}");
                }
            }
            catch (InvalidOperationException)
            {
                throw new DuplicateFieldException("More than one field found with the given key");
            }
            catch (Exception e)
            {
                throw e;
            }

            throw new FieldNotFoundException($"The key has been exhausted and no field has been found");
        }

        public List<Field> GetFieldsFromDefinitions(List<FieldDefinition> fieldDefinitions)
        {
            // TODO: This might hit the performance if the size of the definitions is very large.
            var definitionsString = JsonConvert.SerializeObject(fieldDefinitions);
            var fields = JsonConvert.DeserializeObject<List<Field>>(definitionsString) ?? new List<Field>();
            return fields;
        }

        public List<object?>? GetSourceValues(DataSource source, ConversationFlow conversationFlow, Step step)
        {
            // Get the source key
            // Check if it has {index} in it
            // Get the source object
            // Check if it's a collection
            // If it's not, throw an exception
            // Else, get enumerate and get the keys, each for one element in the source collection

            var sourceObject = this.GetSourceObject(source, conversationFlow, step); // TODO: For now we assume this is always an object that is not null

            var keys = this.GetSourceKeys(sourceObject, source.Key);

            if (keys == null || !keys.Any())
            {
                return null;
            }

            var values = new List<object?>();
            foreach (var key in keys)
            {
                values.Add(this.GetValueFromSource(source, conversationFlow, step, key) ?? null);
            }

            return values;
        }

        public List<string>? GetSourceKeys(object? sourceObject, string key)
        {
            var generatedKeys = this.GenerateKeys(sourceObject, key);
            var keysCount = key.Split('.').Count();
            return generatedKeys?.Where(k => k.Split('.').Count() == keysCount).ToList();
        }

        public object? GetSourceObject(DataSource source, ConversationFlow conversationFlow, Step step)
        {
            var previousStep = conversationFlow.Steps.SingleOrDefault(s => string.Equals(s.DefinitionId, source.PreviousStepDefinitionId));
            var lastExecutedStep = conversationFlow?.Steps?.FirstOrDefault(s => string.Equals(s.Id, conversationFlow.LastExecutedStepId));

            switch (source.SourceType)
            {
                case DataSourceType.Unknown:
                    break;

                case DataSourceType.InitialData:
                    return conversationFlow.InitialData;

                case DataSourceType.StepInput:
                    return step.Input;

                case DataSourceType.ConversationData:
                    return conversationFlow.Data;

                case DataSourceType.PreviousStepData:
                    break;

                case DataSourceType.PreviousStepActionResult:
                    if (previousStep == null)
                    {
                        throw new StepNotFoundException("The previous step with given ID could not be found");
                    }

                    return previousStep.Action?.Result;

                case DataSourceType.PreviousStepActionStatus:
                    if (previousStep == null)
                    {
                        throw new StepNotFoundException("The previous step with given ID could not be found");
                    }

                    return previousStep.Action?.Status ?? StepActionStatus.Unknown;

                case DataSourceType.PreviousStepExecutionStatus:
                    if (previousStep == null)
                    {
                        throw new StepNotFoundException("The previous step with given ID could not be found");
                    }

                    return previousStep.ExecutionStatus;

                case DataSourceType.PreviousStepInput:
                    if (previousStep == null)
                    {
                        throw new StepNotFoundException("The previous step with given ID could not be found");
                    }

                    return previousStep?.Input;

                case DataSourceType.LastExecutedStepInput:
                    if (lastExecutedStep == null)
                    {
                        throw new StepNotFoundException("The last executed step could not be found");
                    }

                    return lastExecutedStep.Input;

                case DataSourceType.LastExecutedStepExecutionStatus:
                    if (lastExecutedStep == null)
                    {
                        throw new StepNotFoundException("The last executed step could not be found");
                    }

                    return lastExecutedStep.ExecutionStatus;

                case DataSourceType.LastExecutedStepActionResult:
                    if (lastExecutedStep == null)
                    {
                        throw new StepNotFoundException("The last executed step could not be found");
                    }

                    return lastExecutedStep.Action?.Result;

                case DataSourceType.LastExecutedStepActionStatus:
                    if (lastExecutedStep == null)
                    {
                        throw new StepNotFoundException("The last executed step could not be found");
                    }

                    return lastExecutedStep.Action?.Status ?? StepActionStatus.Unknown;

                case DataSourceType.StepActionResult:
                    return step.Action?.Result;

                case DataSourceType.Guid:
                    return Guid.NewGuid().ToString();

                case DataSourceType.GuidHex:
                    return Guid.NewGuid().ToString("N");

                case DataSourceType.CurrentUtcDateTime:
                    return DateTime.UtcNow;

                case DataSourceType.StepActionStatus:
                    return step.Action?.Status;

                case DataSourceType.StepExecutionStatus:
                    return step.ExecutionStatus;

                case DataSourceType.Intent:
                    break;

                case DataSourceType.Constant:
                    return source.ConstantValue;

                default:
                    break;
            }

            return null;
        }

        private object? CastAndGetValue(string keyComponent, JToken result)
        {
            var valueType = result.Type.ToString();
            switch (valueType)
            {
                case Constants.IntegerType:
                    return result.Value<int>();

                case Constants.FloatType:
                    return result.Value<float>();

                case Constants.BooleanType:
                    return result.Value<bool>();

                case Constants.StringType:
                    return result.Value<string>();

                case Constants.DateType:
                    return result.Value<DateTime>();

                case Constants.NullType:
                    return null;

                case Constants.ObjectType:
                    return result?.Value<object>();

                case Constants.ArrayType:
                    return result?.ToList();

                default:
                    throw new FieldParsingException($"An unknown data type encountered at {keyComponent}");
            }
        }

        private Func<T, T, bool> GetOperator<T>(ComparisonType comparisonType) where T : IComparable<T>
        {
            switch (comparisonType)
            {
                case ComparisonType.IsEqualTo:
                    return Operators.EqualTo;
                case ComparisonType.IsNotEqualTo:
                    return Operators.NotEqualTo;
                case ComparisonType.IsGreaterThan:
                    return Operators.GreaterThan;
                case ComparisonType.IsLessThan:
                    return Operators.LessThan;
                case ComparisonType.IsGreaterThanOrEqual:
                    return Operators.GreaterThanOrEqual;
                case ComparisonType.IsLessThanOrEqual:
                    return Operators.LessThanOrEqual;
                default:
                    throw new ComparisonTypeNotFoundException("The given comparison type is not supported");
            }
        }

        private bool IsSimpleType(object source)
        {
            var sourceType = source.GetType();
            return sourceType == typeof(int) || sourceType == typeof(long) || sourceType == typeof(float) || sourceType == typeof(double) || sourceType == typeof(bool) || sourceType == typeof(string) || sourceType == typeof(DateTime);
        }

        private List<string> GetKeyComponents(string key)
        {
            var keyComponents = key.Split('.');

            List<string> newKeyComponents = new List<string>();

            foreach (var component in keyComponents)
            {
                // If any key has brackets, get the number from the key and append after it
                if (component.Contains('['))
                {
                    var keySubComponents = component.Split('[');
                    var keySubComponent = keySubComponents[0];
                    var index = keySubComponents[1].Split(']')[0];
                    newKeyComponents.Add(keySubComponent);
                    newKeyComponents.Add(index);
                }
                else
                {
                    newKeyComponents.Add(component);
                }
            }

            return newKeyComponents;
        }

        private object? GetValueOfType(object? fieldValue, FieldValueType valueType)
        {
            if (fieldValue == null)
            {
                return null;
            }

            switch (valueType)
            {
                case FieldValueType.Integer:
                    return this.GetValue<int>(fieldValue.ToString());

                case FieldValueType.Enum:
                    return (int)fieldValue;

                case FieldValueType.Fraction:
                    return this.GetValue<double>(fieldValue.ToString());

                case FieldValueType.Boolean:
                    return this.GetValue<bool>(fieldValue.ToString());

                case FieldValueType.String:
                    return (string?)fieldValue;

                case FieldValueType.DateTime:
                    return this.GetValue<DateTime>(fieldValue);

                default:
                    return fieldValue;
            }
        }

        private object? GetTransformedValue(object? value, DataTransformConfiguration transformConfiguration)
        {
            if (value == null)
            {
                return null;
            }

            if (transformConfiguration == null)
            {
                return value;
            }

            var arguments = transformConfiguration.Arguments;

            switch (transformConfiguration.Type)
            {
                case DataTransformOperationType.DateTimeToString:
                    if (value.GetType() != typeof(DateTime))
                    {
                        return null;
                    }

                    object? transformedValue = null;
                    // For DateTime to String transformation, we support only one function argument, which is the format.
                    if (arguments != null && arguments.Any())
                    {
                        transformedValue = ((DateTime)value).ToString((string)arguments[0]);
                    }
                    else
                    {
                        transformedValue = ((DateTime)value).ToString();
                    }

                    try
                    {
                        return this.GetValueOfType(transformedValue, transformConfiguration.OutputType);
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }

                case DataTransformOperationType.EnumerateSourceCollection:
                    break;

                case DataTransformOperationType.None:
                    break;
                case DataTransformOperationType.StringToInteger:
                    break;
                case DataTransformOperationType.StringToBoolean:
                    break;
                case DataTransformOperationType.StringToFraction:
                    break;
                case DataTransformOperationType.StringToDateTime:
                    break;
                case DataTransformOperationType.IntegerToString:
                    break;
                case DataTransformOperationType.FractionToString:
                    break;
                case DataTransformOperationType.BooleanToString:
                    break;
                case DataTransformOperationType.StringReplace:
                    break;
                case DataTransformOperationType.StringSplit:
                    break;
                case DataTransformOperationType.StringJoin:
                    break;
                case DataTransformOperationType.StringToLowerCase:
                    break;
                case DataTransformOperationType.StringToUpperCase:
                    break;
                case DataTransformOperationType.StringToSnakeCase:
                    break;
                case DataTransformOperationType.StringToCamelCase:
                    break;
                default:
                    break;
            }

            return null;
        }

        private bool AreTypesEqual(object? source, object? target, FieldValueType fieldValueType)
        {
            if (source == null || target == null)
            {
                return false;
            }

            switch (fieldValueType)
            {
                case FieldValueType.Integer:
                    return (source?.GetType() == typeof(int) || source?.GetType() == typeof(long)) && (target?.GetType() == typeof(int) || target?.GetType() == typeof(long));

                case FieldValueType.Fraction:
                    return (source?.GetType() == typeof(float) || source?.GetType() == typeof(double) || source?.GetType() == typeof(decimal)) 
                        && (target?.GetType() == typeof(float) || target?.GetType() == typeof(double) || target?.GetType() == typeof(decimal));

                case FieldValueType.Boolean:
                    return source?.GetType() == typeof(float) && target?.GetType() == typeof(float);

                case FieldValueType.Enum:
                    try
                    {
                        var sourceValue = source.GetType() != typeof(long) ? (int)source : Convert.ToInt32(source);
                        var targetValue = target.GetType() != typeof(long) ? (int)target : Convert.ToInt32(target);
                        return sourceValue.GetType() == targetValue.GetType();
                    }
                    catch (Exception)
                    {
                        return false;
                    }

                case FieldValueType.String:
                case FieldValueType.DateTime:
                case FieldValueType.Object:
                case FieldValueType.Array:
                default:
                    return source?.GetType() ==  target?.GetType();
            }
        }

        private List<string> GenerateKeys(object? sourceObject, string key, List<string>? generatedKeys = null, string? currentSubKey = null, string generatedKey = "")
        {
            if (generatedKeys == null)
            {
                generatedKeys = new List<string>();
            }

            if (string.IsNullOrEmpty(key) || sourceObject == null)
            {
                generatedKeys.Add(generatedKey);
                return generatedKeys;
            }

            var keyComponents = key.Split('.')?.ToList();

            if (keyComponents == null)
            {
                throw new InvalidKeyException("The given key is empty");
            }

            var objectString = JsonConvert.SerializeObject(sourceObject);
            var sourceJObject = JObject.Parse(objectString);

            var subKey = currentSubKey ?? keyComponents.First();

            if (subKey.Contains('['))
            {
                var keySubComponents = subKey.Split('[');
                var keySubComponent = keySubComponents[0];
                var indexKey = keySubComponents[1].Split(']')[0];

                if (string.IsNullOrEmpty(indexKey) || !int.TryParse(indexKey, out _))
                {
                    throw new InvalidSyntaxException("Invalid syntax detected while parsing the key");
                }

                int index = int.Parse(indexKey);

                JToken? result = sourceJObject[keySubComponent]?[index];

                if (result == null)
                {
                    generatedKeys.Add(generatedKey);
                    return generatedKeys;
                }

                // Get the object at index
                generatedKey = string.IsNullOrEmpty(generatedKey) ? $"{subKey}" : $"{generatedKey}.{subKey}";
                keyComponents.RemoveAt(0);
                var newKey = string.Join(".", keyComponents);
                // Recurse
                return GenerateKeys(result, newKey, generatedKeys, null, generatedKey);
            }
            else
            {
                JToken? result = sourceJObject[subKey];
                if (this.IsArray(result))
                {
                    // Get count
                    for (int i = 0; i < result.Count(); i++)
                    {
                        var newSubKey = $"{subKey}[{i}]";
                        // Recurse iteratively
                        GenerateKeys(sourceJObject, key, generatedKeys, newSubKey, generatedKey);
                    }

                    generatedKeys.Add(generatedKey);
                    return generatedKeys;
                }
                else
                {
                    // Get the object at key
                    result = sourceJObject[subKey];
                    keyComponents.RemoveAt(0);
                    generatedKey = string.IsNullOrEmpty(generatedKey) ? $"{subKey}" : $"{generatedKey}.{subKey}";
                    var newKey = string.Join(".", keyComponents);
                    // Recurse
                    return GenerateKeys(result, newKey, generatedKeys, null, generatedKey);
                }
            }
        }

        private bool IsArray(object? result)
        {
            return result != null && (result.GetType().ToString() == Constants.ArrayType || result.GetType().ToString().EndsWith(Constants.ArrayType));
        }

        private bool IsValidJson(string strInput)
        {
            if (string.IsNullOrEmpty(strInput)) { return false; }
            strInput = strInput.Trim();
            if((strInput.StartsWith("{") && strInput.EndsWith("}")) || //For Object
                (strInput.StartsWith("[") && strInput.EndsWith("]"))) //For Array
            {
                try
                {
                    var obj = JToken.Parse(strInput);
                    return true;
                }
                catch(JsonReaderException)
                {
                    //Exception in parsing json
                    return false;
                }
                catch(Exception) //some other exception
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
}
