using Domain.Services;

namespace Presentation
{
    public partial class Form2 : Form
    {
        private readonly CustomerService _customerService;

        public Form2(CustomerService customerService)
        {
            InitializeComponent();
            _customerService = customerService;
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            var customers = await _customerService.GetCustomers();
            if (customers != null && customers.Any())
            {
                dataGridView1.DataSource = customers;
            }
        }
    }
}

