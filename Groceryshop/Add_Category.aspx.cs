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
    public partial class Add_Category : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/PHS" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string ins = "insert into Category(Category_Name,Category_Image,Category_Description,Category_Status)"+"values('" + TextBox1.Text + "','" + p + "','" + TextBox2.Text + "','Available')";
            int i = obj.Fn_Nonquery(ins);
            if(i==1)
            {
                Label4.Visible = true;
                Label4.Text = "Category Added";
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Add_Category.aspx");
        }
    }
}