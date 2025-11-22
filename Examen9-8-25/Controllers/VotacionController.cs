using Microsoft.AspNetCore.Mvc;
using Entities;

namespace Examen9_8_25.Controllers
{
    [ApiController]
    [Route("Votacion")]
    public class VotacionController : ControllerBase
    {
        [HttpPost("cargaVoto")]
        public ActionResult<object> CargaVoto([FromBody] Votacion voto)
        {
            try
            {
                if (Listas.ListaVotacion.Count < 3)
                {
                    Listas.ListaVotacion.Add(voto);
                    return Ok(new { status = true });
                }

                else
                {
                    return Ok (new { status = false, mesagge="No se permiten mas candidatos" });
                }
            }
            catch (Exception)
            {

                return Ok(new { status = false, mesagge = "Error en la APP" });
            }
        }

        [HttpGet("listadoVotos")]
        public ActionResult<object> listadoVoto()
        {
            try
            {
                return Ok(new { lista = Listas.ListaVotacion });
            }
            catch (Exception)
            {

                return Ok(new { status = false, mesagge = "Hubo un error en la APP" });
            }

        }

        [HttpPut("modificacion")]
        public ActionResult<object> Modificar([FromQuery] Votacion votacion)

        {
            try
            {
                if (votacion == null)
                {
                    return Ok(new { status = false, mesagge = "Votación no válida" });
                }

                var item = Listas.ListaVotacion.SingleOrDefault(x => x.Candidato == votacion.Candidato);

                if (item != null)
                {
                    item.Candidato = votacion.Candidato;
                    return Ok(new { status = "true" });
                }

                else
                {
                    return Ok(new { status = false, mesagge = "No se encontro al candidato" });


                }
            }
            catch (Exception)
            {

                return Ok(new { status = false, mesagge = "Error en la App" });
            }
        }

        [HttpDelete("eliminar")]
        public ActionResult<object> Eliminar([FromQuery] string candidato)
        {
            try
            {
                Listas.ListaVotacion.RemoveAll(x => x.Candidato == candidato);
                return Ok(new { status = true });
            }
            catch (Exception)
            {

                return Ok(new { status = false, mesagge = "Error en la APP" });
            }
        }

        [HttpGet("ganador")]
        public ActionResult<object> voto()

        {
            int maximo = 0;
            for (int i = 0; i < 3; i++)
            {
                if (Listas.ListaVotacion[i].Voto > maximo)
                {
                    maximo = Listas.ListaVotacion[i].Voto;
                }
            }

            

            return Ok(new { maximo = maximo });
        }

    }
}
