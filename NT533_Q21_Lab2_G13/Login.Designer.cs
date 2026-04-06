namespace NT533_Q21_Lab2_G13
{
    partial class Login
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
            L_Name = new Label();
            L_Pass = new Label();
            TB_Name = new TextBox();
            TB_Pass = new TextBox();
            B_Login = new Button();
            SuspendLayout();
            // 
            // L_Name
            // 
            L_Name.AutoSize = true;
            L_Name.Font = new Font("Segoe UI", 20F);
            L_Name.Location = new Point(71, 121);
            L_Name.Name = "L_Name";
            L_Name.Size = new Size(192, 46);
            L_Name.TabIndex = 1;
            L_Name.Text = "User Name:";
            // 
            // L_Pass
            // 
            L_Pass.AutoSize = true;
            L_Pass.Font = new Font("Segoe UI", 20F);
            L_Pass.Location = new Point(71, 196);
            L_Pass.Name = "L_Pass";
            L_Pass.Size = new Size(167, 46);
            L_Pass.TabIndex = 2;
            L_Pass.Text = "Password:";
            // 
            // TB_Name
            // 
            TB_Name.Font = new Font("Segoe UI", 15F);
            TB_Name.Location = new Point(295, 130);
            TB_Name.Name = "TB_Name";
            TB_Name.Size = new Size(353, 41);
            TB_Name.TabIndex = 3;
            // 
            // TB_Pass
            // 
            TB_Pass.Font = new Font("Segoe UI", 15F);
            TB_Pass.Location = new Point(295, 205);
            TB_Pass.Name = "TB_Pass";
            TB_Pass.PasswordChar = '*';
            TB_Pass.Size = new Size(353, 41);
            TB_Pass.TabIndex = 4;
            // 
            // B_Login
            // 
            B_Login.Location = new Point(350, 292);
            B_Login.Name = "B_Login";
            B_Login.Size = new Size(194, 60);
            B_Login.TabIndex = 5;
            B_Login.Text = "Đăng nhập";
            B_Login.UseVisualStyleBackColor = true;
            B_Login.Click += B_Login_Click_1;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(B_Login);
            Controls.Add(TB_Pass);
            Controls.Add(TB_Name);
            Controls.Add(L_Pass);
            Controls.Add(L_Name);
            Name = "Login";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label L_OS;
        private System.Windows.Forms.TextBox TB_Name;
        private System.Windows.Forms.TextBox TB_Pass;
        private System.Windows.Forms.Label L_Name;
        private System.Windows.Forms.Label L_Pass;
        private System.Windows.Forms.Button B_Login;
        private System.Windows.Forms.Panel P_L_OS;
        private System.Windows.Forms.Panel P_B_Login;
        private System.Windows.Forms.Panel P_TB_LB_Login;
    }
}
