using Bussines_Layer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD
{
    public class GlobalSettings
    {
        private static  string filepath = "H:\\Programming\\DataBase\\C# & Database Connectivity\\Project\\DVLD\\Login.txt";

        

        public static clsUser LoggedInUser = new clsUser();

        public static void RememberUserNameAndPassword(string UserName, string Password)
        {
            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine(UserName + ',' + Password);
                return;
            }
        }
        public static bool GetLoginInfo(ref string UserName, ref string Password)
        {
            using (StreamReader reader = new StreamReader(filepath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    UserName = parts[0];   
                    Password = parts[1];   
                    return true;
                }
            }
            return false;


        }
    }
}
