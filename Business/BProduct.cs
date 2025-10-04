using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using Data;
using System.Threading.Tasks;

namespace Business
{
    public class BProduct
    {
        private DCustomer dCustomer;
        public List<Customer> Read()
        {
            try
            {
                return dCustomer.GetAllCustomers();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la lista de clientes: " + ex.Message);
            }
        }
    }
}
