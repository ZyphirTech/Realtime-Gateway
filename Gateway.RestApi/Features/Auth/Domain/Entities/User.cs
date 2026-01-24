using WebApplication1.Shared.Domain.Common;

namespace WebApplication1.Features.Auth.Domain.Entities;

public abstract class User: AggregateRoot<Guid>
{
    public User() : base(Guid.NewGuid())
    {}
    public User(Guid id) : base(id)
    {}
    
    public required string FullName { get; set; }             
    public required string Nickname { get; set; }               
    public required string Email { get; set; }                 
    public required string Password { get; set; }            
    public required string Phone { get; set; }
    
    public string? ProfilePictureUrl { get; set; }
    
    public bool IsAvailable { get; set; }
}