namespace COE.AI.Infra.Models.Azure
{
    public partial class CosmosConfig
    {
        public string ConnectionString { get; set; }

        public string Database { get; set; }

        public string Collection { get; set; }

        public string NoneCollection { get; set; }
    }
}
