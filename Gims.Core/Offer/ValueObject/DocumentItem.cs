using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class DocumentItem
    {
        public Guid DocumentId { get; private set; }
        public string FileName { get; private set; }
        public string FileType { get; private set; }
        public long FileSize { get; private set; }

        public string UploadedBy { get; private set; }
        public DateTime UploadedAt { get; private set; }

        public string Category { get; private set; } // Proposal, SupportingDoc, Photo, ID, etc.
        public string StoragePath { get; private set; } // Blob path or S3 key

        private DocumentItem() { }

        public DocumentItem(
            Guid documentId,
            string fileName,
            string fileType,
            long fileSize,
            string uploadedBy,
            string category,
            string storagePath)
        {
            DocumentId = documentId;
            FileName = fileName;
            FileType = fileType;
            FileSize = fileSize;
            UploadedBy = uploadedBy;
            Category = category;
            StoragePath = storagePath;
            UploadedAt = DateTime.UtcNow;
        }
    }
}

