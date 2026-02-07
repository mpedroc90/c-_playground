namespace WorkWithList
{
    partial class FormFixedList<T>
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
        	this.components = new System.ComponentModel.Container();
        	this.addTextBox1 = new System.Windows.Forms.TextBox();
        	this.adicionar = new System.Windows.Forms.Button();
        	this.richTextBox1 = new System.Windows.Forms.RichTextBox();
        	this.insertarButton = new System.Windows.Forms.Button();
        	this.insertNumericUpDown = new System.Windows.Forms.NumericUpDown();
        	this.addgroupBox1 = new System.Windows.Forms.GroupBox();
        	this.groupBox1 = new System.Windows.Forms.GroupBox();
        	this.removeAtButton = new System.Windows.Forms.Button();
        	this.removeButton = new System.Windows.Forms.Button();
        	this.removeNumericUpDown1 = new System.Windows.Forms.NumericUpDown();
        	this.removeTextBox = new System.Windows.Forms.TextBox();
        	this.timer1 = new System.Windows.Forms.Timer(this.components);
        	this.label1 = new System.Windows.Forms.Label();
        	((System.ComponentModel.ISupportInitialize)(this.insertNumericUpDown)).BeginInit();
        	this.addgroupBox1.SuspendLayout();
        	this.groupBox1.SuspendLayout();
        	((System.ComponentModel.ISupportInitialize)(this.removeNumericUpDown1)).BeginInit();
        	this.SuspendLayout();
        	// 
        	// addTextBox1
        	// 
        	this.addTextBox1.Location = new System.Drawing.Point(6, 19);
        	this.addTextBox1.Name = "addTextBox1";
        	this.addTextBox1.Size = new System.Drawing.Size(124, 20);
        	this.addTextBox1.TabIndex = 0;
        	// 
        	// adicionar
        	// 
        	this.adicionar.Location = new System.Drawing.Point(141, 19);
        	this.adicionar.Name = "adicionar";
        	this.adicionar.Size = new System.Drawing.Size(75, 23);
        	this.adicionar.TabIndex = 1;
        	this.adicionar.Text = "Adicionar";
        	this.adicionar.UseVisualStyleBackColor = true;
        	this.adicionar.Click += new System.EventHandler(this.adicionar_Click);
        	// 
        	// richTextBox1
        	// 
        	this.richTextBox1.Location = new System.Drawing.Point(248, 6);
        	this.richTextBox1.Name = "richTextBox1";
        	this.richTextBox1.Size = new System.Drawing.Size(244, 368);
        	this.richTextBox1.TabIndex = 2;
        	this.richTextBox1.Text = "";
        	// 
        	// insertarButton
        	// 
        	this.insertarButton.Location = new System.Drawing.Point(141, 48);
        	this.insertarButton.Name = "insertarButton";
        	this.insertarButton.Size = new System.Drawing.Size(75, 23);
        	this.insertarButton.TabIndex = 3;
        	this.insertarButton.Text = "Insertar";
        	this.insertarButton.UseVisualStyleBackColor = true;
        	this.insertarButton.Click += new System.EventHandler(this.insertarButton_Click);
        	// 
        	// insertNumericUpDown
        	// 
        	this.insertNumericUpDown.Location = new System.Drawing.Point(70, 48);
        	this.insertNumericUpDown.Name = "insertNumericUpDown";
        	this.insertNumericUpDown.Size = new System.Drawing.Size(54, 20);
        	this.insertNumericUpDown.TabIndex = 4;
        	// 
        	// addgroupBox1
        	// 
        	this.addgroupBox1.Controls.Add(this.addTextBox1);
        	this.addgroupBox1.Controls.Add(this.insertNumericUpDown);
        	this.addgroupBox1.Controls.Add(this.adicionar);
        	this.addgroupBox1.Controls.Add(this.insertarButton);
        	this.addgroupBox1.Location = new System.Drawing.Point(12, 12);
        	this.addgroupBox1.Name = "addgroupBox1";
        	this.addgroupBox1.Size = new System.Drawing.Size(225, 77);
        	this.addgroupBox1.TabIndex = 5;
        	this.addgroupBox1.TabStop = false;
        	// 
        	// groupBox1
        	// 
        	this.groupBox1.Controls.Add(this.removeAtButton);
        	this.groupBox1.Controls.Add(this.removeButton);
        	this.groupBox1.Controls.Add(this.removeNumericUpDown1);
        	this.groupBox1.Controls.Add(this.removeTextBox);
        	this.groupBox1.Location = new System.Drawing.Point(12, 95);
        	this.groupBox1.Name = "groupBox1";
        	this.groupBox1.Size = new System.Drawing.Size(225, 74);
        	this.groupBox1.TabIndex = 6;
        	this.groupBox1.TabStop = false;
        	this.groupBox1.Text = "Eliminar";
        	// 
        	// removeAtButton
        	// 
        	this.removeAtButton.Location = new System.Drawing.Point(141, 45);
        	this.removeAtButton.Name = "removeAtButton";
        	this.removeAtButton.Size = new System.Drawing.Size(75, 23);
        	this.removeAtButton.TabIndex = 7;
        	this.removeAtButton.Text = "Eliminar en..";
        	this.removeAtButton.UseVisualStyleBackColor = true;
        	// 
        	// removeButton
        	// 
        	this.removeButton.Location = new System.Drawing.Point(141, 16);
        	this.removeButton.Name = "removeButton";
        	this.removeButton.Size = new System.Drawing.Size(75, 23);
        	this.removeButton.TabIndex = 6;
        	this.removeButton.Text = "Eliminar";
        	this.removeButton.UseVisualStyleBackColor = true;
        	this.removeButton.Click += new System.EventHandler(this.removeClick);
        	// 
        	// removeNumericUpDown1
        	// 
        	this.removeNumericUpDown1.Location = new System.Drawing.Point(70, 45);
        	this.removeNumericUpDown1.Name = "removeNumericUpDown1";
        	this.removeNumericUpDown1.Size = new System.Drawing.Size(54, 20);
        	this.removeNumericUpDown1.TabIndex = 5;
        	// 
        	// removeTextBox
        	// 
        	this.removeTextBox.Location = new System.Drawing.Point(6, 19);
        	this.removeTextBox.Name = "removeTextBox";
        	this.removeTextBox.Size = new System.Drawing.Size(124, 20);
        	this.removeTextBox.TabIndex = 1;
        	// 
        	// label1
        	// 
        	this.label1.Location = new System.Drawing.Point(36, 201);
        	this.label1.Name = "label1";
        	this.label1.Size = new System.Drawing.Size(100, 23);
        	this.label1.TabIndex = 7;
        	this.label1.Text = "label1";
        	this.label1.Click += new System.EventHandler(this.Label1Click);
        	// 
        	// FormFixedList
        	// 
        	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        	this.ClientSize = new System.Drawing.Size(497, 396);
        	this.Controls.Add(this.label1);
        	this.Controls.Add(this.groupBox1);
        	this.Controls.Add(this.addgroupBox1);
        	this.Controls.Add(this.richTextBox1);
        	this.Name = "FormFixedList";
        	this.Text = "FormFixedList";
        	((System.ComponentModel.ISupportInitialize)(this.insertNumericUpDown)).EndInit();
        	this.addgroupBox1.ResumeLayout(false);
        	this.addgroupBox1.PerformLayout();
        	this.groupBox1.ResumeLayout(false);
        	this.groupBox1.PerformLayout();
        	((System.ComponentModel.ISupportInitialize)(this.removeNumericUpDown1)).EndInit();
        	this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button removeAtButton;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.NumericUpDown removeNumericUpDown1;
        private System.Windows.Forms.TextBox removeTextBox;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox addgroupBox1;

        #endregion

        private System.Windows.Forms.TextBox addTextBox1;
        private System.Windows.Forms.Button adicionar;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button insertarButton;
        private System.Windows.Forms.NumericUpDown insertNumericUpDown;
    }
}
