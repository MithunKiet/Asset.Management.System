using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Response
{
    public class Response<T>
    {
        public bool IsSucceeded { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        // Default constructor
        public Response(bool succeeded = true, string message = null)
        {
            IsSucceeded = succeeded;
            Message = message;
        }

        // Constructor with data
        public Response(T data, bool succeeded = true, string message = null)
        {
            IsSucceeded = succeeded;
            Message = message;
            Data = data;
        }

        // Factory method for success
        public static Response<T> Success(T data, string message = "Success") =>
            new Response<T>(data, true, message);

        // Factory method for failure
        public static Response<T> Fail(string message = "Operation failed") =>
            new Response<T>(default, false, message);
    }

}
