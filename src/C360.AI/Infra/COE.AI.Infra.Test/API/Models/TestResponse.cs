using System;

namespace COE.AI.Infra.Tests.API.Models
{
    public class TestResponse<T> where T : new()
    {
        public TestResponse()
        {
            this.Meta = new Meta();
            this.Data = new T();
        }

        public Meta Meta { get; set; }

        public T Data { get; set; }
    }

    public class Meta
    {
        public Meta()
        {
            this.Pagination = new Pagination();
        }

        public Pagination Pagination { get; set; }
    }

    public class Pagination
    {
        public Pagination()
        {
            this.Links = new Links();
        }

        public int Total { get; set; }

        public int Pages { get; set; }

        public int Page { get; set; }

        public int Limit { get; set; }

        public Links Links { get; set; }
    }

    public class Links
    {
        public string Previous { get; set; }

        public string Current { get; set; }

        public string Next { get; set; }
    }

    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Name { get; set; }

        public string Gender { get; set; }

        public string Status { get; set; }
    }
}
