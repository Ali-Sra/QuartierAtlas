using Microsoft.EntityFrameworkCore;

public class AppDbContext(string connection) : DbContext
{
    public DbSet<SocialRequest> Requests => Set<SocialRequest>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseNpgsql(connection);
    protected override void OnModelCreating(ModelBuilder builder)
    {
        var request = builder.Entity<SocialRequest>();
        request.ToTable("requests", "quartieratlas");
        request.HasKey(r=>r.Id);
        foreach (var column in request.Metadata.GetProperties())
            column.SetColumnName(column.Name.ToLowerInvariant());
    }
}
