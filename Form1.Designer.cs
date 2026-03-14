namespace tic_toc_tac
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
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            newGameToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            expToolStripMenuItem = new ToolStripMenuItem();
            A1 = new Button();
            A2 = new Button();
            A3 = new Button();
            B1 = new Button();
            B2 = new Button();
            B3 = new Button();
            C1 = new Button();
            C2 = new Button();
            C3 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(309, 46);
            label1.Name = "label1";
            label1.Size = new Size(245, 41);
            label1.TabIndex = 0;
            label1.Text = "TIC TAC TOE";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { optionsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(879, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newGameToolStripMenuItem, aboutToolStripMenuItem, expToolStripMenuItem });
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(92, 29);
            optionsToolStripMenuItem.Text = "Options";
            // 
            // newGameToolStripMenuItem
            // 
            newGameToolStripMenuItem.Name = "newGameToolStripMenuItem";
            newGameToolStripMenuItem.Size = new Size(270, 34);
            newGameToolStripMenuItem.Text = "New Game";
            newGameToolStripMenuItem.Click += newGameToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(270, 34);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // expToolStripMenuItem
            // 
            expToolStripMenuItem.Name = "expToolStripMenuItem";
            expToolStripMenuItem.Size = new Size(270, 34);
            expToolStripMenuItem.Text = "Exit";
            expToolStripMenuItem.Click += expToolStripMenuItem_Click;
            // 
            // A1
            // 
            A1.Location = new Point(290, 124);
            A1.Name = "A1";
            A1.Size = new Size(84, 78);
            A1.TabIndex = 2;
            A1.UseVisualStyleBackColor = true;
            A1.Click += button_click;
            // 
            // A2
            // 
            A2.Location = new Point(380, 124);
            A2.Name = "A2";
            A2.Size = new Size(84, 78);
            A2.TabIndex = 3;
            A2.UseVisualStyleBackColor = true;
            A2.Click += button_click;
            // 
            // A3
            // 
            A3.Location = new Point(470, 124);
            A3.Name = "A3";
            A3.Size = new Size(84, 78);
            A3.TabIndex = 4;
            A3.UseVisualStyleBackColor = true;
            A3.Click += button_click;
            // 
            // B1
            // 
            B1.Location = new Point(290, 208);
            B1.Name = "B1";
            B1.Size = new Size(84, 78);
            B1.TabIndex = 5;
            B1.UseVisualStyleBackColor = true;
            B1.Click += button_click;
            // 
            // B2
            // 
            B2.Location = new Point(380, 208);
            B2.Name = "B2";
            B2.Size = new Size(84, 78);
            B2.TabIndex = 6;
            B2.UseVisualStyleBackColor = true;
            B2.Click += button_click;
            // 
            // B3
            // 
            B3.Location = new Point(470, 208);
            B3.Name = "B3";
            B3.Size = new Size(84, 78);
            B3.TabIndex = 7;
            B3.UseVisualStyleBackColor = true;
            B3.Click += button_click;
            // 
            // C1
            // 
            C1.Location = new Point(290, 292);
            C1.Name = "C1";
            C1.Size = new Size(84, 78);
            C1.TabIndex = 8;
            C1.UseVisualStyleBackColor = true;
            C1.Click += button_click;
            // 
            // C2
            // 
            C2.Location = new Point(380, 292);
            C2.Name = "C2";
            C2.Size = new Size(84, 78);
            C2.TabIndex = 9;
            C2.UseVisualStyleBackColor = true;
            C2.Click += button_click;
            // 
            // C3
            // 
            C3.Location = new Point(470, 292);
            C3.Name = "C3";
            C3.Size = new Size(84, 78);
            C3.TabIndex = 10;
            C3.UseVisualStyleBackColor = true;
            C3.Click += button_click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(879, 450);
            Controls.Add(C3);
            Controls.Add(C2);
            Controls.Add(C1);
            Controls.Add(B3);
            Controls.Add(B2);
            Controls.Add(B1);
            Controls.Add(A3);
            Controls.Add(A2);
            Controls.Add(A1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem newGameToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem expToolStripMenuItem;
        private Button A1;
        private Button A2;
        private Button A3;
        private Button B1;
        private Button B2;
        private Button B3;
        private Button C1;
        private Button C2;
        private Button C3;
    }
}
