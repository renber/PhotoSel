using Avalonia;
using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhotoSel.Net10.Behaviors
{
    internal class CenterSelectionInListBox : Behavior<ListBox>
    {
        public static readonly StyledProperty<int> ItemWidthProperty = StyledProperty<int>.Register<CenterSelectionInListBox, int>(nameof(ItemWidth), 100);

        /// <summary>
        /// Width of the items
        /// </summary>
        public int ItemWidth
        {
            get { return (int)GetValue(ItemWidthProperty); }
            set { SetValue(ItemWidthProperty, value); }
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            if (AssociatedObject != null)
            {
                AssociatedObject.SelectionChanged += AssociatedObject_SelectionChanged;
            }            
        }

        void AssociatedObject_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox)
            {                
                double displayedItems = listBox.Bounds.Width / ItemWidth;
                int scrolloffset = (int)(displayedItems / 2);
                scrolloffset -= (scrolloffset % 2 == 0) ? 2 : 1;

                if (listBox.SelectedItem != null)
                {
                    listBox.Dispatcher.InvokeAsync(
                        () =>
                        {
                            listBox.UpdateLayout();
                            if (listBox.SelectedItem != null)
                            {
                                int idx = listBox.Items.IndexOf(listBox.SelectedItem);
                                int scrollToIdx = Math.Min(listBox.Items.Count - 1, idx + scrolloffset);

                                if (e.RemovedItems.Count > 0)
                                {
                                    if (listBox.Items.IndexOf(e.RemovedItems[0]) > idx)
                                    {
                                        // user is scrolling backwards
                                        scrollToIdx = Math.Max(0, idx - scrolloffset - 1);
                                    }
                                }

                                if (scrollToIdx >= 0 && scrollToIdx < listBox.Items.Count)
                                {
                                    var item = listBox.Items[scrollToIdx];
                                    if (item != null)
                                    {
                                        listBox.ScrollIntoView(item);
                                    }                                    
                                }                                
                            }
                        });

                }
            }
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            if (AssociatedObject != null)
            {
                AssociatedObject.SelectionChanged -= AssociatedObject_SelectionChanged;
            }
        }
    }
}
