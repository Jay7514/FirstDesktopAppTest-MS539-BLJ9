namespace MS539_Landrau__FirstDesktopAppTest
{
    partial class FormHello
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
            ClickMe = new Button();
            SuspendLayout();
            // 
            // ClickMe
            // 
            ClickMe.Location = new Point(315, 82);
            ClickMe.Name = "ClickMe";
            ClickMe.Size = new Size(174, 102);
            ClickMe.TabIndex = 0;
            ClickMe.Text = "Click Me";
            ClickMe.UseVisualStyleBackColor = true;
            ClickMe.Click += this.ClickMe_Click;
            // 
            // FormHello
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ClickMe);
            Name = "FormHello";
            Text = "Test";
            ResumeLayout(false);
        }

        #endregion

        private Button ClickMe;
    }
}
