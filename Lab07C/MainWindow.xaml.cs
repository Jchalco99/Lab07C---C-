using Business;
using Entity;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab07C
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private BCustomer _bCustomer;
        private Customer _selectedCustomer;

        public MainWindow()
        {
            InitializeComponent();
            _bCustomer = new BCustomer();
            LoadCustomers();
            UpdateStatus("Aplicación iniciada correctamente");
        }

        private void LoadCustomers()
        {
            try
            {
                UpdateStatus("Cargando clientes...");

                List<Customer> customers = _bCustomer.GetAllCustomers();
                dgCustomers.ItemsSource = customers;

                txtCustomerCount.Text = $"Total de clientes: {customers.Count}";
                UpdateStatus($"Se cargaron {customers.Count} clientes correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error al cargar clientes");
            }
        }

        private void DgCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCustomers.SelectedItem != null)
            {
                _selectedCustomer = dgCustomers.SelectedItem as Customer;
                if (_selectedCustomer != null)
                {
                    txtName.Text = _selectedCustomer.Name;
                    txtAddress.Text = _selectedCustomer.Address;
                    txtPhone.Text = _selectedCustomer.Phone;

                    btnUpdate.IsEnabled = true;
                    btnDelete.IsEnabled = true;

                    UpdateStatus($"Cliente seleccionado: {_selectedCustomer.Name}");
                }
            }
            else
            {
                ClearForm();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateForm())
                    return;

                UpdateStatus("Agregando cliente...");

                bool success = _bCustomer.AddCustomer(txtName.Text, txtAddress.Text, txtPhone.Text);

                if (success)
                {
                    MessageBox.Show("Cliente agregado exitosamente.", "Éxito",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCustomers();
                    ClearForm();
                    UpdateStatus("Cliente agregado exitosamente");
                }
                else
                {
                    MessageBox.Show("No se pudo agregar el cliente.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    UpdateStatus("Error al agregar cliente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error al agregar cliente");
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateForm())
                    return;

                if (_selectedCustomer != null)
                {
                    UpdateStatus("Actualizando cliente...");

                    bool success = _bCustomer.UpdateCustomer(
                        _selectedCustomer.CustomerId,
                        txtName.Text,
                        txtAddress.Text,
                        txtPhone.Text);

                    if (success)
                    {
                        MessageBox.Show("Cliente actualizado exitosamente.", "Éxito",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadCustomers();
                        ClearForm();
                        UpdateStatus("Cliente actualizado exitosamente");
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el cliente.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        UpdateStatus("Error al actualizar cliente");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error al actualizar cliente");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedCustomer != null)
                {
                    MessageBoxResult result = MessageBox.Show(
                        $"¿Está seguro de eliminar el cliente '{_selectedCustomer.Name}'?\n\nEsta acción marcará el cliente como inactivo.",
                        "Confirmar eliminación",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        UpdateStatus("Eliminando cliente...");

                        bool success = _bCustomer.DeleteCustomer(_selectedCustomer.CustomerId);

                        if (success)
                        {
                            MessageBox.Show("Cliente eliminado exitosamente.", "Éxito",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadCustomers();
                            ClearForm();
                            UpdateStatus("Cliente eliminado exitosamente");
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el cliente.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            UpdateStatus("Error al eliminar cliente");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error al eliminar cliente");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            UpdateStatus("Campos limpiados");
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            _selectedCustomer = null;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;
            dgCustomers.SelectedItem = null;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("La dirección es obligatoria.", "Validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("El teléfono es obligatorio.", "Validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void UpdateStatus(string message)
        {
            txtStatus.Text = message;
        }
    }
}
