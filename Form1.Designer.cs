namespace CalculatorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.lblOperation = new System.Windows.Forms.Label();

            // Number buttons
            this.btn0 = CreateButton("0");
            this.btn1 = CreateButton("1");
            this.btn2 = CreateButton("2");
            this.btn3 = CreateButton("3");
            this.btn4 = CreateButton("4");
            this.btn5 = CreateButton("5");
            this.btn6 = CreateButton("6");
            this.btn7 = CreateButton("7");
            this.btn8 = CreateButton("8");
            this.btn9 = CreateButton("9");
            this.btnDot = CreateButton(".");

            // Operation buttons
            this.btnAdd = CreateOpButton("+");
            this.btnSubtract = CreateOpButton("-");
            this.btnMultiply = CreateOpButton("×");
            this.btnDivide = CreateOpButton("÷");
            this.btnEquals = CreateEqualButton("=");

            // Function buttons
            this.btnClear = CreateFuncButton("C");
            this.btnBackspace = CreateFuncButton("⌫");
            this.btnPlusMinus = CreateFuncButton("+/-");
            this.btnPercent = CreateFuncButton("%");

            this.SuspendLayout();

            // ---- FORM ----
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(340, 530);
            this.MinimumSize = new System.Drawing.Size(340, 530);
            this.MaximumSize = new System.Drawing.Size(340, 530);
            this.BackColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // ---- LABEL (operation history) ----
            this.lblOperation.Location = new System.Drawing.Point(10, 10);
            this.lblOperation.Size = new System.Drawing.Size(305, 25);
            this.lblOperation.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.lblOperation.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblOperation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblOperation.Text = "";

            // ---- DISPLAY ----
            this.txtDisplay.Location = new System.Drawing.Point(10, 38);
            this.txtDisplay.Size = new System.Drawing.Size(305, 60);
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI Light", 32F, System.Drawing.FontStyle.Regular);
            this.txtDisplay.BackColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.txtDisplay.ForeColor = System.Drawing.Color.White;
            this.txtDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TabStop = false;

            // ---- LAYOUT ----
            int startY = 115;
            int btnW = 68, btnH = 65, gap = 5;
            int col0 = 10, col1 = 83, col2 = 156, col3 = 229;

            // Row 1: C, +/-, %, ÷
            Place(btnClear,     col0, startY, btnW, btnH);
            Place(btnPlusMinus, col1, startY, btnW, btnH);
            Place(btnPercent,   col2, startY, btnW, btnH);
            Place(btnDivide,    col3, startY, btnW, btnH);

            // Row 2: 7, 8, 9, ×
            Place(btn7,        col0, startY + (btnH+gap)*1, btnW, btnH);
            Place(btn8,        col1, startY + (btnH+gap)*1, btnW, btnH);
            Place(btn9,        col2, startY + (btnH+gap)*1, btnW, btnH);
            Place(btnMultiply, col3, startY + (btnH+gap)*1, btnW, btnH);

            // Row 3: 4, 5, 6, -
            Place(btn4,        col0, startY + (btnH+gap)*2, btnW, btnH);
            Place(btn5,        col1, startY + (btnH+gap)*2, btnW, btnH);
            Place(btn6,        col2, startY + (btnH+gap)*2, btnW, btnH);
            Place(btnSubtract, col3, startY + (btnH+gap)*2, btnW, btnH);

            // Row 4: 1, 2, 3, +
            Place(btn1,    col0, startY + (btnH+gap)*3, btnW, btnH);
            Place(btn2,    col1, startY + (btnH+gap)*3, btnW, btnH);
            Place(btn3,    col2, startY + (btnH+gap)*3, btnW, btnH);
            Place(btnAdd,  col3, startY + (btnH+gap)*3, btnW, btnH);

            // Row 5: ⌫, 0, ., =
            Place(btnBackspace, col0, startY + (btnH+gap)*4, btnW, btnH);
            Place(btn0,         col1, startY + (btnH+gap)*4, btnW, btnH);
            Place(btnDot,       col2, startY + (btnH+gap)*4, btnW, btnH);
            Place(btnEquals,    col3, startY + (btnH+gap)*4, btnW, btnH);

            // ---- WIRE EVENTS ----
            btn0.Click += btnNumber_Click;
            btn1.Click += btnNumber_Click;
            btn2.Click += btnNumber_Click;
            btn3.Click += btnNumber_Click;
            btn4.Click += btnNumber_Click;
            btn5.Click += btnNumber_Click;
            btn6.Click += btnNumber_Click;
            btn7.Click += btnNumber_Click;
            btn8.Click += btnNumber_Click;
            btn9.Click += btnNumber_Click;
            btnDot.Click += btnNumber_Click;

            btnAdd.Click += btnOperation_Click;
            btnSubtract.Click += btnOperation_Click;
            btnMultiply.Click += btnOperation_Click;
            btnDivide.Click += btnOperation_Click;

            btnEquals.Click += btnEquals_Click;
            btnClear.Click += btnClear_Click;
            btnBackspace.Click += btnBackspace_Click;
            btnPlusMinus.Click += btnPlusMinus_Click;
            btnPercent.Click += btnPercent_Click;

            // ---- ADD CONTROLS ----
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblOperation, txtDisplay,
                btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9, btnDot,
                btnAdd, btnSubtract, btnMultiply, btnDivide, btnEquals,
                btnClear, btnBackspace, btnPlusMinus, btnPercent
            });

            this.ResumeLayout(false);
        }

        // ---- HELPER METHODS ----
        private void Place(System.Windows.Forms.Control c, int x, int y, int w, int h)
        {
            c.Location = new System.Drawing.Point(x, y);
            c.Size = new System.Drawing.Size(w, h);
        }

        private System.Windows.Forms.Button CreateButton(string text)
        {
            var btn = new System.Windows.Forms.Button();
            btn.Text = text;
            btn.Font = new System.Drawing.Font("Segoe UI", 18F);
            btn.ForeColor = System.Drawing.Color.White;
            btn.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 75, 75);
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 90, 90);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.TabStop = false;
            return btn;
        }

        private System.Windows.Forms.Button CreateOpButton(string text)
        {
            var btn = CreateButton(text);
            btn.BackColor = System.Drawing.Color.FromArgb(255, 149, 0);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 170, 50);
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(200, 120, 0);
            return btn;
        }

        private System.Windows.Forms.Button CreateEqualButton(string text)
        {
            var btn = CreateButton(text);
            btn.BackColor = System.Drawing.Color.FromArgb(255, 149, 0);
            btn.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 170, 50);
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(200, 120, 0);
            return btn;
        }

        private System.Windows.Forms.Button CreateFuncButton(string text)
        {
            var btn = CreateButton(text);
            btn.Font = new System.Drawing.Font("Segoe UI", 14F);
            btn.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            return btn;
        }

        // ---- CONTROLS ----
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Label lblOperation;
        private System.Windows.Forms.Button btn0, btn1, btn2, btn3, btn4, btn5;
        private System.Windows.Forms.Button btn6, btn7, btn8, btn9, btnDot;
        private System.Windows.Forms.Button btnAdd, btnSubtract, btnMultiply, btnDivide, btnEquals;
        private System.Windows.Forms.Button btnClear, btnBackspace, btnPlusMinus, btnPercent;
    }
}
