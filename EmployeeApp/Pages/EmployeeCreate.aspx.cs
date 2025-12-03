using EmployeeApp.Services;
using System;
using System.Web.UI.WebControls;

namespace EmployeeApp.Pages
{
    public partial class EmployeeCreate : System.Web.UI.Page
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        private readonly DepartmentService _departmentService = new DepartmentService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartment();
            }
        }

        private void LoadDepartment()
        {
            ddlDepartment.DataSource = _departmentService.GetAllDepartments();
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "Id";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new ListItem("Seleccione...", "-1"));
            ddlDepartment.Items[0].Attributes["disabled"] = "disabled";
            ddlDepartment.SelectedIndex = 0;
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            var employee = new Models.Employee
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Salary = Convert.ToDecimal(txtSalary.Text),
                DateOfJoining = Convert.ToDateTime(txtDateOfJoining.Text),
                Department = _departmentService.GetDepartmentById(
                                int.Parse(ddlDepartment.SelectedValue))
            };

            _employeeService.AddEmployee(employee);

            Response.RedirectToRoute("EmployeeIndex");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.RedirectToRoute("EmployeeIndex");
        }
    }
}