namespace HelpDeskApp.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; }      // Ex: "Impressora Travada"
        public string Solicitante { get; set; } // Nome do funcionário

        public int SetorId { get; set; }        // lugar especifico onde o serviço vai ser feito

        public string Prioridade { get; set; }  // "Alta", "Media", "Baixa"
        public bool Resolvido { get; set; }     // true = Fechado, false = Pendente
    }
}
