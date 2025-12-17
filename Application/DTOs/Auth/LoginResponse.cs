using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public  class LoginResponse
    {
        //public string Message { get; set; } 
        public string AccessToken { get; set; } 

        public string RefreshToken { get; set; } 

        //public DateTime AccessTokenExpiry { get; set; };

        //public UserResponse User { get; set; } = null!;
    }
}
