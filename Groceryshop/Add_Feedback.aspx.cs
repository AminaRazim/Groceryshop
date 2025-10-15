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
    public partial class Add_Feedback : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int OrderId = Convert.ToInt32(Session["Order_Id"]);
            int ProductId = Convert.ToInt32(Session["Product_Id"]);
            int UserId = Convert.ToInt32(Session["uid"]);
            string s = "insert into Feedback_Tbl values(" + OrderId + "," + ProductId + "," + UserId + ",'" + TextBox1.Text + "', 'null',1)";
            int i = obj.Fn_Nonquery(s);
            Label2.Visible = true;
            Label2.Text = "Thank you for your Feedback";
        }
    }
}