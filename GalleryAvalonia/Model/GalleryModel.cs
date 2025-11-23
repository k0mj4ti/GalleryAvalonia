using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.IO;

namespace GalleryAvalonia.Model
{
    public class GalleryModel
    {
        private readonly string[] _adjectives =
        {
            "Ethereal", "Fleeting", "Forgotten", "Golden", "Luminous",
            "Misty", "Nocturnal", "Radiant", "Silent", "Solitary"
        };

        private readonly string[] _nouns =
        {
            "Dream", "Echo", "Garden", "Harbor", "Horizon",
            "Memory", "Passage", "Reflection", "Twilight", "Whisper"
        };

        private readonly string[] _painterNames =
        {
            "Leonardo da Vinci", "Michelangelo", "Vincent van Gogh",
            "Claude Monet", "Pablo Picasso"
        };

        private readonly string[] _artworkConditions =
        {
            "Pristine", "Lightly Aged", "Restored", "Weathered"
        };

        private readonly List<GalleryPainting> _paintings;
        private readonly Random _random;
        private int _currentPaintingIndex;

        public event EventHandler<GalleryEventArgs> PaintingChanged;

        public GalleryModel(int totalPaintings)
        {
            _random = new Random();
            _paintings = new List<GalleryPainting>();
            _currentPaintingIndex = 0;

            GenerateGallery(totalPaintings);
        }

        private void GenerateGallery(int total)
        {
            for (int i = 0; i < total; i++)
            {
                string name = $"{_adjectives[_random.Next(_adjectives.Length)]} {_nouns[_random.Next(_nouns.Length)]}";
                string creator = _painterNames[_random.Next(_painterNames.Length)];
                string condition = _artworkConditions[_random.Next(_artworkConditions.Length)];
                int price = CalculatePrice(condition, _random.Next(100, 1001));

                string imageName = $"Painting{_random.Next(1, 8)}.jpg";
                Uri imageUri = new Uri($"avares://GalleryAvalonia/Assets/{imageName}");

                using Stream stream = AssetLoader.Open(imageUri);
                Bitmap cardImage = new Bitmap(stream);

                var painting = new GalleryPainting(name, creator, condition, price, cardImage);
                _paintings.Add(painting);
            }
        }

        private int CalculatePrice(string condition, int basePrice) => condition switch
        {
            "Pristine" => basePrice * 10,
            "Lightly Aged" => basePrice * 7,
            "Restored" => basePrice * 3,
            "Weathered" => basePrice - 50,
            _ => basePrice
        };

        public void NextPainting()
        {
            if (_currentPaintingIndex < _paintings.Count - 1)
            {
                _currentPaintingIndex++;
                PaintingChanged?.Invoke(this, new GalleryEventArgs(
                    _paintings[_currentPaintingIndex], _currentPaintingIndex + 1));
            }
        }

        public void PrevPainting()
        {
            if (_currentPaintingIndex > 0)
            {
                _currentPaintingIndex--;
                PaintingChanged?.Invoke(this, new GalleryEventArgs(
                    _paintings[_currentPaintingIndex], _currentPaintingIndex + 1));
            }
        }

        public int GetNumberOfPaintings() => _paintings.Count;

        public GalleryPainting GetPainting(int index)
        {
            if (index < 0 || index >= _paintings.Count)
                return _paintings[0];

            return _paintings[index];
        }
    }
}
