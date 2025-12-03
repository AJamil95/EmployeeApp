using EmployeeApp.Services;
using System;

namespace EmployeeApp.Pages
{
    public partial class Employee : System.Web.UI.Page
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
            }
        }

        private void LoadEmployees()
        {
            gvListEmployees.DataSource = _employeeService.GetAllEmployees();
            gvListEmployees.DataBind();
        }

        protected void btnNewEmployee_Click(object sender, EventArgs e)
        {
            Response.RedirectToRoute("EmployeeCreate");
        }

        protected void gvListEmployees_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditEmployee")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Response.RedirectToRoute("EmployeeEdit", new { id = id });
            }
            else if (e.CommandName == "DeleteEmployee")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                _employeeService.DeleteEmployee(id);
                LoadEmployees();
            }
        }
    }
}