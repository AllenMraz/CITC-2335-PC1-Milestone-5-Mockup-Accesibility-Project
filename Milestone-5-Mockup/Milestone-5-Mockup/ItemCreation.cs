using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Milestone_5_Mockup
{
    public partial class ItemCreation : Form
    {
        int currIndex;

        public DatabaseItem item;
        public ItemCreation(int index)
        {
            InitializeComponent();
            currIndex = index+1;
        }

        public void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txt_itemName.Text) || string.IsNullOrWhiteSpace(txt_type.Text) || string.IsNullOrWhiteSpace(txt_publisher.Text) || string.IsNullOrWhiteSpace(txt_class.Text) || string.IsNullOrWhiteSpace(txt_requesting.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            item = new()
            {
                ItemName = txt_itemName.Text,
                TextbookOrSoftware = txt_type.Text,
                Publisher = txt_publisher.Text,
                VpatStatus = txt_vpatStatus.Text,
                ClassRequesting = txt_class.Text,
                IndividualRequesting = txt_requesting.Text,
                VpatRequestDate = txt_requestDate.Text,
                VpatLink = txt_vpatLink.Text,
                VpatOutreachDate = txt_vpatOutreach.Text,
                OutsideRiskAssessment = txt_outsideRisk.Text,
                InternalRiskAssessment = txt_internalRisk.Text,
                FinalApproval = txt_finalApproval.Text,
                AdditionalNotes = txt_notes.Text,
                ItemVersion = txt_itemVer.Text,
            };

            this.DialogResult = DialogResult.OK;

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
}
