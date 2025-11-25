using System.Diagnostics;
using static System.Windows.Forms.LinkLabel;

namespace Youtube_Video_Downloader
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Icon = new Icon(@"C:\Users\chapa\Documents\Youtube Video Downloader\Youtube Video Downloader\Youtube Video Downloader\icon.ico");



        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Txt Files|*.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                textBox3.Text = openFileDialog.FileName;
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog selectFolder = new FolderBrowserDialog();
            if (selectFolder.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = selectFolder.SelectedPath;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Thread dlThread = new Thread(DownloadThread);
            dlThread.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        public void DownloadThread()
        {
            string link = textBox1.Text;
            string cookiePath = textBox3.Text;
            string outputFolder = textBox2.Text;

            
            Process process = new Process();
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.FileName = "CMD";
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            if (checkBox2.Checked)
            {
                process.StartInfo.Arguments = $"/C yt-dlp --cookies \"{cookiePath}\" -f bestaudio --extract-audio --audio-format mp3 --audio-quality 0 -o \"{outputFolder}\\%(title)s.%(ext)s\" --embed-thumbnail --add-metadata {link} & exit";
            } else if (checkBox1.Checked)
            {
                process.StartInfo.Arguments = $"/C yt-dlp --cookies \"{cookiePath}\" -f \"bestvideo+bestaudio\" --merge-output-format mp4 -o \"{outputFolder}\\%(title)s.%(ext)s\" --embed-thumbnail --add-metadata {link} & exit";
            }
            else
            {
                return;
            }
                //string downloadAudio = $"/C yt-dlp --cookies \"{cookiePath}\" -f bestaudio --extract-audio --audio-format mp3 --audio-quality 0 -o \"{outputFolder}\\%(title)s.%(ext)s\" --embed-thumbnail --add-metadata {link} & exit";
                //System.Diagnostics.Process.Start("CMD.exe", downloadAudio);
            process.Start();

            
            //string downloadAudio = $"/C yt-dlp --cookies \"{cookiePath}\" -f bestaudio --extract-audio --audio-format mp3 --audio-quality 0 -o \"{outputFolder}\\%(title)s.%(ext)s\" --embed-thumbnail --add-metadata {link} & exit";
            //System.Diagnostics.Process.Start("CMD.exe", downloadAudio);
            process.Start();
            string i;
            do
            {
                i = process.StandardOutput.ReadLine();
                textBox4.AppendText(i + "\r\n");
            } while (!process.HasExited);
            // wait for the process to exit
            textBox4.AppendText("Download Completed\r\n==================================\r\n");
        }
    }
}
