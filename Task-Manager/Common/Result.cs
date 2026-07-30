using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Manager.Common
{
    public class Result
    {
        public bool Success { get; set; }

        public string ErrorMessage { get; set; } = "";


        public static Result Ok()
        {
            return new Result
            {
                Success = true
            };
        }


        public static Result Fail(string message)
        {
            return new Result
            {
                Success = false,
                ErrorMessage = message
            };
        }
    }
}
