<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Ticket_Management._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 py-8">

        <div class="mb-8">
            <h1 class="text-3xl font-bold text-slate-800">Dashboard</h1>
            <p class="text-slate-500 mt-2">Welcome to the Ticket Management System.</p>
        </div>

        <!-- Summary Cards -->
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-10">

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Users</h2>
                <asp:Label ID="lblTotalUsers" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Movies</h2>
                <asp:Label ID="lblTotalMovies" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Theatres</h2>
                <asp:Label ID="lblTotalTheatres" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Halls</h2>
                <asp:Label ID="lblTotalHalls" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Shows</h2>
                <asp:Label ID="lblTotalShows" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Bookings</h2>
                <asp:Label ID="lblTotalBookings" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

            <div class="bg-white rounded-2xl shadow-md p-6">
                <h2 class="text-sm font-medium text-slate-500">Total Tickets</h2>
                <asp:Label ID="lblTotalTickets" runat="server" CssClass="text-3xl font-bold text-blue-900"></asp:Label>
            </div>

        </div>

        <!-- Navigation Cards -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">

            <a href="User.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Users</h2>
                <p class="text-slate-600">Manage customer information and user records.</p>
            </a>

            <a href="Movie.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Movies</h2>
                <p class="text-slate-600">Add and manage movie details.</p>
            </a>

            <a href="Theatre.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Theatres</h2>
                <p class="text-slate-600">Manage theater city hall details.</p>
            </a>

            <a href="Show.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Shows</h2>
                <p class="text-slate-600">Manage movie schedules and timings.</p>
            </a>

            <a href="Ticket.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Tickets</h2>
                <p class="text-slate-600">View issued ticket details and status.</p>
            </a>

            <a href="UserTicket.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">User Ticket</h2>
                <p class="text-slate-600">View user details and tickets bought within six months.</p>
            </a>

            <a href="TheaterCityHallMovie.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Theater City Hall Movie</h2>
                <p class="text-slate-600">View movie and showtime details for a selected theater city hall.</p>
            </a>

            <a href="MovieTheatherCityHallOccupancyPerformer.aspx" class="block bg-white rounded-2xl shadow-md p-6 hover:shadow-xl transition">
                <h2 class="text-xl font-semibold text-blue-900 mb-2">Occupancy Performer</h2>
                <p class="text-slate-600">View top 3 theater city halls by seat occupancy for a selected movie.</p>
            </a>

        </div>
    </div>
</asp:Content>