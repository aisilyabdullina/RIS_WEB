using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace backend.Controllers;
[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;
    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger) { _orderService=orderService; _logger=logger; }

    [HttpGet]
    public ActionResult<IReadOnlyList<OrderResponse>> GetAll()
    {
        var all = _orderService.GetAll();
        if (User.IsInRole("Engineer") && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            all = all.Where(order => order.AssigneeUserId == userId).ToList();
        return Ok(all);
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderResponse> GetById(int id)
    {
        var item=_orderService.GetById(id);
        if(item is null) return NotFound(new ProblemDetails { Status=404, Title="Запись не найдена", Detail=$"Заказ с id={id} не существует." });
        if(User.IsInRole("Engineer") && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId) && item.AssigneeUserId != userId)
            return Forbid();
        return Ok(item);
    }

    [HttpPost]
    [Authorize(Roles="Manager")]
    public ActionResult<OrderResponse> Create([FromBody] CreateOrderRequest? request)
    {
        if(request is null) return BadRequest(new ProblemDetails { Status=400, Title="Тело запроса не может быть пустым." });
        if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId))
            return Unauthorized(new ProblemDetails { Status=401, Title="Не удалось определить пользователя." });
        request.CreatedByUserId=userId;
        try {
            var result=_orderService.Create(request);
            if(!result.IsSuccess) return ValidationProblem(new ValidationProblemDetails(result.ValidationErrors ?? new Dictionary<string,string[]>()) { Status=400, Title="Ошибка проверки полей", Detail=result.ErrorMessage });
            var created=result.Data!;
            return CreatedAtAction(nameof(GetById),new { id=created.Id },created);
        } catch(Exception ex) {
            _logger.LogError(ex,"CreateOrder failed for user {UserId}",userId);
            return Problem(title:"Сервер не смог обработать запрос",detail:"Неожиданный сбой при создании записи.",statusCode:500);
        }
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles="Chief")]
    public ActionResult<OrderResponse> AssignAssignee(int id,[FromBody] AssignAssigneeRequest? request) => ToActionResult(_orderService.AssignUser(id,request));

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles="Engineer")]
    public ActionResult<OrderResponse> ChangeStatus(int id,[FromBody] ChangeStatusRequest? request)
    {
        if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId))
            return Unauthorized(new ProblemDetails { Status=401, Title="Не удалось определить пользователя." });
        var order=_orderService.GetById(id);
        if(order is null) return NotFound(new ProblemDetails { Status=404, Title="Заказ не найден." });
        if(order.AssigneeUserId != userId)
            return Forbid();
        return ToActionResult(_orderService.ChangeStatus(id,request));
    }

    private ActionResult<OrderResponse> ToActionResult(ServiceResult<OrderResponse> result)
    {
        if(result.IsSuccess) return Ok(result.Data);
        return result.ErrorType switch {
            OperationErrorType.Validation => ValidationProblem(new ValidationProblemDetails(result.ValidationErrors ?? new Dictionary<string,string[]>()) { Status=400, Title="Ошибка проверки полей", Detail=result.ErrorMessage }),
            OperationErrorType.NotFound => NotFound(new ProblemDetails { Status=404, Title="Запись не найдена", Detail=result.ErrorMessage }),
            OperationErrorType.Conflict => Conflict(new ProblemDetails { Status=409, Title="Конфликт состояния процесса", Detail=result.ErrorMessage }),
            _ => Problem(title:"Сервер не смог обработать запрос",detail:result.ErrorMessage,statusCode:500)
        };
    }
}