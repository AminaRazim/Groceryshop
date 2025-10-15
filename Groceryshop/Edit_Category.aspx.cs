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
    public partial class Edit_Category : System.Web.UI.Page
    {
        Connectioncls obj = new Connectioncls();

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Bind_grid();
            }
        }
        public void Bind_grid()
        {
            string s = "select * from Category";
            DataSet ds = obj.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {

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
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtstatus = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtdescr = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            string s = "update Category set Category_Status='" + txtstatus.Text + "',Category_Description='" + txtdescr.Text + "' where Id=" + getid + "";
            int j = obj.Fn_Nonquery(s);
            GridView1.EditIndex = -1;
            Bind_grid();

        }
    }  
}