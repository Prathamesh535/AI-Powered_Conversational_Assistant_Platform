using COE.AI.Infra.Models.API;
using COE.AI.Infra.Tests.API.Clients;
using COE.AI.Infra.Tests.API.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace COE.AI.Infra.Tests.API
{
    public class BaseAPITest
    {
        public ITestApiClient ApiClient { get; set; }

        public ITestAuthorizedApiClient AuthorizedApiClient { get; set; }

        private IServiceProvider ServiceProvider { get; set; }

        public BaseAPITest()
        {
            this.ApiClient = this.ServiceProvider.GetRequiredService<ITestApiClient>();
            this.AuthorizedApiClient = this.ServiceProvider.GetRequiredService<ITestAuthorizedApiClient>();
        }

        [Fact]
        public void TestHttpGetMany()
        {
            var res = this.ApiClient.Get<TestResponse<List<User>>>(Constants.TestUsersPath);
            Assert.NotNull(res);
            Assert.NotNull(res.Content);
            Assert.NotNull(res.Content.Data);
            Assert.Null(res.Error);
            Assert.True(res.IsSuccess);
        }

        [Fact]
        public void TestHttpGet()
        {
            var randomUser = this.GetRandomUser();
            var res = this.ApiClient.Get<TestResponse<User>>($"{Constants.TestUsersPath}/{randomUser.Id}");
            Assert.NotNull(res);
            Assert.NotNull(res.Content);
            Assert.NotNull(res.Content.Data);
            Assert.Null(res.Error);
            Assert.True(res.IsSuccess);

            var user = res.Content.Data;
            Assert.True(user.Id == randomUser.Id);
            Assert.True(string.Equals(user.Name, randomUser.Name));
            Assert.True(string.Equals(user.Email, randomUser.Email));
            Assert.True(string.Equals(user.Status, randomUser.Status));
        }

        [Fact]
        public void TestHttpPost()
        {
            var randomSuffix = Guid.NewGuid().ToString("N").Substring(0, 6);
            var newUser = new User
            {
                Name = "Rama Prasad " + randomSuffix,
                Email = $"rprasad-{randomSuffix}@example.com",
                Gender = "male",
                Status = "active",
            };

            var req = new BaseApiRequest<User>
            {
                Body = newUser
            };

            var res = this.AuthorizedApiClient.Post<User, TestResponse<User>>(Constants.TestUsersPath, req);
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);

            var createdUser = res.Content.Data;
            Assert.NotNull(createdUser);
            Assert.Equal(newUser.Name, createdUser.Name);
            Assert.NotEqual(0, createdUser.Id);
        }

        [Fact]
        public void TestHttpPut()
        {
            var randomUser = this.GetRandomUser();
            var updatePrefix = " Updated";

            randomUser.Name += updatePrefix;

            var request = new BaseApiRequest<User>
            {
                Body = randomUser,
            };

            var res = this.AuthorizedApiClient.Put<User, TestResponse<User>>($"{Constants.TestUsersPath}/{randomUser.Id}", request);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            Assert.NotNull(res.Content);
            Assert.Null(res.Error);

            var user = res.Content.Data;
            Assert.EndsWith(randomUser.Name, user.Name);
        }

        [Fact]
        public void TestHttpDelete()
        {
            var randomUser = this.GetRandomUser();
            var res = this.AuthorizedApiClient.Delete($"{Constants.TestUsersPath}/{randomUser.Id}");
            Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

            var userResponse = this.ApiClient.Get<TestResponse<User>>($"{Constants.TestUsersPath}/{randomUser.Id}");
            Assert.Equal(HttpStatusCode.NotFound, userResponse.StatusCode);
        }

        public virtual IServiceProvider InitializeIOC()
        {
            var services = new ServiceCollection();
            services.AddScoped<ITestApiClient>(sp => new TestApiClient(Constants.TestBaseURL));

            services.AddScoped<ITestAuthorizedApiClient>(sp => new TestAuthorizedApiClient(
                Constants.TestBaseURL,
                new Dictionary<string, string>
                {
                    { HeaderNames.Authorization, $"Bearer {Constants.ApiKey}" }
                }
            ));

            return services.BuildServiceProvider();
        }

        private User GetRandomUser()
        {
            var usersResponse = this.ApiClient.Get<TestResponse<List<User>>>(Constants.TestUsersPath);
            var users = usersResponse.Content.Data;
            Random r = new Random();
            int index = r.Next(0, users.Count);
            var randomUser = users[index];
            return randomUser;
        }
    }
}
