namespace ConversorTextoNumero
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
            lblInstrucao = new Label();
            txtEntrada = new TextBox();
            btnConverter = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // lblInstrucao
            // 
            lblInstrucao.AutoSize = true;
            lblInstrucao.Location = new Point(3, 36);
            lblInstrucao.Name = "lblInstrucao";
            lblInstrucao.Size = new Size(107, 15);
            lblInstrucao.TabIndex = 0;
            lblInstrucao.Text = "Digite um numero:";
            // 
            // txtEntrada
            // 
            txtEntrada.Location = new Point(116, 28);
            txtEntrada.Name = "txtEntrada";
            txtEntrada.Size = new Size(181, 23);
            txtEntrada.TabIndex = 1;
            // 
            // btnConverter
            // 
            btnConverter.Location = new Point(143, 71);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(145, 46);
            btnConverter.TabIndex = 2;
            btnConverter.Text = "Converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(12, 135);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(59, 15);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "Resultado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(309, 170);
            Controls.Add(lblResultado);
            Controls.Add(btnConverter);
            Controls.Add(txtEntrada);
            Controls.Add(lblInstrucao);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInstrucao;
        private TextBox txtEntrada;
        private Button btnConverter;
        private Label lblResultado;
    }
}
