namespace pryTorres300326
{
    partial class frmCafe
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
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
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHora = new System.Windows.Forms.Label();
            this.lblCafeUno = new System.Windows.Forms.Label();
            this.lblCafeDos = new System.Windows.Forms.Label();
            this.lblCafeTres = new System.Windows.Forms.Label();
            this.cbUno = new System.Windows.Forms.CheckBox();
            this.cbDos = new System.Windows.Forms.CheckBox();
            this.cbTres = new System.Windows.Forms.CheckBox();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Impact", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.Peru;
            this.lblHora.Location = new System.Drawing.Point(180, 9);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(0, 34);
            this.lblHora.TabIndex = 0;
            // 
            // lblCafeUno
            // 
            this.lblCafeUno.AutoSize = true;
            this.lblCafeUno.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeUno.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblCafeUno.Location = new System.Drawing.Point(80, 153);
            this.lblCafeUno.Name = "lblCafeUno";
            this.lblCafeUno.Size = new System.Drawing.Size(105, 20);
            this.lblCafeUno.TabIndex = 2;
            this.lblCafeUno.Text = "Cafe con leche";
            // 
            // lblCafeDos
            // 
            this.lblCafeDos.AutoSize = true;
            this.lblCafeDos.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeDos.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblCafeDos.Location = new System.Drawing.Point(80, 191);
            this.lblCafeDos.Name = "lblCafeDos";
            this.lblCafeDos.Size = new System.Drawing.Size(61, 20);
            this.lblCafeDos.TabIndex = 3;
            this.lblCafeDos.Text = "Cortado";
            // 
            // lblCafeTres
            // 
            this.lblCafeTres.AutoSize = true;
            this.lblCafeTres.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeTres.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblCafeTres.Location = new System.Drawing.Point(80, 231);
            this.lblCafeTres.Name = "lblCafeTres";
            this.lblCafeTres.Size = new System.Drawing.Size(61, 20);
            this.lblCafeTres.TabIndex = 4;
            this.lblCafeTres.Text = "Lagrima";
            // 
            // cbUno
            // 
            this.cbUno.AutoSize = true;
            this.cbUno.Location = new System.Drawing.Point(191, 159);
            this.cbUno.Name = "cbUno";
            this.cbUno.Size = new System.Drawing.Size(15, 14);
            this.cbUno.TabIndex = 5;
            this.cbUno.UseVisualStyleBackColor = true;
            // 
            // cbDos
            // 
            this.cbDos.AutoSize = true;
            this.cbDos.Location = new System.Drawing.Point(191, 197);
            this.cbDos.Name = "cbDos";
            this.cbDos.Size = new System.Drawing.Size(15, 14);
            this.cbDos.TabIndex = 6;
            this.cbDos.UseVisualStyleBackColor = true;
            // 
            // cbTres
            // 
            this.cbTres.AutoSize = true;
            this.cbTres.Location = new System.Drawing.Point(191, 237);
            this.cbTres.Name = "cbTres";
            this.cbTres.Size = new System.Drawing.Size(15, 14);
            this.cbTres.TabIndex = 7;
            this.cbTres.UseVisualStyleBackColor = true;
            // 
            // btnIngresar
            // 
            this.btnIngresar.Location = new System.Drawing.Point(169, 267);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(99, 33);
            this.btnIngresar.TabIndex = 8;
            this.btnIngresar.Text = "Ingresar +1";
            this.btnIngresar.UseVisualStyleBackColor = true;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Impact", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.Peru;
            this.lblTitulo.Location = new System.Drawing.Point(126, 78);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(185, 34);
            this.lblTitulo.TabIndex = 9;
            this.lblTitulo.Text = "Cafe del dia ☕";
            // 
            // frmCafe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(416, 358);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.cbTres);
            this.Controls.Add(this.cbDos);
            this.Controls.Add(this.cbUno);
            this.Controls.Add(this.lblCafeTres);
            this.Controls.Add(this.lblCafeDos);
            this.Controls.Add(this.lblCafeUno);
            this.Controls.Add(this.lblHora);
            this.Name = "frmCafe";
            this.Text = "Cafe del dia";
            this.Load += new System.EventHandler(this.frmCafe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblCafeUno;
        private System.Windows.Forms.Label lblCafeDos;
        private System.Windows.Forms.Label lblCafeTres;
        private System.Windows.Forms.CheckBox cbUno;
        private System.Windows.Forms.CheckBox cbDos;
        private System.Windows.Forms.CheckBox cbTres;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Label lblTitulo;
    }
}

