namespace PetShopAPI.Models
{
    public class ResponseAgendamento
    {
        public int Id { get; set; }
        public string NomeTutor { get; set; } = "";
        public string NomePet { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string Servico { get; set; } = "";
        public DateTime Data { get; set; }
        public TimeSpan Hora { get; set; }
    }
}