namespace Rogue.Web.Models
{
    public class TextPosition
    {
        public int PageNumber { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string Word { get; set; }

        public TextPosition(int pageNumber, double x, double y, double width, double height,string word)
        {
            PageNumber = pageNumber;
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Word = word;
        }
    }

    public class HighlightTextViewModel
    {
        public string MainWord { get; set; }
        public bool IsFirstWord { get; set; } = true;
    }
}
