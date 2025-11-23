using CommunityToolkit.Mvvm.Input;
using GalleryAvalonia.Model;
using System.Collections.ObjectModel;

namespace GalleryAvalonia.ViewModels
{
    public class GalleryViewModel : ViewModelBase
    {
        private readonly GalleryModel _galleryModel;
        private int _currentPaintingIndex;

        public ObservableCollection<GalleryPainting> Paintings { get; }

        public bool NotFirst => _currentPaintingIndex > 1;
        public bool NotLast => _currentPaintingIndex < _galleryModel.GetNumberOfPaintings();
        public string PaintingNumber => $"{_currentPaintingIndex} / {_galleryModel.GetNumberOfPaintings()}";

        public RelayCommand Previous { get; }
        public RelayCommand Next { get; }



        public GalleryViewModel(GalleryModel model)
        {
            _galleryModel = model;
            Paintings = new ObservableCollection<GalleryPainting>();
            _currentPaintingIndex = 1;

            Paintings.Add(_galleryModel.GetPainting(0));
            Next = new RelayCommand(_galleryModel.NextPainting);
            Previous = new RelayCommand(_galleryModel.PrevPainting);

            _galleryModel.PaintingChanged += OnPaintingChanged;
        }

        private void OnPaintingChanged(object sender, GalleryEventArgs e)
        {
            Paintings.Clear();
            Paintings.Add(e.GalleryPainting);

            _currentPaintingIndex = e.PaintingNumber;
            OnPropertyChanged(nameof(NotFirst));
            OnPropertyChanged(nameof(NotLast));
            OnPropertyChanged(nameof(PaintingNumber));
        }
    }
}
