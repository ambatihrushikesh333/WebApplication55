<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="WebApplication55.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Form</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">

                <tr>
                    <td>UserName</td>
                    <td>
                        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfUsername" runat="server"
                            ControlToValidate="txtUsername"
                            ErrorMessage="Enter Username" ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td>Password</td>
                    <td>
                        <asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfPassword" runat="server"
                            ControlToValidate="txtPassword"
                            ErrorMessage="Enter Password" ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btnSub" runat="server"
                            Text="Submit" OnClick="btnSub_Click" />
                    </td>
                </tr>

                <tr>
                    <td colspan="2">

                        <asp:GridView ID="grdData" runat="server"
                            AutoGenerateColumns="false"
                            DataKeyNames="UID"
                            AllowPaging="true"
                            PageSize="5"
                            OnPageIndexChanging="grdData_PageIndexChanging"
                            OnRowEditing="grdData_RowEditing"
                            OnRowCancelingEdit="grdData_RowCancelingEdit"
                            OnRowUpdating="grdData_RowUpdating"
                            OnRowDeleting="grdData_RowDeleting">

                            <Columns>

                                <asp:TemplateField HeaderText="Username">
                                    <ItemTemplate>
                                        <%# Eval("Username") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEditUsername" runat="server"
                                            Text='<%# Bind("Username") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Password">
                                    <ItemTemplate>
                                        <%# Eval("Password") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEditPassword" runat="server"
                                            Text='<%# Bind("Password") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server"
                                            Text="Edit" CommandName="Edit" />
                                        <asp:Button ID="btnDelete" runat="server"
                                            Text="Delete" CommandName="Delete" />
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button ID="btnUpdate" runat="server"
                                            Text="Update" CommandName="Update" />
                                        <asp:Button ID="btnCancel" runat="server"
                                            Text="Cancel" CommandName="Cancel" />
                                    </EditItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                    </td>
                </tr>

            </table>
        </div>
    </form>
</body>
</html>
