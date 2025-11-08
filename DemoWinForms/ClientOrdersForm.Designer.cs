namespace SimpleDemoWin
{
    partial class ClientOrdersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientOrdersForm));
            this.ManagementPanel = new System.Windows.Forms.ToolStrip();
            this.addClientButton = new System.Windows.Forms.ToolStripButton();
            this.removeClientButton = new System.Windows.Forms.ToolStripButton();
            this.sortButton = new System.Windows.Forms.ToolStripButton();
            this.backButton = new System.Windows.Forms.ToolStripButton();
            this.OrdersTable = new System.Windows.Forms.DataGridView();
            this.ManagementPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OrdersTable)).BeginInit();
            this.SuspendLayout();
            // 
            // ManagementPanel
            // 
            this.ManagementPanel.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.ManagementPanel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addClientButton,
            this.removeClientButton,
            this.sortButton,
            this.backButton});
            this.ManagementPanel.Location = new System.Drawing.Point(0, 0);
            this.ManagementPanel.Name = "ManagementPanel";
            this.ManagementPanel.Size = new System.Drawing.Size(800, 39);
            this.ManagementPanel.TabIndex = 2;
            this.ManagementPanel.Text = "toolStrip1";
            // 
            // addClientButton
            // 
            this.addClientButton.AutoSize = false;
            this.addClientButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.addClientButton.Image = ((System.Drawing.Image)(resources.GetObject("addClientButton.Image")));
            this.addClientButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addClientButton.Name = "addClientButton";
            this.addClientButton.Size = new System.Drawing.Size(32, 32);
            this.addClientButton.Text = "toolStripButton1";
            this.addClientButton.ToolTipText = "Добавление";
            this.addClientButton.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // removeClientButton
            // 
            this.removeClientButton.AutoSize = false;
            this.removeClientButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.removeClientButton.Image = ((System.Drawing.Image)(resources.GetObject("removeClientButton.Image")));
            this.removeClientButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.removeClientButton.Name = "removeClientButton";
            this.removeClientButton.Size = new System.Drawing.Size(32, 32);
            this.removeClientButton.Text = "toolStripButton2";
            this.removeClientButton.ToolTipText = "Удаление";
            this.removeClientButton.Click += new System.EventHandler(this.removeClientButton_Click);
            // 
            // sortButton
            // 
            this.sortButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sortButton.Image = ((System.Drawing.Image)(resources.GetObject("sortButton.Image")));
            this.sortButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sortButton.Name = "sortButton";
            this.sortButton.Size = new System.Drawing.Size(36, 36);
            this.sortButton.Text = "toolStripButton3";
            this.sortButton.ToolTipText = "Сортировка по убыванию количества";
            this.sortButton.Click += new System.EventHandler(this.sortButton_Click);
            // 
            // backButton
            // 
            this.backButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.backButton.Image = ((System.Drawing.Image)(resources.GetObject("backButton.Image")));
            this.backButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(36, 36);
            this.backButton.Text = "toolStripButton3";
            this.backButton.ToolTipText = "Сброс сортировки";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // OrdersTable
            // 
            this.OrdersTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OrdersTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.OrdersTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.OrdersTable.Location = new System.Drawing.Point(0, 38);
            this.OrdersTable.Name = "OrdersTable";
            this.OrdersTable.ReadOnly = true;
            this.OrdersTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.OrdersTable.Size = new System.Drawing.Size(800, 412);
            this.OrdersTable.TabIndex = 3;
            // 
            // ClientOrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ManagementPanel);
            this.Controls.Add(this.OrdersTable);
            this.Name = "ClientOrdersForm";
            this.Text = "a";
            this.Load += new System.EventHandler(this.ClientOrdersForm_Load);
            this.ManagementPanel.ResumeLayout(false);
            this.ManagementPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OrdersTable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ManagementPanel;
        private System.Windows.Forms.ToolStripButton addClientButton;
        private System.Windows.Forms.ToolStripButton removeClientButton;
        private System.Windows.Forms.DataGridView OrdersTable;
        private System.Windows.Forms.ToolStripButton sortButton;
        private System.Windows.Forms.ToolStripButton backButton;
    }
}