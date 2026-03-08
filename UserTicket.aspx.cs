using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class UserTicket : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT USERID, USERNAME FROM \"User\" ORDER BY USERNAME";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "USERNAME";
                    ddlUser.DataValueField = "USERID";
                    ddlUser.DataBind();

                    ddlUser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select User --", ""));
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";

            if (string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                lblMessage.Text = "Please select a user.";
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                gvUserTickets.DataSource = null;
                gvUserTickets.DataBind();
                return;
            }

            LoadUserTickets(ddlUser.SelectedValue);
        }

        private void LoadUserTickets(string userId)
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT 
                        U.USERID,
                        U.USERNAME,
                        U.ADDRESS,
                        U.EMAIL,
                        B.BOOKINGID,
                        B.BOOKINGDATE,
                        B.BOOKINGSTATUS,
                        T.TICKETID,
                        T.SEATNUMBER,
                        T.TICKETPRICE,
                        T.TICKETSTATUS,
                        M.TITLE AS MOVIE_TITLE,
                        TO_CHAR(S.SHOWDATE, 'YYYY-MM-DD') AS SHOWDATE,
                        TO_CHAR(S.SHOWTIME, 'HH24:MI') AS SHOWTIME,
                        TH.THEATRENAME,
                        TH.THEATRECITYHALL
                    FROM ""User"" U
                    JOIN BOOKING B ON U.USERID = B.USERID
                    JOIN TICKET T ON B.BOOKINGID = T.BOOKINGID
                    JOIN ""SHOW"" S ON T.SHOWID = S.SHOWID
                    JOIN MOVIE M ON S.MOVIEID = M.MOVIEID
                    JOIN HALL H ON S.HALLID = H.HALLID
                    JOIN THEATRE TH ON H.THEATREID = TH.THEATREID
                    WHERE U.USERID = :USERID
                      AND TO_DATE(B.BOOKINGDATE, 'YYYY-MM-DD') >= ADD_MONTHS(TRUNC(SYSDATE), -6)
                    ORDER BY TO_DATE(B.BOOKINGDATE, 'YYYY-MM-DD') DESC";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":USERID", OracleDbType.Varchar2).Value = userId;

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvUserTickets.DataSource = dt;
                        gvUserTickets.DataBind();

                        if (dt.Rows.Count > 0)
                        {
                            lblMessage.Text = "User ticket records loaded successfully.";
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                        }
                        else
                        {
                            lblMessage.Text = "No tickets found for the selected user within the last 6 months.";
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                        }
                    }
                }
            }
        }
    }
}