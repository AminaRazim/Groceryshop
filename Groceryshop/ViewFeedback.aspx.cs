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
    public partial class ReplyFeedback : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_grid();
            }
        }

        public void Bind_grid()
        {
            string s = "select * from Feedback_Tbl where Feedback_Status=1";
            DataSet ds = obj.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Reply")
            {
                string[] args = e.CommandArgument.ToString().Split(',');
                int UserId = Convert.ToInt32(args[0]);
                int ProductId = Convert.ToInt32(args[1]);
                int OrderId = Convert.ToInt32(args[2]);

                Session["Order_Id"] = OrderId;
                Session["Product_Id"] = ProductId;
                Session["User_Id"] = UserId;

                Response.Redirect("Reply_Feedback.aspx");
            }

        }
        
    }
}

