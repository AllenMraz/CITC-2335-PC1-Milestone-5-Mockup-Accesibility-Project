namespace Milestone_5_Mockup
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbx_itemDisplay = new ListBox();
            SignInBtn = new Button();
            label1 = new Label();
            Search = new TextBox();
            btn_createItem = new Button();
            btn_modifyItem = new Button();
            btn_viewItem = new Button();
            button4 = new Button();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // lbx_itemDisplay
            // 
            lbx_itemDisplay.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbx_itemDisplay.FormattingEnabled = true;
            lbx_itemDisplay.Location = new Point(12, 86);
            lbx_itemDisplay.Name = "lbx_itemDisplay";
            lbx_itemDisplay.Size = new Size(536, 116);
            lbx_itemDisplay.TabIndex = 0;
            // 
            // SignInBtn
            // 
            SignInBtn.Location = new Point(12, 29);
            SignInBtn.Name = "SignInBtn";
            SignInBtn.Size = new Size(75, 23);
            SignInBtn.TabIndex = 1;
            SignInBtn.Text = "Sign In";
            SignInBtn.UseVisualStyleBackColor = true;
            SignInBtn.Click += button1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Location = new Point(12, 66);
            label1.Name = "label1";
            label1.Padding = new Padding(200, 0, 200, 0);
            label1.Size = new Size(536, 17);
            label1.TabIndex = 2;
            label1.Text = "Item Accessibility Status";
            label1.Click += label1_Click;
            // 
            // Search
            // 
            Search.Location = new Point(395, 29);
            Search.Name = "Search";
            Search.PlaceholderText = "Search";
            Search.Size = new Size(153, 23);
            Search.TabIndex = 3;
            Search.TextChanged += Search_TextChanged;
            // 
            // btn_createItem
            // 
            btn_createItem.Location = new Point(12, 216);
            btn_createItem.Name = "btn_createItem";
            btn_createItem.Size = new Size(108, 23);
            btn_createItem.TabIndex = 4;
            btn_createItem.Text = "Create Item";
            btn_createItem.UseVisualStyleBackColor = true;
            btn_createItem.Click += btnAdd_Click;
            // 
            // btn_modifyItem
            // 
            btn_modifyItem.Location = new Point(155, 216);
            btn_modifyItem.Name = "btn_modifyItem";
            btn_modifyItem.Size = new Size(108, 23);
            btn_modifyItem.TabIndex = 5;
            btn_modifyItem.Text = "Modify Item";
            btn_modifyItem.UseVisualStyleBackColor = true;
            btn_modifyItem.Click += btn_modifyItem_Click;
            // 
            // btn_viewItem
            // 
            btn_viewItem.Location = new Point(298, 216);
            btn_viewItem.Name = "btn_viewItem";
            btn_viewItem.Size = new Size(108, 23);
            btn_viewItem.TabIndex = 6;
            btn_viewItem.Text = "View Item Details";
            btn_viewItem.UseVisualStyleBackColor = true;
            btn_viewItem.Click += btn_viewItem_Click;
            // 
            // button4
            // 
            button4.Location = new Point(440, 216);
            button4.Name = "button4";
            button4.Size = new Size(108, 23);
            button4.TabIndex = 7;
            button4.Text = "Main Menu";
            button4.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Location = new Point(395, 10);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(152, 17);
            label2.TabIndex = 8;
            label2.Text = "Search item by name";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // button1
            // 
            button1.Location = new Point(12, 245);
            button1.Name = "button1";
            button1.Size = new Size(108, 23);
            button1.TabIndex = 9;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnDelete_Click;
            // 
            // btnDelete
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 270);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(btn_viewItem);
            Controls.Add(btn_modifyItem);
            Controls.Add(btn_createItem);
            Controls.Add(Search);
            Controls.Add(label1);
            Controls.Add(SignInBtn);
            Controls.Add(lbx_itemDisplay);
            Margin = new Padding(2);
            Name = "btnDelete";
            Text = "View Items Currently Tracked";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbx_itemDisplay;
        private Button SignInBtn;
        private Label label1;
        private TextBox Search;
        private Button btn_createItem;
        private Button btn_modifyItem;
        private Button btn_viewItem;
        private Button button4;
        private Label label2;
        private Button button1;
    }
}
