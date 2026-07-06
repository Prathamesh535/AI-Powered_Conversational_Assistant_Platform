using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest;
using COE.AI.Flow.Steps.ApiRequest.Contracts;
using COE.AI.Infra.Contracts.API;
using COE.AI.Infra.Models.API;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.ApiRequest
{
    public class ApiRequestActionExecutor : IStepActionExecutor, IApiRequestActionExecutor
    {
        public IApiClient ApiClient { get; set; }
        
        public IApiEntityValueMapper ApiEntityValueMapper { get; }

        public ApiRequestActionExecutor(IApiClient apiClient, IApiEntityValueMapper apiEntityValueMapper)
        {
            this.ApiClient = apiClient;
            ApiEntityValueMapper = apiEntityValueMapper;
        }

        public Task<ActionExecutionResult> ExecuteAction(ConversationFlow conversationFlow, Step step)
        {

            var apiRequest = this.GetApiRequestFromStep(conversationFlow, step);

            if (apiRequest.Headers.Any())
            {
                foreach (var header in apiRequest.Headers)
                {
                    this.ApiClient.AddHeader(header.Key, header.Value);
                }
            }

            var actionExecutionResult = new ActionExecutionResult();

            try
            {
                actionExecutionResult = this.ExecuteApiRequest(apiRequest);
            }
            catch (Exception e)
            {
                actionExecutionResult.Error = e;
                actionExecutionResult.Status = StepActionStatus.Aborted;
            }

            return Task.FromResult(actionExecutionResult);
        }

        public BaseApiRequest<object> GetApiRequestFromStep(ConversationFlow conversationFlow, Step step)
        {
            var stepAction = (ApiRequestAction)step.Action;

            if (stepAction.Configuration.EntityMaps != null && stepAction.Configuration.EntityMaps.Any())
            {
                this.ApiEntityValueMapper.MapApiRequestEntities(stepAction.Configuration, conversationFlow, step);
            }

            var url = stepAction.Configuration.Request.Url;
            var headers = stepAction.Configuration.Request.Headers;
            var queryParams = stepAction.Configuration.Request.Params;
            var body = stepAction.Configuration.Request.Body;

            var apiRequest = new BaseApiRequest<object>();

            apiRequest.Url = url;

            if (queryParams != null && queryParams.Any())
            {
                foreach (var queryParam in queryParams)
                {
                    apiRequest.QueryParams.Add(new RequestParam
                    {
                        Key = queryParam.Key,
                        Value = queryParam.Value,
                    });
                }
            }

            if (headers != null && headers.Any())
            {
                foreach (var header in headers)
                {
                    apiRequest.Headers.Add(new RequestParam
                    {
                        Key = header.Key,
                        Value = header.Value,
                    });
                }
            }

            if (body != null)
            {
                apiRequest.Body = body;
            }

            return apiRequest;
        }

        public ActionExecutionResult ExecuteApiRequest(BaseApiRequest<object> apiRequest)
        {
            var actionExecutionResult = new ActionExecutionResult();
            IApiResponse<object>? response = apiRequest.Method switch
            {
                HttpMethod.GET => this.ApiClient.Get<object>(apiRequest.Url, apiRequest),
                HttpMethod.POST => this.ApiClient.Post(apiRequest.Url, apiRequest),
                HttpMethod.PUT => this.ApiClient.Put(apiRequest.Url, apiRequest),
                HttpMethod.DELETE => this.ApiClient.Delete(apiRequest.Url, apiRequest),
                _ => throw new NotImplementedException("Only GET, PUT, POST and DELETE calls are currently supported."),
            };
            if (!response.IsSuccess)
            {
                actionExecutionResult.Data = response.Error;
                actionExecutionResult.Status = StepActionStatus.CompletedUnsuccessfully;
            }
            else
            {
                actionExecutionResult.Data = response.Content;
                actionExecutionResult.Status = StepActionStatus.CompletedSuccessfully;
            }

            return actionExecutionResult;
        }
    }
}
