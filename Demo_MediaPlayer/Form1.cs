using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_MediaPlayer
{
    public partial class Form1 :Format
    {   
        public Form1()
        {
            InitializeComponent();
        }
        public
        static void Main(string[] args)
        {
        }
        private void webBrowser1_DocumentCompleted(object sender, System.Windows.Forms.WebBrowserDocumentCompletedEventArgs e)
        {
            // This method is called when the web browser has finished loading a document.
            // You can add code here to handle the event, such as updating the UI or processing the loaded content.
        }
        private void textBox1_TextChanged(object sender, System.EventArgs e)
        {
            // This method is called when the text in the text box changes.
            // You can add code here to handle the event, such as updating the UI or processing the new text.
        }
    }
}
