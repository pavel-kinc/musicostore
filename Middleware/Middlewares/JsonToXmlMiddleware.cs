using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Xml;

namespace Middlewares
{
    public class JsonToXmlMiddleware
    {
        private readonly RequestDelegate _next;

        public JsonToXmlMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var convertToXmlValue = context.Request.Query["convertToXml"];

            bool convertToXml = !string.IsNullOrEmpty(convertToXmlValue) && convertToXmlValue.ToString().ToLower() == "true";
            if (convertToXml)
            {
                var originalBodyStream = context.Response.Body;

                try
                {
                    using var responseBody = new MemoryStream();
                    context.Response.Body = responseBody;

                    await _next(context);

                    responseBody.Seek(0, SeekOrigin.Begin);

                    var jsonResponse = await new StreamReader(responseBody).ReadToEndAsync();

                    if (context.Response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        var routeData = context.GetRouteData();

                        var controllerName = routeData?.Values["controller"]?.ToString();
                        var xmlResponse = ConvertJsonToXml(jsonResponse, controllerName);

                        if (xmlResponse != jsonResponse)
                        {
                            context.Response.ContentType = "application/xml";
                            context.Response.ContentLength = Encoding.UTF8.GetBytes(xmlResponse).Length;

                            var xmlBytes = Encoding.UTF8.GetBytes(xmlResponse);
                            await originalBodyStream.WriteAsync(xmlBytes, 0, xmlBytes.Length);
                            return;
                        }
                    }

                    var jsonBytes = Encoding.UTF8.GetBytes(jsonResponse);
                    await originalBodyStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
                }
                finally
                {
                    context.Response.Body = originalBodyStream;
                }
            }
            else
            {
                await _next(context);
            }
        }

        private string ConvertJsonToXml(string jsonResponse, string? controllerName)
        {
            controllerName ??= "Item";
            
            XmlDocument? doc = JsonConvert.DeserializeXmlNode("{\"" + controllerName+"\":" + jsonResponse + "}", "response");
            return doc?.OuterXml ?? jsonResponse;
        }
    }
}
