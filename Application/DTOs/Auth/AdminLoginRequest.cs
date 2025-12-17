using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public  class AdminLoginRequest
    {
        public string AdminEmail { get; set; }
        
        public string AdminPassword { get; set; }
    }
}
