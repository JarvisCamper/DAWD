<%@ Page Title="Ticket" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ticket.aspx.cs" Inherits="Ticket_Management.Ticket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-6xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Ticket Management</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">User</label>
                    <asp:DropDownList ID="ddlUser" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 bg-white text-black focus:outline-none focus:ring-2 focus:ring-indigo-500">
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Booking Status</label>
                    <asp:DropDownList ID="ddlBookingStatus" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 bg-white text-black focus:outline-none focus:ring-2 focus:ring-indigo-500">
                        <asp:ListItem Text="-- Select Booking Status --" Value=""></asp:ListItem>
                        <asp:ListItem Text="Confirmed" Value="Confirmed"></asp:ListItem>
                        <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                        <asp:ListItem Text="Rejected" Value="Rejected"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Ticket ID(s)</label>
                    <asp:TextBox ID="txtTicketID" runat="server"
                        placeholder="Example: T001,T002,T003"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 text-black focus:outline-none focus:ring-2 focus:ring-indigo-500" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Show</label>
                    <asp:DropDownList ID="ddlShow" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 bg-white text-black focus:outline-none focus:ring-2 focus:ring-indigo-500">
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Seat Number(s)</label>
                    <asp:TextBox ID="txtSeatNumber" runat="server"
                        placeholder="Example: A1,A2,A3"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 text-black focus:outline-none focus:ring-2 focus:ring-indigo-500" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Ticket Price</label>
                    <asp:TextBox ID="txtTicketPrice" runat="server"
                        placeholder="Example: 500"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 text-black focus:outline-none focus:ring-2 focus:ring-indigo-500" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Ticket Status</label>
                    <asp:DropDownList ID="ddlTicketStatus" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-3 bg-white text-black focus:outline-none focus:ring-2 focus:ring-indigo-500">
                        <asp:ListItem Text="-- Select Ticket Status --" Value=""></asp:ListItem>
                        <asp:ListItem Text="Paid" Value="Paid"></asp:ListItem>
                        <asp:ListItem Text="Unpaid" Value="Unpaid"></asp:ListItem>
                    </asp:DropDownList>
                </div>

            </div>

            <div class="mt-4 bg-indigo-50 border border-indigo-200 text-indigo-700 rounded-xl px-4 py-3 text-sm">
                Select a user and booking status. A new booking will be created automatically.
                Enter the same number of Ticket IDs and Seat Numbers.
                Example: <strong>T001,T002,T003</strong> and <strong>A1,A2,A3</strong>.
                The same ticket price will be applied to all entered tickets.
            </div>

            <div class="mt-6 flex flex-wrap gap-3">
                <asp:Button ID="btnAddTicket" runat="server" Text="Add Ticket(s)"
                    OnClick="btnAddTicket_Click"
                    CssClass="bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-6 py-3 rounded-xl cursor-pointer" />

                <asp:Button ID="btnUpdateTicket" runat="server" Text="Update Ticket"
                    OnClick="btnUpdateTicket_Click"
                    CssClass="bg-amber-500 hover:bg-amber-600 text-white font-medium px-6 py-3 rounded-xl cursor-pointer" />

                <asp:Button ID="btnClearTicket" runat="server" Text="Clear"
                    OnClick="btnClearTicket_Click"
                    CssClass="bg-slate-500 hover:bg-slate-600 text-white font-medium px-6 py-3 rounded-xl cursor-pointer" />
            </div>

            <div class="mt-4">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-sm font-medium"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-2xl shadow-lg p-8 overflow-x-auto">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Ticket List</h2>

            <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
                DataKeyNames="TICKETID"
                OnRowCommand="gvTickets_RowCommand"
                CssClass="min-w-full table-auto border-collapse"
                HeaderStyle-CssClass="bg-slate-100 text-slate-700"
                RowStyle-CssClass="border-t border-slate-200"
                AlternatingRowStyle-CssClass="bg-slate-50">
                <Columns>
                    <asp:BoundField DataField="TICKETID" HeaderText="Ticket ID" />
                    <asp:BoundField DataField="BOOKINGID" HeaderText="Booking ID" />
                    <asp:BoundField DataField="USERNAME" HeaderText="User" />
                    <asp:BoundField DataField="BOOKINGSTATUS" HeaderText="Booking Status" />
                    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                    <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" />
                    <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                    <asp:BoundField DataField="SEATNUMBER" HeaderText="Seat Number" />
                    <asp:BoundField DataField="TICKETPRICE" HeaderText="Ticket Price" />
                    <asp:BoundField DataField="TICKETSTATUS" HeaderText="Ticket Status" />

                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                CommandName="EditTicket"
                                CommandArgument='<%# Eval("TICKETID") %>'
                                CssClass="bg-amber-500 hover:bg-amber-600 text-white px-3 py-1 rounded-lg mr-2 cursor-pointer" />

                            <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                CommandName="DeleteTicket"
                                CommandArgument='<%# Eval("TICKETID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this ticket?');"
                                CssClass="bg-red-600 hover:bg-red-700 text-white px-3 py-1 rounded-lg cursor-pointer" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

    </div>
</asp:Content>