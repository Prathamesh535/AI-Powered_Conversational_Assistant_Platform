using COE.AI.Infra.Contracts.API;
using COE.AI.Infra.Models.API;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Infra.API
{
    public abstract class BaseApiClient : IApiClient
    {
        public string BaseUrl { get; set; }

        protected RestClient RestClient { get; set; }

        public ApiHeaders ApiHeaders { get; protected set; }

        protected BaseApiClient(string baseUrl)
        {
            this.BaseUrl = baseUrl;
            RestClient = new RestClient(baseUrl);
        }

        protected BaseApiClient()
        {
            if (this.ApiHeaders == null)
            {
                this.ApiHeaders = new ApiHeaders();
            }

            this.ApiHeaders.Add(HeaderNames.ContentType, ApiConstants.ApplicationJson);
            this.RestClient = new RestClient();
        }

        public IApiResponse Delete(string url, IApiRequest request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.DELETE);
            if (request != null && request.QueryParams != null && request.QueryParams.Any())
            {
                foreach (var param in request.QueryParams)
                {
                    restRequest.AddQueryParameter(param.Key, param.Value);
                }
            }

            var response = Execute(restRequest);
            return response;
        }

        public IApiResponse<T> Delete<T>(string url, IApiRequest<T> request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.DELETE);

            if (request != null && request.QueryParams != null && request.QueryParams.Any())
            {
                foreach (var param in request.QueryParams)
                {
                    restRequest.AddQueryParameter(param.Key, param.Value);
                }
            }

            var response = Execute<T>(restRequest);
            return response;
        }

        public IApiResponse Get(string url, IApiRequest request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.GET);
            if (request != null && request.QueryParams != null && request.QueryParams.Any())
            {
                foreach (var param in request.QueryParams)
                {
                    restRequest.AddQueryParameter(param.Key, param.Value);
                }
            }

            return Execute(restRequest);
        }

        public IApiResponse<T> Get<T>(string url, IApiRequest request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.GET);
            if (request != null && request.QueryParams.Any())
            {
                foreach (var param in request.QueryParams)
                {
                    restRequest.AddQueryParameter(param.Key, param.Value);
                }
            }

            return Execute<T>(restRequest);
        }

        public IApiResponse Post(string url, object payload, IApiRequest request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.POST);

            if (request != null)
            {
                if (request.QueryParams != null && request.QueryParams.Any())
                {
                    foreach (var param in request.QueryParams)
                    {
                        restRequest.AddQueryParameter(param.Key, param.Value);
                    }
                }

                restRequest.AddJsonBody(payload);
            }

            var response = Execute(restRequest);
            return response;
        }

        public IApiResponse<T> Post<T>(string url, IApiRequest<T> request = null) where T : new()
        {
            return this.Post<T, T>(url, request);
        }

        public IApiResponse<Res> Post<Req, Res>(string url, IApiRequest<Req> request = null) where Req : new()
        {
            RestRequest restRequest = new RestRequest(url, Method.POST);

            if (request != null)
            {
                if (request.QueryParams != null && request.QueryParams.Any())
                {
                    foreach (var param in request.QueryParams)
                    {
                        restRequest.AddQueryParameter(param.Key, param.Value);
                    }
                }

                restRequest.AddJsonBody(request.Body);
            }

            var response = Execute<Res>(restRequest);
            return response;
        }

        public IApiResponse Put(string url, object payload, IApiRequest request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.PUT);
            if (request != null)
            {
                if (request.QueryParams != null && request.QueryParams.Any())
                {
                    foreach (var param in request.QueryParams)
                    {
                        restRequest.AddQueryParameter(param.Key, param.Value);
                    }
                }

                restRequest.AddJsonBody(payload);
            }

            var response = Execute(restRequest);
            return response;
        }

        public IApiResponse<T> Put<T>(string url, IApiRequest<T> request = null)
        {
            return this.Put<T, T>(url, request);
        }

        public IApiResponse<Res> Put<Req, Res>(string url, IApiRequest<Req> request = null)
        {
            RestRequest restRequest = new RestRequest(url, Method.PUT);
            if (request != null)
            {
                if (request.QueryParams != null && request.QueryParams.Any())
                {
                    foreach (var param in request.QueryParams)
                    {
                        restRequest.AddQueryParameter(param.Key, param.Value);
                    }
                }

                restRequest.AddJsonBody(request.Body);
            }

            var response = Execute<Res>(restRequest);
            return response;
        }

        protected virtual IApiResponse Execute(IRestRequest request)
        {
            IApiResponse apiResponse = new BaseApiResponse();
            try
            {
                request.AddHeaders(this.ApiHeaders.SelectMany(h => h.Value.Select(v => KeyValuePair.Create(h.Key, v))).ToList());
                request.JsonSerializer = Serializers.JsonSerializer.Default;
                IRestResponse response = RestClient.Execute(request);
                apiResponse = new BaseApiResponse
                {
                    StatusCode = response.StatusCode
                };

                if (response.IsSuccessful)
                {
                    apiResponse.IsSuccess = true;
                }
                else
                {
                    apiResponse.IsSuccess = false;
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        apiResponse.Error = response.Content;
                    }
                    else
                    {
                        apiResponse.Error = response.ErrorMessage;
                    }
                }
            }
            catch
            {
                // Log the error
            }

            return apiResponse;
        }

        public IApiResponse<T> Execute<T>(IRestRequest request)
        {
            IApiResponse<T> apiResponse = new BaseApiResponse<T>();
            IRestResponse response = default;

            try
            {
                try
                {
                    if (this.ApiHeaders != null)
                    {
                        request.AddHeaders(this.ApiHeaders.SelectMany(h => h.Value.Select(v => KeyValuePair.Create(h.Key, v))).ToList());
                    }

                    request.JsonSerializer = Serializers.JsonSerializer.Default;
                    response = RestClient.Execute(request);
                    apiResponse.StatusCode = response.StatusCode;
                }
                catch
                {
                    // Log the error
                }

                if (response.IsSuccessful)
                {
                    try
                    {
                        apiResponse.Content = JsonConvert.DeserializeObject<T>(response.Content);

                    }
                    catch (Exception ex)
                    {
                        // Log the error
                        apiResponse.Error = ex.Message;
                    }

                    apiResponse.IsSuccess = true;
                }
                else
                {
                    apiResponse.IsSuccess = false;

                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        apiResponse.Error = response.Content;
                    }
                    else
                    {
                        apiResponse.Error = response.ErrorMessage;
                    }
                }
            }
            catch
            {
                // Log the error
            }

            return apiResponse;
        }

        public void AddHeader(string key, string value)
        {
            this.ApiHeaders.Add(key, value);
        }

        public void SetBaseUrl(string baseUrl)
        {
            if (baseUrl == null)
            {
                throw new ArgumentNullException("The base URL cannot be null");
            }

            this.RestClient = new RestClient(baseUrl);
        }
    }
}
