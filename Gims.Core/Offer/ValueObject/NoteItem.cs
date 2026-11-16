using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class NoteItem
    {
        public string Author { get; private set; }
        public string Message { get; private set; }
        public DateTime Timestamp { get; private set; }

        private NoteItem() { }

        public NoteItem(string author, string message)
        {
            Author = author;
            Message = message;
            Timestamp = DateTime.UtcNow;
        }
    }
}

