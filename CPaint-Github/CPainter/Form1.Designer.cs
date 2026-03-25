
namespace CPainter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.RGBBox = new System.Windows.Forms.GroupBox();
            this.BlueText = new System.Windows.Forms.Label();
            this.BlueBar = new System.Windows.Forms.TrackBar();
            this.GreenBar = new System.Windows.Forms.TrackBar();
            this.RedText = new System.Windows.Forms.Label();
            this.GreenText = new System.Windows.Forms.Label();
            this.RedBar = new System.Windows.Forms.TrackBar();
            this.ToolList = new System.Windows.Forms.GroupBox();
            this.CirclePaint = new System.Windows.Forms.RadioButton();
            this.SquarePaintSelect = new System.Windows.Forms.RadioButton();
            this.EyedropperSelect = new System.Windows.Forms.RadioButton();
            this.PaintbrushSelect = new System.Windows.Forms.RadioButton();
            this.toolOptionsBox = new System.Windows.Forms.GroupBox();
            this.toolSCSizeTextbox = new System.Windows.Forms.TextBox();
            this.toolSCSizeLabel = new System.Windows.Forms.Label();
            this.toolFillSecondaryColorCheckBox = new System.Windows.Forms.CheckBox();
            this.addToolButton = new System.Windows.Forms.PictureBox();
            this.toolNameTextbox = new System.Windows.Forms.TextBox();
            this.toolSizeTextBox = new System.Windows.Forms.TextBox();
            this.toolSizeLabel = new System.Windows.Forms.Label();
            this.toolSelect = new System.Windows.Forms.ComboBox();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.editToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.undoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.SelectedColorPreview = new System.Windows.Forms.PictureBox();
            this.SecondaryColorPreview = new System.Windows.Forms.PictureBox();
            this.SwapColorButton = new System.Windows.Forms.PictureBox();
            this.canvas = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.RGBBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BlueBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GreenBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RedBar)).BeginInit();
            this.ToolList.SuspendLayout();
            this.toolOptionsBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.addToolButton)).BeginInit();
            this.menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SelectedColorPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SecondaryColorPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SwapColorButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // RGBBox
            // 
            this.RGBBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.RGBBox.BackColor = System.Drawing.SystemColors.Control;
            this.RGBBox.Controls.Add(this.BlueText);
            this.RGBBox.Controls.Add(this.BlueBar);
            this.RGBBox.Controls.Add(this.GreenBar);
            this.RGBBox.Controls.Add(this.RedText);
            this.RGBBox.Controls.Add(this.GreenText);
            this.RGBBox.Controls.Add(this.RedBar);
            this.RGBBox.Location = new System.Drawing.Point(12, 476);
            this.RGBBox.Name = "RGBBox";
            this.RGBBox.Size = new System.Drawing.Size(272, 117);
            this.RGBBox.TabIndex = 0;
            this.RGBBox.TabStop = false;
            this.RGBBox.Text = "RGB";
            // 
            // BlueText
            // 
            this.BlueText.CausesValidation = false;
            this.BlueText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.BlueText.Location = new System.Drawing.Point(18, 66);
            this.BlueText.Name = "BlueText";
            this.BlueText.Size = new System.Drawing.Size(64, 23);
            this.BlueText.TabIndex = 3;
            this.BlueText.Text = "B: 255";
            // 
            // BlueBar
            // 
            this.BlueBar.Location = new System.Drawing.Point(88, 66);
            this.BlueBar.Maximum = 255;
            this.BlueBar.Name = "BlueBar";
            this.BlueBar.Size = new System.Drawing.Size(178, 45);
            this.BlueBar.TabIndex = 2;
            this.BlueBar.Scroll += new System.EventHandler(this.BlueBar_Scroll);
            // 
            // GreenBar
            // 
            this.GreenBar.BackColor = System.Drawing.SystemColors.Control;
            this.GreenBar.Location = new System.Drawing.Point(88, 38);
            this.GreenBar.Maximum = 255;
            this.GreenBar.Name = "GreenBar";
            this.GreenBar.Size = new System.Drawing.Size(178, 45);
            this.GreenBar.TabIndex = 4;
            this.GreenBar.Scroll += new System.EventHandler(this.GreenBar_Scroll);
            // 
            // RedText
            // 
            this.RedText.CausesValidation = false;
            this.RedText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.RedText.Location = new System.Drawing.Point(18, 16);
            this.RedText.Name = "RedText";
            this.RedText.Size = new System.Drawing.Size(64, 23);
            this.RedText.TabIndex = 1;
            this.RedText.Text = "R: 255";
            // 
            // GreenText
            // 
            this.GreenText.CausesValidation = false;
            this.GreenText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.GreenText.Location = new System.Drawing.Point(18, 43);
            this.GreenText.Name = "GreenText";
            this.GreenText.Size = new System.Drawing.Size(64, 23);
            this.GreenText.TabIndex = 5;
            this.GreenText.Text = "G: 255";
            // 
            // RedBar
            // 
            this.RedBar.Location = new System.Drawing.Point(88, 16);
            this.RedBar.Maximum = 255;
            this.RedBar.Name = "RedBar";
            this.RedBar.Size = new System.Drawing.Size(178, 45);
            this.RedBar.TabIndex = 0;
            this.RedBar.Scroll += new System.EventHandler(this.RedBar_Scroll);
            // 
            // ToolList
            // 
            this.ToolList.BackColor = System.Drawing.SystemColors.Control;
            this.ToolList.Controls.Add(this.CirclePaint);
            this.ToolList.Controls.Add(this.SquarePaintSelect);
            this.ToolList.Controls.Add(this.EyedropperSelect);
            this.ToolList.Controls.Add(this.PaintbrushSelect);
            this.ToolList.Location = new System.Drawing.Point(0, 89);
            this.ToolList.Name = "ToolList";
            this.ToolList.Size = new System.Drawing.Size(76, 200);
            this.ToolList.TabIndex = 2;
            this.ToolList.TabStop = false;
            this.ToolList.Text = "Tools";
            // 
            // CirclePaint
            // 
            this.CirclePaint.Appearance = System.Windows.Forms.Appearance.Button;
            this.CirclePaint.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CirclePaint.Image = global::CPainter.Properties.Resources.CirclePaint;
            this.CirclePaint.Location = new System.Drawing.Point(12, 151);
            this.CirclePaint.Name = "CirclePaint";
            this.CirclePaint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.CirclePaint.Size = new System.Drawing.Size(38, 38);
            this.CirclePaint.TabIndex = 6;
            this.CirclePaint.UseVisualStyleBackColor = true;
            this.CirclePaint.CheckedChanged += new System.EventHandler(this.CirclePaint_CheckedChanged);
            // 
            // SquarePaintSelect
            // 
            this.SquarePaintSelect.Appearance = System.Windows.Forms.Appearance.Button;
            this.SquarePaintSelect.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.SquarePaintSelect.Image = ((System.Drawing.Image)(resources.GetObject("SquarePaintSelect.Image")));
            this.SquarePaintSelect.Location = new System.Drawing.Point(12, 107);
            this.SquarePaintSelect.Name = "SquarePaintSelect";
            this.SquarePaintSelect.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.SquarePaintSelect.Size = new System.Drawing.Size(38, 38);
            this.SquarePaintSelect.TabIndex = 5;
            this.SquarePaintSelect.UseVisualStyleBackColor = true;
            this.SquarePaintSelect.CheckedChanged += new System.EventHandler(this.SquarePaintSelect_CheckedChanged);
            // 
            // EyedropperSelect
            // 
            this.EyedropperSelect.Appearance = System.Windows.Forms.Appearance.Button;
            this.EyedropperSelect.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.EyedropperSelect.Image = global::CPainter.Properties.Resources.Eyedropper;
            this.EyedropperSelect.Location = new System.Drawing.Point(12, 63);
            this.EyedropperSelect.Name = "EyedropperSelect";
            this.EyedropperSelect.Size = new System.Drawing.Size(38, 38);
            this.EyedropperSelect.TabIndex = 4;
            this.EyedropperSelect.UseVisualStyleBackColor = true;
            this.EyedropperSelect.CheckedChanged += new System.EventHandler(this.EyedropperSelect_CheckedChanged);
            // 
            // PaintbrushSelect
            // 
            this.PaintbrushSelect.Appearance = System.Windows.Forms.Appearance.Button;
            this.PaintbrushSelect.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PaintbrushSelect.Checked = true;
            this.PaintbrushSelect.Image = global::CPainter.Properties.Resources.Paintbrush;
            this.PaintbrushSelect.Location = new System.Drawing.Point(12, 19);
            this.PaintbrushSelect.Name = "PaintbrushSelect";
            this.PaintbrushSelect.Size = new System.Drawing.Size(38, 38);
            this.PaintbrushSelect.TabIndex = 3;
            this.PaintbrushSelect.TabStop = true;
            this.PaintbrushSelect.UseVisualStyleBackColor = true;
            this.PaintbrushSelect.CheckedChanged += new System.EventHandler(this.PaintbrushSelect_CheckedChanged);
            // 
            // toolOptionsBox
            // 
            this.toolOptionsBox.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toolOptionsBox.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.toolOptionsBox.Controls.Add(this.toolSCSizeTextbox);
            this.toolOptionsBox.Controls.Add(this.toolSCSizeLabel);
            this.toolOptionsBox.Controls.Add(this.toolFillSecondaryColorCheckBox);
            this.toolOptionsBox.Controls.Add(this.addToolButton);
            this.toolOptionsBox.Controls.Add(this.toolNameTextbox);
            this.toolOptionsBox.Controls.Add(this.toolSizeTextBox);
            this.toolOptionsBox.Controls.Add(this.toolSizeLabel);
            this.toolOptionsBox.Controls.Add(this.toolSelect);
            this.toolOptionsBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolOptionsBox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.toolOptionsBox.Location = new System.Drawing.Point(861, 368);
            this.toolOptionsBox.Name = "toolOptionsBox";
            this.toolOptionsBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.toolOptionsBox.Size = new System.Drawing.Size(181, 191);
            this.toolOptionsBox.TabIndex = 7;
            this.toolOptionsBox.TabStop = false;
            this.toolOptionsBox.Text = "Tool Options";
            // 
            // toolSCSizeTextbox
            // 
            this.toolSCSizeTextbox.Location = new System.Drawing.Point(75, 146);
            this.toolSCSizeTextbox.Name = "toolSCSizeTextbox";
            this.toolSCSizeTextbox.Size = new System.Drawing.Size(100, 20);
            this.toolSCSizeTextbox.TabIndex = 7;
            this.toolSCSizeTextbox.TextChanged += new System.EventHandler(this.toolSCSizeTextboxEdit);
            // 
            // toolSCSizeLabel
            // 
            this.toolSCSizeLabel.AutoSize = true;
            this.toolSCSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolSCSizeLabel.Location = new System.Drawing.Point(21, 147);
            this.toolSCSizeLabel.Name = "toolSCSizeLabel";
            this.toolSCSizeLabel.Size = new System.Drawing.Size(61, 16);
            this.toolSCSizeLabel.TabIndex = 6;
            this.toolSCSizeLabel.Text = "SC Size: ";
            // 
            // toolFillSecondaryColorCheckBox
            // 
            this.toolFillSecondaryColorCheckBox.AutoSize = true;
            this.toolFillSecondaryColorCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolFillSecondaryColorCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolFillSecondaryColorCheckBox.Location = new System.Drawing.Point(20, 121);
            this.toolFillSecondaryColorCheckBox.Name = "toolFillSecondaryColorCheckBox";
            this.toolFillSecondaryColorCheckBox.Size = new System.Drawing.Size(151, 20);
            this.toolFillSecondaryColorCheckBox.TabIndex = 5;
            this.toolFillSecondaryColorCheckBox.Text = "Fill Secondary Color:";
            this.toolFillSecondaryColorCheckBox.UseVisualStyleBackColor = true;
            this.toolFillSecondaryColorCheckBox.CheckedChanged += new System.EventHandler(this.toolFillSecondaryColorCheckBoxCheckChanged);
            // 
            // addToolButton
            // 
            this.addToolButton.BackgroundImage = global::CPainter.Properties.Resources.AddButton;
            this.addToolButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.addToolButton.Location = new System.Drawing.Point(147, 19);
            this.addToolButton.Name = "addToolButton";
            this.addToolButton.Size = new System.Drawing.Size(24, 24);
            this.addToolButton.TabIndex = 4;
            this.addToolButton.TabStop = false;
            this.addToolButton.Click += new System.EventHandler(this.addToolButton_Click);
            // 
            // toolNameTextbox
            // 
            this.toolNameTextbox.Location = new System.Drawing.Point(24, 46);
            this.toolNameTextbox.Name = "toolNameTextbox";
            this.toolNameTextbox.Size = new System.Drawing.Size(147, 20);
            this.toolNameTextbox.TabIndex = 3;
            this.toolNameTextbox.TextChanged += new System.EventHandler(this.toolNameTextboxEdit);
            // 
            // toolSizeTextBox
            // 
            this.toolSizeTextBox.Location = new System.Drawing.Point(61, 95);
            this.toolSizeTextBox.Name = "toolSizeTextBox";
            this.toolSizeTextBox.Size = new System.Drawing.Size(110, 20);
            this.toolSizeTextBox.TabIndex = 2;
            this.toolSizeTextBox.TextChanged += new System.EventHandler(this.toolSizeTextboxEdit);
            // 
            // toolSizeLabel
            // 
            this.toolSizeLabel.AutoSize = true;
            this.toolSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolSizeLabel.Location = new System.Drawing.Point(21, 95);
            this.toolSizeLabel.Name = "toolSizeLabel";
            this.toolSizeLabel.Size = new System.Drawing.Size(40, 16);
            this.toolSizeLabel.TabIndex = 1;
            this.toolSizeLabel.Text = "Size: ";
            // 
            // toolSelect
            // 
            this.toolSelect.FormattingEnabled = true;
            this.toolSelect.Location = new System.Drawing.Point(24, 19);
            this.toolSelect.MaxDropDownItems = 20;
            this.toolSelect.Name = "toolSelect";
            this.toolSelect.Size = new System.Drawing.Size(122, 21);
            this.toolSelect.TabIndex = 0;
            this.toolSelect.SelectedIndexChanged += new System.EventHandler(this.toolSelectChangeTool);
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem1});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1054, 24);
            this.menuStrip.TabIndex = 9;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.exitToolStripMenuItem,
            this.toolStripSeparator1});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(183, 6);
            // 
            // editToolStripMenuItem1
            // 
            this.editToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.undoToolStripMenuItem,
            this.redoToolStripMenuItem});
            this.editToolStripMenuItem1.Name = "editToolStripMenuItem1";
            this.editToolStripMenuItem1.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem1.Text = "Edit";
            // 
            // undoToolStripMenuItem
            // 
            this.undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            this.undoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.undoToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.undoToolStripMenuItem.Text = "Undo";
            this.undoToolStripMenuItem.Click += new System.EventHandler(this.undoToolStripMenuItem_Click);
            // 
            // redoToolStripMenuItem
            // 
            this.redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            this.redoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.redoToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.redoToolStripMenuItem.Text = "Redo";
            this.redoToolStripMenuItem.Click += new System.EventHandler(this.redoToolStripMenuItem_Click);
            // 
            // SelectedColorPreview
            // 
            this.SelectedColorPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SelectedColorPreview.BackColor = System.Drawing.Color.Red;
            this.SelectedColorPreview.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SelectedColorPreview.Location = new System.Drawing.Point(12, 394);
            this.SelectedColorPreview.Name = "SelectedColorPreview";
            this.SelectedColorPreview.Size = new System.Drawing.Size(64, 64);
            this.SelectedColorPreview.TabIndex = 1;
            this.SelectedColorPreview.TabStop = false;
            // 
            // SecondaryColorPreview
            // 
            this.SecondaryColorPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SecondaryColorPreview.BackColor = System.Drawing.Color.Red;
            this.SecondaryColorPreview.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SecondaryColorPreview.Location = new System.Drawing.Point(30, 406);
            this.SecondaryColorPreview.Name = "SecondaryColorPreview";
            this.SecondaryColorPreview.Size = new System.Drawing.Size(64, 64);
            this.SecondaryColorPreview.TabIndex = 3;
            this.SecondaryColorPreview.TabStop = false;
            this.SecondaryColorPreview.Click += new System.EventHandler(this.SecondaryColorPreview_Click);
            // 
            // SwapColorButton
            // 
            this.SwapColorButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SwapColorButton.BackColor = System.Drawing.Color.Transparent;
            this.SwapColorButton.BackgroundImage = global::CPainter.Properties.Resources.SwapSelectedColor;
            this.SwapColorButton.Location = new System.Drawing.Point(68, 376);
            this.SwapColorButton.Name = "SwapColorButton";
            this.SwapColorButton.Size = new System.Drawing.Size(34, 34);
            this.SwapColorButton.TabIndex = 5;
            this.SwapColorButton.TabStop = false;
            this.SwapColorButton.Click += new System.EventHandler(this.SwapColorButton_Click);
            // 
            // canvas
            // 
            this.canvas.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.canvas.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.canvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.canvas.Location = new System.Drawing.Point(320, 64);
            this.canvas.MinimumSize = new System.Drawing.Size(512, 512);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(512, 512);
            this.canvas.TabIndex = 10;
            this.canvas.TabStop = false;
            this.canvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseDown);
            this.canvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseMove);
            this.canvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseUp);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1054, 605);
            this.Controls.Add(this.toolOptionsBox);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.ToolList);
            this.Controls.Add(this.SelectedColorPreview);
            this.Controls.Add(this.RGBBox);
            this.Controls.Add(this.SecondaryColorPreview);
            this.Controls.Add(this.SwapColorButton);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Form1";
            this.Text = "CPainter";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_Closing);
            this.RGBBox.ResumeLayout(false);
            this.RGBBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BlueBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GreenBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RedBar)).EndInit();
            this.ToolList.ResumeLayout(false);
            this.toolOptionsBox.ResumeLayout(false);
            this.toolOptionsBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.addToolButton)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SelectedColorPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SecondaryColorPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SwapColorButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox RGBBox;
        private System.Windows.Forms.TrackBar RedBar;
        private System.Windows.Forms.Label RedText;
        private System.Windows.Forms.Label GreenText;
        private System.Windows.Forms.TrackBar GreenBar;
        private System.Windows.Forms.Label BlueText;
        private System.Windows.Forms.TrackBar BlueBar;
        private System.Windows.Forms.PictureBox SelectedColorPreview;
        private System.Windows.Forms.GroupBox ToolList;
        private System.Windows.Forms.RadioButton PaintbrushSelect;
        private System.Windows.Forms.RadioButton EyedropperSelect;
        private System.Windows.Forms.PictureBox SecondaryColorPreview;
        private System.Windows.Forms.PictureBox SwapColorButton;
        private System.Windows.Forms.GroupBox toolOptionsBox;
        private System.Windows.Forms.TextBox toolSizeTextBox;
        private System.Windows.Forms.Label toolSizeLabel;
        private System.Windows.Forms.ComboBox toolSelect;
        private System.Windows.Forms.TextBox toolNameTextbox;
        private System.Windows.Forms.PictureBox addToolButton;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.RadioButton SquarePaintSelect;
        private System.Windows.Forms.RadioButton CirclePaint;
        private System.Windows.Forms.CheckBox toolFillSecondaryColorCheckBox;
        private System.Windows.Forms.TextBox toolSCSizeTextbox;
        private System.Windows.Forms.Label toolSCSizeLabel;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.PictureBox canvas;
        private System.Windows.Forms.ToolStripMenuItem undoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

