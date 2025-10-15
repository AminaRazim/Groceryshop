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
    public partial class ViewOneProduct : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select * from Product_Tbl where Product_Id=" + Session["pid"] + "";
                SqlDataReader dr = obj.Fn_Reader(s);
                while (dr.Read())
                {
                    Image1.ImageUrl = dr["Product_Photo"].ToString();
                    Label1.Text = dr["Product_Name"].ToString();
                    Label2.Text = dr["Product_Description"].ToString();
                    Label3.Text = dr["Product_Price"].ToString();
                    int stock_count = Convert.ToInt32(dr["Product_Stock"]);
                    Session["stock"] = stock_count;
                    if (Convert.ToInt32(Session["stock"]) <= 0)
                    {
                        stockmsg.Visible = true;
                        Button1.Enabled = false;
                        Button2.Enabled = false;
                        TextBox1.Text = "0";
                    }
                    else
                    {
                        TextBox1.Text = "1";
                    }
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(TextBox1.Text);
            int stock = Convert.ToInt32(Session["stock"]);
            if (quantity < stock)
            {
                quantity++;
                TextBox1.Text = quantity.ToString();
                stockmsg.Text = "";
            }
            else
            {
                stockmsg.Visible = true;
                stockmsg.Text = "Only " + Session["stock"] + " items available!";
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(TextBox1.Text);
            if (quantity > 1)
            {
                quantity--;
                TextBox1.Text = quantity.ToString();
                stockmsg.Text = "";

            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int Product_Id = Convert.ToInt32(Session["pid"]);
            int User_Id = Convert.ToInt32(Session["uid"]);
            int Quantity = Convert.ToInt32(TextBox1.Text);
            decimal Price = Convert.ToDecimal(Label3.Text);
            decimal Sub_Total = Quantity * Price;
            string ins = "insert into Cart_Tb values(" + Product_Id + "," + User_Id + ",'1'," + Quantity + ","+Price+"," + Sub_Total + ")";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                Label5.Visible = true;
                Label5.Text = "Item Added";
            }

        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserHome.aspx");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }
    }
}

        
   
