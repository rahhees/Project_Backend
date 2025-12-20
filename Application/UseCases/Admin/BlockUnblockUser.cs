using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Admin
{
    public  class BlockUnblockUser
    {
        private readonly IUserRepository _userRepository;

        public BlockUnblockUser(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool?> ExecuteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return null;
            }

            // Toggle the status
            user.IsBlocked = !user.IsBlocked;

            await _userRepository.UpdateAsync(user);

            return user.IsBlocked;
        }
    }
}
