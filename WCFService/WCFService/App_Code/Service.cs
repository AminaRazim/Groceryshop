using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Data;
using System.Data.SqlClient;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service" in code, svc and config file together.
public class Service : IService
{
	SqlConnection con = new SqlConnection(@"server=LAPTOP-189IKE7J\SQLEXPRESS;database=DB_Project;Integrated Security=true");
	
	 public string GetBalance(string AccNo)
	{ 
		
		string str = "select Balance_Amount from Account where Account_Number='" + AccNo + "'";
		SqlCommand cmd = new SqlCommand(str, con);
		con.Open();
		SqlDataReader dr = cmd.ExecuteReader();
		string bal = "";
		while(dr.Read())
        {
			bal = dr["Balance_Amount"].ToString();
        }
		con.Close();
		return bal;
	}
     public string UpdateBalance(string AccNo, decimal GrandTotal)
    {
		decimal curBalance = Convert.ToDecimal(GetBalance(AccNo));
		decimal newBal = curBalance - GrandTotal;

        string s = "update Account set Balance_Amount='"+newBal+"' where Account_Number='" + AccNo + "'";
        SqlCommand cmd = new SqlCommand(s, con);
        con.Open();
        int i = cmd.ExecuteNonQuery();
        con.Close();
		return newBal.ToString();
    }

    public string GetData(int value)
	{
		return string.Format("You entered: {0}", value);
	}

	public CompositeType GetDataUsingDataContract(CompositeType composite)
	{
		if (composite == null)
		{
			throw new ArgumentNullException("composite");
		}
		if (composite.BoolValue)
		{
			composite.StringValue += "Suffix";
		}
		return composite;
	}
}
