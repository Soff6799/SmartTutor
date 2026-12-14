using System.Drawing;
using System.Windows.Forms;

namespace TutorApp.Form
{
    partial class RejectReasonForm
    {
        /// <summary>
        /// Required designer variable
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false</param>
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
        /// the contents of this method with the code editor
        /// </summary>
        private void InitializeComponent()
        {
            lblReason = new Label();
            txtReason = new TextBox();
            btnConfirm = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(15, 15);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(70, 20);
            lblReason.Text = "Причина:";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(15, 40);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.ScrollBars = ScrollBars.Vertical;
            txtReason.Size = new Size(360, 100);
            txtReason.TabIndex = 1;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(244, 67, 54);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(15, 155);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(170, 35);
            btnConfirm.TabIndex = 2;
            btnConfirm.Text = "Подтвердить отказ";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(205, 155);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(170, 35);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // RejectReasonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 210);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(txtReason);
            Controls.Add(lblReason);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RejectReasonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Укажите причину отказа";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReason;
        private TextBox txtReason;
        private Button btnConfirm;
        private Button btnCancel;
    }
}