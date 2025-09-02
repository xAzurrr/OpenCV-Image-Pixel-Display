using System.Text;
using System.Windows;
using Microsoft.Win32;
using OpenCvSharp;

namespace OpenCV_Image_Pixel_Display
{
    public partial class MainWindow : System.Windows.Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private static string GetResolutionCategory(int width, int height)
        {
            if (width >= 3840 && height >= 2160)
            {
                return "4K";
            }
            if (width >= 2560 && height >= 1440)
            {
                return "2K";
            }
            if (width >= 1920 && height >= 1080)
            {
                return "1080p";
            }
            return "Below 1080p";
        }

        private void BTN_LoadImage_Click(object sender, RoutedEventArgs e)
        {
            // Den Ordner der laufenden EXE bestimmen, damit der OpenFileDialog dort startet
            string applicationDirectory = System.AppDomain.CurrentDomain.BaseDirectory;

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp", // Nur Bilddateien anzeigen
                InitialDirectory = applicationDirectory         // Startordner setzen
            };

            // Dialog anzeigen und prüfen, ob der Benutzer eine Datei ausgewählt hat
            if (openFileDialog.ShowDialog() != true)
            {
                return; // Abbrechen, falls keine Datei ausgewählt wurde
            }

            // Bild mit OpenCV im Farbmodus laden (BGR)
            Mat loadedImage = Cv2.ImRead(openFileDialog.FileName, ImreadModes.Color);

            // Prüfen, ob das Bild erfolgreich geladen wurde
            if (loadedImage.Empty())
            {
                MessageBox.Show("The image could not be loaded.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Bildinformationen ermitteln
            string imageName = System.IO.Path.GetFileName(openFileDialog.FileName);
            int imageWidth = loadedImage.Width;
            int imageHeight = loadedImage.Height;

            // Kategorie der Auflösung bestimmen (z.B. 1080p, 2K, 4K)
            string resolutionCategory = GetResolutionCategory(imageWidth, imageHeight);

            // Durchschnittsfarbe des Bildes berechnen (B, G, R)
            // Cv2.Mean berechnet den Mittelwert jedes Farbkanals
            Scalar averageColor = Cv2.Mean(loadedImage);

            // Ausgabe vorbereiten
            StringBuilder resultBuilder = new StringBuilder();
            resultBuilder.AppendLine("Image name: " + imageName);
            resultBuilder.AppendLine("Image size: " + imageWidth + " x " + imageHeight);
            resultBuilder.AppendLine("Resolution category: " + resolutionCategory);
            resultBuilder.AppendLine(
                "Average color (B, G, R): (" +
                (int)averageColor.Val0 + ", " +  // Blau-Kanal
                (int)averageColor.Val1 + ", " +  // Grün-Kanal
                (int)averageColor.Val2 + ")"     // Rot-Kanal
            );

            // Ergebnis im TextBlock anzeigen
            TXTB_Pixels.Text = resultBuilder.ToString();
        }
    }
}