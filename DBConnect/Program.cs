using Microsoft.Data.SqlClient;
using System.Data;

namespace DBConnect
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            SqlConnection con = new SqlConnection("server=.;database=Sandeep;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            con.Open();
            Console.WriteLine("Enter Name");
            string m = Console.ReadLine();
            SqlCommand cmd = new SqlCommand("Select * from Student where sname=@nm", con);
            cmd.Parameters.AddWithValue("@nm", m);
            SqlDataReader dr = cmd.ExecuteReader();
            while(dr.Read())
            {
                Console.WriteLine("{0} {1}", dr["stid"],dr["sname"]);
            }
            con.Close();
            Console.WriteLine("Connection success");
            */

            /*
            SqlConnection conn = new SqlConnection("server=.;database=HR;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select sum(sal) from emp", conn);
            object val = cmd.ExecuteScalar();
            Console.WriteLine(val);
            conn.Close();
            */

            /*
            SqlConnection con = new SqlConnection("server=.;database=Sandeep;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into Demo2(ID,name) values(@id,@name)", con);
            Console.WriteLine("Enter ID and name");
            cmd.Parameters.AddWithValue("@id",Console.ReadLine());
            cmd.Parameters.AddWithValue("@name", Console.ReadLine());
            int r = cmd.ExecuteNonQuery();
            if (r > 0)
            {
                Console.WriteLine("Inserted");
            }
            con.Close();
            */

            /*
            SqlConnection con = new SqlConnection("server=.;database=Sandeep;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            con.Open();
            SqlCommand cmd = new SqlCommand("delete Demo2 where ID=@id", con);
            Console.WriteLine("Which ID you want to delete");
            cmd.Parameters.AddWithValue("@id", Console.ReadLine());
            cmd.ExecuteNonQuery();
            Console.WriteLine("Deleted Successfully");
            */

            /*
            SqlConnection con = new SqlConnection("server=.;database=Sandeep;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            con.Open();
            SqlCommand cmd = new SqlCommand("getStu", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while(dr.Read())
            {
                Console.WriteLine(dr[0]);
            }
            con.Close();
            */

            SqlConnection con = new SqlConnection("server=.;database=Sandeep;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            con.Open();
            SqlCommand cmd = new SqlCommand("getStu", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@id", Console.ReadLine());
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Console.WriteLine(dr[1]);
            }
            con.Close();
        }
    }
}
