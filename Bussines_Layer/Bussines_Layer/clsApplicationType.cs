using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsApplicationType
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }

        public clsApplicationType()
        {
            this.ID = -1;
            this.Title = string.Empty;
            this.Fees = 0;
        }
        
        public clsApplicationType(int id, string title, float fees)
        {
            this.ID = id;
            this.Title = title;
            this.Fees = fees;
        }

        public static clsApplicationType Find(int id)
        {

            string title = string.Empty;
            float fees = 0;


            if (ApplicationTypesData.GetApplicationByID(id, ref title, ref fees))
            {
                return new clsApplicationType(id, title, fees);
            }


            else { return null; }
        }
        

        public bool UpdateApplicationType()
        {
            return ApplicationTypesData.Update(this.ID, this.Title, this.Fees);
        }


        public static DataTable GetAllApplications()
        {
            return ApplicationTypesData.GetAllApplicationTypes();
        }
    }

}
