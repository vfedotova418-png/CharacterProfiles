using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CharacterProfiles {
    public partial class Form1 : Form {
        int currentIndex = 0;
        int quoteIndex = 0;
        private readonly object[] images = {
            Properties.Resources.kyle,
            Properties.Resources.aidy,
            Properties.Resources.mike
        };
        Character[] characters = {
            new Character("Kyle Crane",
                "50s",
                "He/him",
                "Sentient Volatile-human",
                "Isn't overly expressive, but can still get emotional.\nDistress often manifests with anger when reasonable.\nPrefers to pick rationality over fake morals.\nMakes sarcastic jokes. Empathetic. Understanding.",
                "Excellent combat skills.\nCrane hides his face to not show that he looks like a Volatile with slightly human features.\nSoft spot for kids. Softens his voice around them."),
            new Character("Aiden Caldwell",
                "23",
                "He/him",
                "Human-Volatile",
                "Headstrong but not stubborn. Empathetic. Caring. Sharp tongue.\nMakes sarcastic jokes or roasts people. Quick to act on his anger. Practical.",
                "Excellent combat skills.\nHe hypes himself up when doing parkour a lot.\nSoftens and lowers his voice when he's panicked."),
            new Character("Michael Clarke",
                "29",
                "He/him",
                "Human-Revenant",
                "Practical. Understanding. Empathetic.\nWon't take shit from anyone trying to manipulate or guilt trip him, even if for a good cause. \ne's loyal to his people, but not crazily.\nQuiet, prefers to work alone or behind the scenes.",
                "Excellent combat skills.\nEither the compound or the infection made him extremely bloodthirsty.\nHas 20/20 eyesight.\n")
        };

        List<List<string>> quotes = new List<List<string>> {
            new List<string>() {
                "\"I see my ‘fame’ precedes me, huh? Yes, I am ‘that’ Kyle Crane.\"",
                "\"If by ‘what you are’ you mean being this weird hybrid of a human\nand a monster, then we're pretty much in the same boat.\"",
                "\"It's almost night. I need to be locked up somewhere.\""
            },
            new List<string>() {
                "\"Man, I wish Spike could've seen this…\"",
                "\"An explosion I was involved in. It's a long story, but…\nMy sister died here. Her grave is nearby.\"",
                "\"Aiden. Aiden Caldwell. Can you tell me how… what…\""
            },
            new List<string>() {
                "\"I'm Michael Clarke, by the way. But you can call me Mike.\nI propose we form an alliance.\"",
                "\"Well, aren’t you a charmer. Yes, I am human. And I do apologize for\nstealing from you, I wasn't quite myself then.\"",
                "\"AIDEN! Snap the hell out of it!\""
            }
        };
        public Form1() {
            InitializeComponent();
            ShowImage();
            UpdateText(characters[currentIndex]);
        }

        private void ShowImage() {
            pictureBox1.Image = (System.Drawing.Image)images[currentIndex];
        }

        private void button_next_Click(object sender, EventArgs e) {
            currentIndex++;
            if (currentIndex >= images.Length) currentIndex = 0;
            ShowImage();
            UpdateText(characters[currentIndex]);
            ResetQuote();
        }

        private void button_back_Click(object sender, EventArgs e) {
            currentIndex--;
            if (currentIndex < 0) currentIndex = images.Length - 1;
            ShowImage();
            UpdateText(characters[currentIndex]);
            ResetQuote();
        }

        private void UpdateText(Character character) {
            name.Text = character.Name;
            age.Text = character.Age;
            pronouns.Text = character.Pronouns;
            race.Text = character.Race;
            personality.Text = character.Personality;
            facts.Text = character.Facts;
        }

        private void ResetQuote() {
            quote.Text = "";
            quoteIndex = 0;
        }

        private void button_stat_Click(object sender, EventArgs e) {
            Random random = new Random();
            quote.Text = quotes[currentIndex][quoteIndex % quotes.Count];
            quoteIndex++;
        }
    }
}