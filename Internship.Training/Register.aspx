<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Internship.Training.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
    <h2>Register Now</h2>
   
        <div class="mb-3 mt-3">
            <label>Name:</label>
            <asp:TextBox ID="txtName"  CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        
        <div class="mb-3 mt-3">
            <label>Contact:</label>
            <asp:TextBox TextMode="Number" ID="txtContact" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
       
        <div class="mb-3 mt-3">
            
            <label>Email:</label>
            <asp:TextBox TextMode="Email" ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
       <%-- <div class="mb-3 mt-3">
            <label>DOB:</label>
            <asp:TextBox TextMode="Date" ID="txtDOB" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        
        <div class="mb-3 mt-3">
            <label>Address:</label>
            <asp:TextBox TextMode="MultiLine" ID="txtAddress" CssClass="form-control" runat="server"></asp:TextBox>
        </div>--%>
        
        <div class="mb-3 mt-3">
            <label>City:</label>
            <asp:DropDownList ID="ddlCities" CssClass="form-control" runat="server">
                <asp:ListItem>Select City</asp:ListItem>
                <asp:ListItem>Kolhapur</asp:ListItem>
                <asp:ListItem>Pune</asp:ListItem>
                <asp:ListItem>Mumbai</asp:ListItem>
                <asp:ListItem>Nashik</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button runat="server" OnClick="btnSubmit_Click" ID="btnSubmit" Text="Submit" CssClass="btn btn-outline-success" />
        
   
</div>
</asp:Content>
