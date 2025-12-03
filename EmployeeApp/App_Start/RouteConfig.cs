using Microsoft.AspNet.FriendlyUrls;
using System.Web.Routing;

namespace EmployeeApp
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();
            settings.AutoRedirectMode = RedirectMode.Permanent;
            routes.EnableFriendlyUrls(settings);

            routes.MapPageRoute(
                "EmployeeIndex",
                "employees",
                "~/Pages/Employee.aspx"
            );

            routes.MapPageRoute(
                "EmployeeCreate",
                "employees/create",
                "~/Pages/EmployeeCreate.aspx"
            );

            routes.MapPageRoute(
                "EmployeeEdit",
                "employees/edit/{id}",
                "~/Pages/EmployeeEdit.aspx"
            );
        }
    }
}
