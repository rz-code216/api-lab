using Microsoft.AspNetCore.Mvc;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;
using AutoMapper;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using AutoMapper;
using DTO;
namespace webAPI.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IOrdersService orderService;
        public OrdersController(IOrdersService orderService, IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<OrderDtoGet>> Get()
        {
            IEnumerable<Order> orders = await orderService.GetAllOrders();
            return mapper.Map<IEnumerable<OrderDtoGet>>(orders);
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<OrderDtoGet> Get(int id)
        {
            Order order = await orderService.GetOrderById(id);
            OrderDtoGet ordersdto = mapper.Map<OrderDtoGet>(order);
            return ordersdto;
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrderCreateDto orderdto)
        {
            Order order = mapper.Map<Order>(orderdto);
            var createdOrder = await orderService.AddOrder(order);
            return CreatedAtAction(nameof(Get), new { id = createdOrder.Id }, createdOrder);
        }


        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
