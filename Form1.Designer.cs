
namespace StudentManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cboGioTinh = new System.Windows.Forms.ComboBox();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
  
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(17, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(57, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Họ và tên:";

            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(24, 43);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(50, 13);
            this.lblGender.TabIndex = 2;
            this.lblGender.Text = "Giới tính:";

            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(226, 42);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(28, 13);
            this.lblClass.TabIndex = 4;
            this.lblClass.Text = "Lớp:";

            this.txtName.Location = new System.Drawing.Point(80, 9);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 20);
            this.txtName.TabIndex = 1;

            this.cboGioTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioTinh.Location = new System.Drawing.Point(80, 39);
            this.cboGioTinh.Name = "cboGioTinh";
            this.cboGioTinh.Size = new System.Drawing.Size(120, 21);
            this.cboGioTinh.TabIndex = 3;
 
            this.txtClass.Location = new System.Drawing.Point(260, 39);
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(140, 20);
            this.txtClass.TabIndex = 5;

            this.btnAdd.Location = new System.Drawing.Point(420, 8);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 25);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
     
            this.btnUpdate.Location = new System.Drawing.Point(420, 37);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 25);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(540, 39);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 25);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
           
            this.btnSearch.Location = new System.Drawing.Point(540, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 25);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvStudents.Location = new System.Drawing.Point(12, 80);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(628, 289);
            this.dgvStudents.TabIndex = 0;
  
            this.panelTop.Controls.Add(this.lblName);
            this.panelTop.Controls.Add(this.txtName);
            this.panelTop.Controls.Add(this.lblGender);
            this.panelTop.Controls.Add(this.cboGioTinh);
            this.panelTop.Controls.Add(this.lblClass);
            this.panelTop.Controls.Add(this.txtClass);
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Controls.Add(this.btnUpdate);
            this.panelTop.Controls.Add(this.btnDelete);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(656, 120);
            this.panelTop.TabIndex = 1;
  
            this.ClientSize = new System.Drawing.Size(656, 379);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.panelTop);
            this.Name = "Form1";
            this.Text = "Student Manager";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cboGioTinh;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Panel panelTop;
    }
}
