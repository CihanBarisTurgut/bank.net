namespace Bank.Domain.Enums;

public enum ApiStatus
{
    Success = 200,
    BadRequest = 400,
    NotFound = 404,
    InternalServerError = 500,
    Unauthorized = 401,
    Forbidden = 403,
    UnprocessableEntity = 422
}