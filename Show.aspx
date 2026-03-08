<%@ Page Title="Shows" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Show.aspx.cs" Inherits="Ticket_Management.Show" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-6xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Show Management</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Show ID</label>
                    <asp:TextBox ID="txtShowID" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Movie</label>
                    <asp:DropDownList ID="ddlMovie" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 bg-white text-black focus:outline-none focus:ring-2 focus:ring-blue-500">
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Hall</label>
                    <asp:DropDownList ID="ddlHall" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 bg-white text-black focus:outline-none focus:ring-2 focus:ring-blue-500">
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Show Date</label>
                    <asp:TextBox ID="txtShowDate" runat="server" TextMode="Date"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Show Time</label>
                    <asp:TextBox ID="txtShowTime" runat="server" TextMode="Time"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Public Holiday</label>
                    <asp:DropDownList ID="ddlPublicHoliday" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 bg-white text-black focus:outline-none focus:ring-2 focus:ring-blue-500">
                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">New Release</label>
                    <asp:DropDownList ID="ddlNewRelease" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 bg-white text-black focus:outline-none focus:ring-2 focus:ring-blue-500">
                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                    </asp:DropDownList>
                </div>

            </div>

            <div class="mt-6 flex flex-wrap gap-3">
                <asp:Button ID="btnSave" runat="server" Text="Add Show"
                    OnClick="btnSave_Click"
                    CssClass="rounded-xl bg-blue-600 text-white px-6 py-2.5 font-medium hover:bg-blue-700 transition cursor-pointer" />

                <asp:Button ID="btnUpdate" runat="server" Text="Update Show"
                    OnClick="btnUpdate_Click"
                    CssClass="rounded-xl bg-amber-500 text-white px-6 py-2.5 font-medium hover:bg-amber-600 transition cursor-pointer" />

                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    OnClick="btnClear_Click"
                    CssClass="rounded-xl bg-slate-500 text-white px-6 py-2.5 font-medium hover:bg-slate-600 transition cursor-pointer" />
            </div>

            <div class="mt-4">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-sm font-medium"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-2xl shadow-lg p-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Show List</h2>

            <div class="overflow-x-auto">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="SHOWID"
                    OnRowCommand="GridView1_RowCommand"
                    CssClass="min-w-full text-sm text-left border border-slate-200 rounded-xl overflow-hidden"
                    HeaderStyle-CssClass="bg-slate-100 text-slate-700"
                    RowStyle-CssClass="border-t border-slate-200"
                    AlternatingRowStyle-CssClass="bg-slate-50"
                    CellPadding="10"
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="SHOWID" HeaderText="Show ID" />
                        <asp:BoundField DataField="MOVIE" HeaderText="Movie" />
                        <asp:BoundField DataField="HALLDISPLAY" HeaderText="Hall" />
                        <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" />
                        <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                        <asp:BoundField DataField="ISPUBLICHOLIDAY" HeaderText="Public Holiday" />
                        <asp:BoundField DataField="ISNEWRELEASE" HeaderText="New Release" />

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                    CommandName="EditShow"
                                    CommandArgument='<%# Eval("SHOWID") %>'
                                    CssClass="bg-amber-500 hover:bg-amber-600 text-white px-3 py-1 rounded-lg mr-2 cursor-pointer" />

                                <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                    CommandName="DeleteShow"
                                    CommandArgument='<%# Eval("SHOWID") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this show?');"
                                    CssClass="bg-red-600 hover:bg-red-700 text-white px-3 py-1 rounded-lg cursor-pointer" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </div>
</asp:Content>