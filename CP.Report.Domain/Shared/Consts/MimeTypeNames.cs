using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Domain.Shared.Consts
{
    public static class MimeTypeNames
    {
        // Office
        public const string ExcelOpenXml = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string WordOpenXml = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        public const string PowerPointOpenXml = "application/vnd.openxmlformats-officedocument.presentationml.presentation";

        // Office Legacy
        public const string ExcelXls = "application/vnd.ms-excel";
        public const string WordDoc = "application/msword";
        public const string PowerPointPpt = "application/vnd.ms-powerpoint";

        // PDF
        public const string Pdf = "application/pdf";

        // Text
        public const string TextPlain = "text/plain";
        public const string Csv = "text/csv";
        public const string Html = "text/html";

        // Images
        public const string Jpeg = "image/jpeg";
        public const string Png = "image/png";
        public const string Gif = "image/gif";
        public const string Bmp = "image/bmp";
        public const string Svg = "image/svg+xml";

        // Audio
        public const string Mp3 = "audio/mpeg";
        public const string Wav = "audio/wav";

        // Video
        public const string Mp4 = "video/mp4";
        public const string Mpeg = "video/mpeg";

        // JSON / XML
        public const string Json = "application/json";
        public const string Xml = "application/xml";

        // ZIP / archive
        public const string Zip = "application/zip";
        public const string Gzip = "application/gzip";

        public const string ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    }
}
