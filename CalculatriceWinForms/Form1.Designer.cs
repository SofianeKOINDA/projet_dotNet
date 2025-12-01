namespace CalculatriceWinForms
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
            textBoxDisplay = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnEqual = new Button();
            btnDot = new Button();
            btn0 = new Button();
            btnPlus = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnMinus = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnMul = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnDiv = new Button();
            btnPercent = new Button();
            btnPar = new Button();
            btnClear = new Button();
            btnBack = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxDisplay
            // 
            textBoxDisplay.BorderStyle = BorderStyle.FixedSingle;
            textBoxDisplay.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxDisplay.Location = new Point(178, 28);
            textBoxDisplay.Name = "textBoxDisplay";
            textBoxDisplay.ReadOnly = true;
            textBoxDisplay.Size = new Size(500, 50);
            textBoxDisplay.TabIndex = 0;
            textBoxDisplay.TextAlign = HorizontalAlignment.Right;
            textBoxDisplay.TextChanged += textBoxDisplay_TextChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.21875F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.78125F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            tableLayoutPanel1.Controls.Add(btnEqual, 3, 4);
            tableLayoutPanel1.Controls.Add(btnDot, 2, 4);
            tableLayoutPanel1.Controls.Add(btn0, 1, 4);
            tableLayoutPanel1.Controls.Add(btnPlus, 3, 3);
            tableLayoutPanel1.Controls.Add(btn3, 2, 3);
            tableLayoutPanel1.Controls.Add(btn2, 1, 3);
            tableLayoutPanel1.Controls.Add(btn1, 0, 3);
            tableLayoutPanel1.Controls.Add(btnMinus, 3, 2);
            tableLayoutPanel1.Controls.Add(btn6, 2, 2);
            tableLayoutPanel1.Controls.Add(btn5, 1, 2);
            tableLayoutPanel1.Controls.Add(btn4, 0, 2);
            tableLayoutPanel1.Controls.Add(btnMul, 3, 1);
            tableLayoutPanel1.Controls.Add(btn9, 2, 1);
            tableLayoutPanel1.Controls.Add(btn8, 1, 1);
            tableLayoutPanel1.Controls.Add(btn7, 0, 1);
            tableLayoutPanel1.Controls.Add(btnDiv, 3, 0);
            tableLayoutPanel1.Controls.Add(btnPercent, 2, 0);
            tableLayoutPanel1.Controls.Add(btnPar, 1, 0);
            tableLayoutPanel1.Controls.Add(btnClear, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBack, 0, 4);
            tableLayoutPanel1.Location = new Point(178, 84);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.75F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 51.25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.Size = new Size(500, 215);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // btnEqual
            // 
            btnEqual.Location = new Point(384, 172);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(113, 40);
            btnEqual.TabIndex = 19;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = true;
            btnEqual.Click += Equal_Click;
            // 
            // btnDot
            // 
            btnDot.Location = new Point(259, 172);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(119, 40);
            btnDot.TabIndex = 18;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = true;
            btnDot.Click += Digit_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(129, 172);
            btn0.Name = "btn0";
            btn0.Size = new Size(122, 40);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Digit_Click;
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(384, 130);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(113, 36);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += Operator_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(259, 130);
            btn3.Name = "btn3";
            btn3.Size = new Size(119, 36);
            btn3.TabIndex = 14;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Digit_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(129, 130);
            btn2.Name = "btn2";
            btn2.Size = new Size(122, 36);
            btn2.TabIndex = 13;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Digit_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(3, 130);
            btn1.Name = "btn1";
            btn1.Size = new Size(120, 36);
            btn1.TabIndex = 12;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Digit_Click;
            // 
            // btnMinus
            // 
            btnMinus.Location = new Point(384, 83);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(113, 41);
            btnMinus.TabIndex = 11;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += Operator_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(259, 83);
            btn6.Name = "btn6";
            btn6.Size = new Size(119, 41);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Digit_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(129, 83);
            btn5.Name = "btn5";
            btn5.Size = new Size(122, 41);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Digit_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(3, 83);
            btn4.Name = "btn4";
            btn4.Size = new Size(120, 41);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Digit_Click;
            // 
            // btnMul
            // 
            btnMul.Location = new Point(384, 42);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(113, 35);
            btnMul.TabIndex = 7;
            btnMul.Text = "x";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += Operator_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(259, 42);
            btn9.Name = "btn9";
            btn9.Size = new Size(119, 35);
            btn9.TabIndex = 6;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Digit_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(129, 42);
            btn8.Name = "btn8";
            btn8.Size = new Size(122, 35);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Digit_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(3, 42);
            btn7.Name = "btn7";
            btn7.Size = new Size(120, 35);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Digit_Click;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(384, 3);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(113, 33);
            btnDiv.TabIndex = 3;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += Operator_Click;
            // 
            // btnPercent
            // 
            btnPercent.Location = new Point(259, 3);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(119, 33);
            btnPercent.TabIndex = 2;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            btnPercent.Click += Percent_Click;
            // 
            // btnPar
            // 
            btnPar.Location = new Point(129, 3);
            btnPar.Name = "btnPar";
            btnPar.Size = new Size(122, 33);
            btnPar.TabIndex = 1;
            btnPar.Text = "( )";
            btnPar.UseVisualStyleBackColor = true;
            btnPar.Click += Prenthesis_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(3, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 33);
            btnClear.TabIndex = 0;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += Clear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(3, 172);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 40);
            btnBack.TabIndex = 16;
            btnBack.Text = "←";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += Backspace_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textBoxDisplay);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxDisplay;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnEqual;
        private Button btnDot;
        private Button btn0;
        private Button btnBack;
        private Button btnPlus;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnMinus;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnMul;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnDiv;
        private Button btnPercent;
        private Button btnPar;
        private Button btnClear;
    }
}
