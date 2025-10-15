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
    public partial class ViewBill : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "SELECT User_Tb.Name,User_Tb.Address,User_Tb.Phone,Order_Tbl.Order_Status FROM User_Tb INNER JOIN Order_Tbl ON User_Tb.User_Id = Order_Tbl.User_Id";
            SqlDataReader dr = obj.Fn_Reader(s);
            while (dr.Read())
            {
                TextBox1.Text = dr["Name"].ToString();
                TextBox2.Text = dr["Address"].ToString();
                TextBox3.Text = dr["Phone"].ToString();
                TextBox4.Text = DateTime.Now.ToString("dd-MM-yyyy");

            }
            if (!IsPostBack)
            {
                Bind_grid();
            }
        }
        public void Bind_grid()
        {
            int User_Id = Convert.ToInt32(Session["uid"]);
            string s = "SELECT Product_Tbl.Product_Id,Product_Tbl.Product_Name,Product_Tbl.Product_Price,Order_Tbl.Quantity, Order_Tbl.Sub_Total FROM Product_Tbl INNER JOIN Order_Tbl ON Product_Tbl.Product_Id = Order_Tbl.Product_Id where Order_Tbl.User_Id=" + User_Id + " and Order_Tbl.Order_Status='Order'";
            DataSet ds = obj.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds.Tables[0];  
                GridView1.DataBind();

                // calculate grand total
                decimal grandTotal = 0;
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    grandTotal += Convert.ToDecimal(row["Sub_Total"]);
                }
                TextBox5.Text = grandTotal.ToString("N2"); // show with 2 decimals
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                TextBox5.Text = "0.00";




            }


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Payment.aspx");
        }
    }
}
