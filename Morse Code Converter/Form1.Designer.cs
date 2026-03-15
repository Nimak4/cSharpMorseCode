namespace Morse_Code_Converter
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
            buttonConvert = new Button();
            buttonExit = new Button();
            label1 = new Label();
            textBoxMorseInput = new TextBox();
            label2 = new Label();
            labelMorseOutput = new Label();
            SuspendLayout();
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new Point(67, 296);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new Size(75, 23);
            buttonConvert.TabIndex = 0;
            buttonConvert.Text = "Convert";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(158, 296);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(75, 23);
            buttonExit.TabIndex = 1;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 25);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 2;
            label1.Text = "Enter a string";
            // 
            // textBoxMorseInput
            // 
            textBoxMorseInput.Location = new Point(11, 43);
            textBoxMorseInput.Name = "textBoxMorseInput";
            textBoxMorseInput.Size = new Size(273, 23);
            textBoxMorseInput.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(116, 75);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 4;
            label2.Text = "Morse Code";
            // 
            // labelMorseOutput
            // 
            labelMorseOutput.BorderStyle = BorderStyle.Fixed3D;
            labelMorseOutput.Font = new Font("Segoe UI", 12F);
            labelMorseOutput.Location = new Point(12, 93);
            labelMorseOutput.Name = "labelMorseOutput";
            labelMorseOutput.Size = new Size(273, 198);
            labelMorseOutput.TabIndex = 5;
            labelMorseOutput.Text = "Morse code output here!";
            labelMorseOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(296, 338);
            Controls.Add(labelMorseOutput);
            Controls.Add(label2);
            Controls.Add(textBoxMorseInput);
            Controls.Add(label1);
            Controls.Add(buttonExit);
            Controls.Add(buttonConvert);
            Name = "Form1";
            Text = "Morse Code Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonConvert;
        private Button buttonExit;
        private Label label1;
        private TextBox textBoxMorseInput;
        private Label label2;
        private Label labelMorseOutput;
    }
}
