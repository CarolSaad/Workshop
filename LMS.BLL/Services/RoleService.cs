using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LMS.BLL.Models;
using LMS.DAL.Entities;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Identity;

namespace LMS.BLL.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public List<ApplicationRole> GetAllRoles()
        {
            List<ApplicationRole> collection = _roleManager.Roles.Where(cat => cat.IsActive == true).ToList();
            return collection;
        }

        public async Task<ApplicationRole> GetRoleBy(string id)
        {
            return await _roleManager.FindByIdAsync(id);
        }

        public async Task<IdentityResult> CreateRole(ApplicationRole model)
        {
            return await _roleManager.CreateAsync(model);
        }

        public async Task<IdentityResult> UpdateRole(ApplicationRole model)
        {
            var existingRole = await _roleManager.FindByIdAsync(model.Id);

            existingRole.Name = model.Name;
            existingRole.NormalizedName = model.Name.ToUpperInvariant();
            existingRole.IsActive = model.IsActive;

            return await _roleManager.UpdateAsync(existingRole);
        }

        public async Task<IdentityResult> DeleteRole(ApplicationRole model)
        {
            model.IsActive = false;
            return await _roleManager.UpdateAsync(model);
        }

        public async Task<List<UserInRoleDTO>> GetUserInRole(string RoleId)
        {
            var role = await _roleManager.FindByIdAsync(RoleId);

            var model = new List<UserInRoleDTO>();

            foreach (var user in _userManager.Users.ToList())
            {
                var userInRole = new UserInRoleDTO()
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    userInRole.IsSelected = true;
                }
                else
                {
                    userInRole.IsSelected = false;
                }
                model.Add(userInRole);
            }
            return model;
        }

        public async Task<IdentityResult> AssignUserToRole(List<UserInRoleDTO> model, string RoleId)
        {
            var role = await _roleManager.FindByIdAsync(RoleId);
            IdentityResult result = null;

            for (int i = 0; i < model.Count; i++)
            {
                var user = await _userManager.FindByIdAsync(model[i].UserId);
                if (model[i].IsSelected && !(await _userManager.IsInRoleAsync(user, role.Name)))
                {
                    result = await _userManager.AddToRoleAsync(user, role.Name);
                }
                if (!model[i].IsSelected && (await _userManager.IsInRoleAsync(user, role.Name)))
                {
                    result = await _userManager.RemoveFromRoleAsync(user, role.Name);
                }
            }
            return result;
        }
    }

    public interface IRoleService
    {
        public List<ApplicationRole> GetAllRoles();
        public Task<ApplicationRole> GetRoleBy(string id);
        public Task<IdentityResult> CreateRole(ApplicationRole model);
        public Task<IdentityResult> UpdateRole(ApplicationRole model);
        public Task<IdentityResult> DeleteRole(ApplicationRole model);
        public Task<List<UserInRoleDTO>> GetUserInRole(string RoleId);
        public Task<IdentityResult> AssignUserToRole(List<UserInRoleDTO> model, string RoleId);
    }
}
