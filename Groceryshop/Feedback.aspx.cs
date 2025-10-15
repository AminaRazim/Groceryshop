using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Groceryshop
{
    public partial class Feedback : System.Web.UI.Page
    {
        
        Connectioncls obj = new Connectioncls();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }
        public void Bind_Grid()
        {
            
            if (Session["uid"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int UserId = Convert.ToInt32(Session["uid"]);

            
            string s = "SELECT p.Product_Id, p.Product_Name, p.Product_Photo, p.Product_Price, o.Order_Id, o.Order_Status FROM Product_Tbl p INNER JOIN Order_Tbl o ON p.Product_Id = o.Product_Id WHERE o.User_Id = " + UserId + " AND o.Order_Status = 'Paid'";
            DataSet ds = obj.Fn_Adapter(s);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SendFeedback")
            {
                
                string[] args = e.CommandArgument.ToString().Split(',');
                string orderId = args[0];
                string productId = args[1];

                Session["Order_Id"] = orderId;
                Session["Product_Id"] = productId;

                Response.Redirect("Add_Feedback.aspx");
            }
        }
    }
}
