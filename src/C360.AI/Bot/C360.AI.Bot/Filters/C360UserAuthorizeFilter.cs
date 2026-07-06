using C360.AI.Bot.Core.API;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;
using System.Net;

namespace C360.AI.Bot.Filters
{
    public class C360UserAuthorizeFilter : IAuthorizationFilter
    {
        private C360ProfileService C360ProfileService { get; set; }

        public C360UserAuthorizeFilter(C360ProfileService c360ProfileService)
        {
            this.C360ProfileService = c360ProfileService;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var accessTokenKey = "accesstoken";
            var customerIdKey = "customerid";

            // Extract JWT from the header
            context.HttpContext.Request.Headers.TryGetValue(accessTokenKey, out var tokenValue);
            context.HttpContext.Request.Headers.TryGetValue(customerIdKey, out var customerIdValue);

            var accessToken = tokenValue.ToString();
            var customerId = customerIdValue.ToString();

            this.C360ProfileService.AddHeader(accessTokenKey, accessToken);
            this.C360ProfileService.AddHeader(customerIdKey, customerId);
            this.C360ProfileService.AddHeader(HeaderNames.Authorization, $"Bearer {accessToken}");

            // Do an API call using the JWT
            var result = this.C360ProfileService.GetProfileResponse().GetAwaiter().GetResult();

            // If the result isn't 200, forbid the user from accesing the resource.
            if (result.StatusCode != HttpStatusCode.OK)
            {
                context.Result = new StatusCodeResult((int)HttpStatusCode.Forbidden);
                return;
            }
        }
    }
}
