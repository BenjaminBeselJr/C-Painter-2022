using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CPainter
{
    public partial class Form1 : Form
    {
        //The selected colors are stored as arrays to allow for easy editing of each color (r, g, b)
        int[] selectedColor = new int[3];
        int[] secondaryColor = new int[3];

        //Drawing variables
        int x = -1;
        int y = -1;
        bool moving = false;
        int paintMethod = 1;
        Graphics paintedImage;
        Pen p = new Pen(Color.Black, 5);
        bool fillSC = false;
        Pen sp = new Pen(Color.Black, 5);
        Pen borderp = new Pen(Color.Black, 5);
        SolidBrush sb = new SolidBrush(Color.Black);

        //Undo and Redo variables
        List<Bitmap> actions = new List<Bitmap>();
        int editIndex;

        //Save variables
        Bitmap drawing;
        bool saved;
        string fileName;
        int extension;

        //Tool variables
        List<PenTool> paintTools = new List<PenTool>();

        public void UpdateFormName()
        {
            if(fileName == "")
            {
                this.Text = "CPainter - New Drawing";
            }
            else
            {
                this.Text = $"CPainter - {fileName}";
            }
            if(saved == false)
            {
                this.Text += "*";
            }
        }

        public void UpdateSColor()
        {
            SelectedColorPreview.BackColor = Color.FromArgb(selectedColor[0], selectedColor[1], selectedColor[2]);
            p.Color = Color.FromArgb(selectedColor[0], selectedColor[1], selectedColor[2]);
            borderp.Color = Color.FromArgb(selectedColor[0], selectedColor[1], selectedColor[2]);

            sb.Color = Color.FromArgb(selectedColor[0], selectedColor[1], selectedColor[2]);

            RedText.Text = $"R: {selectedColor[0]}";
            GreenText.Text = $"G: {selectedColor[1]}";
            BlueText.Text = $"B: {selectedColor[2]}";

            RedBar.Value = selectedColor[0];
            GreenBar.Value = selectedColor[1];
            BlueBar.Value = selectedColor[2];
        }
        public void UpdateSecondaryColor()
        {
            SecondaryColorPreview.BackColor = Color.FromArgb(secondaryColor[0], secondaryColor[1], secondaryColor[2]);
            sp.Color = Color.FromArgb(secondaryColor[0], secondaryColor[1], secondaryColor[2]);
        }
        public void SwapColor()
        {
            (selectedColor, secondaryColor) = (secondaryColor, selectedColor);
            UpdateSColor();
            UpdateSecondaryColor();
        }

        public void UpdateToolList(int selected = 0)
        {
            toolSelect.Items.Clear();
            foreach (PenTool ptl in paintTools)
            {
                toolSelect.Items.Add(ptl.name);
            }
            if (toolSelect.Items.Count >= selected + 1)
            {
                toolSelect.SelectedIndex = selected;
            }
            UpdateSelectedTool();

        }

        public void UpdateSelectedTool()
        {
            int selected = toolSelect.SelectedIndex;
            if (paintTools.Count > (selected) && selected >= 0)
            {
                toolSelect.Text = paintTools[selected].name;
                toolNameTextbox.Text = paintTools[selected].name;
                toolSizeTextBox.Text = paintTools[selected].penSize.ToString();
                toolFillSecondaryColorCheckBox.Checked = paintTools[selected].fillSC;
                toolSCSizeTextbox.Text = paintTools[selected].scPenSize.ToString();
            }
            UpdateTool();
        }

        public void UpdateTool()
        {
            int selected = toolSelect.SelectedIndex;
            if (paintTools.Count > (selected) && selected >= 0)
            {
                if (paintTools[selected].fillSC)
                {
                    sp.Width = paintTools[selected].scPenSize;
                    borderp.Width = paintTools[selected].penSize + paintTools[selected].scPenSize;
                }
                else
                {
                    borderp.Width = 0;
                    sp.Width = 0;
                }
                p.Width = paintTools[selected].penSize;

                fillSC = paintTools[selected].fillSC;
            }

        }

        public Form1()
        {

            InitializeComponent();
            saveFileDialog1.InitialDirectory = @"C:\";
            saveFileDialog1.RestoreDirectory = true;
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.RestoreDirectory = true;
            p.StartCap = p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            sp.StartCap = sp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            borderp.StartCap = sp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            //Program starts with white and black as the selected colors


            selectedColor[0] = 0;
            selectedColor[1] = 0;
            selectedColor[2] = 0;

            secondaryColor[0] = 255;
            secondaryColor[1] = 255;
            secondaryColor[2] = 255;

            UpdateSColor();
            UpdateSecondaryColor();

            paintTools.Add(new PenTool("Pencil"));
            paintTools.Add(new PenTool("Paintbrush", 10));
            paintTools.Add(new PenTool("Stamp", 10, true, 20));
            UpdateToolList();

            //Create canvas
            CreateCanvas();
            
        }

        public void CreateCanvas(Image image = null)
        {
            //Reset canvas and edits
            if(image != null)
            {
                drawing = (Bitmap)image.Clone();
            }
            else
            {
                if (drawing != null)
                {
                    drawing.Dispose();
                }
                drawing = new Bitmap(512, 512);
            }
            if (actions != null)
            {
                foreach (Bitmap b in actions)
                {
                    b.Dispose();
                }
            }
            actions.Clear();
            editIndex = 0;
            paintedImage = canvas.CreateGraphics();
            paintedImage.DrawImage(drawing, 0, 0, drawing.Width, drawing.Height);
            paintedImage.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            UpdateGraphics();
            if (image == null)
            {
                paintedImage.Clear(Color.White);
            }
            UpdateDrawing();
            actions.Add(drawing.Clone(canvas.ClientRectangle, System.Drawing.Imaging.PixelFormat.DontCare));
            UpdateEditButtons();
            UpdateGraphics();
            UpdateDrawing();

            //Reset save properties
            saved = false;
            fileName = "";
            extension = 0;
            UpdateFormName();
        }

        //Color Selection Methods
        private void RedBar_Scroll(object sender, EventArgs e)
        {
            selectedColor[0] = RedBar.Value;
            UpdateSColor();
        }

        private void BlueBar_Scroll(object sender, EventArgs e)
        {
            selectedColor[2] = BlueBar.Value;
            UpdateSColor();
        }

        private void GreenBar_Scroll(object sender, EventArgs e)
        {
            selectedColor[1] = GreenBar.Value;
            UpdateSColor();
        }

        private void SecondaryColorPreview_Click(object sender, EventArgs e)
        {
            SwapColor();
        }

        private void SwapColorButton_Click(object sender, EventArgs e)
        {
            SwapColor();
        }

        //Drawing Methods
        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            switch (paintMethod)
            {
                case 1:
                    moving = true;
                    x = e.X;
                    y = e.Y;
                    canvas.Cursor = Cursors.Cross;
                    break;
                case 2:
                    Color pickedColor = drawing.GetPixel(e.Location.X, e.Location.Y);
                    selectedColor[0] = pickedColor.R;
                    selectedColor[1] = pickedColor.G;
                    selectedColor[2] = pickedColor.B;
                    UpdateSColor();
                    break;
                case 3:
                    UpdateGraphics();
                    moving = false;
                    if (fillSC)
                    {
                        paintedImage.DrawRectangle(borderp, e.X - (borderp.Width / 2), e.Y - (borderp.Width / 2), borderp.Width, borderp.Width);
                        paintedImage.DrawRectangle(sp, e.X - (sp.Width / 2), e.Y - (sp.Width / 2), sp.Width, sp.Width);
                    }
                    else
                    {
                        paintedImage.DrawRectangle(p, e.X - (p.Width / 2), e.Y - (p.Width / 2), p.Width, p.Width);
                    }
                    FinalizeDrawing();
                    saved = false;
                    UpdateFormName();
                    break;
                case 4:
                    UpdateGraphics();
                    moving = false;
                    if (fillSC)
                    {
                        paintedImage.DrawEllipse(borderp, e.X - (borderp.Width / 2), e.Y - (borderp.Width / 2), borderp.Width, borderp.Width);
                        paintedImage.DrawEllipse(sp, e.X - (sp.Width / 2), e.Y - (sp.Width / 2), sp.Width, sp.Width);
                    }
                    else
                    {
                        paintedImage.DrawEllipse(p, e.X- (p.Width / 2), e.Y - (p.Width / 2), p.Width, p.Width);
                    }
                    FinalizeDrawing();
                    saved = false;
                    UpdateFormName();
                    break;
            }
           
        }

        private void canvas_MouseUp(object sender, MouseEventArgs e)
        {
            switch (paintMethod)
            {
                case 1:
                    moving = false;
                    canvas.Cursor = Cursors.Default;
                    saved = false;
                    FinalizeDrawing();
                    UpdateFormName();
                    break;
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            switch (paintMethod)
            {
                case 1:
                    if (moving)
                    {
                        UpdateGraphics();
                        paintedImage.DrawLine(p, new Point(x, y), e.Location);

                        x = e.X;
                        y = e.Y;
                        UpdateDrawing();
                    }
                    break;
            }
        }

        //Drawing Updating Methods
        public void UpdateGraphics()
        {
            paintedImage = Graphics.FromImage(drawing);
        }

        public void UpdateDrawing()
        {
            canvas.Image = drawing;
        }

        public void FinalizeDrawing()
        {
            UpdateDrawing();
            if(actions.Count > editIndex + 1)
            {
                for(int i = (actions.Count - editIndex - 1); i > 0; i--)
                {
                    actions[actions.Count - 1].Dispose();
                    actions.RemoveAt(actions.Count - 1);
                }
            }
            actions.Add(drawing.Clone(canvas.ClientRectangle, System.Drawing.Imaging.PixelFormat.DontCare));
            if (actions.Count > 11)
            {
                actions[0].Dispose();
                actions.RemoveAt(0);
            }
            else
            {
                editIndex++;
            }
            UpdateEditButtons();
        }

        //Undo and Redo Methods
        public void UpdateEditButtons()
        {
            if(editIndex > 0)
            {
                undoToolStripMenuItem.Enabled = true;
            }
            else
            {
                undoToolStripMenuItem.Enabled = false;
            }

            if (editIndex < actions.Count - 1)
            {
                redoToolStripMenuItem.Enabled = true;
            }
            else
            {
                redoToolStripMenuItem.Enabled = false;
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (editIndex > 0)
            {
                editIndex--;
                drawing = actions[editIndex].Clone(canvas.ClientRectangle, System.Drawing.Imaging.PixelFormat.DontCare);
                UpdateGraphics();
                UpdateDrawing();
            }
            UpdateEditButtons();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(editIndex < actions.Count - 1)
            {
                editIndex++;
                drawing = actions[editIndex].Clone(canvas.ClientRectangle, System.Drawing.Imaging.PixelFormat.DontCare);
                UpdateGraphics();
                UpdateDrawing();
            }
            UpdateEditButtons();
        }

        //Tool Methods
        private void toolSelectChangeTool(object sender, EventArgs e)
        {
            UpdateSelectedTool();
        }

        private void toolNameTextboxEdit(object sender, EventArgs e)
        {
            if (toolNameTextbox.Text != "")
            {
                paintTools[toolSelect.SelectedIndex].name = toolNameTextbox.Text;
                int selectedT = toolSelect.SelectedIndex;
                UpdateToolList(selectedT);
            }
        }

        private void toolSizeTextboxEdit(object sender, EventArgs e)
        {
            if (toolSelect.SelectedIndex >= 0)
            {
                double newSize = 0;
                if (double.TryParse(toolSizeTextBox.Text, out newSize))
                {
                    paintTools[toolSelect.SelectedIndex].penSize = Convert.ToSingle(newSize);
                }
            }
            int selectedT = toolSelect.SelectedIndex;
            UpdateToolList(selectedT);
        }

        private void toolSCSizeTextboxEdit(object sender, EventArgs e)
        {
            if (toolSelect.SelectedIndex >= 0)
            {
                double newSize = 0;
                if (double.TryParse(toolSCSizeTextbox.Text, out newSize))
                {
                    paintTools[toolSelect.SelectedIndex].scPenSize = Convert.ToSingle(newSize);
                }
            }
            int selectedT = toolSelect.SelectedIndex;
            UpdateToolList(selectedT);
        }

        private void toolFillSecondaryColorCheckBoxCheckChanged(object sender, EventArgs e)
        {
            if (toolSelect.SelectedIndex >= 0)
            {
                paintTools[toolSelect.SelectedIndex].fillSC = toolFillSecondaryColorCheckBox.Checked;
            }
            int selectedT = toolSelect.SelectedIndex;
            UpdateToolList(selectedT);
        }

        private void addToolButton_Click(object sender, EventArgs e)
        {
            if (toolSelect.Items.Count > 0 && toolSelect.SelectedIndex >= 0)
            {
                PenTool prevTool = paintTools[toolSelect.SelectedIndex];
                PenTool newTool = new PenTool(prevTool.name + " - Copy");
                newTool.penSize = prevTool.penSize;
                newTool.fillSC = prevTool.fillSC;
                newTool.scPenSize = prevTool.scPenSize;

                paintTools.Add(newTool);
                UpdateToolList(paintTools.Count - 1);
            }
        }

        //Exit Methods
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Closing(object sender, FormClosingEventArgs e)
        {
            DialogResult dialog;
            if (!saved)
            {
                if (fileName == "")
                {
                    dialog = MessageBox.Show("You have not saved your drawing. Are you sure you want to close CPaint?", "You have not saved your drawing yet.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                }
                else
                {
                    dialog = MessageBox.Show("You have not saved your changes. Are you sure you want to close CPaint?", $"You have unsaved changes to {fileName}.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                }
                e.Cancel = (dialog == DialogResult.No);
            }
        }

        //Save and Open Methods
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            if (!saved)
            {
                if (fileName == "")
                {
                    dialog = MessageBox.Show("You have not saved your drawing. Are you sure you want to open a file?", "You have not saved your drawing yet.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                }
                else
                {
                    dialog = MessageBox.Show("You have not saved your changes. Are you sure you want to open a file?", $"You have unsaved changes to {fileName}.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                }

                if(dialog == DialogResult.Yes)
                {
                    openFileDialog1.CheckFileExists = true;
                    openFileDialog1.CheckPathExists = true;
                    openFileDialog1.Filter = "Image Files(*.BMP;*.JPG;*.png)|*.BMP;*.JPG;*.png";
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        Image OpenedFile = Image.FromFile(openFileDialog1.FileName);
                        if (OpenedFile.Width < 512 || OpenedFile.Height < 512)
                        {
                            MessageBox.Show("The imported image is too small! The image must be 512x512 pixels or greater.", "You cannot import this image", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if(OpenedFile.Width > 512 || OpenedFile.Height > 512) 
                        {
                            DialogResult warning;
                            warning = MessageBox.Show("The imported image is larger than 512 by 512 pixels. Do you still want to continue importing the image?", "The imported image is not the correct size.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (warning == DialogResult.Yes)
                            {
                                CreateCanvas(OpenedFile);
                            }
                        }
                        else
                        {
                            CreateCanvas(OpenedFile);
                        }
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(fileName == "")
            {
                saveAsToolStripMenuItem_Click(sender, e);
            }
            else
            {
                FileStream fs = File.Open(fileName, FileMode.Open, FileAccess.Write);
                switch(extension)
                {
                    case 1:
                        this.canvas.Image.Save(fs, System.Drawing.Imaging.ImageFormat.Png);
                        extension = 1;
                        break;
                }
                fs.Close();
                saved = true;
                UpdateFormName();
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            saveFileDialog1.CheckFileExists = false;
            saveFileDialog1.CheckPathExists = true;
            saveFileDialog1.Filter = "Png Image (*.png)|*.png";
            saveFileDialog1.Title = "Save an Image File";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (saveFileDialog1.FileName != "")
                {
                    FileStream fs = (FileStream)saveFileDialog1.OpenFile();
                    switch (saveFileDialog1.FilterIndex)
                    {
                        case 1:
                            this.canvas.Image.Save(fs, System.Drawing.Imaging.ImageFormat.Png);
                            extension = 1;
                            break;
                    }
                    fs.Close();
                    saved = true;
                    fileName = saveFileDialog1.FileName;
                    UpdateFormName();
                }
            }
        }

        //Painting tool Select
        private void PaintbrushSelect_CheckedChanged(object sender, EventArgs e)
        {
            paintMethod = 1;
        }

        private void EyedropperSelect_CheckedChanged(object sender, EventArgs e)
        {
            paintMethod = 2;
        }

        private void SquarePaintSelect_CheckedChanged(object sender, EventArgs e)
        {
            paintMethod = 3;
        }

        private void CirclePaint_CheckedChanged(object sender, EventArgs e)
        {
            paintMethod = 4;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateCanvas();
        }
    }
}
