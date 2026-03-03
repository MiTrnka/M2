using kCollectMobileClient.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace kCollectMobileClient.Database
{
    public class kCollectClientDbContext : DbContext
    {
        public kCollectClientDbContext(string connectionString)
          : base(new DbContextOptionsBuilder<kCollectClientDbContext>().UseSqlite(connectionString).Options)
        {
        }

        public kCollectClientDbContext(DbContextOptions<kCollectClientDbContext> options)
            : base(options)
        {
            SQLitePCL.Batteries_V2.Init();
        }

        public DbSet<BinarySound> Sounds { get; set; }
        public DbSet<Process> Processes { get; set; }
        public DbSet<GlobalDataDefinition> GlobalDataDefinition { get; set; }
        public DbSet<Data> Data { get; set; }
        public DbSet<GlobalData> GlobalData { get; set; }
        public DbSet<MediaBinaryEntity> MediaBinaryEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
