using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<PromptHistory> PromptHistories { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}