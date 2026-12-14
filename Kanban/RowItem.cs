using System;

namespace Kanban
{
    public class RowItem
    {
        public int RowNumber { get; set; }
        public bool IsSeparator { get; set; }
        public string? SeparatorColor { get; set; }
        public string? SeparatorText { get; set; }

        public RowItem(int rowNumber)
        {
            RowNumber = rowNumber;
            IsSeparator = false;
        }

        public RowItem(string color, string text)
        {
            IsSeparator = true;
            SeparatorColor = color;
            SeparatorText = text;
        }
    }
}
