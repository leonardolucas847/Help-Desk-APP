namespace HelpDeskApp.Models
{
    public class ChamadoSetorViewModel
    {
        public int IdChamado { get; set; }
        public string Titulo { get; set; }      // Ex: "Impressora Travada"
        public string Solicitante { get; set; } // Nome do funcionário


        public string Prioridade { get; set; }  // "Alta", "Media", "Baixa"
        public bool Resolvido { get; set; }     // true = Fechado, false = Pendente
        public int SetorId { get; set; }        // lugar especifico onde o serviço vai ser feito

        public string? Nome { get; set; }
        public string? Localizacao { get; set; }
    }
}
