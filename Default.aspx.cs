using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;

namespace Ticket_Management
{
    public partial class _Default : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardCounts();
            }
        }

        private void LoadDashboardCounts()
        {
            lblTotalUsers.Text = GetCount("SELECT COUNT(*) FROM \"User\"");
            lblTotalMovies.Text = GetCount("SELECT COUNT(*) FROM MOVIE");
            lblTotalTheatres.Text = GetCount("SELECT COUNT(*) FROM THEATRE");
            lblTotalHalls.Text = GetCount("SELECT COUNT(*) FROM HALL");
            lblTotalShows.Text = GetCount("SELECT COUNT(*) FROM \"SHOW\"");
            lblTotalBookings.Text = GetCount("SELECT COUNT(*) FROM BOOKING");
            lblTotalTickets.Text = GetCount("SELECT COUNT(*) FROM TICKET");
        }

        private string GetCount(string query)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            return result.ToString();
                        }

                        return "0";
                    }
                }
            }
            catch
            {
                return "0";
            }
        }
    }
}