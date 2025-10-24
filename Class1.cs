using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    public static class SharedData
    {
        // Shared list that any form can access
        public static List<string> ItemsFromForm3 = new List<string>();
    }
}
