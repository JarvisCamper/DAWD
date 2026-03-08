<%@ Page Title="Movies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movie.aspx.cs" Inherits="Ticket_Management.Movie" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-6xl mx-auto px-4 py-8">

        <div class="bg-white rounded-2xl shadow-lg p-8 mb-8">
            <h2 class="text-2xl font-semibold text-slate-800 mb-6">Movie Management</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Movie ID</label>
                    <asp:TextBox ID="txtMovieID" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Title</label>
                    <asp:TextBox ID="txtTitle" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Duration</label>
                    <asp:TextBox ID="txtDuration" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Language</label>
                    <asp:TextBox ID="txtLanguage" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Genre</label>
                    <asp:TextBox ID="txtGenre" runat="server"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-medium text-slate-700 mb-2">Release Date</label>
                    <asp:TextBox ID="txtReleaseDate" runat="server" TextMode="Date"
                        CssClass="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-black focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"></asp:TextBox>
                </div>
            </div>

            <div class="mt-6 flex flex-wrap gap-3">
                <asp:Button ID="btnSave" runat="server" Text="Save Movie"
                    CssClass="bg-blue-700 hover:bg-blue-800 text-white font-medium px-6 py-3 rounded-xl shadow transition duration-200 cursor-pointer"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnUpdate" runat="server" Text="Update Movie"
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
                <h2 class="text-2xl font-semibold text-slate-800">Stored Movies</h2>
                <span class="text-sm text-slate-500">Oracle Database Records</span>
            </div>

            <div class="overflow-x-auto">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="MOVIEID"
                    OnRowCommand="GridView1_RowCommand"
                    CssClass="min-w-full text-sm text-left text-slate-700"
                    HeaderStyle-CssClass="bg-blue-900 text-white"
                    RowStyle-CssClass="bg-white border-b"
                    AlternatingRowStyle-CssClass="bg-slate-50 border-b"
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="MOVIEID" HeaderText="Movie ID" />
                        <asp:BoundField DataField="TITLE" HeaderText="Title" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="RELEASEDATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                    CommandName="EditMovie"
                                    CommandArgument='<%# Eval("MOVIEID") %>'
                                    CssClass="bg-amber-500 hover:bg-amber-600 text-white px-3 py-1 rounded-lg mr-2 cursor-pointer" />

                                <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                    CommandName="DeleteMovie"
                                    CommandArgument='<%# Eval("MOVIEID") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this movie?');"
                                    CssClass="bg-red-600 hover:bg-red-700 text-white px-3 py-1 rounded-lg cursor-pointer" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>