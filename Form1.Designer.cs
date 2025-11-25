private void btnSearch_Click(object sender, EventArgs e)
{
    if (!int.TryParse(txtEmpId.Text.Trim(), out int empId))
    {
        MessageBox.Show("Enter a valid Employee ID.");
        return;
    }

    using var db = new EmployeeDbContext();
    var emp = db.Employees.FirstOrDefault(x => x.EmpId == empId);

    if (emp != null)
    {
        dataGridView1.DataSource = new[] { emp };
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
