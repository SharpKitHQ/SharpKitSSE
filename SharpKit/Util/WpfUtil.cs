using System.Windows;
using System.Windows.Media;

namespace SharpKit.Util;

public static class WpfUtil
{
    public static T? FindVisualParent<T>(DependencyObject? child) where T : DependencyObject
    {
        while (child != null)
        {
            if (child is T parent)
                return parent;

            child = VisualTreeHelper.GetParent(child);
        }

        return null;
    }
}