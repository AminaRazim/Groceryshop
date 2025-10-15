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
    public partial class Add_Product : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select Category_Id,Category_Name from Category ";
                DataSet ds = obj.Fn_Adapter(s);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "Category_Name";
                DropDownList1.DataValueField = "Category_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, new ListItem("--Select Category--", "0"));
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/PHS" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string ins = "insert into Product_Tbl values(" + DropDownList1.SelectedItem.Value + ",'" + TextBox1.Text + "','" + p + "','" + TextBox2.Text + "'," + TextBox3.Text + ",'" + TextBox4.Text + "','Available')";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                Label8.Visible = true;
                Label8.Text = "Product Added";
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Add_Product.aspx");
        }
    }
}