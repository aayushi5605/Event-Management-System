// ============================================================
//  Application Entry Point
// ============================================================

using System;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.Forms;

namespace EventMS
{
	static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			// Test database connection before launching
			if (!DatabaseHelper.TestConnection())
			{
				MessageBox.Show(
					"Cannot connect to the database.\n\n" +
					"Please ensure:\n" +
					"1. SQL Server LocalDB is installed.\n" +
					"2. EventMS.mdf is in the application directory.\n" +
					"3. The connection string in DatabaseHelper.cs is correct.",
					"Database Connection Failed",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
				return;
			}

			// Start with role selection - users choose Host or Attendee first
			Application.Run(new frmRoleSelection());
		}
	}
}


