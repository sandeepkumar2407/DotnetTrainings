using Microsoft.Data.SqlClient;
using System.Data;
using System.Transactions;

namespace ScamBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection conn = new SqlConnection("server=.;database=ScamBank;uid=sa;pwd=rps@12345;Encrypt=false;TrustServerCertificate=false");
            bool islogged = false;
            try
            {
                conn.Open();
                Console.WriteLine("\n\n");
                Console.WriteLine("           WELCOME TO SCAMBANK           ");
                Console.WriteLine("\n\n");


                while (!islogged)
                {
                    Console.Write("Enter your ID: ");

                    int ID;
                    int.TryParse(Console.ReadLine(), out ID);

                    Console.Write("Enter your Password: ");

                    string? pwd = Console.ReadLine();



                    if(ID == 7 && pwd == "AdminUser")
                    {
                        islogged = true;
                        while (islogged)
                        {
                            Console.WriteLine("Which action you want to Perform?");
                            Console.WriteLine("1.Create Account");
                            Console.WriteLine("2.Perform Transaction");
                            Console.WriteLine("3.View Customer Balance");
                            Console.WriteLine("4.View a Transaction");
                            Console.WriteLine("5.View a specific Customer Details");
                            Console.WriteLine("6.Delete a Customer");
                            Console.WriteLine("7.View all Customer Details");
                            Console.WriteLine("8.View all Transactions");
                            Console.WriteLine("9.Logout\n");

                            int option;
                            int.TryParse(Console.ReadLine(),out option);

                            if(option == 1)
                            {
                                SqlCommand crtcus = new SqlCommand("INSERT INTO CustomerDetails(CName,AccNo,Balance) VALUES (@newcus, next value for AccNo, @balance)",conn);
                                Console.WriteLine("Enter Customer Name and Balace");
                                crtcus.Parameters.AddWithValue("@newcus", Console.ReadLine());
                                crtcus.Parameters.AddWithValue("@balance", Console.ReadLine());
                                int r = crtcus.ExecuteNonQuery();
                                if (r > 0)
                                {
                                    Console.WriteLine("Customer Created\n");
                                }
                            }
                            else if(option == 2)
                            {
                                SqlCommand pertrans = new SqlCommand("PerTrans", conn);
                                pertrans.CommandType = CommandType.StoredProcedure;
                                Console.WriteLine("Enter amount,the type of Transaction(D/W),CustomerID one after other");
                                pertrans.Parameters.AddWithValue("@amount", Console.ReadLine());
                                pertrans.Parameters.AddWithValue("@type", Console.ReadLine());
                                pertrans.Parameters.AddWithValue("@CID", Console.ReadLine());
                                pertrans.ExecuteNonQuery();
                                Console.WriteLine("Transaction Successful\n");
                            }
                            else if(option == 3)
                            {
                                int custID;
                                Console.Write("Enter CustomerID: ");
                                int.TryParse(Console.ReadLine(), out custID);
                                SqlCommand viewbal = new SqlCommand("Select balance from CustomerDetails where CustomerID=@CID", conn);
                                viewbal.Parameters.AddWithValue("@CID", custID);
                                object val1 = viewbal.ExecuteScalar();

                                if (val1 != null)
                                {
                                    Console.WriteLine($"Bank Balance for {custID} is {val1}\n");
                                }
                                else
                                {
                                    Console.WriteLine($"CustomerID {custID} does not exist.\n");
                                }

                            }
                            else if(option == 4)
                            {
                                Console.Write("Enter TransactionID: ");
                                string? input = Console.ReadLine();
                                int transID;

                                if (!int.TryParse(input, out transID))
                                {
                                    Console.WriteLine("Invalid TransactionID entered.\n");
                                }
                                else
                                {
                                    SqlCommand viewtrans = new SqlCommand("SELECT * FROM Transactions WHERE TransactionID = @TID", conn);
                                    viewtrans.Parameters.AddWithValue("@TID", transID);

                                    SqlDataReader transreader = viewtrans.ExecuteReader();

                                    Console.WriteLine("TransactionID\tAmount\t\tType\t\tTime\t\t\tCustomerID");

                                    if (!transreader.HasRows)
                                    {
                                        Console.WriteLine($"No transaction found with TransactionID {transID}.\n");
                                    }
                                    else
                                    {
                                        while (transreader.Read())
                                        {
                                            Console.WriteLine($"{transreader["TransactionID"]}\t\t{transreader["Amount"]}\t{transreader["Type"]}\t\t{transreader["Time"]}\t{transreader["CustomerID"]}\n");
                                        }
                                    }

                                    transreader.Close();
                                }

                            }
                            else if (option == 5)
                            {
                                Console.WriteLine("Enter CustomerID:");
                                string? input = Console.ReadLine();

                                SqlCommand viewcus = new SqlCommand("SELECT * FROM CustomerDetails WHERE CustomerID = @CID", conn);
                                viewcus.Parameters.AddWithValue("@CID", input);

                                SqlDataReader cusreader = viewcus.ExecuteReader();

                                Console.WriteLine("CustomerID\tCName\tAccNo\tBalance");

                                if (!cusreader.HasRows)
                                {
                                    Console.WriteLine($"No customer found with CustomerID {input}.\n");
                                }
                                else
                                {
                                    while (cusreader.Read())
                                    {
                                        Console.WriteLine($"{cusreader["CustomerID"]}\t{cusreader["CName"]}\t{cusreader["AccNo"]}\t{cusreader["Balance"]}\n");
                                    }
                                }

                                cusreader.Close();

                            }
                            else if(option == 6)
                            {
                                Console.WriteLine("Enter CustomerID");
                                int custID;
                                int.TryParse(Console.ReadLine(), out custID);
                                SqlCommand delcus = new SqlCommand("DELETE FROM CustomerDetails WHERE CustomerID = @CID", conn);
                                delcus.Parameters.AddWithValue("@CID", custID);

                                int rowsAffected = delcus.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    Console.WriteLine("Account Closed Successfully\n");
                                }
                                else
                                {
                                    Console.WriteLine($"No account found with CustomerID {custID}.\n");
                                }

                            }
                            else if(option == 7)
                            {
                                SqlCommand viewcus = new SqlCommand("SELECT * FROM CustomerDetails", conn);
                                SqlDataReader cusreader = viewcus.ExecuteReader();

                                Console.WriteLine("CustomerID\tCName\t\tAccNo\t\tBalance");

                                if (!cusreader.HasRows)
                                {
                                    Console.WriteLine("No customer records found.\n");
                                }
                                else
                                {
                                    while (cusreader.Read())
                                    {
                                        Console.WriteLine($"{cusreader["CustomerID"]}\t\t{cusreader["CName"]}\t\t{cusreader["AccNo"]}\t\t{cusreader["Balance"]}");
                                    }
                                }

                                cusreader.Close();
                            }
                            else if(option == 8)
                            {
                                SqlCommand viewtrans = new SqlCommand("SELECT * FROM Transactions", conn);
                                SqlDataReader transreader = viewtrans.ExecuteReader();

                                Console.WriteLine("TransactionID\tAmount\t\tType\t\tTime\t\t\tCustomerID");

                                if (!transreader.HasRows)
                                {
                                    Console.WriteLine("No transactions found.\n");
                                }
                                else
                                {
                                    while (transreader.Read())
                                    {
                                        Console.WriteLine($"{transreader["TransactionID"]}\t\t{transreader["Amount"]}\t{transreader["Type"]}\t\t{transreader["Time"]}\t{transreader["CustomerID"]}\n");
                                    }
                                }

                                transreader.Close();

                            }
                            else if (option == 9)
                            {
                                islogged = false;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Enter the options in the list\n");
                            }
                        }
                    }
                    else
                    {

                        SqlCommand login = new SqlCommand("Select * from LoginCred Where CustomerID=@ID and Password=@pwd", conn);
                        login.Parameters.AddWithValue("@ID", ID);
                        login.Parameters.AddWithValue("@pwd", pwd);

                        SqlDataReader lgn = login.ExecuteReader();

                        if (lgn.HasRows)
                        {
                            lgn.Read();
                            int personID = lgn.GetInt32(0);

                            Console.WriteLine("Login Successful");
                            lgn.Close();

                            islogged = true;
                            while (islogged)
                            {
                                Console.WriteLine("Which action you want to Perform?");
                                Console.WriteLine("1.View your Details");
                                Console.WriteLine("2.Perform Transaction");
                                Console.WriteLine("3.Change Password");
                                Console.WriteLine("4.View Your Transactions");
                                Console.WriteLine("5.Logout");
                                int option;
                                int.TryParse(Console.ReadLine(), out option);

                                if(option == 1)
                                {
                                    SqlCommand viewcus = new SqlCommand("SELECT * FROM CustomerDetails WHERE CustomerID = @CID", conn);
                                    viewcus.Parameters.AddWithValue("@CID", personID);

                                    SqlDataReader cusreader = viewcus.ExecuteReader();

                                    Console.WriteLine("CustomerID\tCName\tAccNo\tBalance");
                                    
                                    while (cusreader.Read())
                                    {
                                        Console.WriteLine($"{cusreader["CustomerID"]}\t\t{cusreader["CName"]}\t{cusreader["AccNo"]}\t{cusreader["Balance"]}\n");
                                    }
                                    cusreader.Close();
                                }
                                else if(option == 2)
                                {
                                    SqlCommand pertrans = new SqlCommand("PerTrans", conn);
                                    pertrans.CommandType = CommandType.StoredProcedure;
                                    Console.WriteLine("Enter amount,the type of Transaction(D/W) one after other");
                                    pertrans.Parameters.AddWithValue("@amount", Console.ReadLine());
                                    pertrans.Parameters.AddWithValue("@type", Console.ReadLine());
                                    pertrans.Parameters.AddWithValue("@CID", personID);
                                    pertrans.ExecuteNonQuery();
                                    Console.WriteLine("Transaction Successful\n");
                                }
                                else if(option == 3)
                                {
                                    Console.Write("Enter new password: ");
                                    string? newPassword = Console.ReadLine();

                                    Console.Write("Confirm new password: ");
                                    string? confirmPassword = Console.ReadLine();

                                    if (newPassword != confirmPassword)
                                    {
                                        Console.WriteLine("Passwords do not match. Try again.\n");
                                    }
                                    else
                                    {
                                        SqlCommand chpwd = new SqlCommand("UPDATE LoginCred SET Password = @NewPassword WHERE CustomerID = @CID", conn);
                                        chpwd.Parameters.AddWithValue("@NewPassword", newPassword);
                                        chpwd.Parameters.AddWithValue("@CID", personID);

                                        int rowsAffected = chpwd.ExecuteNonQuery();

                                        if (rowsAffected > 0)
                                        {
                                            Console.WriteLine("Password updated successfully.\n");
                                        }
                                        else
                                        {
                                            Console.WriteLine("CustomerID not found. Password not changed.\n");
                                        }
                                    }

                                }
                                else if(option == 4)
                                {
                                    SqlCommand viewtrans = new SqlCommand("SELECT * FROM Transactions WHERE CustomerID = @CID", conn);
                                    viewtrans.Parameters.AddWithValue("@CID", personID);

                                    SqlDataReader transreader = viewtrans.ExecuteReader();

                                    Console.WriteLine("TransactionID\tAmount\t\tType\t\tTime\t\t\tCustomerID");

                                    if (!transreader.HasRows)
                                    {
                                        Console.WriteLine($"No transactions found for CustomerID {personID}.\n");
                                    }
                                    else
                                    {
                                        while (transreader.Read())
                                        {
                                            Console.WriteLine($"{transreader["TransactionID"]}\t\t{transreader["Amount"]}\t{transreader["Type"]}\t\t{transreader["Time"]}\t{transreader["CustomerID"]}\n");
                                        }
                                    }
                                    transreader.Close();
                                }
                                else if(option == 5)
                                {
                                    islogged = false;
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Enter the options in the list\n");
                                }
                            }
                        }
                       Console.WriteLine("Please Enter Correct Credentials\n");
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}