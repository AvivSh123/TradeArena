using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/stocks")]
    public class StocksController : ControllerBase
    {
        private readonly StockDB stockDB;

        public StocksController(StockDB stockDB)
        {
            this.stockDB = stockDB;
        }

        [HttpGet]
        public List<Stock> GetAll()
        {
            return stockDB.GetAll();
        }
    }
}
