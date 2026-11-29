using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Sklejomat;

namespace SklejomatMods
{
    public class Mod_Sessentials  IMod
    {
        public string Name = Sklejomat Essentials (Podgląd, Nakładki);
        
        private Form1 _mainForm;
        private Panel _previewPanel;
        private AxWMPLib.AxWindowsMediaPlayer _mediaPlayer;
        
        private ListOverlayElement _overlays = new ListOverlayElement();
        private OverlayElement _selectedOverlay = null;
        private bool _isDragging = false;
        private Point _dragOffset;

        public void Initialize(Form1 mainForm)
        {
            _mainForm = mainForm;
        }

        public void Execute()
        {
            MessageBox.Show(Ładowanie Sklejomat Essentials...nDodaję podgląd i system nakładek., Mod Essentials);
            
             1. Znajdujemy zakładkę Edytora
            TabControl tabs = (TabControl)_mainForm.Controls[0];
            TabPage editorTab = tabs.TabPages[0];

             2. Tworzymy panel podglądu (zamiast czarnego tła)
            _previewPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Black };
            
             Inicjalizacja Windows Media Player (ActiveX)
            try
            {
                _mediaPlayer = new AxWMPLib.AxWindowsMediaPlayer();
                ((System.ComponentModel.ISupportInitialize)_mediaPlayer).BeginInit();
                _mediaPlayer.Dock = DockStyle.Fill;
                _previewPanel.Controls.Add(_mediaPlayer);
                ((System.ComponentModel.ISupportInitialize)_mediaPlayer).EndInit();
            }
            catch
            {
                MessageBox.Show(Brak Windows Media Player. Podgląd wideo będzie niedostępny.);
            }

             3. Dodajemy przyciski do paska narzędzi edytora
            Panel toolsPanel = (Panel)editorTab.Controls[1];  Pasek narzędzi
            
            Button btnDodajObraz = new Button { Text = Dodaj Obraz, Left = 800, Top = 10, Width = 100 };
            btnDodajObraz.Click += (s, e) = DodajNakladke(image);
            
            Button btnDodajTekst = new Button { Text = Dodaj Tekst, Left = 910, Top = 10, Width = 100 };
            btnDodajTekst.Click += (s, e) = DodajNakladke(text);

            toolsPanel.Controls.Add(btnDodajObraz);
            toolsPanel.Controls.Add(btnDodajTekst);

             4. Podmieniamy oś czasu na podgląd (lub dodajemy SplitContainer)
            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            split.Panel1.Controls.Add(_previewPanel);
            
             Przenosimy timeline do dolnego panelu
            Control timeline = editorTab.Controls[0];
            editorTab.Controls.Remove(timeline);
            split.Panel2.Controls.Add(timeline);
            
            editorTab.Controls.Add(split);
            split.BringToFront();
            toolsPanel.BringToFront();

             5. Obsługa myszy na podglądzie (przeciąganie nakładek)
            _previewPanel.MouseDown += Preview_MouseDown;
            _previewPanel.MouseMove += Preview_MouseMove;
            _previewPanel.MouseUp += Preview_MouseUp;
            _previewPanel.Paint += Preview_Paint;
        }

        private void DodajNakladke(string typ)
        {
            if (typ == text)
            {
                string tekst = Prompt.ShowDialog(Wpisz tekst nakładki, Dodaj Tekst);
                if (!string.IsNullOrWhiteSpace(tekst))
                {
                    _overlays.Add(new OverlayElement { Type = text, Text = tekst, X = 100, Y = 100, Font = new Font(Arial, 24, FontStyle.Bold), Color = Color.White });
                }
            }
            else if (typ == image)
            {
                using var ofd = new OpenFileDialog { Filter = Obrazy.png;.jpg;.jpeg };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _overlays.Add(new OverlayElement { Type = image, Image = Image.FromFile(ofd.FileName), X = 50, Y = 50 });
                }
            }
            _previewPanel.Invalidate();
        }

        private void Preview_Paint(object sender, PaintEventArgs e)
        {
            foreach (var ov in _overlays)
            {
                if (ov.Type == text)
                {
                    e.Graphics.DrawString(ov.Text, ov.Font, new SolidBrush(ov.Color), ov.X, ov.Y);
                }
                else if (ov.Type == image && ov.Image != null)
                {
                    e.Graphics.DrawImage(ov.Image, ov.X, ov.Y, ov.Image.Width, ov.Image.Height);
                }
            }
        }

        private void Preview_MouseDown(object sender, MouseEventArgs e)
        {
             Sprawdzamy, czy kliknięto w nakładkę
            foreach (var ov in _overlays)
            {
                Rectangle rect = ov.Type == text 
                     new Rectangle((int)ov.X, (int)ov.Y, TextRenderer.MeasureText(ov.Text, ov.Font).Width, TextRenderer.MeasureText(ov.Text, ov.Font).Height)
                     new Rectangle((int)ov.X, (int)ov.Y, ov.Image.Width  0, ov.Image.Height  0);

                if (rect.Contains(e.Location))
                {
                    _selectedOverlay = ov;
                    _isDragging = true;
                    _dragOffset = new Point(e.X - (int)ov.X, e.Y - (int)ov.Y);
                    break;
                }
            }
        }

        private void Preview_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _selectedOverlay != null)
            {
                _selectedOverlay.X = e.X - _dragOffset.X;
                _selectedOverlay.Y = e.Y - _dragOffset.Y;
                _previewPanel.Invalidate();
            }
        }

        private void Preview_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
            _selectedOverlay = null;
        }
    }

    public class OverlayElement
    {
        public string Type { get; set; }  text lub image
        public string Text { get; set; }
        public Image Image { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public Font Font { get; set; }
        public Color Color { get; set; } = Color.White;
    }

    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form() { Width = 500, Height = 150, FormBorderStyle = FormBorderStyle.FixedDialog, Text = caption, StartPosition = FormStartPosition.CenterScreen };
            Label textLabel = new Label() { Left = 50, Top = 20, Text = text, Width = 400 };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = OK, Left = 350, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) = { prompt.Close(); };
            prompt.Controls.Add(textBox); prompt.Controls.Add(confirmation); prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog() == DialogResult.OK  textBox.Text  ;
        }
    }
}