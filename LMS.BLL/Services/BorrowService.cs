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
    public class BorrowService : IBorrowService
    {
        private readonly IGenericRepository<Borrow> _genericRepo;
        private readonly IMapper _mapper;

        public BorrowService(IGenericRepository<Borrow> genericRepo, IMapper mapper)
        {
            _genericRepo = genericRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BorrowDTO>> GetAllBorrows(int pageNumber, int pageSize)
        {
            var skipValue = (pageNumber - 1) * pageSize;

            IEnumerable<Borrow> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Borrow, object>>>
                {
                    a => a.UserId,
                    b => b.BookId
                },
                orderBy: a => a.OrderBy(a => a.Id),
                skip: skipValue,
                take: pageSize
            );

            var borrowDTO = _mapper.Map<IEnumerable<BorrowDTO>>(collection);
            return borrowDTO;
        }

        public async Task<IEnumerable<BorrowDTO>> GetAllBorrows()
        {
            IEnumerable<Borrow> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Borrow, object>>>
                {
                    a => a.UserId,
                    b => b.BookId
                },
                orderBy: a => a.OrderBy(a => a.Id)
            );

            var borrowDTO = _mapper.Map<IEnumerable<BorrowDTO>>(collection);
            return borrowDTO;
        }

        public async Task<BorrowDTO> GetBorrowBy(int id)
        {
            Borrow book = await _genericRepo.GetByAsync(cat => cat.IsActive == true && cat.Id == id,
                includeProperties: new List<System.Linq.Expressions.Expression<Func<Borrow, object>>>
                {
                    a => a.UserId,
                    b => b.BookId    
                });
            var borrowDTO = _mapper.Map<BorrowDTO>(book);
            return borrowDTO;
        }

        public async Task<IEnumerable<Borrow>> GetBorrowsByBookWithUsers(int bookId)
        {
            var borrows = await _genericRepo.GetAllAsync(
                filter: b => b.IsActive && b.BookId == bookId,
                includeProperties: new List<Expression<Func<Borrow, object>>>
                {
                    b => b.User
                },
                orderBy: a => a.OrderBy(a => a.User.UserName)
            );
            return borrows;
        }

        public async Task<IEnumerable<BorrowDTO>> GetBorrowByBook(int bookId)
        {
            IEnumerable<Borrow> collection = await _genericRepo.GetAllAsync(
                filter: cat => cat.IsActive == true && cat.BookId == bookId,
                orderBy: a => a.OrderBy(a => a.Book.Title));

            var booksDTO = _mapper.Map<IEnumerable<BorrowDTO>>(collection);
            return booksDTO;
        }

        public async Task CreateBorrow(BorrowDTO model)
        {
            var book = _mapper.Map<Borrow>(model);
            bool result = _genericRepo.Update(book);

            if (result)
            {
                await _genericRepo.SaveAsync();
            }

            return;
        }
    }

    public interface IBorrowService
    {
        public Task<IEnumerable<BorrowDTO>> GetAllBorrows(int pageNumber, int pageSize);
        public Task<IEnumerable<BorrowDTO>> GetAllBorrows();

        public Task<BorrowDTO> GetBorrowBy(int id);
        public Task CreateBorrow(BorrowDTO model);
        public Task<IEnumerable<Borrow>> GetBorrowsByBookWithUsers(int bookId);
        public Task<IEnumerable<BorrowDTO>> GetBorrowByBook(int bookId);
    }
}
