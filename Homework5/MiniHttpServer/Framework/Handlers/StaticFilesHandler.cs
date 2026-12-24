using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Handlers
{
    internal class StaticFilesHandler : RequestHandler
    {
        public override async Task HandleRequest(HttpListenerContext context)
        {
            var request = context.Request;
            string path = request.Url.LocalPath;
            var response = context.Response;

            //if (string.IsNullOrEmpty(path) || path == "/")
            //{
            //    path = "/SearchEn.html";
            //}


            //Console.WriteLine("Внимание запрос");

            bool isFile = path.Contains(".");



            


            if (isFile)
            {
                string filePath = Directory.GetCurrentDirectory() + $"/static{path}";

                FileInfo fileInfo = new FileInfo(filePath);
                if (!fileInfo.Exists)
                {
                    response.StatusCode = 404;
                    filePath = Directory.GetCurrentDirectory() + $"/static/404.html";

   
                    if (!File.Exists(filePath))
                    {
                        response.Close();
                        return;
                    }

                    fileInfo = new FileInfo(filePath);
                }

          

                        //Console.WriteLine(filePath);
                        //Console.WriteLine(path);


                        Console.WriteLine(filePath);

                //if (fileInfo.Extension == "")
                //{
                //    string[] extensions = { ".html", ".png" };

                //    foreach (string ext in extensions)
                //    {
                //        if (File.Exists(filePath + ext))
                //        {
                //            filePath += ext;
                //            fileInfo = new FileInfo(filePath);
                //            break;
                //        }
                //    }
                //}
                //Console.WriteLine(filePath);



                response.ContentType = MimeTypeProvider.GetContentType(fileInfo.Extension);

                byte[] buffer = File.ReadAllBytes(filePath);

                response.ContentLength64 = buffer.Length;
                using Stream output = response.OutputStream;

                await output.WriteAsync(buffer);
                await output.FlushAsync();

                Console.WriteLine("Запрос обработан");


            }

            else if (Successor != null)
            {
                await Successor.HandleRequest(context);
            }
        }
    }
}
