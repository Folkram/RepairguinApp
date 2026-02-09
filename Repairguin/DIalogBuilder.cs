using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static Repairguin.ConfirmCloseWindow;

namespace Repairguin
{
    internal class DIalogBuilder
    {
        // default values
        private string _title; // message title
        private string _message; // main message
        private IconType _icon; // message icon
        private ButtonType _buttons; // count and type btns
        private bool _drag = true; // show drad panel
        private Window _owner = null; // main window

        // сonfiguration methods
        public DIalogBuilder SetTitle(string title) { _title = title; return this; }
        public DIalogBuilder SetMessage(string msg) { _message = msg; return this; }
        public DIalogBuilder SetIcon(IconType icon) { _icon = icon; return this; }
        public DIalogBuilder ShowDragPanel(bool show) { _drag = show; return this; }
        public DIalogBuilder WithButtons(ButtonType btnType) { _buttons = btnType; return this; }
        public DIalogBuilder OwnerWindow(Window owner) { _owner = owner; return this; }

        // create dialog
        public ConfirmCloseWindow Build()
        {
            return new ConfirmCloseWindow(_title, _message, _icon, _buttons, _drag, _owner);
        }
    }
}
