using Microsoft.EntityFrameworkCore;

namespace Dal
{
    public class ProtectedSpacesDB:DbContext
    {
        public DbSet<Core.Models.Shelter> Shelters { get; set; }
        public DbSet<Core.Models.BuildingType> BuildingTypes { get; set; }
        public DbSet<Core.Models.Review> Reviews { get; set; }
        public DbSet<Core.Models.ReviewImage> ReviewImages { get; set; }

        public ProtectedSpacesDB(DbContextOptions<ProtectedSpacesDB> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
     => optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=ProtectedSpacesDB;Trusted_Connection=True;TrustServerCertificate=True");

    }
}
