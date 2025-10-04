using Entity;
using Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class BCustomer
    {
        private readonly DCustomer _dCustomer;

        public BCustomer()
        {
            _dCustomer = new DCustomer();
        }

        public List<Customer> GetAllCustomers()
        {
            try
            {
                return _dCustomer.GetAllCustomers();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la lista de clientes: " + ex.Message);
            }
        }

        public bool AddCustomer(string name, string address, string phone)
        {
            try
            {
                // Validaciones de negocio
                if (string.IsNullOrWhiteSpace(name))
                    throw new ArgumentException("El nombre del cliente es obligatorio.");

                if (string.IsNullOrWhiteSpace(address))
                    throw new ArgumentException("La dirección del cliente es obligatoria.");

                if (string.IsNullOrWhiteSpace(phone))
                    throw new ArgumentException("El teléfono del cliente es obligatorio.");

                if (name.Length > 255)
                    throw new ArgumentException("El nombre no puede exceder los 255 caracteres.");

                if (address.Length > 255)
                    throw new ArgumentException("La dirección no puede exceder los 255 caracteres.");

                if (phone.Length > 15)
                    throw new ArgumentException("El teléfono no puede exceder los 15 caracteres.");

                Customer customer = new Customer
                {
                    Name = name.Trim(),
                    Address = address.Trim(),
                    Phone = phone.Trim()
                };

                return _dCustomer.InsertCustomer(customer);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar el cliente: " + ex.Message);
            }
        }

        public bool UpdateCustomer(int customerId, string name, string address, string phone)
        {
            try
            {
                // Validaciones de negocio
                if (customerId <= 0)
                    throw new ArgumentException("El ID del cliente debe ser mayor a cero.");

                if (string.IsNullOrWhiteSpace(name))
                    throw new ArgumentException("El nombre del cliente es obligatorio.");

                if (string.IsNullOrWhiteSpace(address))
                    throw new ArgumentException("La dirección del cliente es obligatoria.");

                if (string.IsNullOrWhiteSpace(phone))
                    throw new ArgumentException("El teléfono del cliente es obligatorio.");

                if (name.Length > 255)
                    throw new ArgumentException("El nombre no puede exceder los 255 caracteres.");

                if (address.Length > 255)
                    throw new ArgumentException("La dirección no puede exceder los 255 caracteres.");

                if (phone.Length > 15)
                    throw new ArgumentException("El teléfono no puede exceder los 15 caracteres.");

                Customer customer = new Customer
                {
                    CustomerId = customerId,
                    Name = name.Trim(),
                    Address = address.Trim(),
                    Phone = phone.Trim()
                };

                return _dCustomer.UpdateCustomer(customer);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar el cliente: " + ex.Message);
            }
        }

        public bool DeleteCustomer(int customerId)
        {
            try
            {
                if (customerId <= 0)
                    throw new ArgumentException("El ID del cliente debe ser mayor a cero.");

                return _dCustomer.DeleteCustomer(customerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar el cliente: " + ex.Message);
            }
        }

        public bool ValidateCustomerData(string name, string address, string phone)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   !string.IsNullOrWhiteSpace(address) &&
                   !string.IsNullOrWhiteSpace(phone) &&
                   name.Length <= 255 &&
                   address.Length <= 255 &&
                   phone.Length <= 15;
        }
    }
}
