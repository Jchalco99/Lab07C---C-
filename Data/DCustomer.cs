using Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DCustomer
    {
        public string _connectionString = "Server=LAPTOP-D76ORAN2\\SQLEXPRESS;Database=InvoicesDB;" +
    "Integrated Security=true; TrustServerCertificate=true";

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_ListarCustomers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                CustomerId = Convert.ToInt32(reader["customer_id"]),
                                Name = reader["name"].ToString(),
                                Address = reader["address"].ToString(),
                                Phone = reader["phone"].ToString(),
                                Active = Convert.ToBoolean(reader["active"])
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }

        public bool InsertCustomer(Customer customer)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_InsertarCustomer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@name", customer.Name);
                        command.Parameters.AddWithValue("@address", customer.Address);
                        command.Parameters.AddWithValue("@phone", customer.Phone);

                        connection.Open();
                        command.ExecuteNonQuery();

                        // Si llegamos aquí sin excepción, la operación fue exitosa
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Opcional: Log del error para debugging
                System.Diagnostics.Debug.WriteLine($"Error en InsertCustomer: {ex.Message}");
                return false;
            }
        }

        public bool UpdateCustomer(Customer customer)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_ActualizarCustomer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customer_id", customer.CustomerId);
                        command.Parameters.AddWithValue("@name", customer.Name);
                        command.Parameters.AddWithValue("@address", customer.Address);
                        command.Parameters.AddWithValue("@phone", customer.Phone);

                        connection.Open();
                        command.ExecuteNonQuery();

                        // Si llegamos aquí sin excepción, la operación fue exitosa
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Opcional: Log del error para debugging
                System.Diagnostics.Debug.WriteLine($"Error en UpdateCustomer: {ex.Message}");
                return false;
            }
        }

        public bool DeleteCustomer(int customerId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_EliminarCustomer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customer_id", customerId);

                        connection.Open();
                        command.ExecuteNonQuery();

                        // Si llegamos aquí sin excepción, la operación fue exitosa
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Opcional: Log del error para debugging
                System.Diagnostics.Debug.WriteLine($"Error en DeleteCustomer: {ex.Message}");
                return false;
            }
        }
    }
}
