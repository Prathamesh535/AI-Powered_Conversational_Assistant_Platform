using COE.AI.Common.Models;
using COE.AI.Flow.Models;
using COE.AI.Infra.Models.Core;
using COE.AI.Infra.Models.Core.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace COE.AI.Infra.Data.SQL
{
    public class BotDBContext : DbContext
    {
        public virtual DbSet<BotResponse> BotResponses { get; set; }

        public virtual DbSet<Intent> Intent { get; set; }

        public virtual DbSet<NoneIntents> NoneIntents { get; set; }

        public virtual DbSet<BotCard> BotCard { get; set; }

        public virtual DbSet<BotCardAction> BotCardAction { get; set; }

        public virtual DbSet<BotCardEntity> BotCardEntity { get; set; }

        public virtual DbSet<BotCardEntityValue> BotCardEntityValue { get; set; }

        public virtual DbSet<BotCardEntityValueView> BotCardEntityValueView { get; set; }

        private readonly bool _enableConfigBuilding = true;

        public BotDBContext()
        {
        }

        public BotDBContext(DbContextOptions<BotDBContext> options) : base(options)
        {
        }

        public BotDBContext(DbContextOptions<BotDBContext> options, bool disableConfig) : base(options)
        {
            this._enableConfigBuilding = !disableConfig;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (this._enableConfigBuilding)
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json");
                var config = builder.Build();
                var connectionString = config.GetConnectionString("DBConnectionString");

                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseSqlServer(connectionString);
                }
            }
        }
    }
}
