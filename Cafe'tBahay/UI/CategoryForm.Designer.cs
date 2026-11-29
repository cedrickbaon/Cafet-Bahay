using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class CategoryForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeader = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(17, 24, 39);
            lblHeader.Location = new Point(22, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(176, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Add New Category";

            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(100, 116, 139);
            lblName.Location = new Point(22, 56);
            lblName.Name = "lblName";
            lblName.Size = new Size(106, 13);
            lblName.TabIndex = 1;
            lblName.Text = "CATEGORY NAME *";

            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.Location = new Point(22, 75);
            txtName.MaxLength = 20;
            txtName.Name = "txtName";
            txtName.Size = new Size(246, 26);
            txtName.TabIndex = 2;

            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(278, 56);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 13);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "STATUS *";

            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 9.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.Location = new Point(278, 75);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(120, 26);
            cmbStatus.TabIndex = 4;

            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblDescription.Location = new Point(22, 112);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(80, 13);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "DESCRIPTION";

            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(22, 131);
            txtDescription.MaxLength = 20;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(376, 26);
            txtDescription.TabIndex = 6;

            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(100, 116, 139);
            lblNotes.Location = new Point(22, 168);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(165, 13);
            lblNotes.TabIndex = 7;
            lblNotes.Text = "NOTES / REMARKS (OPT.)";

            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 9.5F);
            txtNotes.Location = new Point(22, 187);
            txtNotes.MaxLength = 20;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(376, 26);
            txtNotes.TabIndex = 8;

            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(27, 36, 48);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(196, 286);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(115, 34);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save Category";
            btnSave.UseVisualStyleBackColor = false;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(17, 24, 39);
            btnCancel.Location = new Point(318, 286);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 34);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // CategoryForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 345);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "CategoryForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeader;
        private Label lblName;
        private TextBox txtName;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}