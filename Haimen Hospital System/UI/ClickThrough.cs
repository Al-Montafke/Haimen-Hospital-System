using System;
using System.Collections.Generic;
using System.Text;

namespace Haimen_Hospital_System
{
    public static class ClickThrough
    {
        public static void Apply(Control card, Action<EventArgs> raiseClick)
        {
            card.Cursor = Cursors.Hand;
            Forward(card, raiseClick);
        }

        private static void Forward(Control parent, Action<EventArgs> raiseClick)
        {
            foreach (Control child in parent.Controls)
            {
                child.Click += (_, e) => raiseClick(e);
                child.Cursor = Cursors.Hand;
                Forward(child, raiseClick);
            }
        }
    }
}
