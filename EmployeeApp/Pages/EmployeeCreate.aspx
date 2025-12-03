<%@ Page Title="Employess" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EmployeeCreate.aspx.cs" Inherits="EmployeeApp.Pages.EmployeeCreate" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-md-8 offset-md-2">
                <div class="card">
                    <div class="card-header bg-primary text-light">
                        <h2>Crear Nuevo Empleado</h2>
                    </div>
                    <div class="card-body">
                        <asp:ValidationSummary runat="server" CssClass="text-danger mb-3" />
                        <div class="form-group mb-3">
                        <asp:Label ID="lblFirstName" runat="server" AssociatedControlID="txtFirstName">Nombre</asp:Label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator 
                            runat="server"
                            ControlToValidate="txtFirstName"
                            ErrorMessage="El nombre es obligatorio"
                            CssClass="text-danger" />
                        </div>
                        <div class="form-group mb-3">
                            <asp:Label ID="lblLastName" runat="server" AssociatedControlID="txtLastName">Apellido</asp:Label>
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator 
                                runat="server"
                                ControlToValidate="txtLastName"
                                ErrorMessage="El apellido es obligatorio"
                                CssClass="text-danger" />
                        </div>
                        <div class="form-group mb-3">
                            <asp:Label ID="lblSalary" runat="server" AssociatedControlID="txtSalary">Salario</asp:Label>
                            <asp:TextBox ID="txtSalary" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator 
                                runat="server"
                                ControlToValidate="txtSalary"
                                ErrorMessage="El salario es obligatorio"
                                CssClass="text-danger" />
                            <asp:CompareValidator 
                                runat="server"
                                ControlToValidate="txtSalary"
                                Operator="DataTypeCheck"
                                Type="Currency"
                                ErrorMessage="Debe ingresar un número válido"
                                CssClass="text-danger" />

                            <asp:CustomValidator 
                                ID="cvSalary"
                                runat="server"
                                ControlToValidate="txtSalary"
                                ClientValidationFunction="validateSalary"
                                ErrorMessage="El salario debe ser mayor a 0"
                                CssClass="text-danger" />

                        </div>
                        <div class="form-group mb-3">
                            <asp:Label ID="lblDateOfJoining" runat="server" AssociatedControlID="txtDateOfJoining">Fecha de Incorporación</asp:Label>
                            <asp:TextBox ID="txtDateOfJoining" runat="server" CssClass="form-control"
                                         TextMode="DateTimeLocal" />
                            <asp:RequiredFieldValidator 
                                runat="server"
                                ControlToValidate="txtDateOfJoining"
                                ErrorMessage="La fecha es obligatoria"
                                CssClass="text-danger" />
                        </div>
                        <div class="form-group mb-3">
                            <asp:Label ID="lblDepartment" runat="server" AssociatedControlID="ddlDepartment">Departamento</asp:Label>                            
                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator 
                                runat="server"
                                ControlToValidate="ddlDepartment"
                                InitialValue="-1"
                                ErrorMessage="Seleccione un departamento"
                                CssClass="text-danger" />
                        </div>
                        <div class="d-flex justify-content-between">
                            <asp:Button ID="btnCreate" runat="server" Text="Crear"
                                        CssClass="btn btn-success"
                                        OnClick="btnCreate_Click" />

                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar"
                                        CssClass="btn btn-secondary"
                                        OnClick="btnCancel_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function validateSalary(sender, args) {
            var value = parseFloat(args.Value);
            args.IsValid = !isNaN(value) && value > 0;
        }
    </script>
</asp:Content>
