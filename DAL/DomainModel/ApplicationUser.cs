using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DomainModel
{
    public class ApplicationUser:IdentityUser
    {
        public bool IsAgree { get; set; }
    }
}
