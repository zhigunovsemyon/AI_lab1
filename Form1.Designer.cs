namespace AI_lab1
{
    partial class Form1
    {
        /// <summary>
        /// Требуется переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent ()
	{
		components = new System.ComponentModel.Container();
		picState = new System.Windows.Forms.PictureBox();
		numericUpDown1 = new System.Windows.Forms.NumericUpDown();
		label1 = new System.Windows.Forms.Label();
		timer1 = new System.Windows.Forms.Timer(components);
		txtResults = new System.Windows.Forms.TextBox();
		comboSearchMethod = new System.Windows.Forms.ComboBox();
		btnSolve = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)picState).BeginInit();
		((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
		SuspendLayout();
		// 
		// picState
		// 
		picState.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		picState.BackColor = System.Drawing.Color.White;
		picState.Location = new System.Drawing.Point(14, 121);
		picState.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		picState.Name = "picState";
		picState.Size = new System.Drawing.Size(746, 533);
		picState.TabIndex = 1;
		picState.TabStop = false;
		picState.Paint += picState_Paint;
		// 
		// numericUpDown1
		// 
		numericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
		numericUpDown1.Location = new System.Drawing.Point(313, 76);
		numericUpDown1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		numericUpDown1.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
		numericUpDown1.Name = "numericUpDown1";
		numericUpDown1.Size = new System.Drawing.Size(59, 26);
		numericUpDown1.TabIndex = 6;
		// 
		// label1
		// 
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Liberation Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
		label1.Location = new System.Drawing.Point(235, 76);
		label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(70, 17);
		label1.TabIndex = 7;
		label1.Text = "Уровень";
		// 
		// timer1
		// 
		timer1.Interval = 1000;
		timer1.Tick += timer1_Tick;
		// 
		// txtResults
		// 
		txtResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtResults.BackColor = System.Drawing.Color.White;
		txtResults.Location = new System.Drawing.Point(14, 2);
		txtResults.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		txtResults.Multiline = true;
		txtResults.Name = "txtResults";
		txtResults.ReadOnly = true;
		txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		txtResults.Size = new System.Drawing.Size(745, 53);
		txtResults.TabIndex = 9;
		// 
		// comboSearchMethod
		// 
		comboSearchMethod.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		comboSearchMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		comboSearchMethod.DropDownWidth = 400;
		comboSearchMethod.Font = new System.Drawing.Font("Liberation Sans", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
		comboSearchMethod.FormattingEnabled = true;
		comboSearchMethod.Location = new System.Drawing.Point(380, 72);
		comboSearchMethod.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		comboSearchMethod.Name = "comboSearchMethod";
		comboSearchMethod.Size = new System.Drawing.Size(280, 25);
		comboSearchMethod.TabIndex = 10;
		// 
		// btnSolve
		// 
		btnSolve.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnSolve.BackColor = System.Drawing.Color.White;
		btnSolve.Font = new System.Drawing.Font("Liberation Sans", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
		btnSolve.Location = new System.Drawing.Point(670, 61);
		btnSolve.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		btnSolve.Name = "btnSolve";
		btnSolve.Size = new System.Drawing.Size(90, 47);
		btnSolve.TabIndex = 11;
		btnSolve.Text = "Найти";
		btnSolve.UseVisualStyleBackColor = false;
		btnSolve.Click += btnSolve_Click;
		// 
		// Form1
		// 
		AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
		AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		BackColor = System.Drawing.Color.White;
		ClientSize = new System.Drawing.Size(774, 666);
		Controls.Add(btnSolve);
		Controls.Add(comboSearchMethod);
		Controls.Add(txtResults);
		Controls.Add(label1);
		Controls.Add(numericUpDown1);
		Controls.Add(picState);
		FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
		Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		MaximizeBox = true;
		MinimumSize = new System.Drawing.Size(640, 420);
		Text = "Лаб. 1";
		Load += Form1_Load;
		((System.ComponentModel.ISupportInitialize)picState).EndInit();
		((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}

	private System.Windows.Forms.ComboBox comboSearchMethod;

	#endregion

        private System.Windows.Forms.PictureBox picState;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
	private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Button btnSolve;
    }
}

