using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Xml;

namespace WebAPI.Middleware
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
            // Check if the request is for the specific API controller
            if (convertToXml)
            {
                // Capture the original response
                var originalBodyStream = context.Response.Body;

                try
                {
                    // Create a new memory stream to store the modified response
                    using var responseBody = new MemoryStream();
                    // Replace the original response stream with the memory stream
                    context.Response.Body = responseBody;

                    // Call the next middleware in the pipeline
                    await _next(context);

                    // Rewind the memory stream to read the JSON response
                    responseBody.Seek(0, SeekOrigin.Begin);

                    // Read the JSON response
                    var jsonResponse = await new StreamReader(responseBody).ReadToEndAsync();

                    if (context.Response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        // Convert JSON to XML
                        var routeData = context.GetRouteData();

                        var controllerName = routeData?.Values["controller"]?.ToString();
                        var xmlResponse = ConvertJsonToXml(jsonResponse, controllerName);

                        if (xmlResponse != jsonResponse)
                        {
                            // Set the Content-Type to XML
                            context.Response.ContentType = "application/xml";
                            context.Response.ContentLength = Encoding.UTF8.GetBytes(xmlResponse).Length;

                            // Write the XML response to the original response stream
                            var xmlBytes = Encoding.UTF8.GetBytes(xmlResponse);
                            await originalBodyStream.WriteAsync(xmlBytes, 0, xmlBytes.Length);
                            return;
                        }
                    }

                    // Write the JSON response to the original response stream
                    var jsonBytes = Encoding.UTF8.GetBytes(jsonResponse);
                    await originalBodyStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
                }
                finally
                {
                    // Restore the original response stream
                    context.Response.Body = originalBodyStream;
                }
            }
            else
            {
                // Call the next middleware in the pipeline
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
