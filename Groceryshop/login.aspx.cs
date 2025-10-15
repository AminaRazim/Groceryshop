using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Groceryshop
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "select count(Reg_Id) from Login_Tb where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
            string se = obj.Fn_Scalar(s);
            int se1 = Convert.ToInt32(se);
            if (se1 == 1)
            {
                string i = "select Reg_Id from Login_Tb where Username='" + TextBox1.Text + "' and Password='"+TextBox2.Text+"'";
                string regid = obj.Fn_Scalar(i);
                Session["uid"] = regid;

                string j = "select Log_Type from Login_Tb where Reg_Id=" + Session["uid"] + "";
                string LogType = obj.Fn_Scalar(j);
                if (LogType == "Admin")
                {

                    Response.Redirect("AdminHome.aspx");
                }
                else if (LogType == "User")
                {
                    Response.Redirect("UserHome.aspx");
                }
            }
        }
    }
}