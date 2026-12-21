namespace MovingCoinGame
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ExitBtn = new System.Windows.Forms.Button();
            this.RestartBtn = new System.Windows.Forms.Button();
            this.UserScoresBtn = new System.Windows.Forms.Button();
            this.WelcomeLbl = new System.Windows.Forms.Label();
            this.EnterNameLbl = new System.Windows.Forms.Label();
            this.UserNameTxtBx = new System.Windows.Forms.TextBox();
            this.StartBtn = new System.Windows.Forms.Button();
            this.UsersLb = new System.Windows.Forms.ListBox();
            this.RulesLbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.winlbl = new System.Windows.Forms.Label();
            this.wintrieslbl = new System.Windows.Forms.Label();
            this.Closescoresbtn = new System.Windows.Forms.Button();
            this.playerspb = new System.Windows.Forms.PictureBox();
            this.starpb = new System.Windows.Forms.PictureBox();
            this.Pb9 = new System.Windows.Forms.PictureBox();
            this.Pb8 = new System.Windows.Forms.PictureBox();
            this.Pb7 = new System.Windows.Forms.PictureBox();
            this.Pb6 = new System.Windows.Forms.PictureBox();
            this.Pb5 = new System.Windows.Forms.PictureBox();
            this.Pb4 = new System.Windows.Forms.PictureBox();
            this.Pb3 = new System.Windows.Forms.PictureBox();
            this.Pb2 = new System.Windows.Forms.PictureBox();
            this.Pb1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.playerspb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.starpb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).BeginInit();
            this.SuspendLayout();
            // 
            // ExitBtn
            // 
            this.ExitBtn.BackColor = System.Drawing.Color.Pink;
            this.ExitBtn.Font = new System.Drawing.Font("Kristen ITC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitBtn.Location = new System.Drawing.Point(719, 375);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Size = new System.Drawing.Size(102, 63);
            this.ExitBtn.TabIndex = 10;
            this.ExitBtn.Text = "&Exit";
            this.ExitBtn.UseVisualStyleBackColor = false;
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            // 
            // RestartBtn
            // 
            this.RestartBtn.BackColor = System.Drawing.Color.Pink;
            this.RestartBtn.Font = new System.Drawing.Font("Kristen ITC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RestartBtn.Location = new System.Drawing.Point(136, 375);
            this.RestartBtn.Name = "RestartBtn";
            this.RestartBtn.Size = new System.Drawing.Size(102, 63);
            this.RestartBtn.TabIndex = 11;
            this.RestartBtn.Text = "&Restart";
            this.RestartBtn.UseVisualStyleBackColor = false;
            this.RestartBtn.Click += new System.EventHandler(this.RestartBtn_Click);
            // 
            // UserScoresBtn
            // 
            this.UserScoresBtn.BackColor = System.Drawing.Color.Pink;
            this.UserScoresBtn.Font = new System.Drawing.Font("Kristen ITC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserScoresBtn.Location = new System.Drawing.Point(408, 370);
            this.UserScoresBtn.Name = "UserScoresBtn";
            this.UserScoresBtn.Size = new System.Drawing.Size(102, 73);
            this.UserScoresBtn.TabIndex = 12;
            this.UserScoresBtn.Text = "&Display user scores";
            this.UserScoresBtn.UseVisualStyleBackColor = false;
            this.UserScoresBtn.Click += new System.EventHandler(this.UserScoresBtn_Click);
            // 
            // WelcomeLbl
            // 
            this.WelcomeLbl.AutoSize = true;
            this.WelcomeLbl.Font = new System.Drawing.Font("Kristen ITC", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WelcomeLbl.Location = new System.Drawing.Point(150, 74);
            this.WelcomeLbl.Name = "WelcomeLbl";
            this.WelcomeLbl.Size = new System.Drawing.Size(619, 44);
            this.WelcomeLbl.TabIndex = 13;
            this.WelcomeLbl.Text = "Welcome to the Moving Coin Game!";
            // 
            // EnterNameLbl
            // 
            this.EnterNameLbl.AutoSize = true;
            this.EnterNameLbl.Font = new System.Drawing.Font("Kristen ITC", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnterNameLbl.Location = new System.Drawing.Point(227, 128);
            this.EnterNameLbl.Name = "EnterNameLbl";
            this.EnterNameLbl.Size = new System.Drawing.Size(232, 27);
            this.EnterNameLbl.TabIndex = 14;
            this.EnterNameLbl.Text = "Please enter your name:";
            // 
            // UserNameTxtBx
            // 
            this.UserNameTxtBx.Font = new System.Drawing.Font("Lucida Sans Typewriter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserNameTxtBx.Location = new System.Drawing.Point(476, 128);
            this.UserNameTxtBx.Name = "UserNameTxtBx";
            this.UserNameTxtBx.Size = new System.Drawing.Size(166, 26);
            this.UserNameTxtBx.TabIndex = 15;
            // 
            // StartBtn
            // 
            this.StartBtn.BackColor = System.Drawing.Color.Pink;
            this.StartBtn.Font = new System.Drawing.Font("Kristen ITC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartBtn.Location = new System.Drawing.Point(408, 375);
            this.StartBtn.Margin = new System.Windows.Forms.Padding(2);
            this.StartBtn.Name = "StartBtn";
            this.StartBtn.Size = new System.Drawing.Size(102, 63);
            this.StartBtn.TabIndex = 16;
            this.StartBtn.Text = "&Start";
            this.StartBtn.UseVisualStyleBackColor = false;
            this.StartBtn.Click += new System.EventHandler(this.StartBtn_Click);
            // 
            // UsersLb
            // 
            this.UsersLb.Font = new System.Drawing.Font("Lucida Sans", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UsersLb.FormattingEnabled = true;
            this.UsersLb.ItemHeight = 22;
            this.UsersLb.Location = new System.Drawing.Point(384, 37);
            this.UsersLb.Name = "UsersLb";
            this.UsersLb.Size = new System.Drawing.Size(151, 136);
            this.UsersLb.TabIndex = 17;
            // 
            // RulesLbl
            // 
            this.RulesLbl.AutoSize = true;
            this.RulesLbl.Font = new System.Drawing.Font("Lucida Sans Typewriter", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RulesLbl.Location = new System.Drawing.Point(154, 190);
            this.RulesLbl.Name = "RulesLbl";
            this.RulesLbl.Size = new System.Drawing.Size(626, 132);
            this.RulesLbl.TabIndex = 18;
            this.RulesLbl.Text = resources.GetString("RulesLbl.Text");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(214, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 20;
            // 
            // winlbl
            // 
            this.winlbl.AutoSize = true;
            this.winlbl.Font = new System.Drawing.Font("Kristen ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.winlbl.Location = new System.Drawing.Point(47, 59);
            this.winlbl.Name = "winlbl";
            this.winlbl.Size = new System.Drawing.Size(653, 40);
            this.winlbl.TabIndex = 21;
            this.winlbl.Text = "Congrats! You won the moving coin game!!";
            // 
            // wintrieslbl
            // 
            this.wintrieslbl.AutoSize = true;
            this.wintrieslbl.Font = new System.Drawing.Font("Kristen ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wintrieslbl.Location = new System.Drawing.Point(345, 99);
            this.wintrieslbl.Name = "wintrieslbl";
            this.wintrieslbl.Size = new System.Drawing.Size(104, 40);
            this.wintrieslbl.TabIndex = 23;
            this.wintrieslbl.Text = "label2";
            // 
            // Closescoresbtn
            // 
            this.Closescoresbtn.BackColor = System.Drawing.Color.Pink;
            this.Closescoresbtn.Font = new System.Drawing.Font("Kristen ITC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Closescoresbtn.Location = new System.Drawing.Point(545, 128);
            this.Closescoresbtn.Name = "Closescoresbtn";
            this.Closescoresbtn.Size = new System.Drawing.Size(95, 45);
            this.Closescoresbtn.TabIndex = 24;
            this.Closescoresbtn.Text = "&Close";
            this.Closescoresbtn.UseVisualStyleBackColor = false;
            this.Closescoresbtn.Click += new System.EventHandler(this.Closescores_Click);
            // 
            // playerspb
            // 
            this.playerspb.Image = global::MovingCoinGame.Properties.Resources.peoplestar;
            this.playerspb.Location = new System.Drawing.Point(146, 48);
            this.playerspb.Name = "playerspb";
            this.playerspb.Size = new System.Drawing.Size(196, 114);
            this.playerspb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.playerspb.TabIndex = 25;
            this.playerspb.TabStop = false;
            // 
            // starpb
            // 
            this.starpb.Image = global::MovingCoinGame.Properties.Resources.winstar;
            this.starpb.Location = new System.Drawing.Point(745, 59);
            this.starpb.Name = "starpb";
            this.starpb.Size = new System.Drawing.Size(111, 117);
            this.starpb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.starpb.TabIndex = 22;
            this.starpb.TabStop = false;
            // 
            // Pb9
            // 
            this.Pb9.Image = global::MovingCoinGame.Properties.Resources.dime;
            this.Pb9.Location = new System.Drawing.Point(820, 197);
            this.Pb9.Name = "Pb9";
            this.Pb9.Size = new System.Drawing.Size(82, 82);
            this.Pb9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb9.TabIndex = 8;
            this.Pb9.TabStop = false;
            this.Pb9.Click += new System.EventHandler(this.Pb9_Click);
            // 
            // Pb8
            // 
            this.Pb8.Image = global::MovingCoinGame.Properties.Resources.dime;
            this.Pb8.Location = new System.Drawing.Point(719, 197);
            this.Pb8.Name = "Pb8";
            this.Pb8.Size = new System.Drawing.Size(82, 82);
            this.Pb8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb8.TabIndex = 7;
            this.Pb8.TabStop = false;
            this.Pb8.Click += new System.EventHandler(this.Pb8_Click);
            // 
            // Pb7
            // 
            this.Pb7.Image = global::MovingCoinGame.Properties.Resources.dime;
            this.Pb7.Location = new System.Drawing.Point(618, 197);
            this.Pb7.Name = "Pb7";
            this.Pb7.Size = new System.Drawing.Size(82, 82);
            this.Pb7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb7.TabIndex = 6;
            this.Pb7.TabStop = false;
            this.Pb7.Click += new System.EventHandler(this.Pb7_Click);
            // 
            // Pb6
            // 
            this.Pb6.Image = global::MovingCoinGame.Properties.Resources.dime;
            this.Pb6.Location = new System.Drawing.Point(517, 197);
            this.Pb6.Name = "Pb6";
            this.Pb6.Size = new System.Drawing.Size(82, 82);
            this.Pb6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb6.TabIndex = 5;
            this.Pb6.TabStop = false;
            this.Pb6.Click += new System.EventHandler(this.Pb6_Click);
            // 
            // Pb5
            // 
            this.Pb5.Image = global::MovingCoinGame.Properties.Resources.whitesquare;
            this.Pb5.Location = new System.Drawing.Point(416, 197);
            this.Pb5.Name = "Pb5";
            this.Pb5.Size = new System.Drawing.Size(82, 82);
            this.Pb5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb5.TabIndex = 4;
            this.Pb5.TabStop = false;
            this.Pb5.Click += new System.EventHandler(this.Pb5_Click);
            // 
            // Pb4
            // 
            this.Pb4.Image = global::MovingCoinGame.Properties.Resources.nickel;
            this.Pb4.Location = new System.Drawing.Point(315, 197);
            this.Pb4.Name = "Pb4";
            this.Pb4.Size = new System.Drawing.Size(82, 82);
            this.Pb4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb4.TabIndex = 3;
            this.Pb4.TabStop = false;
            this.Pb4.Click += new System.EventHandler(this.Pb4_Click);
            // 
            // Pb3
            // 
            this.Pb3.Image = global::MovingCoinGame.Properties.Resources.nickel;
            this.Pb3.Location = new System.Drawing.Point(214, 197);
            this.Pb3.Name = "Pb3";
            this.Pb3.Size = new System.Drawing.Size(82, 82);
            this.Pb3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb3.TabIndex = 2;
            this.Pb3.TabStop = false;
            this.Pb3.Click += new System.EventHandler(this.Pb3_Click);
            // 
            // Pb2
            // 
            this.Pb2.Image = global::MovingCoinGame.Properties.Resources.nickel;
            this.Pb2.Location = new System.Drawing.Point(113, 197);
            this.Pb2.Name = "Pb2";
            this.Pb2.Size = new System.Drawing.Size(82, 82);
            this.Pb2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb2.TabIndex = 1;
            this.Pb2.TabStop = false;
            this.Pb2.Click += new System.EventHandler(this.Pb2_Click);
            // 
            // Pb1
            // 
            this.Pb1.Image = global::MovingCoinGame.Properties.Resources.nickel;
            this.Pb1.Location = new System.Drawing.Point(12, 197);
            this.Pb1.Name = "Pb1";
            this.Pb1.Size = new System.Drawing.Size(82, 82);
            this.Pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb1.TabIndex = 0;
            this.Pb1.TabStop = false;
            this.Pb1.Click += new System.EventHandler(this.Pb1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(918, 465);
            this.Controls.Add(this.playerspb);
            this.Controls.Add(this.Closescoresbtn);
            this.Controls.Add(this.wintrieslbl);
            this.Controls.Add(this.starpb);
            this.Controls.Add(this.winlbl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RulesLbl);
            this.Controls.Add(this.UsersLb);
            this.Controls.Add(this.StartBtn);
            this.Controls.Add(this.UserNameTxtBx);
            this.Controls.Add(this.EnterNameLbl);
            this.Controls.Add(this.WelcomeLbl);
            this.Controls.Add(this.UserScoresBtn);
            this.Controls.Add(this.RestartBtn);
            this.Controls.Add(this.ExitBtn);
            this.Controls.Add(this.Pb9);
            this.Controls.Add(this.Pb8);
            this.Controls.Add(this.Pb7);
            this.Controls.Add(this.Pb6);
            this.Controls.Add(this.Pb5);
            this.Controls.Add(this.Pb4);
            this.Controls.Add(this.Pb3);
            this.Controls.Add(this.Pb2);
            this.Controls.Add(this.Pb1);
            this.Name = "Form1";
            this.Text = "Moving Coin Game";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.playerspb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.starpb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pb1;
        private System.Windows.Forms.PictureBox Pb2;
        private System.Windows.Forms.PictureBox Pb3;
        private System.Windows.Forms.PictureBox Pb4;
        private System.Windows.Forms.PictureBox Pb5;
        private System.Windows.Forms.PictureBox Pb6;
        private System.Windows.Forms.PictureBox Pb7;
        private System.Windows.Forms.PictureBox Pb8;
        private System.Windows.Forms.PictureBox Pb9;
        private System.Windows.Forms.Button ExitBtn;
        private System.Windows.Forms.Button RestartBtn;
        private System.Windows.Forms.Button UserScoresBtn;
        private System.Windows.Forms.Label WelcomeLbl;
        private System.Windows.Forms.Label EnterNameLbl;
        private System.Windows.Forms.TextBox UserNameTxtBx;
        private System.Windows.Forms.Button StartBtn;
        private System.Windows.Forms.ListBox UsersLb;
        private System.Windows.Forms.Label RulesLbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label winlbl;
        private System.Windows.Forms.PictureBox starpb;
        private System.Windows.Forms.Label wintrieslbl;
        private System.Windows.Forms.Button Closescoresbtn;
        private System.Windows.Forms.PictureBox playerspb;
    }
}

