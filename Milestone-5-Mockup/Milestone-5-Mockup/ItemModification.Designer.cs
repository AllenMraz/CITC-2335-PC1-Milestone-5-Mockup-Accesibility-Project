namespace Milestone_5_Mockup
{
    partial class ItemModification
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label14 = new Label();
            txt_itemVer = new TextBox();
            label1 = new Label();
            txt_vpatOutreach = new TextBox();
            button2 = new Button();
            button1 = new Button();
            label13 = new Label();
            txt_notes = new TextBox();
            label12 = new Label();
            txt_finalApproval = new TextBox();
            label11 = new Label();
            txt_internalRisk = new TextBox();
            label10 = new Label();
            txt_outsideRisk = new TextBox();
            label9 = new Label();
            txt_itemName = new TextBox();
            label8 = new Label();
            txt_vpatLink = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txt_requestDate = new TextBox();
            txt_requesting = new TextBox();
            txt_class = new TextBox();
            txt_vpatStatus = new TextBox();
            txt_publisher = new TextBox();
            txt_type = new TextBox();
            SuspendLayout();
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(31, 397);
            label14.Name = "label14";
            label14.Size = new Size(111, 25);
            label14.TabIndex = 89;
            label14.Text = "Item Version";
            // 
            // txt_itemVer
            // 
            txt_itemVer.Location = new Point(31, 425);
            txt_itemVer.Name = "txt_itemVer";
            txt_itemVer.Size = new Size(150, 31);
            txt_itemVer.TabIndex = 88;
            txt_itemVer.Text = "1.0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(500, 108);
            label1.Name = "label1";
            label1.Size = new Size(162, 25);
            label1.TabIndex = 87;
            label1.Text = "Vpat outreach date";
            // 
            // txt_vpatOutreach
            // 
            txt_vpatOutreach.Location = new Point(500, 136);
            txt_vpatOutreach.Name = "txt_vpatOutreach";
            txt_vpatOutreach.Size = new Size(150, 31);
            txt_vpatOutreach.TabIndex = 86;
            txt_vpatOutreach.Text = "11/4/2026";
            // 
            // button2
            // 
            button2.Location = new Point(296, 525);
            button2.Name = "button2";
            button2.Size = new Size(166, 34);
            button2.TabIndex = 85;
            button2.Text = "Cancel Modification";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(484, 524);
            button1.Name = "button1";
            button1.Size = new Size(166, 34);
            button1.TabIndex = 84;
            button1.Text = "Modify Item";
            button1.UseVisualStyleBackColor = true;
            button1.Click += confirmModification;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(29, 194);
            label13.Name = "label13";
            label13.Size = new Size(146, 25);
            label13.TabIndex = 83;
            label13.Text = "Additional Notes";
            // 
            // txt_notes
            // 
            txt_notes.Location = new Point(29, 222);
            txt_notes.Multiline = true;
            txt_notes.Name = "txt_notes";
            txt_notes.Size = new Size(236, 132);
            txt_notes.TabIndex = 82;
            txt_notes.Text = "This is a sample item to auto populate the list again with this.";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(500, 397);
            label12.Name = "label12";
            label12.Size = new Size(126, 25);
            label12.TabIndex = 81;
            label12.Text = "Final Approval";
            // 
            // txt_finalApproval
            // 
            txt_finalApproval.Location = new Point(500, 425);
            txt_finalApproval.Name = "txt_finalApproval";
            txt_finalApproval.Size = new Size(150, 31);
            txt_finalApproval.TabIndex = 80;
            txt_finalApproval.Text = "Denied";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(500, 295);
            label11.Name = "label11";
            label11.Size = new Size(207, 25);
            label11.TabIndex = 79;
            label11.Text = "Internal Risk Assessment";
            // 
            // txt_internalRisk
            // 
            txt_internalRisk.Location = new Point(500, 323);
            txt_internalRisk.Name = "txt_internalRisk";
            txt_internalRisk.Size = new Size(150, 31);
            txt_internalRisk.TabIndex = 78;
            txt_internalRisk.Text = "Failed";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(500, 196);
            label10.Name = "label10";
            label10.Size = new Size(210, 25);
            label10.TabIndex = 77;
            label10.Text = "Outside Risk Assessment";
            // 
            // txt_outsideRisk
            // 
            txt_outsideRisk.Location = new Point(500, 224);
            txt_outsideRisk.Name = "txt_outsideRisk";
            txt_outsideRisk.Size = new Size(150, 31);
            txt_outsideRisk.TabIndex = 76;
            txt_outsideRisk.Text = "Passed";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(29, 25);
            label9.Name = "label9";
            label9.Size = new Size(100, 25);
            label9.TabIndex = 75;
            label9.Text = "Item Name";
            // 
            // txt_itemName
            // 
            txt_itemName.Location = new Point(29, 53);
            txt_itemName.Multiline = true;
            txt_itemName.Name = "txt_itemName";
            txt_itemName.Size = new Size(236, 114);
            txt_itemName.TabIndex = 74;
            txt_itemName.Text = "Systems Analysis and Design, 5th Edition - Alan Dennis, Barbara";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(500, 25);
            label8.Name = "label8";
            label8.Size = new Size(84, 25);
            label8.TabIndex = 73;
            label8.Text = "Vpat Link";
            // 
            // txt_vpatLink
            // 
            txt_vpatLink.Location = new Point(500, 53);
            txt_vpatLink.Name = "txt_vpatLink";
            txt_vpatLink.Size = new Size(150, 31);
            txt_vpatLink.TabIndex = 72;
            txt_vpatLink.Text = "Example Link";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(29, 499);
            label7.Name = "label7";
            label7.Size = new Size(152, 25);
            label7.TabIndex = 71;
            label7.Text = "Vpat request date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(296, 397);
            label6.Name = "label6";
            label6.Size = new Size(181, 25);
            label6.TabIndex = 70;
            label6.Text = "Requesting individual";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(296, 295);
            label5.Name = "label5";
            label5.Size = new Size(161, 25);
            label5.TabIndex = 69;
            label5.Text = "Class needing item";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(296, 196);
            label4.Name = "label4";
            label4.Size = new Size(101, 25);
            label4.TabIndex = 68;
            label4.Text = "Vpat Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(296, 108);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 67;
            label3.Text = "Publisher";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(296, 25);
            label2.Name = "label2";
            label2.Size = new Size(161, 25);
            label2.TabIndex = 66;
            label2.Text = "Textbook/Software";
            // 
            // txt_requestDate
            // 
            txt_requestDate.Location = new Point(29, 527);
            txt_requestDate.Name = "txt_requestDate";
            txt_requestDate.Size = new Size(150, 31);
            txt_requestDate.TabIndex = 65;
            txt_requestDate.Text = "11/4/2026";
            // 
            // txt_requesting
            // 
            txt_requesting.Location = new Point(296, 425);
            txt_requesting.Name = "txt_requesting";
            txt_requesting.Size = new Size(150, 31);
            txt_requesting.TabIndex = 64;
            txt_requesting.Text = "Example Name";
            // 
            // txt_class
            // 
            txt_class.Location = new Point(296, 323);
            txt_class.Name = "txt_class";
            txt_class.Size = new Size(150, 31);
            txt_class.TabIndex = 63;
            txt_class.Text = "CITC-2335-PC1";
            // 
            // txt_vpatStatus
            // 
            txt_vpatStatus.Location = new Point(296, 224);
            txt_vpatStatus.Name = "txt_vpatStatus";
            txt_vpatStatus.Size = new Size(150, 31);
            txt_vpatStatus.TabIndex = 62;
            txt_vpatStatus.Text = "Obtained";
            // 
            // txt_publisher
            // 
            txt_publisher.Location = new Point(296, 136);
            txt_publisher.Name = "txt_publisher";
            txt_publisher.Size = new Size(150, 31);
            txt_publisher.TabIndex = 61;
            txt_publisher.Text = "John Wiley & Sons";
            // 
            // txt_type
            // 
            txt_type.Location = new Point(296, 53);
            txt_type.Name = "txt_type";
            txt_type.Size = new Size(150, 31);
            txt_type.TabIndex = 60;
            txt_type.Text = "Textbook";
            // 
            // ItemModification
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(739, 585);
            Controls.Add(label14);
            Controls.Add(txt_itemVer);
            Controls.Add(label1);
            Controls.Add(txt_vpatOutreach);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label13);
            Controls.Add(txt_notes);
            Controls.Add(label12);
            Controls.Add(txt_finalApproval);
            Controls.Add(label11);
            Controls.Add(txt_internalRisk);
            Controls.Add(label10);
            Controls.Add(txt_outsideRisk);
            Controls.Add(label9);
            Controls.Add(txt_itemName);
            Controls.Add(label8);
            Controls.Add(txt_vpatLink);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txt_requestDate);
            Controls.Add(txt_requesting);
            Controls.Add(txt_class);
            Controls.Add(txt_vpatStatus);
            Controls.Add(txt_publisher);
            Controls.Add(txt_type);
            Name = "ItemModification";
            Text = "Modify Item";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label14;
        private TextBox txt_itemVer;
        private Label label1;
        private TextBox txt_vpatOutreach;
        private Button button2;
        private Button button1;
        private Label label13;
        private TextBox txt_notes;
        private Label label12;
        private TextBox txt_finalApproval;
        private Label label11;
        private TextBox txt_internalRisk;
        private Label label10;
        private TextBox txt_outsideRisk;
        private Label label9;
        private TextBox txt_itemName;
        private Label label8;
        private TextBox txt_vpatLink;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txt_requestDate;
        private TextBox txt_requesting;
        private TextBox txt_class;
        private TextBox txt_vpatStatus;
        private TextBox txt_publisher;
        private TextBox txt_type;
    }
}