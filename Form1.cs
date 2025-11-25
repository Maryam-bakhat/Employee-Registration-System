using System;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeRegistrationSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDepartment.Items.AddRange(new[] { "IT", "HR", "Finance", "Admin", "Sales" });
            cmbDepartment.SelectedIndex = 0;
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadAllEmployees();
        }

        private void LoadAllEmployees()
        {
            using var db = new EmployeeDbContext();
            var list = db.Employees.OrderBy(e => e.EmpId).ToList();
            dataGridView1.DataSource = list;
        }

        private bool ValidateInputs(out Employee emp, out string error)
        {
            emp = null!;
            error = "";

            if (!int.TryParse(txtEmpId.Text, out int empId))
            {
                error = "Employee ID must be a number.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                error = "Name is required.";
                return false;
            }

            if (txtCNIC.Text.Length != 13 || !txtCNIC.Text.All(char.IsDigit))
            {
                error = "CNIC must be 13 digits.";
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary))
            {
                error = "Salary must be a valid number.";
                return false;
            }

            emp = new Employee
            {
                EmpId = empId,
                Name = txtName.Text.Trim(),
                FatherName = txtFatherName.Text.Trim(),
                CNIC = txtCNIC.Text.Trim(),
                Designation = txtDesignation.Text.Trim(),
                Salary = salary,
                Department = cmbDepartment.SelectedItem?.ToString() ?? "",
                HireDate = dtpHireDate.Value.Date
            };

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Step 1: Validate inputs and build Employee object
            if (!ValidateInputs(out var emp, out var error))
            {
                MessageBox.Show(error); // Show validation error
                return;
            }

            // Step 2: Connect to database
            using var db = new EmployeeDbContext();

            // Step 3: Check if EmpId already exists
            if (db.Employees.Any(e => e.EmpId == emp.EmpId))
            {
                MessageBox.Show("Employee ID already exists.");
                return;
            }

            // Step 4: Add employee to database
            db.Employees.Add(emp);
            db.SaveChanges();

            // Step 5: Show success message and refresh grid
            MessageBox.Show("Employee added successfully.");
            LoadAllEmployees();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Step 1: Validate inputs and build Employee object
            if (!ValidateInputs(out var empInput, out var error))
            {
                MessageBox.Show(error); // Show validation error
                return;
            }

            // Step 2: Connect to database
            using var db = new EmployeeDbContext();

            // Step 3: Find existing employee by EmpId
            var existing = db.Employees.Find(empInput.EmpId);
            if (existing == null)
            {
                MessageBox.Show("Employee not found.");
                return;
            }

            // Step 4: Update fields
            existing.Name = empInput.Name;
            existing.FatherName = empInput.FatherName;
            existing.CNIC = empInput.CNIC;
            existing.Designation = empInput.Designation;
            existing.Salary = empInput.Salary;
            existing.Department = empInput.Department;
            existing.HireDate = empInput.HireDate;

            // Step 5: Save changes and refresh grid
            db.SaveChanges();
            MessageBox.Show("Employee updated successfully.");
            LoadAllEmployees();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Step 1: Validate EmpId input
            if (!int.TryParse(txtEmpId.Text.Trim(), out int empId))
            {
                MessageBox.Show("Enter a valid Employee ID.");
                return;
            }

            // Step 2: Connect to database
            using var db = new EmployeeDbContext();

            // Step 3: Find employee by EmpId
            var emp = db.Employees.Find(empId);
            if (emp == null)
            {
                MessageBox.Show("Employee not found.");
                return;
            }

            // Step 4: Remove employee and save changes
            db.Employees.Remove(emp);
            db.SaveChanges();

            // Step 5: Show success message and refresh grid
            MessageBox.Show("Employee deleted successfully.");
            LoadAllEmployees();
        }


        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            LoadAllEmployees(); // Refresh the grid with all records
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Step 1: Validate EmpId input
            if (!int.TryParse(txtEmpId.Text.Trim(), out int empId))
            {
                MessageBox.Show("Enter a valid Employee ID.");
                return;
            }

            // Step 2: Connect to database
            using var db = new EmployeeDbContext();

            // Step 3: Find employee by EmpId
            var emp = db.Employees.FirstOrDefault(x => x.EmpId == empId);

            // Step 4: Show result
            if (emp != null)
            {
                // Display only the found employee in the grid
                dataGridView1.DataSource = new[] { emp };

                // Populate fields for editing
                txtName.Text = emp.Name;
                txtFatherName.Text = emp.FatherName;
                txtCNIC.Text = emp.CNIC;
                txtDesignation.Text = emp.Designation;
                txtSalary.Text = emp.Salary.ToString();
                cmbDepartment.SelectedItem = emp.Department;
                dtpHireDate.Value = emp.HireDate;
            }
            else
            {
                MessageBox.Show("Employee not found.");
            }
        }

    }
}
