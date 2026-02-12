using Microsoft.EntityFrameworkCore;

namespace Repro;

public class MyDbContext : DbContext
{
    public DbSet<Blog> Blogs => Set<Blog>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=repro.db");
}

public class Blog
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
