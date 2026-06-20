using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Identity;

namespace LMS.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public List<ApplicationUser> GetAllUsers()
        {
            List<ApplicationUser> collection = _userManager.Users.Where(cat => cat.IsActive == true).ToList();
            return collection;
        }
        public async Task<ApplicationUser> GetUserBy(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<IdentityResult> UpdateUser(ApplicationUser model)
        {
            var existingUser = await _userManager.FindByIdAsync(model.Id);

            existingUser.UserName = model.UserName;
            existingUser.Email = model.Email;
            existingUser.IsAgree = model.IsAgree;
            existingUser.IsActive = model.IsActive;

            return await _userManager.UpdateAsync(existingUser);
        }

        public async Task<IdentityResult> DeleteUser(ApplicationUser model)
        {
            model.IsActive = false;
            return await _userManager.UpdateAsync(model);
        }
    }

    public interface IUserService
    {
        public List<ApplicationUser> GetAllUsers();
        public Task<ApplicationUser> GetUserBy(string id);
        public Task<IdentityResult> UpdateUser(ApplicationUser model);
        public Task<IdentityResult> DeleteUser(ApplicationUser model);
    }
}
