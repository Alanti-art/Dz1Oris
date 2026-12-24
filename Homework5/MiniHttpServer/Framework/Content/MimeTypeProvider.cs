using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Content
{
    public static class MimeTypeProvider
    {
        public static string GetContentType(string extension)
        {
            switch (extension.ToLowerInvariant())
            {
                case ".html":
                case ".htm":
                    return "text/html; charset=utf-8";
                case ".css":
                    return "text/css; charset=utf-8";
                case ".js":
                case ".mjs":
                    return "text/javascript; charset=utf-8";
                case ".json":
                case ".map":
                    return "application/json; charset=utf-8";
                case ".xml":
                    return "application/xml; charset=utf-8";
                case ".txt":
                    return "text/plain; charset=utf-8";
                case ".csv":
                    return "text/csv; charset=utf-8";
                case ".md":
                    return "text/markdown; charset=utf-8";
                case ".png":
                    return "image/png";
                case ".jpg":
                case ".jpeg":
                case ".jpe":
                case ".jfif":
                    return "image/jpeg";
                case ".gif":
                    return "image/gif";
                case ".svg":
                    return "image/svg+xml";
                case ".ico":
                    return "image/x-icon";
                case ".bmp":
                    return "image/bmp";
                case ".webp":
                    return "image/webp";
                case ".avif":
                    return "image/avif";
                case ".tif":
                case ".tiff":
                    return "image/tiff";
                case ".woff":
                    return "font/woff";
                case ".woff2":
                    return "font/woff2";
                case ".ttf":
                    return "font/ttf";
                case ".otf":
                    return "font/otf";
                case ".eot":
                    return "application/vnd.ms-fontobject";
                case ".mp3":
                    return "audio/mpeg";
                case ".wav":
                    return "audio/wav";
                case ".ogg":
                case ".oga":
                    return "audio/ogg";
                case ".m4a":
                    return "audio/mp4";
                case ".flac":
                    return "audio/flac";
                case ".mp4":
                    return "video/mp4";
                case ".webm":
                    return "video/webm";
                case ".ogv":
                    return "video/ogg";
                case ".avi":
                    return "video/x-msvideo";
                case ".mov":
                    return "video/quicktime";
                case ".mkv":
                    return "video/x-matroska";
                case ".pdf":
                    return "application/pdf";
                case ".zip":
                    return "application/zip";
                case ".gz":
                    return "application/gzip";
                case ".7z":
                    return "application/x-7z-compressed";
                case ".rar":
                    return "application/vnd.rar";
                case ".wasm":
                    return "application/wasm";
                case ".webmanifest":
                    return "application/manifest+json";
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls":
                    return "application/vnd.ms-excel";
                case ".xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".ppt":
                    return "application/vnd.ms-powerpoint";
                case ".pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                default:
                    return "application/octet-stream";
            }
        }
    }
}
