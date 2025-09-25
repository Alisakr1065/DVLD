using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsTestType
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public float Fees { get; set; }

        public enum enTestType { VisionTest = 1, WrittenTest = 2, PracticalTest = 3};

        public clsTestType()
        {
            this.ID = -1;
            this.Title = string.Empty;
            this.Description = string.Empty;
            this.Fees = 0;

        }
        public clsTestType(int id, string title, string description, float fees)
        {
            this.ID = id;
            this.Title = title;
            this.Description = description;
            this.Fees = fees;
        }



        public static float GetTestTypeFees(enTestType Type)
        {
            return TestTypesData.GetTestTypeFees((int)Type);
        }
            

        public static clsTestType Find(int id)
        {

            string title = string.Empty;
            string description = string.Empty;
            float fees = 0;


            if (TestTypesData.GetTestByID(id, ref title,ref description, ref fees))
            {
                return new clsTestType(id, title, description, fees);
            }


            else { return null; }
        }

        public bool UpdateTestType()
        {
            return TestTypesData.Update(this.ID, this.Title,this.Description, this.Fees);
        }

        public static DataTable GetAllTests()
        {
            return TestTypesData.GetAllTestTypes();
        }
    }
}
