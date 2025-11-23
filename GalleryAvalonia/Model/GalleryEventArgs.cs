using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalleryAvalonia.Model
{
    public class GalleryEventArgs : EventArgs
    {
        public GalleryPainting GalleryPainting { get; }

        public int PaintingNumber { get; }

        public GalleryEventArgs(GalleryPainting galleryPainting, int num)
        {
            GalleryPainting = galleryPainting;
            PaintingNumber = num;
        }

    }
}
