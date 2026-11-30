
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


            var results = from i in accessibleItems
                          orderby i.ItemId
                          select new
                          {

                              i.ItemName,
                              i.TextbookOrSoftware,
                              i.ItemVersion,
                              i.VpatStatus,
                              i.FinalApproval

                          };

            string firstName = string.Empty;

            // This displays the first row as descriptors for what the information displayed is.

            lbx_itemDisplay.Items.Add("Item Name".PadRight(20) +
                                    "Textbook/Software".PadRight(20) +
                                    "Version Num".PadRight(5) +
                                    "VPAT/WCAG".PadRight(15) +
                                    "Approval");

            foreach (var t in results)
            {

                // This has been updated to display the item information from the linq query.

                lbx_itemDisplay.Items.Add(Fit(t.ItemName, 20) +
                                            Fit(t.TextbookOrSoftware, 20) +
                                            Fit(t.ItemVersion, 5) +
                                            Fit(t.VpatStatus, 15) +
                                            t.FinalApproval);


            }
        }

        private static string Fit(string text, int width)
        {
            text = text ?? "";
            return text.Length > width
                ? text.Substring(0, width)
                : text.PadRight(width);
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

            var selectedItem = context.DatabaseItems.Find(lbx_itemDisplay.SelectedIndex);
            if (selectedItem == null)
            {
                MessageBox.Show("Please select an item to modify.");
                return;
            }
            using (ItemModification child = new ItemModification(lbx_itemDisplay.SelectedIndex, selectedItem))
            {
                if (child.ShowDialog() == DialogResult.OK)
                {
                    selectedItem.ItemName = child.item.ItemName;
                    selectedItem.TextbookOrSoftware = child.item.TextbookOrSoftware;
                    selectedItem.Publisher = child.item.Publisher;
                    selectedItem.VpatStatus = child.item.VpatStatus;
                    selectedItem.ClassRequesting = child.item.ClassRequesting;
                    selectedItem.IndividualRequesting = child.item.IndividualRequesting;
                    selectedItem.VpatRequestDate = child.item.VpatRequestDate;
                    selectedItem.VpatLink = child.item.VpatLink;
                    selectedItem.VpatOutreachDate = child.item.VpatOutreachDate;
                    selectedItem.OutsideRiskAssessment = child.item.OutsideRiskAssessment;
                    selectedItem.InternalRiskAssessment = child.item.InternalRiskAssessment;
                    selectedItem.FinalApproval = child.item.FinalApproval;
                    selectedItem.AdditionalNotes = child.item.AdditionalNotes;
                    selectedItem.ItemVersion = child.item.ItemVersion;

                    context.DatabaseItems.Update(selectedItem);
                    context.SaveChanges();
                    displayCurrentItems();

                }

            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selectedItem = context.DatabaseItems.Find(lbx_itemDisplay.SelectedIndex);
            if (selectedItem == null)
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }
            DialogResult button = MessageBox.Show("Are you sure you want to delete this item?", "Delete Confirmation", MessageBoxButtons.YesNo);
            if (button == DialogResult.Yes)
            {

                if (selectedItem != null)
                {
                    context.DatabaseItems.Remove(selectedItem);
                    context.SaveChanges();
                    displayCurrentItems();
                }
                else
                {
                    displayCurrentItems();
                }
            }
        }

        private void btn_viewItem_Click(object sender, EventArgs e) 
        {
            var selectedItem = context.DatabaseItems.Find(lbx_itemDisplay.SelectedIndex);

            if (selectedItem == null)
            {
                MessageBox.Show("Please select an item to modify.");
                return;
            }
            Form viewItem = new ViewDetails(selectedItem);
            viewItem.Show();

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
