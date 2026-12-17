using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB9920_UltraTimelineView_BindingList_WinFormsApp1.Data;

internal class MyAppointment
{
    public int AppointmentID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public String Subject { get; set; } = "";
    public String OwnerKey { get; set; } = "";

    public MyAppointment()
    {
    }
}
