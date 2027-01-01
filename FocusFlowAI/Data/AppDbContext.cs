using FocusFlowAI.Models;
using Microsoft.EntityFrameworkCore;

namespace FocusFlowAI.Data;


public class AppDbContext  : DbContext
{
    
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {
        
    }

    public DbSet<ActionItem> ActionItems {get; set;}
}
