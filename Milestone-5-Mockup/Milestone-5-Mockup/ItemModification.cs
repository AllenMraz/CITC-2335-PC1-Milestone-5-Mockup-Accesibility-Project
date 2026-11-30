using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Milestone_5_Mockup
{
    public partial class ItemModification : Form
    {
        DatabaseItem v;
        public ItemModification(int currIndex, DatabaseItem v)
        {
            InitializeComponent();
            this.currIndex = currIndex;
            populateText(v);
        }
        public int currIndex;
        public DatabaseItem item;
        public void confirmModification(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txt_itemName.Text) || string.IsNullOrWhiteSpace(txt_type.Text) || string.IsNullOrWhiteSpace(txt_publisher.Text) || string.IsNullOrWhiteSpace(txt_class.Text) || string.IsNullOrWhiteSpace(txt_requesting.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            item = new()
            {
                ItemId = currIndex,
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

        private void populateText(DatabaseItem v)
        {
            txt_itemName.Text = v.ItemName;
            txt_type.Text = v.TextbookOrSoftware;
            txt_publisher.Text = v.Publisher;
            txt_vpatStatus.Text = v.VpatStatus;
            txt_class.Text = v.ClassRequesting;
            txt_requesting.Text = v.IndividualRequesting;
            txt_requestDate.Text = v.VpatRequestDate;
            txt_vpatLink.Text = v.VpatLink;
            txt_vpatOutreach.Text = v.VpatOutreachDate;
            txt_outsideRisk.Text = v.OutsideRiskAssessment;
            txt_internalRisk.Text = v.InternalRiskAssessment;
            txt_finalApproval.Text = v.FinalApproval;
            txt_notes.Text = v.AdditionalNotes;
            txt_itemVer.Text = v.ItemVersion;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ItemModification_Load(object sender, EventArgs e)
        {

        }
    }
}
