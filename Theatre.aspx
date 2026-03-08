<%@ Page Title="Theatres" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Theatre.aspx.cs" Inherits="Ticket_Management.Theatre" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-6xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Theatre Management</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Theatre ID</label>
                    <asp:TextBox ID="txtTheatreID" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Theatre Name</label>
                    <asp:TextBox ID="txtTheatreName" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Theatre City</label>
                    <asp:TextBox ID="txtTheatreCity" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Theatre City Hall</label>
                    <asp:TextBox ID="txtTheatreCityHall" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>
            </div>

            <div class="mt-6 flex flex-wrap gap-3">
                <asp:Button ID="btnSave" runat="server" Text="Save Theatre"
                    CssClass="bg-blue-700 hover:bg-blue-800 text-white font-medium px-6 py-3 rounded-xl shadow transition duration-200 cursor-pointer"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnUpdate" runat="server" Text="Update Theatre"
                    CssClass="bg-amber-500 hover:bg-amber-600 text-white font-medium px-6 py-3 rounded-xl shadow transition duration-200 cursor-pointer"
                    OnClick="btnUpdate_Click" />

                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="bg-slate-500 hover:bg-slate-600 text-white font-medium px-6 py-3 rounded-xl shadow transition duration-200 cursor-pointer"
                    OnClick="btnClear_Click" />
            </div>

            <div class="mt-4">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-sm font-medium"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-2xl shadow-lg p-8">
            <div class="flex items-center justify-between mb-6">
                <h2 class="text-2xl font-semibold text-slate-800">Stored Theatres</h2>
                <span class="text-sm text-slate-500">Oracle Database Records</span>
            </div>

            <div class="overflow-x-auto">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="THEATREID"
                    OnRowCommand="GridView1_RowCommand"
                    CssClass="min-w-full text-sm text-left text-slate-700"
                    HeaderStyle-CssClass="bg-blue-900 text-white"
                    RowStyle-CssClass="bg-white border-b"
                    AlternatingRowStyle-CssClass="bg-slate-50 border-b"
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="THEATREID" HeaderText="Theatre ID" />
                        <asp:BoundField DataField="THEATRENAME" HeaderText="Theatre Name" />
                        <asp:BoundField DataField="THEATRECITY" HeaderText="Theatre City" />
                        <asp:BoundField DataField="THEATRECITYHALL" HeaderText="Theatre City Hall" />

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                    CommandName="EditTheatre"
                                    CommandArgument='<%# Eval("THEATREID") %>'
                                    CssClass="bg-amber-500 hover:bg-amber-600 text-white px-3 py-1 rounded-lg mr-2 cursor-pointer" />

                                <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                    CommandName="DeleteTheatre"
                                    CommandArgument='<%# Eval("THEATREID") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this theatre?');"
                                    CssClass="bg-red-600 hover:bg-red-700 text-white px-3 py-1 rounded-lg cursor-pointer" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>