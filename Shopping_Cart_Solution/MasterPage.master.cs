using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using Salt_Password_Sample;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;
using System.Net.Mail;
using System.IO;
using Twilio.TwiML.Voice;
using Syn.Bot.Oscova;
using System.Diagnostics;



public partial class MasterPage : System.Web.UI.MasterPage
{

    public static class EmailInfo
    {
        public static string Email;
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["Search"] = txtSearch.Text;
        Response.Redirect("searchB");
    }
    

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        Guid newGUID = Guid.NewGuid();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        bool exists = false;

        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [REGISTRATION] WHERE Email = @email", conn))
        {
            cmd.Parameters.AddWithValue("Email", txt_RegEmail.Text);
            exists = (int)cmd.ExecuteScalar() > 0;
        }


        if (exists)
        {
            Response.Write("<script>alert('Sorry, Email is already taken!');</script>");
        }

        else
        {

            if (txt_RegPassword.Text.Length < 8)
            {
                Response.Write("<script>alert('Sorry, Password Length is too short!');</script>");
            }

            else
            {
                string insertQuery = "INSERT INTO REGISTRATION (Id, First_Name, Last_Name, Email, Password, account_status, Verified) " +
                    "values (@id, @first, @last, @email, @password, @account_status, @Verified)";

                SqlCommand com = new SqlCommand(insertQuery, conn);
                string ePass = Hash.ComputeHash(txt_RegPassword.Text, "SHA512", null);
                com.Parameters.AddWithValue("@password", ePass);
                com.Parameters.AddWithValue("@id", newGUID.ToString());
                com.Parameters.AddWithValue("@email", txt_RegEmail.Text);
                com.Parameters.AddWithValue("@first", txt_FirstName.Text);
                com.Parameters.AddWithValue("@last", txt_LastName.Text);
                com.Parameters.AddWithValue("@account_status", "Unlocked");
                com.Parameters.AddWithValue("@Verified", "No");
                com.ExecuteNonQuery();
                Guid guid = Guid.NewGuid();
                string uid = guid.ToString();
                string url = "http://localhost:10068/EmailVerify.aspx?email=" + Session["Email"];
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress("your-email@example.com");
                    mail.To.Add(txt_RegEmail.Text);
                    mail.Subject = "Email Verification";
                    Dictionary<string, string> replacements = new Dictionary<string, string>();
                    mail.Body = "<a href='{{url}}' style='background:#b78846;border:15px solid #b78846;padding:0 10px;color:#ffffff;font-family:'brandon-grotesque','Brandon Grotesque',helvetica,arial,sans-serif;text-transform:uppercase;letter-spacing:2px;font-size:16px;line-height:1.1;text-align:center;text-decoration:none;display:block;border-radius:3px;font-weight:bold' class='m_3305083137375821314button-a' target='_blank'> Email Verification </a>";
                    replacements.Add("{{url}}", url);
                    string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "emailVerify.html");
                    string htmlBody = File.ReadAllText(htmlPath);
                    foreach (var replacement in replacements)
                    {
                        htmlBody = htmlBody.Replace(replacement.Key, replacement.Value);
                    }

                    mail.Body = htmlBody;
                    mail.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new System.Net.NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }

                }

                Response.Write("<script>alert('Please go to your email to verify account! ');</script>");
            }


        }

        conn.Close();

        txt_FirstName.Text = "";
        txt_LastName.Text = "";
        txt_RegEmail.Text = "";
    }

    protected void btnSignIn_Click(object sender, EventArgs e)
    {
        Session["Email"] = txt_Email.Text;
        System.Diagnostics.Debug.WriteLine(Session["Email"]);

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        string checkuser = "SELECT COUNT(*) FROM REGISTRATION WHERE Email = @email";
        SqlCommand com = new SqlCommand(checkuser, conn);
        com.Parameters.AddWithValue("@email", txt_Email.Text);

        int temp = Convert.ToInt32(com.ExecuteScalar().ToString());

        conn.Close();

        if (temp == 1)
        {
            EmailInfo.Email= txt_Email.Text;
            conn.Open();

            string checkPasswordQuery = "SELECT Password FROM REGISTRATION WHERE Email = @email2";

            SqlCommand pwcomm = new SqlCommand(checkPasswordQuery, conn);
            pwcomm.Parameters.AddWithValue("@email2", txt_Email.Text);
            string password = pwcomm.ExecuteScalar().ToString();
            bool flag = Hash.VerifyHash(txt_Password.Text, "SHA512", password);

            bool resulting = false;
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [user_attempts] WHERE email = @email", conn))
            {
                cmd.Parameters.AddWithValue("@email", txt_Email.Text);
                exists = (int)cmd.ExecuteScalar() > 0;
            }
            

                DateTime timenow = DateTime.Now;

            string status = "Unlocked";
            string verified = "Yes";
            

            
            if (exists)
            {
                string unlocked = "SELECT unlockdate FROM user_attempts WHERE email =@email";
                SqlCommand unlockedcmd = new SqlCommand(unlocked, conn);
                unlockedcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                object unlockdatetiming = unlockedcmd.ExecuteScalar();
                if (!unlockdatetiming.Equals(DBNull.Value))
                {
                    DateTime dtvariable = Convert.ToDateTime(unlockdatetiming);
                    if (dtvariable < timenow)
                    {
                        string updatecmdline = "UPDATE user_attempts SET status=@status WHERE email=@email";
                        SqlCommand updatingcmd = new SqlCommand(updatecmdline, conn);
                        updatingcmd.Parameters.AddWithValue("@status", "Unlocked");
                        updatingcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                        updatingcmd.ExecuteNonQuery();


                        string updateregistration = "UPDATE REGISTRATION SET account_status=@account_status WHERE email=@email";
                        SqlCommand regcmd = new SqlCommand(updateregistration, conn);
                        regcmd.Parameters.AddWithValue("@account_status", "Unlocked");
                        regcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                        regcmd.ExecuteNonQuery();


                        string updateatttempts = "UPDATE user_attempts SET attempts = @attempts WHERE email = @email";
                        SqlCommand attempts = new SqlCommand(updateatttempts, conn);
                        attempts.Parameters.AddWithValue("@attempts", 0);
                        attempts.Parameters.AddWithValue("@email", txt_Email.Text);
                        attempts.ExecuteNonQuery();


                        string updatenull = "UPDATE user_attempts SET unlockdate=NULL WHERE email=@email";
                        SqlCommand ucmd = new SqlCommand(updatenull, conn);
                        ucmd.Parameters.AddWithValue("@email", txt_Email.Text);
                        ucmd.ExecuteNonQuery();
                    }
                }

                string statuscheck = "SELECT status FROM user_attempts WHERE email =@email";
                SqlCommand statcmd = new SqlCommand(statuscheck, conn);
                statcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                status = Convert.ToString(statcmd.ExecuteScalar());



            }
            string verificationcheck = "SELECT Verified FROM REGISTRATION WHERE email =@email";
            SqlCommand vericmd = new SqlCommand(verificationcheck, conn);
            vericmd.Parameters.AddWithValue("@email", txt_Email.Text);
            verified = Convert.ToString(vericmd.ExecuteScalar());
            System.Diagnostics.Debug.WriteLine(verified);
            Response.Write("<script>alert(" + verified + ");</script>");
            Console.WriteLine(verified);

            if (verified != "No")
            {
                if (status != "Locked")
                {

                    if (flag == true)
                    {

                        Random rd = new Random();
                        int otpcode = rd.Next(100000, 999999);

                        string insertotp = "INSERT INTO OTP (code)" + "values(@code)";
                        SqlCommand otpthing = new SqlCommand(insertotp, conn);
                        otpthing.Parameters.AddWithValue("@code", otpcode);
                        otpthing.ExecuteNonQuery();
                        string messagetosend = "Enter Your OTP within 5 minutes: " + otpcode;
                        var accountSid = "YOUR_TWILIO_ACCOUNT_SID";
                        var authToken = "YOUR_TWILIO_AUTH_TOKEN";

                        TwilioClient.Init(accountSid, authToken);
                        var message = MessageResource.Create(
                            to: new Twilio.Types.PhoneNumber("+10000000000"),
                            from: new Twilio.Types.PhoneNumber("+10000000000"),
                            body: messagetosend);


                        lblincorrectpassword.Text = "";
                        txt_Password.Text = "";
                        id01.Attributes.Add("style", "display:none");
                        otp.Attributes.Add("style", "display:block");
                        string updateatttempts = "UPDATE user_attempts SET attempts = @attempts WHERE email = @email";
                        SqlCommand attempts = new SqlCommand(updateatttempts, conn);
                        attempts.Parameters.AddWithValue("@attempts", 0);
                        attempts.Parameters.AddWithValue("@email", txt_Email.Text);
                        attempts.ExecuteNonQuery();
                    }
                    else
                    {
                        DateTime datetimenow = DateTime.Now;
                        DateTime unlockdate = datetimenow.AddMinutes(30);

                        if (exists)
                        {
                            string counter = "SELECT attempts FROM user_attempts WHERE email =@email";
                            SqlCommand countercmd = new SqlCommand(counter, conn);
                            countercmd.Parameters.AddWithValue("@email", txt_Email.Text);
                            int counting = Convert.ToInt32(countercmd.ExecuteScalar());
                            counting += 1;


                            //set number of attempts
                            string updateatttempts = "UPDATE user_attempts SET attempts = @attempts WHERE email = @email";
                            SqlCommand attempts = new SqlCommand(updateatttempts, conn);
                            attempts.Parameters.AddWithValue("@attempts", counting);
                            attempts.Parameters.AddWithValue("@email", txt_Email.Text);
                            attempts.ExecuteNonQuery();


                            if (counting == 4)
                            {
                                string updatelockdate = "UPDATE user_attempts SET lockdate = @lockdate, unlockdate=@unlockdate, status=@status WHERE email = @email";
                                SqlCommand lockdatecmd = new SqlCommand(updatelockdate, conn);
                                lockdatecmd.Parameters.AddWithValue("@lockdate", datetimenow);
                                lockdatecmd.Parameters.AddWithValue("@unlockdate", unlockdate);
                                lockdatecmd.Parameters.AddWithValue("@status", "Locked");
                                lockdatecmd.Parameters.AddWithValue("@email", txt_Email.Text);
                                lockdatecmd.ExecuteNonQuery();


                                string updateregistration = "UPDATE REGISTRATION SET account_status=@account_status WHERE email=@email";
                                SqlCommand regcmd = new SqlCommand(updateregistration, conn);
                                regcmd.Parameters.AddWithValue("@account_status", "Locked");
                                regcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                                regcmd.ExecuteNonQuery();

                                string updatelogging = "INSERT INTO eventlogging (event, email, datetime)" + "values (@event, @email, @datetime)";
                                SqlCommand logs = new SqlCommand(updatelogging, conn);
                                logs.Parameters.AddWithValue("@event", "Account Locked");
                                logs.Parameters.AddWithValue("@email", txt_Email.Text);
                                logs.Parameters.AddWithValue("@datetime", datetimenow);
                                logs.ExecuteNonQuery();
                            }

                            lblincorrectpassword.Text = "Password or UserName is incorrect";
                            if (counting > 0)
                            {
                                lblincorrectpassword.Text = "Incorrect! " + (4 - counting) + " Tries Left";

                            }
                            if ((4 - counting) == 0)
                            {
                                lblincorrectpassword.Text = "Your Account has Been Locked for 30 Minutes";

                            }


                            id01.Attributes.Add("style", "display:block");
                            otp.Attributes.Add("style", "display:none");
                        }

                        else
                        {
                            string insertnewattempt = "INSERT INTO user_attempts (email, attempts, status)" + "values(@email, @attempts, @status)";
                            SqlCommand insertnewcmd = new SqlCommand(insertnewattempt, conn);
                            insertnewcmd.Parameters.AddWithValue("@email", txt_Email.Text);
                            insertnewcmd.Parameters.AddWithValue("@attempts", 0);
                            insertnewcmd.Parameters.AddWithValue("@status", "Unlocked");
                            insertnewcmd.ExecuteNonQuery();

                            lblincorrectpassword.Text = "Password or UserName is incorrect";

                            id01.Attributes.Add("style", "display:block");
                            otp.Attributes.Add("style", "display:none");
                        }

                    }
                }








                else
                {
                    lblincorrectpassword.Text = "Your Account has Been Locked for 30 Minutes";
                    id01.Attributes.Add("style", "display:block");
                }
            }
            else
            {
                lblincorrectpassword.Text = "Go verify email before logging in again";
                id01.Attributes.Add("style", "display:block");
                Guid guid = Guid.NewGuid();
                string uid = guid.ToString();
                string url = "http://localhost:10068/EmailVerify.aspx?email=" + Session["Email"];
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress("your-email@example.com");
                    mail.To.Add(txt_Email.Text);
                    mail.Subject = "Email Verification";
                    Dictionary<string, string> replacements = new Dictionary<string, string>();
                    mail.Body = "<a href='{{url}}' style='background:#b78846;border:15px solid #b78846;padding:0 10px;color:#ffffff;font-family:'brandon-grotesque','Brandon Grotesque',helvetica,arial,sans-serif;text-transform:uppercase;letter-spacing:2px;font-size:16px;line-height:1.1;text-align:center;text-decoration:none;display:block;border-radius:3px;font-weight:bold' class='m_3305083137375821314button-a' target='_blank'> Email Verification </a>";
                    replacements.Add("{{url}}", url);
                    string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "emailVerify.html");
                    string htmlBody = File.ReadAllText(htmlPath);
                    foreach (var replacement in replacements)
                    {
                        htmlBody = htmlBody.Replace(replacement.Key, replacement.Value);
                    }

                    mail.Body = htmlBody;
                    mail.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new System.Net.NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }

                }
                
            }
        }







        else
        {
            lblincorrectpassword.Text = "Password or UserName is incorrect";
            id01.Attributes.Add("style", "display:block");
            otp.Attributes.Add("style", "display:none");
        }


    }


    protected void otp_submit(object sender, EventArgs e)
    {


        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        string counting = "SELECT COUNT FROM COUNTER WHERE ID = 1";
        SqlCommand execounting = new SqlCommand(counting, conn);
        string countstring = execounting.ExecuteScalar().ToString();
        int count = Convert.ToInt32(countstring);

        if (count > 2)
        {
            newotpbutton.Visible = true;
        }

        string otp = "SELECT TOP 1 code FROM OTP ORDER BY ID DESC";

        SqlCommand exeotp = new SqlCommand(otp, conn);
        string otpcode = exeotp.ExecuteScalar().ToString();
        string code = otpcode.ToString();
        string beforelivecode = '0'.ToString();
        if (otpbox.Text == code)

        {

            string updatezero = "UPDATE COUNTER SET COUNT=0 WHERE Id = 1";
            SqlCommand exeupdatetozero = new SqlCommand(updatezero, conn);
            exeupdatetozero.ExecuteNonQuery();

            DateTime datetimenow = DateTime.Now;

            string updatelogging = "INSERT INTO eventlogging (event, email, datetime)" + "values (@event, @email, @datetime)";
            SqlCommand logs = new SqlCommand(updatelogging, conn);
            logs.Parameters.AddWithValue("@event", "Successful Log in");
            logs.Parameters.AddWithValue("@email", txt_Email.Text);
            logs.Parameters.AddWithValue("@datetime", datetimenow);
            logs.ExecuteNonQuery();
            conn.Close();

            Session["Email"] = txt_Email.Text;

            txt_Email.Text = "";


            Session["CHANGE_MASTERPAGE"] = "~/AfterLogin.Master";
            Session["CHANGE_MASTERPAGE2"] = null;
            Response.Redirect(Request.Url.AbsoluteUri);

        }
        else
        {
            incorrectotp.Visible = true;
            count++;

            string updatecount = "UPDATE COUNTER SET COUNT=@countvalue WHERE Id = 1";
            SqlCommand exeupdatect = new SqlCommand(updatecount, conn);
            exeupdatect.Parameters.AddWithValue("@countvalue", count);
            exeupdatect.ExecuteNonQuery();
            conn.Close();
        }

    }


    protected void new_otp(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        Random rd = new Random();
        int otpcode = rd.Next(100000, 999999);

        string insertotp = "INSERT INTO OTP (code)" + "values(@code)";
        SqlCommand otpthing = new SqlCommand(insertotp, conn);
        otpthing.Parameters.AddWithValue("@code", otpcode);
        otpthing.ExecuteNonQuery();
        string messagetosend = "Enter Your OTP within 5 minutes: " + otpcode;
        var accountSid = "YOUR_TWILIO_ACCOUNT_SID";
        var authToken = "YOUR_TWILIO_AUTH_TOKEN";
        TwilioClient.Init(accountSid, authToken);
        var message = MessageResource.Create(
            to: new Twilio.Types.PhoneNumber("+10000000000"),
            from: new Twilio.Types.PhoneNumber("+10000000000"),
            body: messagetosend);


    }
    protected void Verification_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);
        conn.Open();
        string updateregistration = "UPDATE REGISTRATION SET Verified=@Verified WHERE email=@email";
        SqlCommand regcmd = new SqlCommand(updateregistration, conn);
        regcmd.Parameters.AddWithValue("@Verified", "Yes");
        regcmd.Parameters.AddWithValue("@email", txt_Email.Text);
        regcmd.ExecuteNonQuery();
    }
    


        protected void return_to_login(object sender, EventArgs e)
    {
        forgetpassword2.Attributes.Add("style", "display:none");
        id01.Attributes.Add("style", "display:block");
    }

    protected void firstclick_forget_password(object sender, EventArgs e)
    {
        forgetpassword.Attributes.Add("style", "display:none");
        forgetpassword2.Attributes.Add("style", "display:block");
        Label1.Text = TextBox1.Text;

        Guid guid = Guid.NewGuid();
        string uid = guid.ToString();
        string url = "http://localhost:10068/ResetPass/forget_password.aspx?uid=" + uid;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        bool exists = false;

        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [REGISTRATION] WHERE Email = @email", conn))
        {
            cmd.Parameters.AddWithValue("Email", TextBox1.Text);
            exists = (int)cmd.ExecuteScalar() > 0;
        }

        if (exists)
        {
            DateTime datetimenow = DateTime.Now;

            string insertchangerequest = "INSERT INTO changerequest(id, email, datetime, used)" + "values (@id, @email, @datetime, @used)";
            SqlCommand changerequest = new SqlCommand(insertchangerequest, conn);
            changerequest.Parameters.AddWithValue("@id", uid);
            changerequest.Parameters.AddWithValue("@email", TextBox1.Text);
            changerequest.Parameters.AddWithValue("@datetime", datetimenow);
            changerequest.Parameters.AddWithValue("@used", "N");
            changerequest.ExecuteNonQuery();



            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress("your-email@example.com");
                mail.To.Add(TextBox1.Text);
                mail.Subject = "Reset Password";
                Dictionary<string, string> replacements = new Dictionary<string, string>();
                mail.Body = "Click on this link to reset password - Valid for 5 minutes only </br>" + url;
                replacements.Add("{{url}}", url);
                string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "emailFormat.html");
                string htmlBody = File.ReadAllText(htmlPath);
                foreach (var replacement in replacements)
                {
                    htmlBody = htmlBody.Replace(replacement.Key, replacement.Value);
                }

                mail.Body = htmlBody;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new System.Net.NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }


            string updatelogging = "INSERT INTO eventlogging (event, email, datetime)" + "values (@event, @email, @datetime)";
            SqlCommand logs = new SqlCommand(updatelogging, conn);
            logs.Parameters.AddWithValue("@event", "Requested password Reset Link");
            logs.Parameters.AddWithValue("@email", TextBox1.Text);
            logs.Parameters.AddWithValue("@datetime", datetimenow);
            logs.ExecuteNonQuery();
            conn.Close();
        }
    }





    protected void btnAdminSignIn_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();

        string checkuser = "SELECT COUNT(*) FROM [ADMIN] WHERE Email = @email";

        SqlCommand com = new SqlCommand(checkuser, conn);
        com.Parameters.AddWithValue("@email", txt_AdminEmail.Text);

        int temp = Convert.ToInt32(com.ExecuteScalar().ToString());

        conn.Close();

        if (temp == 1)
        {
            conn.Open();

            string checkPasswordQuery = "SELECT AdminID, Password FROM [ADMIN] WHERE Email = @email2";

            SqlCommand pwcomm = new SqlCommand(checkPasswordQuery, conn);
            pwcomm.Parameters.AddWithValue("@email2", txt_AdminEmail.Text);

            SqlDataReader reader = pwcomm.ExecuteReader();
            reader.Read();
            string password = reader["Password"].ToString();
            string UserId = reader["AdminID"].ToString();
            reader.Close();

            if (password == txt_AdminPassword.Text)
            {
                Response.Redirect("AdminIndex");
            }
            else
            {
                reader.Close();
                Response.Write("<script language=javascript>alert('Password or Username is not correct')</script>");
            }
        }
        else
        {
            Response.Write("<script language=javascript>alert('Password or UserName is not correct')</script>");
        }

        txt_AdminEmail.Text = "";
    }
}