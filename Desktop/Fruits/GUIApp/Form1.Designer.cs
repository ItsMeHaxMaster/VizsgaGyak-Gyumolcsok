namespace GUIApp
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
            listBoxFruits = new ListBox();
            dataGridViewArrivals = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewArrivals).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // listBoxFruits
            // 
            listBoxFruits.Dock = DockStyle.Left;
            listBoxFruits.FormattingEnabled = true;
            listBoxFruits.Location = new Point(0, 0);
            listBoxFruits.Name = "listBoxFruits";
            listBoxFruits.Size = new Size(172, 450);
            listBoxFruits.TabIndex = 0;
            // 
            // dataGridViewArrivals
            // 
            dataGridViewArrivals.BackgroundColor = SystemColors.ControlDarkDark;
            dataGridViewArrivals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewArrivals.Dock = DockStyle.Fill;
            dataGridViewArrivals.Location = new Point(172, 0);
            dataGridViewArrivals.Name = "dataGridViewArrivals";
            dataGridViewArrivals.RowHeadersWidth = 47;
            dataGridViewArrivals.Size = new Size(628, 450);
            dataGridViewArrivals.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(btnDelete, 2, 0);
            tableLayoutPanel1.Controls.Add(btnEdit, 1, 0);
            tableLayoutPanel1.Controls.Add(btnNew, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(172, 379);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(628, 71);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.None;
            btnDelete.Location = new Point(468, 14);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(109, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.None;
            btnEdit.Location = new Point(259, 14);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(109, 42);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.None;
            btnNew.Location = new Point(50, 14);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(109, 42);
            btnNew.TabIndex = 0;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(dataGridViewArrivals);
            Controls.Add(listBoxFruits);
            Name = "Form1";
            Text = "Fruit Management";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewArrivals).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxFruits;
        private DataGridView dataGridViewArrivals;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnNew;
    }
}
