using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LMS.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.DAL.Database
{
    public class DbInitializer
    {
        private readonly ModelBuilder modelBuilder;

        public DbInitializer(ModelBuilder modelBuilder)
        {
            this.modelBuilder = modelBuilder;
        }

        public void Seed()
        {
            modelBuilder.Entity<Borrow>().ToTable("Borrow").HasData
                (
                new Borrow
                {
                    Id = 1,
                    BookId = 3,
                    UserId = "3283b263-27cb-4089-8725-31349519c70e", // User
                    ReturnDate = new DateTime(2025, 12, 01),
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Borrow
                {
                    Id = 2,
                    BookId = 2,
                    UserId = "3283b263-27cb-4089-8725-31349519c70e", // User
                    ReturnDate = new DateTime(2025, 10, 20),
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Borrow
                {
                    Id = 3,
                    BookId = 4,
                    UserId = "cf568357-6f80-40bc-9054-e8fbb0c53453", // Admin
                    ReturnDate = new DateTime(2026, 10, 20),
                    CreatedOn = DateTime.Now,
                    IsActive = true
                });
        }
    }
}
