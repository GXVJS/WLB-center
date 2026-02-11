using System;
using System.Collections.Generic;
using System.Text;

namespace WLBCenter.Application.Auth.DTO
{
    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

}
