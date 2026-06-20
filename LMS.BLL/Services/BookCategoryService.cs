using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LMS.BLL.Models;
using LMS.BLL.Repository;
using LMS.DAL.Entities;

namespace LMS.BLL.Services
{
    public class BookCategoryService : IBookCategoryService
    {
        private readonly IGenericRepository<Category> _genericRepo;
        private readonly IMapper _mapper;

        public BookCategoryService(IGenericRepository<Category> genericRepo, IMapper mapper)
        {
            _genericRepo = genericRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllCategories(int pageNumber, int pageSize)
        {
            var skipValue = (pageNumber - 1) * pageSize;

            IEnumerable<Category> collection = await _genericRepo.GetAllAsync(
                cat => cat.IsActive == true,
                orderBy : a => a.OrderBy(a => a.Name),
                skip : skipValue,
                take : pageSize
            );

            var categoriesDTO = _mapper.Map<IEnumerable<CategoryDTO>>(collection);
            return categoriesDTO;
        }
        public async Task<IEnumerable<CategoryDTO>> GetAllCategories()
        {

            IEnumerable<Category> collection = await _genericRepo.GetAllAsync(
                cat => cat.IsActive == true,
                orderBy: a => a.OrderBy(a => a.Name)
            );

            var categoriesDTO = _mapper.Map<IEnumerable<CategoryDTO>>(collection);
            return categoriesDTO;
        }

        public async Task<CategoryDTO> GetCategoryBy(int id)
        {
            Category category = await _genericRepo.GetByAsync(cat => cat.IsActive == true && cat.Id == id);
            var categoryDTO = _mapper.Map<CategoryDTO>(category);
            return categoryDTO;
        }

        public async Task CreateCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result = _genericRepo.Create(category);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }
        public async Task UpdateCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result = _genericRepo.Update(category);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }

        public async Task DeleteCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result = _genericRepo.Delete(category);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }
    }

    public interface IBookCategoryService
    {
        public Task<IEnumerable<CategoryDTO>> GetAllCategories(int pageNumber, int pageSize);
        public Task<IEnumerable<CategoryDTO>> GetAllCategories();
        public Task<CategoryDTO> GetCategoryBy(int id);
        public Task CreateCategory(CategoryDTO model);
        public Task UpdateCategory(CategoryDTO model);
        public Task DeleteCategory(CategoryDTO model);
    }
}
