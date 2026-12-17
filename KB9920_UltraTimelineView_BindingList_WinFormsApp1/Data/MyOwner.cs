using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB9920_UltraTimelineView_BindingList_WinFormsApp1.Data;

internal class MyOwner
{
    public int OwnerID { get; set; }
    public String Name { get; set; } = "";
    public String OwnerKey { get; set; } = "";

    public MyOwner()
    {
    }
}
