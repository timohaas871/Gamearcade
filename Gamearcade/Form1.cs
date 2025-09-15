using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gamearcade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void startButton_Click(object sender, EventArgs e) //when the button is clicked
        {
            SoundPlayer soundPlay = new SoundPlayer(Properties.Resources.gamesound);
            //tells the program where to find the sound
            soundPlay.Play(); //plays the sound
            startButton.Visible = false; //makes the startButton disappear after clicking it
            countDownText.Visible = true; //makes the countDownText appear
            countDownText.Text = "Game starts in: 3"; //makes Game starts in: 3 appear
            Refresh(); //refreshes the page, so the text disappears
            Thread.Sleep(1000); //the program waits/freezes for 1000ms
            countDownText.Text = "Game starts in: 2"; //makes Game starts in: 2 appear
            Refresh(); //refreshes the page, so the text disappears
            Thread.Sleep(1000); //the program waits/freezes for 1000ms
            countDownText.Text = "Game starts in: 1"; //makes Game starts in: 3 appear
            Refresh(); //refreshes the page, so the text disappears
            Thread.Sleep(1000); //the program waits/freezes for 1000ms
            soundPlay.Stop(); //stops the playing sound
            BackColor = Color.Blue; //turns the background color to blue
            countDownText.Text = "Go!"; //the text Go! appears and stays


        }
    }
}
