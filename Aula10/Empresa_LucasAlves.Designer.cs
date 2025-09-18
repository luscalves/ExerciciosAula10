namespace Aula10
{
    partial class Empresa_LucasAlves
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
            txtEmpresa = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtValor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnCadastro = new ReaLTaiizor.Controls.MaterialButton();
            btnPatrimonio = new ReaLTaiizor.Controls.MaterialButton();
            txtEnd = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEstado = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtFunc = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            SuspendLayout();
            // 
            // txtEmpresa
            // 
            txtEmpresa.AnimateReadOnly = false;
            txtEmpresa.AutoCompleteMode = AutoCompleteMode.None;
            txtEmpresa.AutoCompleteSource = AutoCompleteSource.None;
            txtEmpresa.BackgroundImageLayout = ImageLayout.None;
            txtEmpresa.CharacterCasing = CharacterCasing.Normal;
            txtEmpresa.Depth = 0;
            txtEmpresa.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEmpresa.HideSelection = true;
            txtEmpresa.Hint = "Nome da Empresa:";
            txtEmpresa.LeadingIcon = null;
            txtEmpresa.Location = new Point(32, 113);
            txtEmpresa.MaxLength = 32767;
            txtEmpresa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.PasswordChar = '\0';
            txtEmpresa.PrefixSuffixText = null;
            txtEmpresa.ReadOnly = false;
            txtEmpresa.RightToLeft = RightToLeft.No;
            txtEmpresa.SelectedText = "";
            txtEmpresa.SelectionLength = 0;
            txtEmpresa.SelectionStart = 0;
            txtEmpresa.ShortcutsEnabled = true;
            txtEmpresa.Size = new Size(489, 48);
            txtEmpresa.TabIndex = 0;
            txtEmpresa.TabStop = false;
            txtEmpresa.TextAlign = HorizontalAlignment.Left;
            txtEmpresa.TrailingIcon = null;
            txtEmpresa.UseSystemPasswordChar = false;
            // 
            // txtValor
            // 
            txtValor.AnimateReadOnly = false;
            txtValor.AutoCompleteMode = AutoCompleteMode.None;
            txtValor.AutoCompleteSource = AutoCompleteSource.None;
            txtValor.BackgroundImageLayout = ImageLayout.None;
            txtValor.CharacterCasing = CharacterCasing.Normal;
            txtValor.Depth = 0;
            txtValor.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValor.HideSelection = true;
            txtValor.Hint = "Valor Patrimonial:";
            txtValor.LeadingIcon = null;
            txtValor.Location = new Point(32, 383);
            txtValor.MaxLength = 32767;
            txtValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValor.Name = "txtValor";
            txtValor.PasswordChar = '\0';
            txtValor.PrefixSuffixText = null;
            txtValor.ReadOnly = false;
            txtValor.RightToLeft = RightToLeft.No;
            txtValor.SelectedText = "";
            txtValor.SelectionLength = 0;
            txtValor.SelectionStart = 0;
            txtValor.ShortcutsEnabled = true;
            txtValor.Size = new Size(489, 48);
            txtValor.TabIndex = 7;
            txtValor.TabStop = false;
            txtValor.TextAlign = HorizontalAlignment.Left;
            txtValor.TrailingIcon = null;
            txtValor.UseSystemPasswordChar = false;
            // 
            // btnCadastro
            // 
            btnCadastro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCadastro.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCadastro.Depth = 0;
            btnCadastro.HighEmphasis = true;
            btnCadastro.Icon = null;
            btnCadastro.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnCadastro.Location = new Point(32, 463);
            btnCadastro.Margin = new Padding(4, 6, 4, 6);
            btnCadastro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnCadastro.Name = "btnCadastro";
            btnCadastro.NoAccentTextColor = Color.Empty;
            btnCadastro.Size = new Size(106, 36);
            btnCadastro.TabIndex = 2;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCadastro.UseAccentColor = false;
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // btnPatrimonio
            // 
            btnPatrimonio.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPatrimonio.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPatrimonio.Depth = 0;
            btnPatrimonio.HighEmphasis = true;
            btnPatrimonio.Icon = null;
            btnPatrimonio.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnPatrimonio.Location = new Point(167, 463);
            btnPatrimonio.Margin = new Padding(4, 6, 4, 6);
            btnPatrimonio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnPatrimonio.Name = "btnPatrimonio";
            btnPatrimonio.NoAccentTextColor = Color.Empty;
            btnPatrimonio.Size = new Size(257, 36);
            btnPatrimonio.TabIndex = 3;
            btnPatrimonio.Text = "Empresa com mais patrimonio";
            btnPatrimonio.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnPatrimonio.UseAccentColor = false;
            btnPatrimonio.UseVisualStyleBackColor = true;
            btnPatrimonio.Click += btnPatrimonio_Click;
            // 
            // txtEnd
            // 
            txtEnd.AnimateReadOnly = false;
            txtEnd.AutoCompleteMode = AutoCompleteMode.None;
            txtEnd.AutoCompleteSource = AutoCompleteSource.None;
            txtEnd.BackgroundImageLayout = ImageLayout.None;
            txtEnd.CharacterCasing = CharacterCasing.Normal;
            txtEnd.Depth = 0;
            txtEnd.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEnd.HideSelection = true;
            txtEnd.Hint = "Endereço:";
            txtEnd.ImeMode = ImeMode.Off;
            txtEnd.LeadingIcon = null;
            txtEnd.Location = new Point(32, 221);
            txtEnd.MaxLength = 32767;
            txtEnd.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEnd.Name = "txtEnd";
            txtEnd.PasswordChar = '\0';
            txtEnd.PrefixSuffixText = null;
            txtEnd.ReadOnly = false;
            txtEnd.RightToLeft = RightToLeft.No;
            txtEnd.SelectedText = "";
            txtEnd.SelectionLength = 0;
            txtEnd.SelectionStart = 0;
            txtEnd.ShortcutsEnabled = true;
            txtEnd.Size = new Size(489, 48);
            txtEnd.TabIndex = 4;
            txtEnd.TabStop = false;
            txtEnd.TextAlign = HorizontalAlignment.Left;
            txtEnd.TrailingIcon = null;
            txtEnd.UseSystemPasswordChar = false;
            // 
            // txtCidade
            // 
            txtCidade.AnimateReadOnly = false;
            txtCidade.AutoCompleteMode = AutoCompleteMode.None;
            txtCidade.AutoCompleteSource = AutoCompleteSource.None;
            txtCidade.BackgroundImageLayout = ImageLayout.None;
            txtCidade.CharacterCasing = CharacterCasing.Normal;
            txtCidade.Depth = 0;
            txtCidade.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCidade.HideSelection = true;
            txtCidade.Hint = "Cidade:";
            txtCidade.LeadingIcon = null;
            txtCidade.Location = new Point(32, 275);
            txtCidade.MaxLength = 32767;
            txtCidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCidade.Name = "txtCidade";
            txtCidade.PasswordChar = '\0';
            txtCidade.PrefixSuffixText = null;
            txtCidade.ReadOnly = false;
            txtCidade.RightToLeft = RightToLeft.No;
            txtCidade.SelectedText = "";
            txtCidade.SelectionLength = 0;
            txtCidade.SelectionStart = 0;
            txtCidade.ShortcutsEnabled = true;
            txtCidade.Size = new Size(489, 48);
            txtCidade.TabIndex = 5;
            txtCidade.TabStop = false;
            txtCidade.TextAlign = HorizontalAlignment.Left;
            txtCidade.TrailingIcon = null;
            txtCidade.UseSystemPasswordChar = false;
            // 
            // txtEstado
            // 
            txtEstado.AnimateReadOnly = false;
            txtEstado.AutoCompleteMode = AutoCompleteMode.None;
            txtEstado.AutoCompleteSource = AutoCompleteSource.None;
            txtEstado.BackgroundImageLayout = ImageLayout.None;
            txtEstado.CharacterCasing = CharacterCasing.Normal;
            txtEstado.Depth = 0;
            txtEstado.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEstado.HideSelection = true;
            txtEstado.Hint = "Estado:";
            txtEstado.LeadingIcon = null;
            txtEstado.Location = new Point(32, 329);
            txtEstado.MaxLength = 32767;
            txtEstado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEstado.Name = "txtEstado";
            txtEstado.PasswordChar = '\0';
            txtEstado.PrefixSuffixText = null;
            txtEstado.ReadOnly = false;
            txtEstado.RightToLeft = RightToLeft.No;
            txtEstado.SelectedText = "";
            txtEstado.SelectionLength = 0;
            txtEstado.SelectionStart = 0;
            txtEstado.ShortcutsEnabled = true;
            txtEstado.Size = new Size(489, 48);
            txtEstado.TabIndex = 6;
            txtEstado.TabStop = false;
            txtEstado.TextAlign = HorizontalAlignment.Left;
            txtEstado.TrailingIcon = null;
            txtEstado.UseSystemPasswordChar = false;
            // 
            // txtFunc
            // 
            txtFunc.AnimateReadOnly = false;
            txtFunc.AutoCompleteMode = AutoCompleteMode.None;
            txtFunc.AutoCompleteSource = AutoCompleteSource.None;
            txtFunc.BackgroundImageLayout = ImageLayout.None;
            txtFunc.CharacterCasing = CharacterCasing.Normal;
            txtFunc.Depth = 0;
            txtFunc.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFunc.HideSelection = true;
            txtFunc.Hint = "Quantidade de Funcionarios:";
            txtFunc.LeadingIcon = null;
            txtFunc.Location = new Point(32, 167);
            txtFunc.MaxLength = 32767;
            txtFunc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtFunc.Name = "txtFunc";
            txtFunc.PasswordChar = '\0';
            txtFunc.PrefixSuffixText = null;
            txtFunc.ReadOnly = false;
            txtFunc.RightToLeft = RightToLeft.No;
            txtFunc.SelectedText = "";
            txtFunc.SelectionLength = 0;
            txtFunc.SelectionStart = 0;
            txtFunc.ShortcutsEnabled = true;
            txtFunc.Size = new Size(489, 48);
            txtFunc.TabIndex = 2;
            txtFunc.TabStop = false;
            txtFunc.TextAlign = HorizontalAlignment.Left;
            txtFunc.TrailingIcon = null;
            txtFunc.UseSystemPasswordChar = false;
            // 
            // Empresa_LucasAlves
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 621);
            Controls.Add(txtFunc);
            Controls.Add(txtEstado);
            Controls.Add(txtCidade);
            Controls.Add(txtEnd);
            Controls.Add(btnPatrimonio);
            Controls.Add(btnCadastro);
            Controls.Add(txtValor);
            Controls.Add(txtEmpresa);
            Name = "Empresa_LucasAlves";
            Text = "Cadastre as Empresas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEmpresa;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValor;
        private ReaLTaiizor.Controls.MaterialButton btnCadastro;
        private ReaLTaiizor.Controls.MaterialButton btnPatrimonio;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEnd;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEstado;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtFunc;
    }
}
