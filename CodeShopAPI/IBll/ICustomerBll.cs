using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll
{
    public interface  ICustomerBll
    {
        Task<DTO.CustomerDTO?> GetCustomerByEmail(string email);
        Task<bool> CheckPhone(string email, string Phone    );
        Task<DTO.CustomerDTO?> Login(string email, string Phone);
        Task<DTO.CustomerDTO> Register(string email, string name,string phone,DateOnly? birthDate);
    }
}
