using Microsoft.EntityFrameworkCore;
using WebApplication1.Features.Auth.Domain.Entities;

namespace WebApplication1.Shared.Domain.Common;

public interface IRepository
{
    public DbSet<User> Users { get; set; }
}