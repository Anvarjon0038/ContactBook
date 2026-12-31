using ContactBook.Models;
using Microsoft.EntityFrameworkCore;
namespace ContactBook.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> op) : base(op)
    {
        
    }
    
    public DbSet<Contact> Contacts { get; set; }
    
}