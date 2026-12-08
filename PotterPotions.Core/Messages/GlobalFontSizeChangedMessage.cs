using System;
using System.Collections.Generic;
using System.Text;

namespace PotterPotions.Core.Messages
{
    public class GlobalFontSizeChangedMessage
    {
        public double GlobalFontSize { get; }

        public GlobalFontSizeChangedMessage(double globalFontSize)
        {
            GlobalFontSize = globalFontSize;
        }
    }
}
