using BlazorCrudApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorCrudApp.Services
{
    public class BlazorCrudContext : DbContext
    {
        public BlazorCrudContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Client> clients { get; set; }
    }
}
