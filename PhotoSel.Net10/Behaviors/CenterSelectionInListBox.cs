using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhotoSel.Net10.Behaviors
{
    internal class CenterSelectionInListBox : Behavior<ListBox>
    {
        int itemWidth = 80;

        /// <summary>
        ///  When Beahvior is attached
        /// </summary>
        protected override void OnAttached()
        {
            base.OnAttached();

            if (AssociatedObject != null)
            {
                AssociatedObject.SelectionChanged += AssociatedObject_SelectionChanged;
            }            
        }

        /// <summary>
        /// On Selection Changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void AssociatedObject_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox)
            {                
                double displayedItems = listBox.Bounds.Width / itemWidth - 1;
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

        /// <summary>
        /// When behavior is detached
        /// </summary>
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
