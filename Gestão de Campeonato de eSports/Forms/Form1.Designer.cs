namespace Gestão_de_Campeonato_de_eSports
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlXML = new System.Windows.Forms.Panel();
            this.grpXML = new System.Windows.Forms.GroupBox();
            this.btnConverterXMLParaJSON = new System.Windows.Forms.Button();
            this.btnExportarXML = new System.Windows.Forms.Button();
            this.btnImportarXML = new System.Windows.Forms.Button();
            this.pnlJSON = new System.Windows.Forms.Panel();
            this.grpJSON = new System.Windows.Forms.GroupBox();
            this.btnConverterJSONParaXML = new System.Windows.Forms.Button();
            this.btnImportarJSON = new System.Windows.Forms.Button();
            this.btnExportarJSON = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpModulos = new System.Windows.Forms.GroupBox();
            this.BtnHelpLogs = new System.Windows.Forms.Button();
            this.btnAbrirLinq = new System.Windows.Forms.Button();
            this.btnAbrirTorneio = new System.Windows.Forms.Button();
            this.btnAbrirEquipas = new System.Windows.Forms.Button();
            this.ofdFicheiro = new System.Windows.Forms.OpenFileDialog();
            this.sfdFicheiro = new System.Windows.Forms.SaveFileDialog();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlTitulo.SuspendLayout();
            this.pnlXML.SuspendLayout();
            this.grpXML.SuspendLayout();
            this.pnlJSON.SuspendLayout();
            this.grpJSON.SuspendLayout();
            this.panel1.SuspendLayout();
            this.grpModulos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Location = new System.Drawing.Point(10, 11);
            this.pnlTitulo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Size = new System.Drawing.Size(333, 25);
            this.pnlTitulo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTitulo.Location = new System.Drawing.Point(3, 3);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(336, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GESTÃO DE CAMPEONATOS DE ESPORTS";
            // 
            // pnlXML
            // 
            this.pnlXML.Controls.Add(this.grpXML);
            this.pnlXML.Location = new System.Drawing.Point(10, 41);
            this.pnlXML.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlXML.Name = "pnlXML";
            this.pnlXML.Size = new System.Drawing.Size(176, 125);
            this.pnlXML.TabIndex = 1;
            // 
            // grpXML
            // 
            this.grpXML.Controls.Add(this.btnConverterXMLParaJSON);
            this.grpXML.Controls.Add(this.btnExportarXML);
            this.grpXML.Controls.Add(this.btnImportarXML);
            this.grpXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpXML.Location = new System.Drawing.Point(3, 3);
            this.grpXML.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpXML.Name = "grpXML";
            this.grpXML.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpXML.Size = new System.Drawing.Size(171, 119);
            this.grpXML.TabIndex = 0;
            this.grpXML.TabStop = false;
            this.grpXML.Text = "Ficheiros XML";
            // 
            // btnConverterXMLParaJSON
            // 
            this.btnConverterXMLParaJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnConverterXMLParaJSON.Location = new System.Drawing.Point(5, 75);
            this.btnConverterXMLParaJSON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConverterXMLParaJSON.Name = "btnConverterXMLParaJSON";
            this.btnConverterXMLParaJSON.Size = new System.Drawing.Size(56, 19);
            this.btnConverterXMLParaJSON.TabIndex = 2;
            this.btnConverterXMLParaJSON.Text = "Converter";
            this.btnConverterXMLParaJSON.UseVisualStyleBackColor = true;
            this.btnConverterXMLParaJSON.Click += new System.EventHandler(this.btnConverterXMLParaJSON_Click);
            // 
            // btnExportarXML
            // 
            this.btnExportarXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnExportarXML.Location = new System.Drawing.Point(5, 50);
            this.btnExportarXML.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExportarXML.Name = "btnExportarXML";
            this.btnExportarXML.Size = new System.Drawing.Size(56, 19);
            this.btnExportarXML.TabIndex = 1;
            this.btnExportarXML.Text = "Exportar";
            this.btnExportarXML.UseVisualStyleBackColor = true;
            this.btnExportarXML.Click += new System.EventHandler(this.btnExportarXML_Click);
            // 
            // btnImportarXML
            // 
            this.btnImportarXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnImportarXML.Location = new System.Drawing.Point(5, 26);
            this.btnImportarXML.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnImportarXML.Name = "btnImportarXML";
            this.btnImportarXML.Size = new System.Drawing.Size(56, 19);
            this.btnImportarXML.TabIndex = 0;
            this.btnImportarXML.Text = "Importar";
            this.btnImportarXML.UseVisualStyleBackColor = true;
            this.btnImportarXML.Click += new System.EventHandler(this.btnImportarXML_Click);
            // 
            // pnlJSON
            // 
            this.pnlJSON.Controls.Add(this.grpJSON);
            this.pnlJSON.Location = new System.Drawing.Point(190, 41);
            this.pnlJSON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlJSON.Name = "pnlJSON";
            this.pnlJSON.Size = new System.Drawing.Size(152, 125);
            this.pnlJSON.TabIndex = 2;
            // 
            // grpJSON
            // 
            this.grpJSON.Controls.Add(this.btnConverterJSONParaXML);
            this.grpJSON.Controls.Add(this.btnImportarJSON);
            this.grpJSON.Controls.Add(this.btnExportarJSON);
            this.grpJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpJSON.Location = new System.Drawing.Point(2, 6);
            this.grpJSON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpJSON.Name = "grpJSON";
            this.grpJSON.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpJSON.Size = new System.Drawing.Size(140, 119);
            this.grpJSON.TabIndex = 1;
            this.grpJSON.TabStop = false;
            this.grpJSON.Text = "Ficheiros JSON";
            this.grpJSON.Enter += new System.EventHandler(this.grpJSON_Enter);
            // 
            // btnConverterJSONParaXML
            // 
            this.btnConverterJSONParaXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnConverterJSONParaXML.Location = new System.Drawing.Point(4, 72);
            this.btnConverterJSONParaXML.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConverterJSONParaXML.Name = "btnConverterJSONParaXML";
            this.btnConverterJSONParaXML.Size = new System.Drawing.Size(56, 19);
            this.btnConverterJSONParaXML.TabIndex = 5;
            this.btnConverterJSONParaXML.Text = "Converter";
            this.btnConverterJSONParaXML.UseVisualStyleBackColor = true;
            this.btnConverterJSONParaXML.Click += new System.EventHandler(this.btnConverterJSON_Click);
            // 
            // btnImportarJSON
            // 
            this.btnImportarJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnImportarJSON.Location = new System.Drawing.Point(4, 24);
            this.btnImportarJSON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnImportarJSON.Name = "btnImportarJSON";
            this.btnImportarJSON.Size = new System.Drawing.Size(56, 19);
            this.btnImportarJSON.TabIndex = 3;
            this.btnImportarJSON.Text = "Importar";
            this.btnImportarJSON.UseVisualStyleBackColor = true;
            this.btnImportarJSON.Click += new System.EventHandler(this.btnImportarJSON_Click);
            // 
            // btnExportarJSON
            // 
            this.btnExportarJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnExportarJSON.Location = new System.Drawing.Point(4, 48);
            this.btnExportarJSON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExportarJSON.Name = "btnExportarJSON";
            this.btnExportarJSON.Size = new System.Drawing.Size(56, 19);
            this.btnExportarJSON.TabIndex = 4;
            this.btnExportarJSON.Text = "Exportar";
            this.btnExportarJSON.UseVisualStyleBackColor = true;
            this.btnExportarJSON.Click += new System.EventHandler(this.btnExportarJSON_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grpModulos);
            this.panel1.Location = new System.Drawing.Point(10, 172);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(333, 84);
            this.panel1.TabIndex = 3;
            // 
            // grpModulos
            // 
            this.grpModulos.Controls.Add(this.BtnHelpLogs);
            this.grpModulos.Controls.Add(this.btnAbrirLinq);
            this.grpModulos.Controls.Add(this.btnAbrirTorneio);
            this.grpModulos.Controls.Add(this.btnAbrirEquipas);
            this.grpModulos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpModulos.Location = new System.Drawing.Point(3, 3);
            this.grpModulos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpModulos.Name = "grpModulos";
            this.grpModulos.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpModulos.Size = new System.Drawing.Size(320, 79);
            this.grpModulos.TabIndex = 0;
            this.grpModulos.TabStop = false;
            this.grpModulos.Text = "Módulos de Gestão e Análise";
            // 
            // BtnHelpLogs
            // 
            this.BtnHelpLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnHelpLogs.Location = new System.Drawing.Point(276, 34);
            this.BtnHelpLogs.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtnHelpLogs.Name = "BtnHelpLogs";
            this.BtnHelpLogs.Size = new System.Drawing.Size(28, 27);
            this.BtnHelpLogs.TabIndex = 4;
            this.BtnHelpLogs.Text = "?";
            this.BtnHelpLogs.UseVisualStyleBackColor = true;
            this.BtnHelpLogs.Click += new System.EventHandler(this.BtnHelpLogs_Click);
            // 
            // btnAbrirLinq
            // 
            this.btnAbrirLinq.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnAbrirLinq.Location = new System.Drawing.Point(184, 29);
            this.btnAbrirLinq.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAbrirLinq.Name = "btnAbrirLinq";
            this.btnAbrirLinq.Size = new System.Drawing.Size(75, 41);
            this.btnAbrirLinq.TabIndex = 4;
            this.btnAbrirLinq.Text = "Filtros e Pesquisas";
            this.btnAbrirLinq.UseVisualStyleBackColor = true;
            this.btnAbrirLinq.Click += new System.EventHandler(this.btnAbrirLinq_Click);
            // 
            // btnAbrirTorneio
            // 
            this.btnAbrirTorneio.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnAbrirTorneio.Location = new System.Drawing.Point(98, 29);
            this.btnAbrirTorneio.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAbrirTorneio.Name = "btnAbrirTorneio";
            this.btnAbrirTorneio.Size = new System.Drawing.Size(75, 41);
            this.btnAbrirTorneio.TabIndex = 3;
            this.btnAbrirTorneio.Text = "Torneio e Partidas";
            this.btnAbrirTorneio.UseVisualStyleBackColor = true;
            this.btnAbrirTorneio.Click += new System.EventHandler(this.btnAbrirTorneio_Click);
            // 
            // btnAbrirEquipas
            // 
            this.btnAbrirEquipas.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnAbrirEquipas.Location = new System.Drawing.Point(5, 29);
            this.btnAbrirEquipas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAbrirEquipas.Name = "btnAbrirEquipas";
            this.btnAbrirEquipas.Size = new System.Drawing.Size(75, 41);
            this.btnAbrirEquipas.TabIndex = 0;
            this.btnAbrirEquipas.Text = "Equipa e Jogadores";
            this.btnAbrirEquipas.UseVisualStyleBackColor = true;
            this.btnAbrirEquipas.Click += new System.EventHandler(this.btnAbrirEquipas_Click);
            // 
            // ofdFicheiro
            // 
            this.ofdFicheiro.FileName = "OpenFileDialog";
            // 
            // sfdFicheiro
            // 
            this.sfdFicheiro.FileName = "SaveFileDialog";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 266);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlJSON);
            this.Controls.Add(this.pnlXML);
            this.Controls.Add(this.pnlTitulo);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Ficheiros e Navegação";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            this.pnlXML.ResumeLayout(false);
            this.grpXML.ResumeLayout(false);
            this.pnlJSON.ResumeLayout(false);
            this.grpJSON.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.grpModulos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlXML;
        private System.Windows.Forms.Panel pnlJSON;
        private System.Windows.Forms.GroupBox grpXML;
        private System.Windows.Forms.Button btnImportarXML;
        private System.Windows.Forms.GroupBox grpJSON;
        private System.Windows.Forms.Button btnConverterXMLParaJSON;
        private System.Windows.Forms.Button btnExportarXML;
        private System.Windows.Forms.Button btnConverterJSONParaXML;
        private System.Windows.Forms.Button btnImportarJSON;
        private System.Windows.Forms.Button btnExportarJSON;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grpModulos;
        private System.Windows.Forms.OpenFileDialog ofdFicheiro;
        private System.Windows.Forms.SaveFileDialog sfdFicheiro;
        private System.Windows.Forms.Button btnAbrirEquipas;
        private System.Windows.Forms.Button btnAbrirLinq;
        private System.Windows.Forms.Button btnAbrirTorneio;
        private System.Windows.Forms.Button BtnHelpLogs;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

