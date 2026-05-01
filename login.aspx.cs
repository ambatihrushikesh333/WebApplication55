using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication55
{
    public partial class login : System.Web.UI.Page
    {
        string conStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=LoginForm;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            // FIX validation error
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                BindGridData();
            }
        }

        public void BindGridData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM logins", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                grdData.DataSource = dt;
                grdData.DataBind();
            }
        }

        protected void btnSub_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO logins (Username, Password) VALUES (@u,@p)", con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindGridData();

            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        protected void grdData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdData.PageIndex = e.NewPageIndex;
            BindGridData();
        }

        protected void grdData_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdData.EditIndex = e.NewEditIndex;
            BindGridData();
        }

        protected void grdData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdData.EditIndex = -1;
            BindGridData();
        }

        protected void grdData_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int uid = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);

            TextBox txtUsername = (TextBox)grdData.Rows[e.RowIndex].FindControl("txtEditUsername");
            TextBox txtPassword = (TextBox)grdData.Rows[e.RowIndex].FindControl("txtEditPassword");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE logins SET Username=@u, Password=@p WHERE UID=@id", con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                cmd.Parameters.AddWithValue("@id", uid);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            grdData.EditIndex = -1;
            BindGridData();
        }

        protected void grdData_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int uid = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM logins WHERE UID=@id", con);
                cmd.Parameters.AddWithValue("@id", uid);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindGridData();
        }
    }
}
