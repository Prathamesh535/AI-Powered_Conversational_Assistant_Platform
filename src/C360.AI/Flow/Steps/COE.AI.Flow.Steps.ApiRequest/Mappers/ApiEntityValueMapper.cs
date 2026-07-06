using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Steps.ApiRequest.Contracts;
using System;

namespace COE.AI.Flow.Steps.ApiRequest.Mappers
{
    public class ApiEntityValueMapper : IApiEntityValueMapper
    {
        public IFieldsResolver FieldsResolverService { get; private set; }

        public ApiEntityValueMapper(IFieldsResolver fieldsResolverService)
        {
            this.FieldsResolverService = fieldsResolverService;
        }

        public void MapApiRequestEntities(ApiRequestActionConfiguration actionConfiguration, ConversationFlow conversationFlow, Step step)
        {
            if (actionConfiguration != null && actionConfiguration.EntityMaps != null)
            {
                foreach (var entityMap in actionConfiguration.EntityMaps)
                {
                    var sourceValue = this.FieldsResolverService.GetValueFromSource(entityMap.Source, conversationFlow, step);
                    if (sourceValue == null)
                    {
                        continue;
                    }

                    switch (entityMap.Target.Type)
                    {
                        // TODO VALIDATION: entityMap.Target.Key should not be null or empty
                        case ApiRequestActionTargetEntityType.Params:
                            actionConfiguration.Request.Params.Add(entityMap.Target.Key, (string)sourceValue);
                            break;

                        case ApiRequestActionTargetEntityType.Headers:
                            actionConfiguration.Request.Headers.Add(entityMap.Target.Key, (string)sourceValue);
                            break;

                        case ApiRequestActionTargetEntityType.Url:
                            actionConfiguration.Request.Url = (string)sourceValue;
                            break;

                        case ApiRequestActionTargetEntityType.Body:
                            // TODO: Implement this
                            throw new NotImplementedException("Mapping data to body hasn't been implemented yet");

                        case ApiRequestActionTargetEntityType.Unknown:
                        default:
                            throw new InvalidOperationException("The given API requestion action target type could not be found");
                    }
                }
            }
        }
    }
}
