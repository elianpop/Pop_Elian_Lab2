using Microsoft.EntityFrameworkCore;

public class Pop_ELian_Lab2Context(DbContextOptions<Pop_ELian_Lab2Context> options) : DbContext(options)
{
    public DbSet<Pop_ELian_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Pop_ELian_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Pop_ELian_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<Pop_ELian_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<Pop_ELian_Lab2.Models.Member> Member { get; set; } = default!;
    public DbSet<Pop_ELian_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
}
