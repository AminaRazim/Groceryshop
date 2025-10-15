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
    public partial class Fruits : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_List();
            }
        }
        public void Bind_List()
        { 
            string s = "select Product_Id, Product_Name, Product_Photo, Product_Description, " +"CONCAT('Rs ', CAST(Product_Price as varchar)) as Product_Price, " +"Product_Stock, Product_Status " +"from Product_Tbl where Category_Id='" + Session["cid"] + "'";
            DataSet ds = obj.Fn_Adapter(s);
            DataList1.DataSource = ds;
            DataList1.DataBind();
        }

        protected void DataList1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["pid"] = getid;
            Response.Redirect("ViewOneProduct.aspx");
        }
    }
    }


       
        

    

    
