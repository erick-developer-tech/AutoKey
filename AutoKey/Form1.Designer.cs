namespace AutoKey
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            textBoxLetra = new TextBox();
            numericUpDownTiempo = new NumericUpDown();
            label2 = new Label();
            textBoxRespuestas = new TextBox();
            groupBox1 = new GroupBox();
            buttonDetener = new Button();
            buttonIniciar = new Button();
            timerRepeticion = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)numericUpDownTiempo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 30);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(137, 21);
            label1.TabIndex = 0;
            label1.Text = "Escriba el caracter:";
            // 
            // textBoxLetra
            // 
            textBoxLetra.BorderStyle = BorderStyle.FixedSingle;
            textBoxLetra.Location = new Point(169, 27);
            textBoxLetra.MaxLength = 1;
            textBoxLetra.Name = "textBoxLetra";
            textBoxLetra.Size = new Size(100, 29);
            textBoxLetra.TabIndex = 1;
            // 
            // numericUpDownTiempo
            // 
            numericUpDownTiempo.BorderStyle = BorderStyle.FixedSingle;
            numericUpDownTiempo.Location = new Point(400, 27);
            numericUpDownTiempo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownTiempo.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDownTiempo.Name = "numericUpDownTiempo";
            numericUpDownTiempo.Size = new Size(102, 29);
            numericUpDownTiempo.TabIndex = 2;
            numericUpDownTiempo.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(298, 30);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 3;
            label2.Text = "Tiempo(ms):";
            // 
            // textBoxRespuestas
            // 
            textBoxRespuestas.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxRespuestas.Location = new Point(25, 87);
            textBoxRespuestas.Multiline = true;
            textBoxRespuestas.Name = "textBoxRespuestas";
            textBoxRespuestas.ReadOnly = true;
            textBoxRespuestas.ScrollBars = ScrollBars.Vertical;
            textBoxRespuestas.Size = new Size(244, 161);
            textBoxRespuestas.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonDetener);
            groupBox1.Controls.Add(buttonIniciar);
            groupBox1.Location = new Point(302, 87);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 161);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Controles";
            // 
            // buttonDetener
            // 
            buttonDetener.Location = new Point(49, 95);
            buttonDetener.Name = "buttonDetener";
            buttonDetener.Size = new Size(114, 33);
            buttonDetener.TabIndex = 1;
            buttonDetener.Text = "Detener (F2)";
            buttonDetener.UseVisualStyleBackColor = true;
            buttonDetener.Click += buttonDetener_Click;
            // 
            // buttonIniciar
            // 
            buttonIniciar.Location = new Point(49, 38);
            buttonIniciar.Name = "buttonIniciar";
            buttonIniciar.Size = new Size(117, 34);
            buttonIniciar.TabIndex = 0;
            buttonIniciar.Text = "Iniciar (F1)";
            buttonIniciar.UseVisualStyleBackColor = true;
            buttonIniciar.Click += buttonIniciar_Click;
            // 
            // timerRepeticion
            // 
            timerRepeticion.Tick += timerRepeticion_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 271);
            Controls.Add(groupBox1);
            Controls.Add(textBoxRespuestas);
            Controls.Add(label2);
            Controls.Add(numericUpDownTiempo);
            Controls.Add(textBoxLetra);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Auto Key";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)numericUpDownTiempo).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxLetra;
        private NumericUpDown numericUpDownTiempo;
        private Label label2;
        private TextBox textBoxRespuestas;
        private GroupBox groupBox1;
        private System.Windows.Forms.Timer timerRepeticion;
        private Button buttonDetener;
        private Button buttonIniciar;
    }
}
