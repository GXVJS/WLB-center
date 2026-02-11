using System;
using System.Collections.Generic;
using System.Text;
using WLBCenter.Domain.Entities;

namespace WLBCenter.Application.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(string email, string password, string fullName);
    }
}
