using Bussines_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests.Vision_Test
{
    public partial class frmScheduleTest : Form
    {
        int _LDApplicationID = -1;
        int _AppointmentID = -1;
        clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        public frmScheduleTest( int LDApplicationID, clsTestType.enTestType testType, int AppointmentID = -1)
        {
            InitializeComponent();

            _LDApplicationID = LDApplicationID;
            _AppointmentID = AppointmentID;
            _TestType = testType;
        }


        private void frmScheduleVisionTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.TestTypeID = _TestType;
            ctrlScheduleTest1.LoadScheduleTest(_LDApplicationID, _AppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
