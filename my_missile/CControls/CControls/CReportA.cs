using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CControls
{
    public partial class CReportA : UserControl
    {
        public CReportA()
        {
            InitializeComponent();
        }

        public string Info1
        {
            set
            {
                label1.Text = value.ToString();
            }
        }

        public void ShowInfo(string idx, string val)
        {
            try
            {
                foreach (Control ctl in this.Controls)
                {
                    if (ctl.GetType() == typeof(Label) && ctl.Tag.ToString() == idx)
                    {
                        ((Label)ctl).Text = val;
                    }
                }
            }
            catch(Exception ex)
            {

            }
            
        }





    }

    
}
