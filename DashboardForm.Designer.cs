namespace LoanFinanceManager
{
    partial class DashboardForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnNewLoan = new System.Windows.Forms.Button();
            this.btnLoanTypes = new System.Windows.Forms.Button();
            this.panelActiveIndicator = new System.Windows.Forms.Panel();
            this.btnClients = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.flowLayoutPanelCards = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTotalClients = new System.Windows.Forms.Panel();
            this.lblClientCount = new System.Windows.Forms.Label();
            this.lblClientTitle = new System.Windows.Forms.Label();
            this.panelTotalLoanTypes = new System.Windows.Forms.Panel();
            this.lblLoanTypeCount = new System.Windows.Forms.Label();
            this.lblLoanTypeTitle = new System.Windows.Forms.Label();
            this.panelTotalLoanAmount = new System.Windows.Forms.Panel();
            this.lblTotalLoanAmount = new System.Windows.Forms.Label();
            this.lblTotalLoanAmountTitle = new System.Windows.Forms.Label();
            this.panelTodaysCollection = new System.Windows.Forms.Panel();
            this.lblTodaysCollection = new System.Windows.Forms.Label();
            this.lblTodaysCollectionTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.flowLayoutPanelCards.SuspendLayout();
            this.panelTotalClients.SuspendLayout();
            this.panelTotalLoanTypes.SuspendLayout();
            this.panelTotalLoanAmount.SuspendLayout();
            this.panelTodaysCollection.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Navy;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(344, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(506, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LOAN AND FINANCE MANAGER";
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelMenu.Controls.Add(this.btnReports);
            this.panelMenu.Controls.Add(this.btnPayments);
            this.panelMenu.Controls.Add(this.btnNewLoan);
            this.panelMenu.Controls.Add(this.btnLoanTypes);
            this.panelMenu.Controls.Add(this.panelActiveIndicator);
            this.panelMenu.Controls.Add(this.btnClients);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 80);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 649);
            this.panelMenu.TabIndex = 1;
            // 
            // btnReports
            // 
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.Navy;
            this.btnReports.Location = new System.Drawing.Point(0, 270);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 50);
            this.btnReports.TabIndex = 8;
            this.btnReports.Text = "  📋  Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPayments.ForeColor = System.Drawing.Color.Navy;
            this.btnPayments.Location = new System.Drawing.Point(0, 220);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnPayments.Size = new System.Drawing.Size(220, 50);
            this.btnPayments.TabIndex = 7;
            this.btnPayments.Text = "  💳  Collect Payment";
            this.btnPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayments.UseVisualStyleBackColor = true;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnNewLoan
            // 
            this.btnNewLoan.FlatAppearance.BorderSize = 0;
            this.btnNewLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewLoan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNewLoan.ForeColor = System.Drawing.Color.Navy;
            this.btnNewLoan.Location = new System.Drawing.Point(0, 170);
            this.btnNewLoan.Name = "btnNewLoan";
            this.btnNewLoan.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNewLoan.Size = new System.Drawing.Size(220, 50);
            this.btnNewLoan.TabIndex = 6;
            this.btnNewLoan.Text = "  💵  New Loan";
            this.btnNewLoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewLoan.UseVisualStyleBackColor = true;
            this.btnNewLoan.Click += new System.EventHandler(this.btnNewLoan_Click);
            // 
            // btnLoanTypes
            // 
            this.btnLoanTypes.FlatAppearance.BorderSize = 0;
            this.btnLoanTypes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoanTypes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLoanTypes.ForeColor = System.Drawing.Color.Navy;
            this.btnLoanTypes.Location = new System.Drawing.Point(3, 126);
            this.btnLoanTypes.Name = "btnLoanTypes";
            this.btnLoanTypes.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnLoanTypes.Size = new System.Drawing.Size(220, 50);
            this.btnLoanTypes.TabIndex = 5;
            this.btnLoanTypes.Text = "  🏷️  Loan Types";
            this.btnLoanTypes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLoanTypes.UseVisualStyleBackColor = true;
            this.btnLoanTypes.Click += new System.EventHandler(this.btnLoanTypes_Click);
            // 
            // panelActiveIndicator
            // 
            this.panelActiveIndicator.BackColor = System.Drawing.Color.Goldenrod;
            this.panelActiveIndicator.Location = new System.Drawing.Point(0, 20);
            this.panelActiveIndicator.Name = "panelActiveIndicator";
            this.panelActiveIndicator.Size = new System.Drawing.Size(10, 50);
            this.panelActiveIndicator.TabIndex = 4;
            // 
            // btnClients
            // 
            this.btnClients.FlatAppearance.BorderSize = 0;
            this.btnClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClients.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClients.ForeColor = System.Drawing.Color.Navy;
            this.btnClients.Location = new System.Drawing.Point(0, 70);
            this.btnClients.Name = "btnClients";
            this.btnClients.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnClients.Size = new System.Drawing.Size(220, 50);
            this.btnClients.TabIndex = 0;
            this.btnClients.Text = "  👥  Clients";
            this.btnClients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClients.UseVisualStyleBackColor = true;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.Navy;
            this.btnDashboard.Location = new System.Drawing.Point(0, 20);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 50);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "  📊  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FloralWhite;
            this.panelMain.Controls.Add(this.flowLayoutPanelCards);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(220, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(980, 649);
            this.panelMain.TabIndex = 2;
            // 
            // flowLayoutPanelCards
            // 
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalClients);
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalLoanTypes);
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalLoanAmount);
            this.flowLayoutPanelCards.Controls.Add(this.panelTodaysCollection);
            this.flowLayoutPanelCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCards.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelCards.Name = "flowLayoutPanelCards";
            this.flowLayoutPanelCards.Padding = new System.Windows.Forms.Padding(20);
            this.flowLayoutPanelCards.Size = new System.Drawing.Size(980, 649);
            this.flowLayoutPanelCards.TabIndex = 0;
            // 
            // panelTotalClients
            // 
            this.panelTotalClients.BackColor = System.Drawing.Color.Navy;
            this.panelTotalClients.Controls.Add(this.lblClientCount);
            this.panelTotalClients.Controls.Add(this.lblClientTitle);
            this.panelTotalClients.Location = new System.Drawing.Point(40, 40);
            this.panelTotalClients.Margin = new System.Windows.Forms.Padding(20);
            this.panelTotalClients.Name = "panelTotalClients";
            this.panelTotalClients.Size = new System.Drawing.Size(220, 120);
            this.panelTotalClients.TabIndex = 0;
            // 
            // lblClientCount
            // 
            this.lblClientCount.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold);
            this.lblClientCount.ForeColor = System.Drawing.Color.White;
            this.lblClientCount.Location = new System.Drawing.Point(3, 19);
            this.lblClientCount.Name = "lblClientCount";
            this.lblClientCount.Size = new System.Drawing.Size(214, 55);
            this.lblClientCount.TabIndex = 1;
            this.lblClientCount.Text = "0";
            this.lblClientCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblClientTitle
            // 
            this.lblClientTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblClientTitle.ForeColor = System.Drawing.Color.White;
            this.lblClientTitle.Location = new System.Drawing.Point(3, 74);
            this.lblClientTitle.Name = "lblClientTitle";
            this.lblClientTitle.Size = new System.Drawing.Size(214, 28);
            this.lblClientTitle.TabIndex = 2;
            this.lblClientTitle.Text = "Total Clients";
            this.lblClientTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalLoanTypes
            // 
            this.panelTotalLoanTypes.BackColor = System.Drawing.Color.Navy;
            this.panelTotalLoanTypes.Controls.Add(this.lblLoanTypeCount);
            this.panelTotalLoanTypes.Controls.Add(this.lblLoanTypeTitle);
            this.panelTotalLoanTypes.Location = new System.Drawing.Point(300, 40);
            this.panelTotalLoanTypes.Margin = new System.Windows.Forms.Padding(20);
            this.panelTotalLoanTypes.Name = "panelTotalLoanTypes";
            this.panelTotalLoanTypes.Size = new System.Drawing.Size(220, 120);
            this.panelTotalLoanTypes.TabIndex = 1;
            // 
            // lblLoanTypeCount
            // 
            this.lblLoanTypeCount.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold);
            this.lblLoanTypeCount.ForeColor = System.Drawing.Color.White;
            this.lblLoanTypeCount.Location = new System.Drawing.Point(3, 19);
            this.lblLoanTypeCount.Name = "lblLoanTypeCount";
            this.lblLoanTypeCount.Size = new System.Drawing.Size(214, 55);
            this.lblLoanTypeCount.TabIndex = 1;
            this.lblLoanTypeCount.Text = "0";
            this.lblLoanTypeCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLoanTypeTitle
            // 
            this.lblLoanTypeTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblLoanTypeTitle.ForeColor = System.Drawing.Color.White;
            this.lblLoanTypeTitle.Location = new System.Drawing.Point(3, 74);
            this.lblLoanTypeTitle.Name = "lblLoanTypeTitle";
            this.lblLoanTypeTitle.Size = new System.Drawing.Size(214, 28);
            this.lblLoanTypeTitle.TabIndex = 2;
            this.lblLoanTypeTitle.Text = "Loan Products";
            this.lblLoanTypeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalLoanAmount
            // 
            this.panelTotalLoanAmount.BackColor = System.Drawing.Color.Navy;
            this.panelTotalLoanAmount.Controls.Add(this.lblTotalLoanAmount);
            this.panelTotalLoanAmount.Controls.Add(this.lblTotalLoanAmountTitle);
            this.panelTotalLoanAmount.Location = new System.Drawing.Point(560, 40);
            this.panelTotalLoanAmount.Margin = new System.Windows.Forms.Padding(20);
            this.panelTotalLoanAmount.Name = "panelTotalLoanAmount";
            this.panelTotalLoanAmount.Size = new System.Drawing.Size(220, 120);
            this.panelTotalLoanAmount.TabIndex = 2;
            // 
            // lblTotalLoanAmount
            // 
            this.lblTotalLoanAmount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblTotalLoanAmount.ForeColor = System.Drawing.Color.White;
            this.lblTotalLoanAmount.Location = new System.Drawing.Point(3, 19);
            this.lblTotalLoanAmount.Name = "lblTotalLoanAmount";
            this.lblTotalLoanAmount.Size = new System.Drawing.Size(214, 55);
            this.lblTotalLoanAmount.TabIndex = 1;
            this.lblTotalLoanAmount.Text = "₹ 0.00";
            this.lblTotalLoanAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalLoanAmountTitle
            // 
            this.lblTotalLoanAmountTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblTotalLoanAmountTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalLoanAmountTitle.Location = new System.Drawing.Point(3, 74);
            this.lblTotalLoanAmountTitle.Name = "lblTotalLoanAmountTitle";
            this.lblTotalLoanAmountTitle.Size = new System.Drawing.Size(214, 28);
            this.lblTotalLoanAmountTitle.TabIndex = 2;
            this.lblTotalLoanAmountTitle.Text = "Total Amount Disbursed";
            this.lblTotalLoanAmountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTodaysCollection
            // 
            this.panelTodaysCollection.BackColor = System.Drawing.Color.Navy;
            this.panelTodaysCollection.Controls.Add(this.lblTodaysCollection);
            this.panelTodaysCollection.Controls.Add(this.lblTodaysCollectionTitle);
            this.panelTodaysCollection.Location = new System.Drawing.Point(40, 200);
            this.panelTodaysCollection.Margin = new System.Windows.Forms.Padding(20);
            this.panelTodaysCollection.Name = "panelTodaysCollection";
            this.panelTodaysCollection.Size = new System.Drawing.Size(220, 120);
            this.panelTodaysCollection.TabIndex = 3;
            // 
            // lblTodaysCollection
            // 
            this.lblTodaysCollection.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblTodaysCollection.ForeColor = System.Drawing.Color.White;
            this.lblTodaysCollection.Location = new System.Drawing.Point(3, 19);
            this.lblTodaysCollection.Name = "lblTodaysCollection";
            this.lblTodaysCollection.Size = new System.Drawing.Size(214, 55);
            this.lblTodaysCollection.TabIndex = 1;
            this.lblTodaysCollection.Text = "₹ 0.00";
            this.lblTodaysCollection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodaysCollectionTitle
            // 
            this.lblTodaysCollectionTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblTodaysCollectionTitle.ForeColor = System.Drawing.Color.White;
            this.lblTodaysCollectionTitle.Location = new System.Drawing.Point(3, 74);
            this.lblTodaysCollectionTitle.Name = "lblTodaysCollectionTitle";
            this.lblTodaysCollectionTitle.Size = new System.Drawing.Size(214, 28);
            this.lblTodaysCollectionTitle.TabIndex = 2;
            this.lblTodaysCollectionTitle.Text = "Today\'s Collection";
            this.lblTodaysCollectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1200, 729);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelHeader);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan and Finance Manager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.flowLayoutPanelCards.ResumeLayout(false);
            this.panelTotalClients.ResumeLayout(false);
            this.panelTotalLoanTypes.ResumeLayout(false);
            this.panelTotalLoanAmount.ResumeLayout(false);
            this.panelTodaysCollection.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel panelActiveIndicator;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCards;
        private System.Windows.Forms.Panel panelTotalClients;
        private System.Windows.Forms.Label lblClientCount;
        private System.Windows.Forms.Label lblClientTitle;
        private System.Windows.Forms.Button btnLoanTypes;
        private System.Windows.Forms.Panel panelTotalLoanTypes;
        private System.Windows.Forms.Label lblLoanTypeCount;
        private System.Windows.Forms.Label lblLoanTypeTitle;
        private System.Windows.Forms.Button btnNewLoan;
        private System.Windows.Forms.Panel panelTotalLoanAmount;
        private System.Windows.Forms.Label lblTotalLoanAmount;
        private System.Windows.Forms.Label lblTotalLoanAmountTitle;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Panel panelTodaysCollection;
        private System.Windows.Forms.Label lblTodaysCollection;
        private System.Windows.Forms.Label lblTodaysCollectionTitle;
        private System.Windows.Forms.Button btnReports;
    }
}