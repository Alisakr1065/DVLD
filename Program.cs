using DVLD.Applications;
using DVLD.Detain_Licenses;
using DVLD.Drivers.Driver_License_Info;
using DVLD.Driving_License_Services;
using DVLD.Manage_Applications.Applications.Replacement_for_Damaged_or_lost_License;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogIn());




            //Application.Run(new frmManageDetainedLicenses());
            //Application.Run(new frmLocalDrivingLicenseApplication());
            //Application.Run(new frmMainScreen());
            //Application.Run(new frmMain());
        }
    }
}
