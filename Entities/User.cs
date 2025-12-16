using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Tamrin.Entities;

public class User : IdentityUser
{
    public string? OTP { get; set; }
    public User()
    {
        var rg = new Random();
        OTP = rg.Next(1000, 9999).ToString();
    }
}
