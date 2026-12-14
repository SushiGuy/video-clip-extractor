using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace videoClipExtractor
{
    public partial class Form1 : Form
    {
        private string selectedVideoFilepath = "";
        private string defaultTimeValue = "00:00:00";
        private string outputFileModifier = "-CLIP";
        private string openFileDialogFilter = "MP4 files (*.mp4)|*.mp4|MKV files (*.mkv)|*.mkv|AVI files (*.avi)|*.avi";
        private string openFileDialogTypesLabel = ".mp4 .mkv .avi";

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }
        private void InitializeForm()
        {
            resetFields();
        }

        private void resetFields()
        {
            openFileDialog1.FileName = "";
            labelFileTypesSupported.Text = openFileDialogTypesLabel;
            textBox1.Text = "";
            textBoxFrom.Text = defaultTimeValue;
            textBoxTo.Text = defaultTimeValue;
            labelOutputFile.Text = "";
            labelOutputFileLabel.Visible = false;
            labelOutputLength.Text = "";
            labelOutputLengthLabel.Visible = false;
        }

        private void chooseVideoFile()
        {
            openFileDialog1.DefaultExt = "mp4";
            openFileDialog1.Filter = openFileDialogFilter;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedVideoFilepath
                    = textBox1.Text
                    = openFileDialog1.FileName;
            }
            videoFileChosen();
        }

        private void videoFileChosen()
        {
            if (string.IsNullOrEmpty(selectedVideoFilepath))
            {
                showVideoFileName(false, "", "");
            }
            else
            {
                string outputFileName = Path.GetDirectoryName(selectedVideoFilepath)
                    + "\\" + Path.GetFileNameWithoutExtension(selectedVideoFilepath)
                    + outputFileModifier
                    + Path.GetExtension(selectedVideoFilepath);

                showVideoFileName(true, outputFileName, "00:jer:00");
            }
        }

        private void videoFileGetProperties()
        {
            List<string> arrHeaders = new List<string>();

            Shell32.Shell shell = new Shell32.Shell();
            Shell32.Folder objFolder;

            objFolder = shell.NameSpace(Path.GetDirectoryName(selectedVideoFilepath));

            for (int i = 0; i < short.MaxValue; i++)
            {
                string header = objFolder.GetDetailsOf(null, i);
                if (String.IsNullOrEmpty(header))
                    break;
                arrHeaders.Add(header);
            }

            foreach (Shell32.FolderItem2 item in objFolder.Items())
            {
                for (int i = 0; i < arrHeaders.Count; i++)
                {
                    textBoxFileDetails.AppendText(
                      $"{i}\t{arrHeaders[i]}: {objFolder.GetDetailsOf(item, i)}"
                    );
                }
            }
        }

        private void showVideoFileName(bool shouldDisplay, string outputFileName, string outputFileLength)
        {
            labelOutputFile.Text = outputFileName;
            labelOutputLength.Text = outputFileLength;
            labelOutputFileLabel.Visible = shouldDisplay;
            labelOutputLengthLabel.Visible = shouldDisplay;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chooseVideoFile();
        }

        private void textBoxFrom_Click(object sender, EventArgs e)
        {
            if (textBoxFrom.Text == defaultTimeValue) {
                textBoxFrom.Text = "";
            }
        }

        private void textBoxTo_TextChanged(object sender, EventArgs e)
        {
            if (textBoxFrom.Text == defaultTimeValue)
            {
                textBoxFrom.Text = "";
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            resetFields();
        }

    }
}
