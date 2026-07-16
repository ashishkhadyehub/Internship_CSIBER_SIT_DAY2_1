<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="Session1.aspx.cs" Inherits="Internship.Training.Session1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="container mt-3">
     <h2>Register Now</h2>
    
         <div class="mb-3 mt-3">
             <label>Name:</label>
             <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox>
         </div>
         
         <div class="mb-3 mt-3">
             <label>Contact:</label>
             <asp:TextBox TextMode="Number" ID="txtContact" CssClass="form-control" runat="server"></asp:TextBox>
         </div>
        
    
         <asp:Button runat="server" OnClick="btnSubmit_Click" ID="btnSubmit" Text="Confirm" CssClass="btn btn-outline-success" />
         
    
 </div>
</asp:Content>
