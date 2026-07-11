using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Domain.Enums;

/// <summary>
/// Reference enum for the roles used in the system. The DB itself stores the role as
/// a string (see User.Role) so this is mainly for compile-time safety when writing code
/// that needs to reason about roles (e.g. seeding, tests).
/// </summary>
public enum UserRole
{
    User = 0,
    Admin = 1
}

