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
    public partial class ViewCart : System.Web.UI.Page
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
            int User_Id = Convert.ToInt32(Session["uid"]);
            string s= "SELECT Cart_Tb.Cart_Id, Product_Tbl.Product_Id, Product_Tbl.Product_Name,Product_Tbl.Product_Photo,Product_Tbl.Product_Price,Cart_Tb.Quantity,Cart_Tb.SubTotal from Cart_Tb JOIN Product_Tbl ON Cart_Tb.Product_Id = Product_Tbl.Product_Id where Cart_Status='1' and User_Id="+User_Id+"";
            DataSet ds = obj.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
              

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string del = "Delete from Cart_Tb where Cart_Id=" + getid + "";
            int j = obj.Fn_Nonquery(del);
            if (j == 1)
            {
                Label1.Visible = true;
                Label1.Text = "Deleted";
            }
            Bind_grid();

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_grid();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Bind_grid();

        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int cartId = Convert.ToInt32(GridView1.DataKeys[i].Values["Cart_Id"]);
            long price = Convert.ToInt64(GridView1.DataKeys[i].Values["Product_Price"]);
                        GridViewRow row = GridView1.Rows[i];
            TextBox txtQty = (TextBox)row.Cells[6].Controls[0];
            int newQty = Convert.ToInt32(txtQty.Text);
            decimal newSubtotal = newQty * price;

            string upd = "update Cart_Tb set Quantity=" + newQty + ",Subtotal=" + newSubtotal + " where Cart_Id=" + cartId + "";
            int j = obj.Fn_Nonquery(upd);

            if (j == 1)
            {
                Label2.Visible = true;
                Label2.Text = "Updated";
            }

            GridView1.EditIndex = -1;
            Bind_grid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int User_Id = Convert.ToInt32(Session["uid"]);
            string sel = "select Product_Id from Cart_Tb where User_Id=" + User_Id + " and Cart_Status=1";
            SqlDataReader dr = obj.Fn_Reader(sel);
            List<int> pdctlist = new List<int>();
            while (dr.Read())
            {
                pdctlist.Add(Convert.ToInt32(dr["Product_Id"]));
            }
            foreach (int productid in pdctlist)
            {
                string sel1 = "select * from Cart_Tb where Product_Id=" + productid + " and User_Id=" + User_Id + " ";
                SqlDataReader dr1 = obj.Fn_Reader(sel1);
                int quantity = 0;
                decimal subtotal = 0;
                while (dr1.Read())
                {
                    quantity = (Convert.ToInt32(dr1["Quantity"]));
                    subtotal = (Convert.ToDecimal(dr1["SubTotal"]));
                }
                
                string ins = "insert into Order_Tbl values("+productid+"," + User_Id + ","+quantity+",'" + DateTime.Now.ToString("yyyy-MM-dd") + "','Order'," + subtotal + ")";
                int i = obj.Fn_Nonquery(ins);
                string upd = "update Cart_tb set Cart_Status=0 where Product_Id=" + productid + "";
                int j = obj.Fn_Nonquery(upd);
            }
            string sel2 = "select sum(Sub_Total) from Order_Tbl where User_Id=" + User_Id + " and Order_Status='Order'";
            string l = obj.Fn_Scalar(sel2);
            decimal Grand_Total = 0;
            if (!string.IsNullOrEmpty(l))
            {
                Grand_Total = Convert.ToDecimal(l);
            }
            string ins1 = "insert into Bill values(" + User_Id + "," + Grand_Total + ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "')";
            int k = obj.Fn_Nonquery(ins1);

            if (k == 1)
            {
                Response.Redirect("ViewBill.aspx");
            }

        }
    }
}
