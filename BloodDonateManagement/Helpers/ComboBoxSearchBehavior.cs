using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace BloodDonateManagement.Helpers
{
    /// <summary>
    /// Attached behavior that turns any WPF ComboBox into a real-time searchable &amp; filterable dropdown.
    /// Users can type any keyword (diacritic-insensitive: "linh", "42", "O+", "090...") and the dropdown
    /// opens and filters matching items immediately.
    /// </summary>
    public static class ComboBoxSearchBehavior
    {
        public static readonly DependencyProperty IsSearchableProperty =
            DependencyProperty.RegisterAttached(
                "IsSearchable",
                typeof(bool),
                typeof(ComboBoxSearchBehavior),
                new PropertyMetadata(false, OnIsSearchableChanged));

        private static readonly DependencyProperty IsAttachedInternalProperty =
            DependencyProperty.RegisterAttached("IsAttachedInternal", typeof(bool), typeof(ComboBoxSearchBehavior), new PropertyMetadata(false));

        public static void OnAnyComboBoxLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox || !comboBox.IsEditable) return;

            if (!(bool)comboBox.GetValue(IsAttachedInternalProperty))
            {
                comboBox.SetValue(IsAttachedInternalProperty, true);
                comboBox.IsTextSearchEnabled = false;
                comboBox.StaysOpenOnEdit = true;
                comboBox.SelectionChanged += ComboBox_SelectionChanged;
                comboBox.DropDownOpened += ComboBox_DropDownOpened;
                comboBox.DropDownClosed += ComboBox_DropDownClosed;
                comboBox.PreviewKeyDown += ComboBox_PreviewKeyDown;
            }

            ComboBox_Loaded(comboBox, e);
        }

        private static readonly DependencyProperty IsSuppressingFilterProperty =
            DependencyProperty.RegisterAttached("IsSuppressingFilter", typeof(bool), typeof(ComboBoxSearchBehavior), new PropertyMetadata(false));

        private static void OnIsSearchableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ComboBox comboBox) return;

            if ((bool)e.NewValue)
            {
                comboBox.IsEditable = true;
                comboBox.IsTextSearchEnabled = false;
                comboBox.StaysOpenOnEdit = true;

                comboBox.Loaded += ComboBox_Loaded;
                comboBox.SelectionChanged += ComboBox_SelectionChanged;
                comboBox.DropDownOpened += ComboBox_DropDownOpened;
                comboBox.DropDownClosed += ComboBox_DropDownClosed;
                comboBox.PreviewKeyDown += ComboBox_PreviewKeyDown;
            }
            else
            {
                comboBox.Loaded -= ComboBox_Loaded;
                comboBox.SelectionChanged -= ComboBox_SelectionChanged;
                comboBox.DropDownOpened -= ComboBox_DropDownOpened;
                comboBox.DropDownClosed -= ComboBox_DropDownClosed;
                comboBox.PreviewKeyDown -= ComboBox_PreviewKeyDown;
            }
        }

        private static void ComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox) return;

            if (comboBox.Template.FindName("PART_EditableTextBox", comboBox) is TextBox textBox)
            {
                textBox.TextChanged -= EditableTextBox_TextChanged;
                textBox.TextChanged += EditableTextBox_TextChanged;
                textBox.GotKeyboardFocus -= EditableTextBox_GotKeyboardFocus;
                textBox.GotKeyboardFocus += EditableTextBox_GotKeyboardFocus;
            }
        }

        private static void EditableTextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not TextBox textBox) return;
            var comboBox = FindParentComboBox(textBox);
            if (comboBox == null) return;

            // Select all text when clicking/focusing so the user can immediately type to filter
            textBox.Dispatcher.BeginInvoke(new Action(() =>
            {
                textBox.SelectAll();
            }));
        }

        private static void EditableTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox) return;
            var comboBox = FindParentComboBox(textBox);
            if (comboBox == null) return;

            if ((bool)comboBox.GetValue(IsSuppressingFilterProperty)) return;

            // Only filter when the user is actively typing inside the editable TextBox
            if (!textBox.IsKeyboardFocusWithin) return;

            var query = textBox.Text?.Trim() ?? string.Empty;
            var selectedText = GetItemText(comboBox, comboBox.SelectedItem);

            // If text exactly equals current selected item's display text, show all items
            if (!string.IsNullOrEmpty(selectedText) && string.Equals(query, selectedText, StringComparison.OrdinalIgnoreCase))
            {
                ClearFilter(comboBox);
                return;
            }

            ApplyFilter(comboBox, query, textBox);
        }

        private static void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox) return;
            if (comboBox.SelectedItem == null) return;

            // When an item is selected, restore full list so next dropdown open shows all options
            try
            {
                comboBox.SetValue(IsSuppressingFilterProperty, true);
                ClearFilter(comboBox);
            }
            finally
            {
                comboBox.SetValue(IsSuppressingFilterProperty, false);
            }
        }

        private static void ComboBox_DropDownOpened(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox) return;

            // If opened via arrow button, make sure all items are visible unless user is typing a partial filter
            var selectedText = GetItemText(comboBox, comboBox.SelectedItem);
            if (string.IsNullOrWhiteSpace(comboBox.Text) || string.Equals(comboBox.Text, selectedText, StringComparison.OrdinalIgnoreCase))
            {
                ClearFilter(comboBox);
            }
        }

        private static void ComboBox_DropDownClosed(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox) return;
            try
            {
                comboBox.SetValue(IsSuppressingFilterProperty, true);
                ClearFilter(comboBox);

                // If user typed something that didn't select anything, snap back to SelectedItem text or first matching item
                if (comboBox.SelectedItem != null)
                {
                    var expectedText = GetItemText(comboBox, comboBox.SelectedItem);
                    if (!string.Equals(comboBox.Text, expectedText, StringComparison.Ordinal))
                    {
                        comboBox.Text = expectedText;
                    }
                }
            }
            finally
            {
                comboBox.SetValue(IsSuppressingFilterProperty, false);
            }
        }

        private static void ComboBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox) return;

            if (e.Key == Key.Down || e.Key == Key.Up)
            {
                if (!comboBox.IsDropDownOpen)
                {
                    comboBox.IsDropDownOpen = true;
                }
            }
            else if (e.Key == Key.Escape)
            {
                ClearFilter(comboBox);
                comboBox.IsDropDownOpen = false;
            }
        }

        private static void ApplyFilter(ComboBox comboBox, string query, TextBox textBox)
        {
            if (comboBox.ItemsSource == null) return;

            var view = CollectionViewSource.GetDefaultView(comboBox.ItemsSource);
            if (view == null) return;

            var caretIndex = textBox.CaretIndex;
            var currentText = textBox.Text;

            try
            {
                comboBox.SetValue(IsSuppressingFilterProperty, true);

                var normalizedQuery = RemoveDiacritics(query).ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(normalizedQuery))
                {
                    view.Filter = null;
                }
                else
                {
                    view.Filter = item =>
                    {
                        if (item == null) return false;
                        var displayText = GetItemText(comboBox, item);
                        var fullSearchText = $"{displayText} {item}";
                        var normalizedItem = RemoveDiacritics(fullSearchText).ToLowerInvariant();

                        // Support multi-word search (e.g., "linh A+")
                        var tokens = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var token in tokens)
                        {
                            if (!normalizedItem.Contains(token, StringComparison.Ordinal))
                                return false;
                        }
                        return true;
                    };
                }

                if (!comboBox.IsDropDownOpen)
                {
                    comboBox.IsDropDownOpen = true;
                }

                // Restore typed text & caret position in case CollectionView refresh altered it
                if (textBox.Text != currentText)
                {
                    textBox.Text = currentText;
                }
                textBox.SelectionLength = 0;
                textBox.CaretIndex = Math.Min(caretIndex, textBox.Text.Length);
            }
            finally
            {
                comboBox.SetValue(IsSuppressingFilterProperty, false);
            }
        }

        private static void ClearFilter(ComboBox comboBox)
        {
            if (comboBox.ItemsSource == null) return;
            var view = CollectionViewSource.GetDefaultView(comboBox.ItemsSource);
            if (view?.Filter != null)
            {
                view.Filter = null;
            }
        }

        private static string GetItemText(ComboBox comboBox, object? item)
        {
            if (item == null) return string.Empty;
            if (item is string str) return str;

            var memberPath = comboBox.DisplayMemberPath;
            if (!string.IsNullOrWhiteSpace(memberPath))
            {
                var prop = item.GetType().GetProperty(memberPath, BindingFlags.Public | BindingFlags.Instance);
                if (prop != null)
                {
                    return prop.GetValue(item)?.ToString() ?? string.Empty;
                }
            }

            return item.ToString() ?? string.Empty;
        }

        private static ComboBox? FindParentComboBox(DependencyObject child)
        {
            var current = child;
            while (current != null)
            {
                if (current is ComboBox cb) return cb;
                current = System.Windows.Media.VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        public static string RemoveDiacritics(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);

            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c switch
                    {
                        'đ' => 'd',
                        'Đ' => 'D',
                        _ => c
                    });
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
