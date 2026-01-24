using Microsoft.EntityFrameworkCore;
using WebApplication1.Features.Auth.Domain.Entities;
using WebApplication1.Shared.Domain.Common;

namespace WebApplication1.Shared.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IRepository
{
    public DbSet<User> Users { get; set; }
}