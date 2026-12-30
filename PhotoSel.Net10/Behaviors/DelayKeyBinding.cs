using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace PhotoSel.Net10.Behaviors
{
    class DelayKeyBinding : KeyBinding
    {
        // Using a DependencyProperty as the backing store for RepeatDelay.  This enables animation, styling, binding, etc...
        public static readonly StyledProperty<int> RepeatDelayProperty = StyledProperty<int>.Register< DelayKeyBinding, int>(nameof(RepeatDelay), 0);

        /// <summary>
        /// The repeat delay in milliseconds
        /// </summary>
        public int RepeatDelay
        {
            get { return (int)GetValue(RepeatDelayProperty); }
            set { SetValue(RepeatDelayProperty, value); }
        }

        public DelayKeyBinding()
        {            
            PropertyChanged += DelayKeyBinding_PropertyChanged;

            InputElement.KeyUpEvent.AddClassHandler<Window>(HandleKeyUp);          
        }        

        protected void HandleKeyUp(Window w, KeyEventArgs args)
        {
            if (Gesture.Matches(args) && Command is DelayedCommand delayedCommand)
            {
                delayedCommand.Reset();
            }
        }

        private void DelayKeyBinding_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == CommandProperty)
            {                
                if (e.NewValue is ICommand cmd && e.NewValue is not DelayedCommand)
                {
                    Command = new DelayedCommand(cmd);
                }
            }            
        }                
    }

    class DelayedCommand : ICommand
    {
        ICommand wrapped;
        long lastExecTick = 0;

        public DelayedCommand(ICommand wrapped)
        {
            this.wrapped = wrapped;            
        }

        public event EventHandler? CanExecuteChanged
        {
            add => wrapped.CanExecuteChanged += value;            
            remove => wrapped.CanExecuteChanged -= value;            
        }

        public void Reset()
        {
            lastExecTick = 0;
        }

        public bool CanExecute(object? parameter)
        {
            return wrapped.CanExecute(parameter);
        }

        public void Execute(object? parameter)
        {
            if (lastExecTick == 0 || Environment.TickCount64 - lastExecTick >= 500)
            {
                wrapped.Execute(parameter);
                lastExecTick = Environment.TickCount64;
            }            
        }
    }
}
