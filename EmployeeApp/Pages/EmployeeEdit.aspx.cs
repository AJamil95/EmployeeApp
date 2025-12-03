using EmployeeApp.Services;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeApp.Pages
{
    public partial class EmployeeEdit : System.Web.UI.Page
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        private readonly DepartmentService _departmentService = new DepartmentService();
        private int EmployeeId => Convert.ToInt32(Page.RouteData.Values["id"]?.ToString() ?? "0");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadEmployee();
            }
        }
        private void LoadDepartments()
        {
            ddlDepartment.DataSource = _departmentService.GetAllDepartments();
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "Id";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new ListItem("Seleccione...", "-1"));
            ddlDepartment.Items[0].Attributes["disabled"] = "disabled";
            ddlDepartment.SelectedIndex = 0;
        }

        private void LoadEmployee()
        {
            if (EmployeeId == 0) return;

            var employee = _employeeService.GetEmployeeById(EmployeeId);
            if (employee == null) return;

            txtFirstName.Text = employee.FirstName;
            txtLastName.Text = employee.LastName;
            txtSalary.Text = (employee.Salary % 1 == 0) ? employee.Salary.ToString("0") : employee.Salary.ToString("0.00");
            txtDateOfJoining.Text = employee.DateOfJoining.ToString("yyyy-MM-dd HH:mm");

            if (employee.Department != null)
                ddlDepartment.SelectedValue = employee.Department.Id.ToString();
        }



        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.RedirectToRoute("EmployeeIndex");
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var employee = _employeeService.GetEmployeeById(EmployeeId);
            if (employee == null) return;

            employee.FirstName = txtFirstName.Text;
            employee.LastName = txtLastName.Text;
            employee.Salary = Convert.ToDecimal(txtSalary.Text);
            employee.DateOfJoining = Convert.ToDateTime(txtDateOfJoining.Text);

            int? departmentId = null;
            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
            {
                departmentId = int.Parse(ddlDepartment.SelectedValue);
            }

            _employeeService.UpdateEmployee(employee, departmentId);

            Response.RedirectToRoute("EmployeeIndex");

        }
    }
}