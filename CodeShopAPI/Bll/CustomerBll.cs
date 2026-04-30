using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class CustomerBll:IBll.ICustomerBll
    {
        private readonly IDal.ICustomerDal c;
        public CustomerBll(IDal.ICustomerDal c)
        {
            this.c = c;
        }
        public async Task<DTO.CustomerDTO?> GetCustomerByEmail(string email)
        {
            return await c.GetCustomerByEmail(email);
        }

        public async Task<bool> CheckPhone(string email, string Phone)
        {
            return await c.CheckPhone(email, Phone);
        }

        public async Task<DTO.CustomerDTO?> Login(string email, string Phone)
        {
            return await c.Login(email, Phone);
        }

        public async Task<DTO.CustomerDTO> Register(string email, string name, string phone, DateOnly? birthDate)
        {
            return await c.Register(email, name, phone, birthDate);
        }
    }
}
