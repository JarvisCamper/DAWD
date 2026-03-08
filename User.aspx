<%@ Page Title="Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="User.aspx.cs" Inherits="Ticket_Management.User" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-6xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Add New User</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">User ID</label>
                    <asp:TextBox ID="txtUserID" runat="server" CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>
            </div>

            <div class="mt-6">
                <asp:Button ID="Button1" runat="server" Text="Save User"
                    CssClass="bg-blue-700 hover:bg-blue-800 text-white font-medium px-6 py-3 rounded-xl shadow transition duration-200 cursor-pointer"
                    OnClick="Button1_Click" />
            </div>

            <div class="mt-4">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-sm font-medium text-green-600"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-2xl shadow-lg p-8">
            <div class="flex items-center justify-between mb-6">
                <h2 class="text-2xl font-semibold text-slate-800">Stored Users</h2>
                <span class="text-sm text-slate-500">Oracle Database Records</span>
            </div>

            <div class="overflow-x-auto">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"
                    CssClass="min-w-full text-sm text-left text-slate-700"
                    HeaderStyle-CssClass="bg-blue-900 text-white"
                    RowStyle-CssClass="bg-white border-b"
                    AlternatingRowStyle-CssClass="bg-slate-50 border-b"
                    GridLines="None">
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>