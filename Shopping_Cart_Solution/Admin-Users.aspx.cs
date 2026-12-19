using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Users : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
       
    }

    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void dothis(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        GridViewRow gvr = (GridViewRow)btn.NamingContainer;
        int index = gvr.RowIndex;
        string email_add = gvUsers.Rows[index].Cells[0].Text;
        string status = gvUsers.Rows[index].Cells[3].Text;


        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);
        conn.Open();
        string updateregistration = "UPDATE REGISTRATION SET account_status=@account_status WHERE email=@email";

        if (status == "Locked")
        {

            SqlCommand regcmd = new SqlCommand(updateregistration, conn);
            regcmd.Parameters.AddWithValue("@account_status", "Unlocked");
            regcmd.Parameters.AddWithValue("@email", email_add);
            regcmd.ExecuteNonQuery();


            bool exists = false;
            //check whether exist record
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [user_attempts] WHERE email = @email", conn))
            {
                //checks if the uid exists in the database table
                cmd.Parameters.AddWithValue("@email", email_add);
                exists = (int)cmd.ExecuteScalar() > 0;
            }

            DateTime timenow = DateTime.Now;

            if (exists)
            {
                string updatethis = "UPDATE user_attempts SET status=@status WHERE email=@email";
                SqlCommand unlockedcmd = new SqlCommand(updatethis, conn);
                unlockedcmd.Parameters.AddWithValue("@status", "Unlocked");
                unlockedcmd.Parameters.AddWithValue("@email", email_add);
                unlockedcmd.ExecuteNonQuery();

                string updateatttempts = "UPDATE user_attempts SET attempts = @attempts WHERE email = @email";
                SqlCommand attempts = new SqlCommand(updateatttempts, conn);
                attempts.Parameters.AddWithValue("@attempts", 0);
                attempts.Parameters.AddWithValue("@email", email_add);
                attempts.ExecuteNonQuery();
            }
            else
            {
                DateTime datetimenow = DateTime.Now;
                DateTime Unlocktime = datetimenow.AddMinutes(30);
                string insertnew = "INSERT INTO user_attempts (attempts, email, lockdate, unlockdate, status)" + "values(@attempts, @email ,@lockdate,@unlockdate ,@status)";
                SqlCommand inscmd = new SqlCommand(insertnew, conn);
                inscmd.Parameters.AddWithValue("@attempts", 0);
                inscmd.Parameters.AddWithValue("@email", email_add);
                inscmd.Parameters.AddWithValue("@lockdate", datetimenow);
                inscmd.Parameters.AddWithValue("@unlockdate", Unlocktime);
                inscmd.Parameters.AddWithValue("@status", "Unlocked");
                inscmd.ExecuteNonQuery();
            }

            Response.Redirect("AdminManageUsers");
        }




        else if (status == "Unlocked")
        {

            SqlCommand updatecmd = new SqlCommand(updateregistration, conn);
            updatecmd.Parameters.AddWithValue("@account_status", "Locked");
            updatecmd.Parameters.AddWithValue("@email", email_add);
            updatecmd.ExecuteNonQuery();


            bool exists = false;
            //check whether exist record
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [user_attempts] WHERE email = @email", conn))
            {
                //checks if the uid exists in the database table
                cmd.Parameters.AddWithValue("@email", email_add);
                exists = (int)cmd.ExecuteScalar() > 0;
            }

            DateTime timenow = DateTime.Now;


            if (exists)
            {
                string updatethis = "UPDATE user_attempts SET status=@status WHERE email=@email";
                SqlCommand unlockedcmd = new SqlCommand(updatethis, conn);
                unlockedcmd.Parameters.AddWithValue("@status", "Locked");
                unlockedcmd.Parameters.AddWithValue("@email", email_add);
                unlockedcmd.ExecuteNonQuery();
            }

            else
            {
                DateTime datetimenow = DateTime.Now;
                DateTime Unlocktime = datetimenow.AddMinutes(30);
                string insertnew = "INSERT INTO user_attempts (attempts, email, lockdate, unlockdate, status)" + "values(@attempts, @email ,@lockdate,@unlockdate ,@status)";
                SqlCommand inscmd = new SqlCommand(insertnew, conn);
                inscmd.Parameters.AddWithValue("@attempts", 0);
                inscmd.Parameters.AddWithValue("@email", email_add);
                inscmd.Parameters.AddWithValue("@lockdate", datetimenow);
                inscmd.Parameters.AddWithValue("@unlockdate", Unlocktime);
                inscmd.Parameters.AddWithValue("@status", "Locked");
                inscmd.ExecuteNonQuery();
            }
            Response.Redirect("AdminManageUsers");


        }






    }
}