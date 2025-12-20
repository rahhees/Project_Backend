using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Admin
{
    public  class DeleteUserCase
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
           
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return false;
            }

         
            await _userRepository.DeleteAsync(user);
            return true;
        }
    }
}
