using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using PetShopAPI.Models;

namespace PetShopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgendamentosController : ControllerBase
    {
       [HttpPost("NovoAgendamento")]
       public ActionResult NovoAgendamento([FromBody] RequestAgendamento request)
       {
            try
            {   
                if (request != null)
                {
                    var nome = request.NomeTutor;
                    var pet = request.NomePet;
                    var telefone = request.Telefone;
                    var servico = request.Servico;
                    var data = request.Data;
                    var hora = request.Hora;

                    var response = new ResponseAgendamento
                    {
                        Id = new Random().Next(1, 1000),
                        NomeTutor = nome,
                        NomePet = pet,
                        Telefone = telefone,
                        Servico = servico,
                        Data = data,
                        Hora = hora
                    };

                    return Ok(response);
                }
                else
                {
                    return BadRequest("Dados do agendamento não fornecidos.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar o agendamento: {ex.Message}");
            }
       }
    }
}