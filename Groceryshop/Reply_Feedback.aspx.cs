using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace Groceryshop
{
    public partial class Reply_Feedback : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["User_Id"] != null)
                {
                    int userId = Convert.ToInt32(Session["User_Id"]);
                    string sel = "SELECT Name, Email FROM User_Tb WHERE User_Id = " + userId;
                    SqlDataReader dr = obj.Fn_Reader(sel);

                    if (dr.Read())
                    {
                        TextBox2.Text = dr["Email"].ToString(); // "To" email
                        ViewState["UserName"] = dr["Name"].ToString();
                    }
                    dr.Close();

                    // From (admin email)
                    TextBox1.Text = "aminaarazim@gmail.com";
                }
                else
                {
                    Response.Write("<script>alert('Session expired. Please login again');</script>");
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["Product_Id"] != null && Session["Order_Id"] != null)
            {
                int userId = Convert.ToInt32(Session["User_Id"]);
                int productId = Convert.ToInt32(Session["Product_Id"]);
                int orderId = Convert.ToInt32(Session["Order_Id"]);

                string adminName = "Amina Razim";
                string adminEmail = "aminaarazim@gmail.com";
                string adminPassword = "xbqw pdnq fbxs ikrz"; // <-- Gmail App Password here

                string userName = ViewState["UserName"].ToString();
                string toEmail = TextBox2.Text.Trim();
                string subject = TextBox3.Text.Trim();
                string body = TextBox4.Text.Trim();

                if (string.IsNullOrEmpty(body))
                    body = $"Dear {userName},<br/><br/>Thank you for your valuable feedback!<br/>Regards,<br/>GroceryShop Team";

                try
                {
                    SendEmail2(adminName, adminEmail, adminPassword, userName, toEmail, subject, body);

                    string safeBody = body.Replace("'", "''");
                    string upd = "UPDATE Feedback_Tbl SET Feedback_Status = 0, Reply = '" + safeBody + "' WHERE Product_Id = " + productId + " AND User_Id = " + userId;

                    int i = obj.Fn_Nonquery(upd);

                    if (i > 0)
                    {
                        Response.Write("<script>alert('Reply sent anf feedback updated successfully');</script>");
                        TextBox3.Text = "";
                        TextBox4.Text = "";
                    }
                    else
                    {
                        Response.Write("<script>alert('mail sent but feedback updated failed');</script>");
                    }


                }

                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error sending mail: " + ex.Message + "');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Session expired. Please login again');</script>");
            }
        }

        public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(yourGmailUserName, yourName);
            message.To.Add(new MailAddress(toEmail, toName));
            message.Subject = subject;
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                throw new Exception("Mail sending failed: " + ex.Message);
            }
        }
    }
}
