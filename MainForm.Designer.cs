namespace mssa_3._4
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtRoastLevel;
        private System.Windows.Forms.CheckBox chkIsDecaf;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblRoastLevel;
        private System.Windows.Forms.Label lblIsDecaf;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtRoastLevel = new System.Windows.Forms.TextBox();
            this.chkIsDecaf = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblRoastLevel = new System.Windows.Forms.Label();
            this.lblIsDecaf = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Size = new System.Drawing.Size(560, 200);
            this.dataGridView1.TabIndex = 0;

            // lblName
            this.lblName.Location = new System.Drawing.Point(12, 220);
            this.lblName.Size = new System.Drawing.Size(80, 23);
            this.lblName.Text = "Name:";

            // txtName
            this.txtName.Location = new System.Drawing.Point(100, 220);
            this.txtName.Size = new System.Drawing.Size(120, 23);

            // lblSize
            this.lblSize.Location = new System.Drawing.Point(12, 250);
            this.lblSize.Size = new System.Drawing.Size(80, 23);
            this.lblSize.Text = "Size:";

            // txtSize
            this.txtSize.Location = new System.Drawing.Point(100, 250);
            this.txtSize.Size = new System.Drawing.Size(120, 23);

            // lblPrice
            this.lblPrice.Location = new System.Drawing.Point(12, 280);
            this.lblPrice.Size = new System.Drawing.Size(80, 23);
            this.lblPrice.Text = "Price:";

            // txtPrice
            this.txtPrice.Location = new System.Drawing.Point(100, 280);
            this.txtPrice.Size = new System.Drawing.Size(120, 23);

            // lblRoastLevel
            this.lblRoastLevel.Location = new System.Drawing.Point(250, 220);
            this.lblRoastLevel.Size = new System.Drawing.Size(80, 23);
            this.lblRoastLevel.Text = "Roast Level:";

            // txtRoastLevel
            this.txtRoastLevel.Location = new System.Drawing.Point(340, 220);
            this.txtRoastLevel.Size = new System.Drawing.Size(120, 23);

            // lblIsDecaf
            this.lblIsDecaf.Location = new System.Drawing.Point(250, 250);
            this.lblIsDecaf.Size = new System.Drawing.Size(80, 23);
            this.lblIsDecaf.Text = "Decaf:";

            // chkIsDecaf
            this.chkIsDecaf.Location = new System.Drawing.Point(340, 250);
            this.chkIsDecaf.Size = new System.Drawing.Size(20, 23);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(250, 280);
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(360, 280);
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(584, 331);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblRoastLevel);
            this.Controls.Add(this.txtRoastLevel);
            this.Controls.Add(this.lblIsDecaf);
            this.Controls.Add(this.chkIsDecaf);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Name = "MainForm";
            this.Text = "Coffee List";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}