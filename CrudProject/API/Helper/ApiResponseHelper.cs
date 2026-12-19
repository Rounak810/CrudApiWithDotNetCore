using CrudProject.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace CrudProject.API.Helper
{
    public class ApiResponseHelper
    {
        public static IActionResult Success<T>(
            ControllerBase controller,
            T data,
            string message = "Success",
            int status = 200)
        {
            return controller.StatusCode(status, new ApiResponse<T>
            {
                Status = status,
                Msg = true,
                Message = message,
                Data = data
            });
        }

        public static IActionResult Error(
            ControllerBase controller,
            string message,
            int status)
        {
            return controller.StatusCode(status, new ApiResponse<object>
            {
                Status = status,
                Msg = false,
                Message = message,
                Data = null
            });
        }
    }
}
