<%@ Page Title="User Ticket" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="Ticket_Management.UserTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">User Ticket</h2>
            <p class="text-slate-500 mb-6">Select a user to view user details and tickets bought within the last six months.</p>

            <div class="grid grid-cols-1 md:grid-cols-3 gap-6 items-end">
                <div class="md:col-span-2">
                    <label class="block text-sm font-medium text-slate-700 mb-2">Select User</label>
                    <asp:DropDownList ID="ddlUser" runat="server"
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
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">User Ticket Details</h2>

            <asp:GridView ID="gvUserTickets" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full table-auto border-collapse"
                HeaderStyle-CssClass="bg-slate-100 text-slate-700"
                RowStyle-CssClass="border-t border-slate-200"
                AlternatingRowStyle-CssClass="bg-slate-50">
                <Columns>
                    <asp:BoundField DataField="USERID" HeaderText="User ID" />
                    <asp:BoundField DataField="USERNAME" HeaderText="Username" />
                    <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
                    <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                    <asp:BoundField DataField="BOOKINGID" HeaderText="Booking ID" />
                    <asp:BoundField DataField="BOOKINGDATE" HeaderText="Booking Date" />
                    <asp:BoundField DataField="BOOKINGSTATUS" HeaderText="Booking Status" />
                    <asp:BoundField DataField="TICKETID" HeaderText="Ticket ID" />
                    <asp:BoundField DataField="SEATNUMBER" HeaderText="Seat Number" />
                    <asp:BoundField DataField="TICKETPRICE" HeaderText="Ticket Price" />
                    <asp:BoundField DataField="TICKETSTATUS" HeaderText="Ticket Status" />
                    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie Title" />
                    <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" />
                    <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                    <asp:BoundField DataField="THEATRENAME" HeaderText="Theatre Name" />
                    <asp:BoundField DataField="THEATRECITYHALL" HeaderText="Theatre City Hall" />
                </Columns>
            </asp:GridView>
        </div>

    </div>
</asp:Content>