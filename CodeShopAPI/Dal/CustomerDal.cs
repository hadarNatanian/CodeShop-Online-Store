using Dal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class CustomerDal:IDal.ICustomerDal
    {
        CodeShopDbContext db;
        public CustomerDal(CodeShopDbContext db)
        {
            this.db = db;
        }

        public async Task<DTO.CustomerDTO?> GetCustomerByEmail(string email)
        {
            var customer = await db.Customers
           .FirstOrDefaultAsync(p => p.Email == email);

            return customer == null ? null : Converts.CustomerConverts.ToDto(customer);

        }

        public async Task<bool> CheckPhone(string email, string Phone)
        {
            var p = await db.Customers
            .FirstOrDefaultAsync(c => c.Email == email && c.Phone == Phone);

            return p != null; 
        }
        public async Task<DTO.CustomerDTO?> Login(string email, string phone)
        {
            var byEmail = await GetCustomerByEmail(email);
            if (byEmail == null)
                return null; // אין משתמש כזה

            var check = await CheckPhone(email, phone);
            if (!check)
                return null; // טלפון לא תואם

            // הצלחה
            return byEmail; // כבר DTO
        }
        public async Task<DTO.CustomerDTO> Register(string email, string name, string phone, DateOnly? birthDate)
        {
          Models.Customer  newCustomer= new Customer();
            newCustomer.Email = email;
            newCustomer.CustomerName = name;
            newCustomer.Phone = phone;
            newCustomer.BirthDate = birthDate;

            db.Customers.Add(newCustomer);
            await db.SaveChangesAsync();

            return Converts.CustomerConverts.ToDto(newCustomer);
        }
    }
}
