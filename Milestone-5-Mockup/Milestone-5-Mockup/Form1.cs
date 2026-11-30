namespace Milestone_5_Mockup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            displayCurrentItems();
            DatabaseItemContext context = new DatabaseItemContext();
        }

        // I moved the list outside of the
        public List<DatabaseItem> accessibleItems = ObjectListFromFilePath.GetObjects();


        // Creates a child form, takes object from child form, adds it to list box.
        // Then forces the display to refresh with the new item.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (ItemCreation child = new ItemCreation(accessibleItems.Max(p => p.ItemId)))
            {
                if (child.ShowDialog() == DialogResult.OK)
                {
                    var itemToAdd = child.item;
                    accessibleItems.Add(itemToAdd);
                    displayCurrentItems();
                }

            }
        }


        public void displayCurrentItems()
        {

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
            try
            {
                using (ItemModification child = new ItemModification(lbx_itemDisplay.SelectedIndex - 1, accessibleItems[lbx_itemDisplay.SelectedIndex - 1]))
                {
                    if (child.ShowDialog() == DialogResult.OK)
                    {
                        var itemToAdd = child.item;
                        accessibleItems[lbx_itemDisplay.SelectedIndex - 1] = itemToAdd;
                        displayCurrentItems();
                    }

                }
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Please select an item to modify.");
            }
        }
    }
}
