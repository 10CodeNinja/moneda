using Moneda.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Moneda.Controllers
{
    public class MonedaController : Controller
    {

        private readonly HttpClient _httpClient;

        public MonedaController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public MonedaController() { 
        _httpClient = new HttpClient();
        }


        public async Task<ActionResult> ConvertirMoneda(DtoEntrada datos)
        {
            

            HttpResponseMessage response = await _httpClient.GetAsync($"https://api.frankfurter.app/latest?amount={datos.cantidad}&from={datos.tipotipoMonedaEntrada}&to={datos.tipoMonedaSalida}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var cambio = JsonConvert.DeserializeObject<Cambio>(json);
                int tasaUsada = 0;
                return Json(new
                {
                    sucess = true,
                    tasa = tasaUsada, 
                    cambio = cambio,
                    message = "completado"
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new
                {
                    sucess = false,
                    message = "No se pudo completar la tarea"
                }, JsonRequestBehavior.AllowGet);
            }
            


        }
    }
}