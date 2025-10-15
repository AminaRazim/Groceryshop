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
    public partial class UserSignup : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select State_Id,State_Name from State_Tbl";
                DataSet ds = obj.Fn_Adapter(s);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "State_Name";
                DropDownList1.DataValueField = "State_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, new ListItem("--Select State--", "0"));
            }
        }
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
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
            string ins = "insert into User_Tb values(" + reg_id + ","+DropDownList1.SelectedItem.Value+","+DropDownList2.SelectedItem.Value+",'" + TextBox1.Text + "'," + TextBox2.Text + ",'" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','Available')";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inse = "insert into Login_Tb values(" + reg_id + ",'" + TextBox11.Text + "','" + TextBox12.Text + "','User')";
                int j = obj.Fn_Nonquery(inse);
                if (i == 1 && j == 1)
                {
                    Label13.Visible = true;
                    Label13.Text = "Successfully registered";
                }
            }
            else
            {
                Label13.Text = "Invalid Entry";
            }

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string se = "select District_Id,District_Name from District where State_Id=" + DropDownList1.SelectedValue + "";
            DataSet ds = obj.Fn_Adapter(se);
            DropDownList2.DataSource = ds;
            DropDownList2.DataTextField = "District_Name";
            DropDownList2.DataValueField = "District_Id";
            DropDownList2.DataBind();           
            DropDownList2.Items.Insert(0, new ListItem("--Select District--", "0"));
        }
    }
}
