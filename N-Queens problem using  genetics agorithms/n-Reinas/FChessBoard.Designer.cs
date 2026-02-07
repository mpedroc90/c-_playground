namespace n_Reinas
{
    partial class FChessBoard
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.numericUpDownLongitudTablero = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.button2 = new System.Windows.Forms.Button();
            this.numericUpDownProbabilidadMutacion = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownCantIndEnUnaGeneracion = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownCantIteraciones = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownProbabilidadCruzamiento = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLongitudTablero)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProbabilidadMutacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCantIndEnUnaGeneracion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCantIteraciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProbabilidadCruzamiento)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel2.Location = new System.Drawing.Point(15, 25);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(553, 553);
            this.panel2.TabIndex = 1;
            // 
            // numericUpDownLongitudTablero
            // 
            this.numericUpDownLongitudTablero.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.numericUpDownLongitudTablero.Location = new System.Drawing.Point(21, 56);
            this.numericUpDownLongitudTablero.Maximum = new decimal(new int[] {
            75,
            0,
            0,
            0});
            this.numericUpDownLongitudTablero.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownLongitudTablero.Name = "numericUpDownLongitudTablero";
            this.numericUpDownLongitudTablero.Size = new System.Drawing.Size(83, 22);
            this.numericUpDownLongitudTablero.TabIndex = 2;
            this.numericUpDownLongitudTablero.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.groupBox1.Controls.Add(this.progressBar1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.numericUpDownProbabilidadMutacion);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.numericUpDownCantIndEnUnaGeneracion);
            this.groupBox1.Controls.Add(this.numericUpDownCantIteraciones);
            this.groupBox1.Controls.Add(this.numericUpDownProbabilidadCruzamiento);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.numericUpDownLongitudTablero);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.groupBox1.Location = new System.Drawing.Point(574, 25);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(245, 553);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Establezca los siguientes datos";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(19, 523);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(217, 15);
            this.progressBar1.TabIndex = 13;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.button2.Image = global::n_Reinas.Properties.Resources.Log_Off;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(138, 455);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 46);
            this.button2.TabIndex = 10;
            this.button2.Text = "Salir";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // numericUpDownProbabilidadMutacion
            // 
            this.numericUpDownProbabilidadMutacion.DecimalPlaces = 4;
            this.numericUpDownProbabilidadMutacion.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.numericUpDownProbabilidadMutacion.Location = new System.Drawing.Point(22, 407);
            this.numericUpDownProbabilidadMutacion.Maximum = new decimal(new int[] {
            75,
            0,
            0,
            0});
            this.numericUpDownProbabilidadMutacion.Name = "numericUpDownProbabilidadMutacion";
            this.numericUpDownProbabilidadMutacion.Size = new System.Drawing.Size(83, 22);
            this.numericUpDownProbabilidadMutacion.TabIndex = 12;
            this.numericUpDownProbabilidadMutacion.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 113);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(192, 32);
            this.label5.TabIndex = 11;
            this.label5.Text = "Cantidad de individuos en \r\nuna generación";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Cantidad de iteraciones";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 388);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Probabilidad de mutación";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 299);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Probabilidad de cruzamiento";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Longitud del tablero";
            // 
            // numericUpDownCantIndEnUnaGeneracion
            // 
            this.numericUpDownCantIndEnUnaGeneracion.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.numericUpDownCantIndEnUnaGeneracion.Location = new System.Drawing.Point(21, 148);
            this.numericUpDownCantIndEnUnaGeneracion.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownCantIndEnUnaGeneracion.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownCantIndEnUnaGeneracion.Name = "numericUpDownCantIndEnUnaGeneracion";
            this.numericUpDownCantIndEnUnaGeneracion.Size = new System.Drawing.Size(83, 22);
            this.numericUpDownCantIndEnUnaGeneracion.TabIndex = 6;
            this.numericUpDownCantIndEnUnaGeneracion.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownCantIteraciones
            // 
            this.numericUpDownCantIteraciones.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.numericUpDownCantIteraciones.Location = new System.Drawing.Point(22, 234);
            this.numericUpDownCantIteraciones.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownCantIteraciones.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownCantIteraciones.Name = "numericUpDownCantIteraciones";
            this.numericUpDownCantIteraciones.Size = new System.Drawing.Size(83, 22);
            this.numericUpDownCantIteraciones.TabIndex = 5;
            this.numericUpDownCantIteraciones.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownProbabilidadCruzamiento
            // 
            this.numericUpDownProbabilidadCruzamiento.DecimalPlaces = 4;
            this.numericUpDownProbabilidadCruzamiento.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.numericUpDownProbabilidadCruzamiento.Location = new System.Drawing.Point(22, 318);
            this.numericUpDownProbabilidadCruzamiento.Maximum = new decimal(new int[] {
            75,
            0,
            0,
            0});
            this.numericUpDownProbabilidadCruzamiento.Name = "numericUpDownProbabilidadCruzamiento";
            this.numericUpDownProbabilidadCruzamiento.Size = new System.Drawing.Size(83, 22);
            this.numericUpDownProbabilidadCruzamiento.TabIndex = 4;
            this.numericUpDownProbabilidadCruzamiento.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // button1
            // 
            this.button1.BackgroundImage = global::n_Reinas.Properties.Resources.Click_Here_Cursor;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(21, 455);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 46);
            this.button1.TabIndex = 3;
            this.button1.Text = "Aceptar";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FChessBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(834, 593);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.ForeColor = System.Drawing.Color.LightGray;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FChessBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Problema de las n-Reinas";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLongitudTablero)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProbabilidadMutacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCantIndEnUnaGeneracion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCantIteraciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProbabilidadCruzamiento)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown numericUpDownLongitudTablero;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.NumericUpDown numericUpDownProbabilidadMutacion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownCantIndEnUnaGeneracion;
        private System.Windows.Forms.NumericUpDown numericUpDownCantIteraciones;
        private System.Windows.Forms.NumericUpDown numericUpDownProbabilidadCruzamiento;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

