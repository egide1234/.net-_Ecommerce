using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Configuration;
using System.IO;
using System.Web.UI.WebControls;

namespace Ecommerce
{

    public class Utils
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter sda;
        SqlDataReader sdr;
        DataTable dt;
        
        public static string getConnection()
        {
            return ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        }

        public static bool isValidExtension(string filename)
        {
            bool isValid = false;
            string[] fileExtension = { ".jpg", ".png", ".jpeg" };
            foreach (string file in fileExtension)
            {
                if (filename.Contains(file))
                {
                    isValid = true;
                    break;
                }
            }
            return isValid;
        }

        public static string getUniqueId()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString();
        }

        public static string getImageUrl(object url)
        {
            string url1 = string.Empty;
            if (string.IsNullOrEmpty(url.ToString()) || url == DBNull.Value)
            {
                url1 = "../Images/No_image.png";
            }
            else
            {
                url1 = string.Format("../{0}", url);
            }
            return url1;
    
        }

        public static string[] getImagePath(string[] images)
        {
            List<string> list = new List<string>();
            string fileExtension = string.Empty;
            for (int i = 0; i < images.Length-1; i++)
            {
                fileExtension = Path.GetExtension(images[i]);
                list.Add("Images/Product/" + getUniqueId().ToString()+fileExtension);
            }
            return list.ToArray();
        }

        public  static string getItemWithCommaSeparator(ListBox listBox)
        {
            string selectedItem = string.Empty;
            foreach(var item in listBox.GetSelectedIndices())
            {
                selectedItem += listBox.Items[item].Text + ",";
            }
            return selectedItem;
        }
    }

}