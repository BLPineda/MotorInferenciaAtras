using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SistemaExpertoSIEM
{
    public class MotorInferencia
    {
        public List<Regla> Reglas { get; set; }
        public HashSet<string> Hechos { get; set; }
        public List<string> Razonamiento { get; set; }

        public MotorInferencia()
        {
            Reglas = new List<Regla>();
            Hechos = new HashSet<string>();
            Razonamiento = new List<string>();
            CargarReglasSIEM();
        }

        private void CargarReglasSIEM()
        {
            Reglas.Add(new Regla(new[] { "evento_falla_auth", "fuente_externa" }, "evento_sospechoso"));
            Reglas.Add(new Regla(new[] { "incremento_intentos", "ip_reputacion_mala" }, "evento_sospechoso"));
            Reglas.Add(new Regla(new[] { "evento_sospechoso", "criticidad_alta" }, "alarma_critica"));
            Reglas.Add(new Regla(new[] { "alarma_critica" }, "notificar_equipo_seguridad"));
            Reglas.Add(new Regla(new[] { "logs_redes", "patrones_dos" }, "evento_sospechoso"));
            Reglas.Add(new Regla(new[] { "agente_no_reporta", "servidor_critico" }, "incidente_posible"));
            Reglas.Add(new Regla(new[] { "incidente_posible", "evidencia_forense" }, "es_incidente_confirmado"));
            Reglas.Add(new Regla(new[] { "fuente_externa" }, "origen_externo"));
            Reglas.Add(new Regla(new[] { "detector_firma", "regla_correlation" }, "patrones_dos"));
            Reglas.Add(new Regla(new[] { "ml_modelo_anomalias", "score_alto" }, "evento_sospechoso"));
        }

        public bool Inferir(string objetivo)
        {
            if (Hechos.Contains(objetivo))
                return true;

            var reglasObjetivo = Reglas.Where(r => r.Conclusion == objetivo).ToList();

            foreach (var regla in reglasObjetivo)
            {
                bool todasCondiciones = true;

                foreach (var condicion in regla.Condiciones)
                {
                    if (!Hechos.Contains(condicion))
                    {
                        if (!Inferir(condicion))
                        {
                            DialogResult respuesta = MessageBox.Show(
                                $"¿Es cierto el hecho: {condicion}?",
                                "Confirmar hecho",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (respuesta == DialogResult.Yes)
                                Hechos.Add(condicion);
                            else
                            {
                                todasCondiciones = false;
                                break;
                            }
                        }
                    }
                }

                if (todasCondiciones)
                {
                    Hechos.Add(objetivo);
                    Razonamiento.Add($"Usando regla: SI {string.Join(" AND ", regla.Condiciones)} ENTONCES {regla.Conclusion}");
                    return true;
                }
            }

            return false;
        }
    }
}