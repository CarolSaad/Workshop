using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LMS.BLL.Models;
using LMS.BLL.Repository;
using LMS.DAL.Entities;

namespace LMS.BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IGenericRepository<Book> _genericRepo;
        private readonly IMapper _mapper;

        public BookService(IGenericRepository<Book> genericRepo, IMapper mapper)
        {
            _genericRepo = genericRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDTO>> GetAllBooks(int pageNumber, int pageSize)
        {
            var skipValue = (pageNumber - 1) * pageSize;

            IEnumerable<Book> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Book, object>>>
                {
                    a => a.Category
                },
                orderBy: a => a.OrderBy(a => a.Title),
                skip: skipValue,
                take: pageSize
            );

            var booksDTO = _mapper.Map<IEnumerable<BookDTO>>(collection);
            return booksDTO;
        }

        public async Task<IEnumerable<BookDTO>> GetAllBooks()
        {
            IEnumerable<Book> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Book, object>>>
                {
                    a => a.Category
                },
                orderBy: a => a.OrderBy(a => a.Title)
            );

            var booksDTO = _mapper.Map<IEnumerable<BookDTO>>(collection);
            return booksDTO;
        }

        public async Task<BookDTO> GetBookBy(int id)
        {
            Book book = await _genericRepo.GetByAsync(cat => cat.IsActive == true && cat.Id == id,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Book, object>>>
                {
                    a => a.Category
                });
            var bookDTO = _mapper.Map<BookDTO>(book);
            return bookDTO;
        }

        public async Task<IEnumerable<BookDTO>> GetBooksByCategory(int categoryId)
        {
            IEnumerable<Book> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true && cat.CategoryId == categoryId);

            var booksDTO = _mapper.Map<IEnumerable<BookDTO>>(collection);
            return booksDTO;
        }

        public async Task CreateBook(BookDTO model)
        {
            var book = _mapper.Map<Book>(model);
            bool result = _genericRepo.Create(book);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }
        public async Task UpdateBook(BookDTO model)
        {
            var book = _mapper.Map<Book>(model);
            bool result = _genericRepo.Update(book);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }

        public async Task DeleteBook(BookDTO model)
        {
            var book = _mapper.Map<Book>(model);
            bool result = _genericRepo.Delete(book);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }
    }

    public interface IBookService
    {
        public Task<IEnumerable<BookDTO>> GetAllBooks(int pageNumber, int pageSize);
        public Task<IEnumerable<BookDTO>> GetAllBooks();
        public Task<BookDTO> GetBookBy(int id);
        public Task CreateBook(BookDTO model);
        public Task UpdateBook(BookDTO model);
        public Task DeleteBook(BookDTO model);
        public Task<IEnumerable<BookDTO>> GetBooksByCategory(int categoryId);
    }
}
