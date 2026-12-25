namespace RusIronSlovarik
{
    partial class FormDictionery
    {
        /// <summary>
        /// Обязательная переменная конструктора.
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
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripMenu = new System.Windows.Forms.MenuStrip();
            this.DictioneryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.очиститьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ReferenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listViewlistWords = new System.Windows.Forms.ListView();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.textBoxRussianword = new System.Windows.Forms.TextBox();
            this.textBoxIronWord = new System.Windows.Forms.TextBox();
            this.labelPares = new System.Windows.Forms.Label();
            this.labelFound = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonAddӕ = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.menuStripMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMenu
            // 
            this.menuStripMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DictioneryToolStripMenuItem,
            this.ReferenceToolStripMenuItem});
            this.menuStripMenu.Location = new System.Drawing.Point(0, 0);
            this.menuStripMenu.Name = "menuStripMenu";
            this.menuStripMenu.Size = new System.Drawing.Size(784, 24);
            this.menuStripMenu.TabIndex = 0;
            this.menuStripMenu.Text = "menuStrip1";
            // 
            // DictioneryToolStripMenuItem
            // 
            this.DictioneryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.очиститьToolStripMenuItem});
            this.DictioneryToolStripMenuItem.Name = "DictioneryToolStripMenuItem";
            this.DictioneryToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.DictioneryToolStripMenuItem.Text = "Словарь";
            // 
            // очиститьToolStripMenuItem
            // 
            this.очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            this.очиститьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.очиститьToolStripMenuItem.Text = "Очистить";
            // 
            // ReferenceToolStripMenuItem
            // 
            this.ReferenceToolStripMenuItem.Name = "ReferenceToolStripMenuItem";
            this.ReferenceToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.ReferenceToolStripMenuItem.Text = "Спарвка";
            // 
            // listViewlistWords
            // 
            this.listViewlistWords.HideSelection = false;
            this.listViewlistWords.Location = new System.Drawing.Point(58, 166);
            this.listViewlistWords.Name = "listViewlistWords";
            this.listViewlistWords.Size = new System.Drawing.Size(506, 294);
            this.listViewlistWords.TabIndex = 1;
            this.listViewlistWords.UseCompatibleStateImageBehavior = false;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(616, 192);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(113, 34);
            this.buttonDelete.TabIndex = 2;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(645, 78);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(84, 32);
            this.buttonAdd.TabIndex = 3;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(58, 140);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(221, 20);
            this.textBoxSearch.TabIndex = 4;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // textBoxRussianword
            // 
            this.textBoxRussianword.Location = new System.Drawing.Point(58, 85);
            this.textBoxRussianword.Name = "textBoxRussianword";
            this.textBoxRussianword.Size = new System.Drawing.Size(221, 20);
            this.textBoxRussianword.TabIndex = 5;
            // 
            // textBoxIronWord
            // 
            this.textBoxIronWord.Location = new System.Drawing.Point(344, 85);
            this.textBoxIronWord.Name = "textBoxIronWord";
            this.textBoxIronWord.Size = new System.Drawing.Size(220, 20);
            this.textBoxIronWord.TabIndex = 6;
            // 
            // labelPares
            // 
            this.labelPares.AutoSize = true;
            this.labelPares.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPares.Location = new System.Drawing.Point(55, 482);
            this.labelPares.Name = "labelPares";
            this.labelPares.Size = new System.Drawing.Size(97, 16);
            this.labelPares.TabIndex = 7;
            this.labelPares.Text = "Всего пар: 0";
            // 
            // labelFound
            // 
            this.labelFound.AutoSize = true;
            this.labelFound.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFound.Location = new System.Drawing.Point(213, 482);
            this.labelFound.Name = "labelFound";
            this.labelFound.Size = new System.Drawing.Size(119, 16);
            this.labelFound.TabIndex = 8;
            this.labelFound.Text = "Найдено пар: 0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(60, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Русское слово:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(351, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "Осетинское слово:";
            // 
            // buttonAddӕ
            // 
            this.buttonAddӕ.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAddӕ.Location = new System.Drawing.Point(579, 78);
            this.buttonAddӕ.Name = "buttonAddӕ";
            this.buttonAddӕ.Size = new System.Drawing.Size(33, 32);
            this.buttonAddӕ.TabIndex = 11;
            this.buttonAddӕ.Text = "ӕ";
            this.buttonAddӕ.UseVisualStyleBackColor = true;
            this.buttonAddӕ.Click += new System.EventHandler(this.buttonAddӕ_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Поиск по русскому и осетинскому слову:";
            // 
            // FormDictionery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 511);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonAddӕ);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelFound);
            this.Controls.Add(this.labelPares);
            this.Controls.Add(this.textBoxIronWord);
            this.Controls.Add(this.textBoxRussianword);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.listViewlistWords);
            this.Controls.Add(this.menuStripMenu);
            this.MainMenuStrip = this.menuStripMenu;
            this.Name = "FormDictionery";
            this.Load += new System.EventHandler(this.FormDictionery_Load);
            this.menuStripMenu.ResumeLayout(false);
            this.menuStripMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMenu;
        private System.Windows.Forms.ToolStripMenuItem DictioneryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem очиститьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ReferenceToolStripMenuItem;
        private System.Windows.Forms.ListView listViewlistWords;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.TextBox textBoxRussianword;
        private System.Windows.Forms.TextBox textBoxIronWord;
        private System.Windows.Forms.Label labelPares;
        private System.Windows.Forms.Label labelFound;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonAddӕ;
        private System.Windows.Forms.Label label3;
    }
}

