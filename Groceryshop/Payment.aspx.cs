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
    public partial class Payment : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click1(object sender, EventArgs e)
        {
            
            int User_Id = Convert.ToInt32(Session["uid"]);
            string ins = "insert into Account values(" + User_Id + ",'" + TextBox1.Text + "'," + TextBox2.Text + "," + TextBox3.Text + ")";
            int i = obj.Fn_Nonquery(ins);
            Label11.Visible = true;
            Label11.Text = "Account Details Added";
        }

        protected void Button2_Click1(object sender, EventArgs e)
        {
                {
                    Balance_Sum_Service.ServiceClient obj = new Balance_Sum_Service.ServiceClient();

                    string accNo = TextBox4.Text;
                    decimal grandTotal = Convert.ToDecimal(TextBox5.Text);

                    // Get Current Balance
                    string bal = obj.GetBalance(accNo);

                    // Update Balance after purchase
                    string upd = obj.UpdateBalance(accNo, grandTotal);

                    Label8.Visible = true;
                    Label8.Text = "Current Balance: " + bal + "  |    Updated Balance:" + upd;

                    obj.Close();
                }
                int User_Id = Convert.ToInt32(Session["uid"]);
                string sel = "select Product_Id from Order_Tbl where User_Id=" + User_Id + " and Order_Status='Order'";
                SqlDataReader dr = obj.Fn_Reader(sel);
                List<int> pdctlist = new List<int>();
                while (dr.Read())
                {
                    pdctlist.Add(Convert.ToInt32(dr["Product_Id"]));
                }
                foreach (int productid in pdctlist)
                {
                    string sel1 = "select Quantity from Order_Tbl where Product_Id=" + productid + " and User_Id=" + User_Id + " ";
                    int qnty = Convert.ToInt32(obj.Fn_Scalar(sel1));

                    string sel2 = "select Product_Stock from Product_Tbl where Product_Id=" + productid + "";
                    int stock = Convert.ToInt32(obj.Fn_Scalar(sel2));

                    int newstock = stock - qnty;
                    string updt = "update Product_Tbl set Product_Stock=" + newstock + " where Product_Id=" + productid + "";
                    obj.Fn_Nonquery(updt);

                    string updt1 = "update Order_Tbl set Order_Status='Paid' where Product_Id=" + productid + " and User_Id=" + User_Id + " ";
                    obj.Fn_Nonquery(updt1);

                    Label9.Visible = true;
                    Label9.Text = "Payment Completed";
                }

            }

        protected void TextBox2_TextChanged1(object sender, EventArgs e)
        {
            int User_Id = Convert.ToInt32(Session["uid"]);
            string inse = "select count(Account_Id) from Account where Account_Number=" + TextBox2.Text + " and User_Id=" + User_Id + "";
            string s = obj.Fn_Scalar(inse).ToString();
            if (s == "1")
            {
                Label10.Visible = true;
                Label10.Text = "Account already Added";
            }
            else
            {
                Label10.Visible = false;
            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Panel2.Visible = true;
            Panel3.Visible = false;
        }

        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            Panel3.Visible = true;
            Panel2.Visible = false;
            int userid = Convert.ToInt32(Session["uid"]);
            string str = "select Grand_Total from Bill where User_Id=" + userid + " ";
            SqlDataReader dr = obj.Fn_Reader(str);
            while (dr.Read())
            {
                TextBox5.Text = dr["Grand_Total"].ToString();
            }
        }
    }
    }
