using MediaHarbor.Models.Persistence.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace MediaHarbor.Models.Persistence.Context;

public class HarborUser : 
    IdentityUser<Guid>,
    IPersistenceEntity
{
}