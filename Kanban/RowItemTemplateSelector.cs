using System.Windows;
using System.Windows.Controls;

namespace Kanban
{
    public class RowItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate RowTemplate { get; set; }
        public DataTemplate SeparatorTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is RowItem rowItem)
            {
                return rowItem.IsSeparator ? SeparatorTemplate : RowTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
}
