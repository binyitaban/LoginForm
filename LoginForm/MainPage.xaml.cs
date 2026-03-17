using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace LoginForm
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        string connectDB = "Data Source=BSELITEBOOK\\SQLEXPRESS;Initial Catalog=loginDB;User ID=sa;Password=sap;Encrypt=False";
        public MainPage()
        {
            
            this.InitializeComponent();
        }

        private async void btnlogin_Click(object sender, RoutedEventArgs e)
        {
            if (username_.Text ==""&&password_.Password =="")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter credentials").ShowAsync();
                return;
                
            }else if (username_.Text =="")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter username").ShowAsync();
                return;
            }
            else if (password_.Password =="")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter password").ShowAsync();
                return;
            }




            SqlConnection conn = new SqlConnection(connectDB);
            conn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
           //cmd.CommandText = "select *from login_tbl where employeeName='" + username_.Text + "'and employee_Password='" + password_.Password + "'";
            cmd.CommandText = "select * from login_tbl where employeeName=@uname and employee_Password=@pwd";
            cmd.Parameters.AddWithValue("@uname", username_.Text);
            cmd.Parameters.AddWithValue("@pwd", password_.Password);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Frame.Navigate(typeof(HomePage));
                await new Windows.UI.Popups.MessageDialog("Login Successful").ShowAsync();
                return;
            }
            else
            {
                await new Windows.UI.Popups.MessageDialog("Login Failed, Wrong Credentials").ShowAsync();
            }
        }
    }
}
