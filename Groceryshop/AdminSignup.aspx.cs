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
    public partial class AdminSignup : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(Reg_Id) from Login_Tb";
            string maxregid = obj.Fn_Scalar(sel);
            int reg_id = 0;
            if (maxregid == "")
            {
                reg_id = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                reg_id = newregid + 1;
            }
            string ins = "insert into Admin_Tb values(" + reg_id + ",'" + TextBox1.Text + "','" + TextBox2.Text + "',"+TextBox3.Text+")";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inse = "insert into Login_Tb values(" + reg_id + ",'" + TextBox4.Text + "','" + TextBox5.Text + "','Admin')";
                int j = obj.Fn_Nonquery(inse);
                if (i == 1 && j == 1)
                {
                    Label6.Visible = true;
                    Label6.Text = "Successfully Registered";
                }
            }
            else
            {
                Label6.Text = "Invalid Entry";
            }
        }
    }
}