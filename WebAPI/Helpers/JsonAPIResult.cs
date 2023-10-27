using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;

namespace WebAPI.Helpers
{
    public static class JsonAPIResult
    {
        public static IActionResult Json(object obj)
        {
            return new JsonResult(obj,
                new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver(),
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                }
            );
        }
    }
}
