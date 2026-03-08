<%@ Page Title="Movie Theater City Hall Occupancy Performer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieTheatherCityHallOccupancyPerformer.aspx.cs" Inherits="Ticket_Management.MovieTheatherCityHallOccupancyPerformer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Movie Theater City Hall Occupancy Performer</h2>
            <p class="text-slate-500 mb-6">Select a movie to view the top 3 theater city halls with maximum seat occupancy percentage for paid tickets.</p>

            <div class="grid grid-cols-1 md:grid-cols-3 gap-6 items-end">
                <div class="md:col-span-2">
                    <label class="block text-sm font-medium text-slate-700 mb-2">Select Movie</label>
                    <asp:DropDownList ID="ddlMovie" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 bg-white text-black focus:outline-none focus:ring-2 focus:ring-indigo-500">
                    </asp:DropDownList>
                </div>

                <div>
                    <asp:Button ID="btnSearch" runat="server" Text="Search"
                        OnClick="btnSearch_Click"
                        CssClass="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-6 py-3 rounded-xl cursor-pointer" />
                </div>
            </div>

            <div class="mt-4">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-sm font-medium"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-2xl shadow-lg p-8 overflow-x-auto">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Top 3 Occupancy Performers</h2>

            <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full table-auto border-collapse"
                HeaderStyle-CssClass="bg-slate-100 text-slate-700"
                RowStyle-CssClass="border-t border-slate-200"
                AlternatingRowStyle-CssClass="bg-slate-50">
                <Columns>
                    <asp:BoundField DataField="THEATRECITYHALL" HeaderText="Theatre City Hall" />
                    <asp:BoundField DataField="THEATRENAME" HeaderText="Theatre Name" />
                    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie Title" />
                    <asp:BoundField DataField="HALLNUMBER" HeaderText="Hall Number" />
                    <asp:BoundField DataField="HALLCAPACITY" HeaderText="Hall Capacity" />
                    <asp:BoundField DataField="PAID_TICKETS" HeaderText="Paid Tickets" />
                    <asp:BoundField DataField="OCCUPANCY_PERCENTAGE" HeaderText="Occupancy %" />
                </Columns>
            </asp:GridView>
        </div>

    </div>
</asp:Content>