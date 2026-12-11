
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
