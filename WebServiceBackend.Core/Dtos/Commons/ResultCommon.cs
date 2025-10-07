using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Dtos.Responses;

namespace WebServiceBackend.Core.Dtos.Commons
{
    public class ResultCommon<T>
    {
        public bool Success { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public string TransactionDatetime {  get; set; } = string.Empty;
        public T? Item { get; set; }
        public List<T>? Items { get; set; }
        public PaginationResponse? Pagination {  get; set; }
        public object? Key { get; set; }

        public static ResultCommon<T> CreateItemsSuccessRespone(List<T> items, string massage = "Success", string description = "ข้อมูลถูกเรียกสำเร็จ", string? authToken = null)
        {
            return new ResultCommon<T>
            {
                Success = true,
                Code = "200",
                Message = massage,
                Description = description,
                Items = items,
                Key = authToken,
            };
        }
        public static ResultCommon<T> CreateItemSuccessRespone(T item, string massage = "Success", string description = "ข้อมูลถูกเรียกสำเร็จ", string? authToken = null)
        {
            return new ResultCommon<T>
            {
                Success = true,
                Code = "200",
                Message = massage,
                Description = description,
                Item = item,
                Key = authToken,
            };
        }
        public static ResultCommon<object> CreateErrorRespone(string code, string message, string? description)
        {
            return new ResultCommon<object>
            {
                Success = false,
                Code = code,
                Message = message,
                Description = message,
            };
        }
        public static ResultCommon<T> CreateErrorUnauthorizedResponse(string message = "Unauthorized", string description = "ไม่ได้รับสิทธิ์ในการเข้าถึงระบบ")
        {
            return new ResultCommon<T>
            {
                Success = false,
                Code = "401",
                Message = message,
                Description = description,
            };
        }
        public static ResultCommon<object> CreateInternalErrorRespone(string message)
        {
            return new ResultCommon<object>
            {
                Success = false,
                Code = "500",
                Message = "Internal Server Error",
                Description = message,
            };
        }

    }
}
