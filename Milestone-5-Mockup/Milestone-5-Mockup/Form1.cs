
using Microsoft.EntityFrameworkCore;

namespace Milestone_5_Mockup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            displayCurrentItems();
        }

        private DatabaseItemContext context = new();

        private List<DatabaseItem> search = new();

        bool isSearching = false;

        public Form1(DatabaseItemContext ctx) => context = ctx;
        // I moved the list outside of the



        // Creates a child form, takes object from child form, adds it to list box.
        // Then forces the display to refresh with the new item.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var accessibleItems = context.DatabaseItems.ToList();
            using (ItemCreation child = new ItemCreation(accessibleItems.Max(p => p.ItemId)))
            {
                if (child.ShowDialog() == DialogResult.OK)
                {
                    var itemToAdd = child.item;
                    context.DatabaseItems.Add(itemToAdd);
                    context.SaveChanges();
                    displayCurrentItems();
                }

            }
        }


        public void displayCurrentItems()
        {
            List<DatabaseItem> accessibleItems;

            if (search != null && isSearching)
            {
                accessibleItems = search;
            }
            else
            {
                accessibleItems = context.DatabaseItems.ToList();
            }

            lbx_itemDisplay.Items.Clear();


            string firstName = string.Empty;

            // This displays the first row as descriptors for what the information displayed is.

            lbx_itemDisplay.Items.Add("Item Name".PadRight(20) +
                                    "Textbook/Software".PadRight(20) +
                                    "Version Num".PadRight(5) +
                                    "VPAT/WCAG".PadRight(15) +
                                    "Approval");

            foreach (var item in accessibleItems.OrderBy(i => i.ItemId))
            {
                lbx_itemDisplay.Items.Add(item);
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_modifyItem_Click(object sender, EventArgs e)
        {
            if(lbx_itemDisplay.SelectedItem is DatabaseItem selectedItem)
            {
                var chosenItem = context.DatabaseItems.Find(selectedItem.ItemId);
                if (chosenItem == null)
                {
                    MessageBox.Show("Please select an item to modify.");
                    return;
                }
                using (ItemModification child = new ItemModification(lbx_itemDisplay.SelectedIndex, chosenItem))
                {
                    if (child.ShowDialog() == DialogResult.OK)
                    {
                        chosenItem.ItemName = child.item.ItemName;
                        chosenItem.TextbookOrSoftware = child.item.TextbookOrSoftware;
                        chosenItem.Publisher = child.item.Publisher;
                        chosenItem.VpatStatus = child.item.VpatStatus;
                        chosenItem.ClassRequesting = child.item.ClassRequesting;
                        chosenItem.IndividualRequesting = child.item.IndividualRequesting;
                        chosenItem.VpatRequestDate = child.item.VpatRequestDate;
                        chosenItem.VpatLink = child.item.VpatLink;
                        chosenItem.VpatOutreachDate = child.item.VpatOutreachDate;
                        chosenItem.OutsideRiskAssessment = child.item.OutsideRiskAssessment;
                        chosenItem.InternalRiskAssessment = child.item.InternalRiskAssessment;
                        chosenItem.FinalApproval = child.item.FinalApproval;
                        chosenItem.AdditionalNotes = child.item.AdditionalNotes;
                        chosenItem.ItemVersion = child.item.ItemVersion;
                        context.DatabaseItems.Update(chosenItem);
                        context.SaveChanges();
                        displayCurrentItems();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an item to modify.");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (lbx_itemDisplay.SelectedItem is DatabaseItem selectedItem)
            {

                var chosenItem = context.DatabaseItems.Find(selectedItem.ItemId);

                if (chosenItem == null)
                {
                    MessageBox.Show("Please select an item to delete.");
                    return;
                }
                DialogResult button = MessageBox.Show("Are you sure you want to delete this item?", "Delete Confirmation", MessageBoxButtons.YesNo);
                if (button == DialogResult.Yes)
                {

                    if (chosenItem != null)
                    {
                        context.DatabaseItems.Remove(chosenItem);
                        context.SaveChanges();
                        displayCurrentItems();
                    }
                    else
                    {
                        displayCurrentItems();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete.");
            }
        }

        private void btn_viewItem_Click(object sender, EventArgs e) 
        {
            if (lbx_itemDisplay.SelectedItem is DatabaseItem selectedItem)
            {


                var chosenItem = context.DatabaseItems.Find(selectedItem.ItemId);

                if (chosenItem == null)
                {
                    MessageBox.Show("Please select an item to modify.");
                    return;
                }
                Form viewItem = new ViewDetails(chosenItem);
                viewItem.Show();
            }
            else
            {
                MessageBox.Show("Please select an item to view.");
            }

        }

        private void Search_TextChanged(object sender, EventArgs e) 
        {
            search = context.DatabaseItems.ToList();
            if (string.IsNullOrWhiteSpace(Search.Text))
            {
                isSearching = false;
            }
            else
            {
                search = search.Where(i => i.ItemName.ToLower().Contains(Search.Text.ToLower().Trim())).ToList();
                isSearching = true;
            }
            displayCurrentItems();

        }
    }
}
