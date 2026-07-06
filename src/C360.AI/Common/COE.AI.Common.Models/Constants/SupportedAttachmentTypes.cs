using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models.Constants
{
    public class SupportedAttachmentTypes
    {
        public String[] supportedAttachmentTypes
        {
            get
            {
                return new string[]
                {
                    "image/gif",
                    "image/jpeg",
                    "image/png",
                    "image/tiff",
                    "application/pdf",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    "image/bmp",
                    "application/msword",
                    "application/postscript",
                    "image/vnd.adobe.photoshop",
                    "image/x-citrix-jpeg"
                };
            }
        }
    }
}
