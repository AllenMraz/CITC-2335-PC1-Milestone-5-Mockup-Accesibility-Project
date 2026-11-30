using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Milestone_5_Mockup
{
    public partial class ViewDetails : Form
    {
        DatabaseItem view;
        public ViewDetails(DatabaseItem view)
        {

            InitializeComponent();
            this.view = view;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
