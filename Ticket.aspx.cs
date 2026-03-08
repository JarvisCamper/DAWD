using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace Ticket_Management
{
    public partial class Ticket : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                LoadShows();
                LoadTickets();
            }
        }

        private void LoadUsers()
        {
            ddlUser.Items.Clear();
            ddlUser.Items.Add(new ListItem("-- Select User --", ""));

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT USERID, USERNAME FROM \"User\" ORDER BY USERNAME";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string userId = dr["USERID"].ToString();
                        string userName = dr["USERNAME"].ToString();

                        ddlUser.Items.Add(new ListItem(userName, userId));
                    }
                }
            }

            ddlUser.SelectedIndex = 0;
        }

        private void LoadShows()
        {
            ddlShow.Items.Clear();
            ddlShow.Items.Add(new ListItem("-- Select Show --", ""));

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT S.SHOWID, M.TITLE, S.SHOWDATE, S.SHOWTIME
                    FROM ""SHOW"" S
                    JOIN MOVIE M ON S.MOVIEID = M.MOVIEID
                    ORDER BY S.SHOWID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string showId = dr["SHOWID"].ToString();
                        string title = dr["TITLE"].ToString();
                        string showDate = Convert.ToDateTime(dr["SHOWDATE"]).ToString("yyyy-MM-dd");
                        string showTime = dr["SHOWTIME"].ToString();

                        ddlShow.Items.Add(new ListItem(title + " - " + showDate + " - " + showTime, showId));
                    }
                }
            }

            ddlShow.SelectedIndex = 0;
        }

        private void LoadTickets()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT
                        T.TICKETID,
                        T.BOOKINGID,
                        U.USERNAME,
                        B.BOOKINGSTATUS,
                        M.TITLE AS MOVIE_TITLE,
                        TO_CHAR(S.SHOWDATE, 'YYYY-MM-DD') AS SHOWDATE,
                        TO_CHAR(S.SHOWTIME, 'HH:MI:SS AM') AS SHOWTIME,
                        T.SEATNUMBER,
                        T.TICKETPRICE,
                        T.TICKETSTATUS
                    FROM TICKET T
                    JOIN BOOKING B ON T.BOOKINGID = B.BOOKINGID
                    JOIN ""User"" U ON B.USERID = U.USERID
                    JOIN ""SHOW"" S ON T.SHOWID = S.SHOWID
                    JOIN MOVIE M ON S.MOVIEID = M.MOVIEID
                    ORDER BY T.TICKETID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();
                }
            }
        }

        private string GetNextBookingId(OracleConnection con, OracleTransaction trans)
        {
            string query = "SELECT NVL(MAX(TO_NUMBER(BOOKINGID)), 0) + 1 FROM BOOKING";

            using (OracleCommand cmd = new OracleCommand(query, con))
            {
                cmd.Transaction = trans;
                object result = cmd.ExecuteScalar();
                return result.ToString();
            }
        }

        protected void btnAddTicket_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";

            if (ddlUser.SelectedIndex == 0 || ddlBookingStatus.SelectedIndex == 0 || ddlShow.SelectedIndex == 0 || ddlTicketStatus.SelectedIndex == 0)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select user, booking status, show, and ticket status.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTicketID.Text) ||
                string.IsNullOrWhiteSpace(txtSeatNumber.Text) ||
                string.IsNullOrWhiteSpace(txtTicketPrice.Text))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please fill all fields.";
                return;
            }

            decimal ticketPrice;
            if (!decimal.TryParse(txtTicketPrice.Text.Trim(), out ticketPrice))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please enter a valid ticket price.";
                return;
            }

            string[] ticketIds = txtTicketID.Text.Split(',');
            string[] seatNumbers = txtSeatNumber.Text.Split(',');

            if (ticketIds.Length != seatNumbers.Length)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Ticket IDs and Seat Numbers count must match.";
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();
                OracleTransaction trans = con.BeginTransaction();

                try
                {
                    string bookingId = GetNextBookingId(con, trans);

                    string bookingQuery = @"
                        INSERT INTO BOOKING
                        (BOOKINGID, USERID, BOOKINGDATE, BOOKINGSTATUS)
                        VALUES
                        (:bookingId, :userId, SYSDATE, :bookingStatus)";

                    using (OracleCommand bookingCmd = new OracleCommand(bookingQuery, con))
                    {
                        bookingCmd.Transaction = trans;
                        bookingCmd.Parameters.Add(":bookingId", OracleDbType.Varchar2).Value = bookingId;
                        bookingCmd.Parameters.Add(":userId", OracleDbType.Varchar2).Value = ddlUser.SelectedValue;
                        bookingCmd.Parameters.Add(":bookingStatus", OracleDbType.Varchar2).Value = ddlBookingStatus.SelectedValue;
                        bookingCmd.ExecuteNonQuery();
                    }

                    for (int i = 0; i < ticketIds.Length; i++)
                    {
                        string ticketId = ticketIds[i].Trim();
                        string seatNumber = seatNumbers[i].Trim();

                        if (string.IsNullOrEmpty(ticketId) || string.IsNullOrEmpty(seatNumber))
                        {
                            throw new Exception("Ticket ID or Seat Number cannot be empty.");
                        }

                        string checkSeatQuery = @"
                            SELECT COUNT(*)
                            FROM TICKET
                            WHERE SHOWID = :showId
                              AND SEATNUMBER = :seatNumber";

                        using (OracleCommand checkCmd = new OracleCommand(checkSeatQuery, con))
                        {
                            checkCmd.Transaction = trans;
                            checkCmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = ddlShow.SelectedValue;
                            checkCmd.Parameters.Add(":seatNumber", OracleDbType.Varchar2).Value = seatNumber;

                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (count > 0)
                            {
                                throw new Exception("Seat " + seatNumber + " is already booked for the selected show.");
                            }
                        }

                        string insertQuery = @"
                            INSERT INTO TICKET
                            (TICKETID, BOOKINGID, SHOWID, SEATNUMBER, TICKETPRICE, TICKETSTATUS)
                            VALUES
                            (:ticketId, :bookingId, :showId, :seatNumber, :ticketPrice, :ticketStatus)";

                        using (OracleCommand cmd = new OracleCommand(insertQuery, con))
                        {
                            cmd.Transaction = trans;
                            cmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = ticketId;
                            cmd.Parameters.Add(":bookingId", OracleDbType.Varchar2).Value = bookingId;
                            cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = ddlShow.SelectedValue;
                            cmd.Parameters.Add(":seatNumber", OracleDbType.Varchar2).Value = seatNumber;
                            cmd.Parameters.Add(":ticketPrice", OracleDbType.Decimal).Value = ticketPrice;
                            cmd.Parameters.Add(":ticketStatus", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();
                    lblMessage.CssClass = "text-sm font-medium text-green-600";
                    lblMessage.Text = "Booking created and ticket(s) inserted successfully.";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    lblMessage.CssClass = "text-sm font-medium text-red-600";
                    lblMessage.Text = "Error: " + ex.Message;
                    return;
                }
            }

            ClearForm();
            LoadUsers();
            LoadShows();
            LoadTickets();
        }

        protected void btnUpdateTicket_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";

            if (ddlUser.SelectedIndex == 0 || ddlBookingStatus.SelectedIndex == 0 || ddlShow.SelectedIndex == 0 || ddlTicketStatus.SelectedIndex == 0)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select user, booking status, show, and ticket status.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTicketID.Text) ||
                string.IsNullOrWhiteSpace(txtSeatNumber.Text) ||
                string.IsNullOrWhiteSpace(txtTicketPrice.Text))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please fill all fields for update.";
                return;
            }

            if (txtTicketID.Text.Contains(",") || txtSeatNumber.Text.Contains(","))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Update works for one ticket at a time only.";
                return;
            }

            decimal ticketPrice;
            if (!decimal.TryParse(txtTicketPrice.Text.Trim(), out ticketPrice))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please enter a valid ticket price.";
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();
                OracleTransaction trans = con.BeginTransaction();

                try
                {
                    string getBookingQuery = "SELECT BOOKINGID FROM TICKET WHERE TICKETID = :ticketId";
                    string bookingId = "";

                    using (OracleCommand getCmd = new OracleCommand(getBookingQuery, con))
                    {
                        getCmd.Transaction = trans;
                        getCmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = txtTicketID.Text.Trim();
                        object result = getCmd.ExecuteScalar();

                        if (result == null)
                        {
                            throw new Exception("Ticket not found.");
                        }

                        bookingId = result.ToString();
                    }

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM TICKET
                        WHERE SHOWID = :showId
                          AND SEATNUMBER = :seatNumber
                          AND TICKETID <> :ticketId";

                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, con))
                    {
                        checkCmd.Transaction = trans;
                        checkCmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = ddlShow.SelectedValue;
                        checkCmd.Parameters.Add(":seatNumber", OracleDbType.Varchar2).Value = txtSeatNumber.Text.Trim();
                        checkCmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = txtTicketID.Text.Trim();

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            throw new Exception("This seat is already booked for the selected show.");
                        }
                    }

                    string updateTicketQuery = @"
                        UPDATE TICKET
                        SET SHOWID = :showId,
                            SEATNUMBER = :seatNumber,
                            TICKETPRICE = :ticketPrice,
                            TICKETSTATUS = :ticketStatus
                        WHERE TICKETID = :ticketId";

                    using (OracleCommand cmd = new OracleCommand(updateTicketQuery, con))
                    {
                        cmd.Transaction = trans;
                        cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = ddlShow.SelectedValue;
                        cmd.Parameters.Add(":seatNumber", OracleDbType.Varchar2).Value = txtSeatNumber.Text.Trim();
                        cmd.Parameters.Add(":ticketPrice", OracleDbType.Decimal).Value = ticketPrice;
                        cmd.Parameters.Add(":ticketStatus", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                        cmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = txtTicketID.Text.Trim();
                        cmd.ExecuteNonQuery();
                    }

                    string updateBookingQuery = @"
                        UPDATE BOOKING
                        SET USERID = :userId,
                            BOOKINGSTATUS = :bookingStatus
                        WHERE BOOKINGID = :bookingId";

                    using (OracleCommand bookingCmd = new OracleCommand(updateBookingQuery, con))
                    {
                        bookingCmd.Transaction = trans;
                        bookingCmd.Parameters.Add(":userId", OracleDbType.Varchar2).Value = ddlUser.SelectedValue;
                        bookingCmd.Parameters.Add(":bookingStatus", OracleDbType.Varchar2).Value = ddlBookingStatus.SelectedValue;
                        bookingCmd.Parameters.Add(":bookingId", OracleDbType.Varchar2).Value = bookingId;
                        bookingCmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    lblMessage.CssClass = "text-sm font-medium text-green-600";
                    lblMessage.Text = "Ticket updated successfully.";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    lblMessage.CssClass = "text-sm font-medium text-red-600";
                    lblMessage.Text = "Error: " + ex.Message;
                    return;
                }
            }

            ClearForm();
            LoadUsers();
            LoadShows();
            LoadTickets();
        }

        protected void btnClearTicket_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string ticketId = e.CommandArgument.ToString();

            if (e.CommandName == "EditTicket")
            {
                LoadTicketForEdit(ticketId);
            }
            else if (e.CommandName == "DeleteTicket")
            {
                DeleteTicket(ticketId);
            }
        }

        private void LoadTicketForEdit(string ticketId)
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT
                        T.TICKETID,
                        T.SEATNUMBER,
                        T.TICKETPRICE,
                        T.TICKETSTATUS,
                        T.SHOWID,
                        B.BOOKINGSTATUS,
                        B.USERID
                    FROM TICKET T
                    JOIN BOOKING B ON T.BOOKINGID = B.BOOKINGID
                    WHERE T.TICKETID = :ticketId";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = ticketId;

                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtTicketID.Text = dr["TICKETID"].ToString();
                            txtSeatNumber.Text = dr["SEATNUMBER"].ToString();
                            txtTicketPrice.Text = dr["TICKETPRICE"].ToString();

                            string userId = dr["USERID"].ToString();
                            string showId = dr["SHOWID"].ToString();
                            string bookingStatus = dr["BOOKINGSTATUS"].ToString();
                            string ticketStatus = dr["TICKETSTATUS"].ToString();

                            if (ddlUser.Items.FindByValue(userId) != null)
                                ddlUser.SelectedValue = userId;

                            if (ddlShow.Items.FindByValue(showId) != null)
                                ddlShow.SelectedValue = showId;

                            if (ddlBookingStatus.Items.FindByValue(bookingStatus) != null)
                                ddlBookingStatus.SelectedValue = bookingStatus;

                            if (ddlTicketStatus.Items.FindByValue(ticketStatus) != null)
                                ddlTicketStatus.SelectedValue = ticketStatus;

                            lblMessage.CssClass = "text-sm font-medium text-amber-600";
                            lblMessage.Text = "Ticket loaded. You can now update it.";
                        }
                    }
                }
            }
        }

        private void DeleteTicket(string ticketId)
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "DELETE FROM TICKET WHERE TICKETID = :ticketId";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":ticketId", OracleDbType.Varchar2).Value = ticketId;
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        lblMessage.CssClass = "text-sm font-medium text-green-600";
                        lblMessage.Text = "Ticket deleted successfully.";
                    }
                    else
                    {
                        lblMessage.CssClass = "text-sm font-medium text-red-600";
                        lblMessage.Text = "Ticket not found.";
                    }
                }
            }

            ClearForm();
            LoadUsers();
            LoadShows();
            LoadTickets();
        }

        private void ClearForm()
        {
            txtTicketID.Text = "";
            txtSeatNumber.Text = "";
            txtTicketPrice.Text = "";

            ddlUser.SelectedIndex = 0;
            ddlBookingStatus.SelectedIndex = 0;
            ddlShow.SelectedIndex = 0;
            ddlTicketStatus.SelectedIndex = 0;
        }
    }
}