using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converts
{
    public class CustomerConverts
    {
        public static DTO.CustomerDTO ToDto(Models.Customer c)
        {
            return new DTO.CustomerDTO()
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                Email = c.Email,
                Phone = c.Phone,
                BirthDate = c.BirthDate,
            };

        }

        public static List<DTO.CustomerDTO> ToDto(List<Models.Customer> lp)
        {
            var dtoList = new List<DTO.CustomerDTO>();
            foreach (var c in lp)
            {
                dtoList.Add(ToDto(c));
            }
            return dtoList;
        }
    }
}
