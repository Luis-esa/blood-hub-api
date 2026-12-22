namespace BloodHub.Domain.Entities;

public class Doacao
{
    public int Id { get; set; }
    public int DoadorId { get; set; }
    public DateTime DataDoacao { get; set; }
    public decimal PesoKg { get; set; }
    public int VolumeMl { get; set; }
    public string Status { get; set; } = "Realizada";
    public string? MotivoRecusa { get; set; }
    public string LocalColeta { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public DateTime CriadoEm { get; set; }
    public Doador? Doador { get; set; }

    public bool EhRealizada() => Status == "Realizada";

    public bool EhRecusada() => Status == "Recusada";

    public void NormalizarDados()
    {
        LocalColeta = string.IsNullOrWhiteSpace(LocalColeta) ? "Hemocentro Central" : LocalColeta.Trim();
        Status = string.IsNullOrWhiteSpace(Status) ? "Realizada" : Status.Trim();
        MotivoRecusa = string.IsNullOrWhiteSpace(MotivoRecusa) ? null : MotivoRecusa.Trim();
        Observacao = string.IsNullOrWhiteSpace(Observacao) ? null : Observacao.Trim();
    }

    public List<string> Validar()
    {
        var erros = new List<string>();

        if (DoadorId <= 0)
            erros.Add("O ID do doador informado é inválido.");

        if (DataDoacao == default)
            erros.Add("A data da doação é obrigatória.");
        else if (DataDoacao.Date > DateTime.Today)
            erros.Add("A data da doação não pode ser uma data futura.");

        if (PesoKg <= 0 || PesoKg > 999.99m)
            erros.Add("O peso registrado na triagem deve ser maior que zero e válido.");

        if (VolumeMl < 0 || VolumeMl > 1000)
            erros.Add("O volume coletado deve estar entre 0 e 1000 mL.");

        if (Status is not ("Realizada" or "Recusada"))
            erros.Add("O status da doação deve ser 'Realizada' ou 'Recusada'.");

        if (EhRealizada() && VolumeMl <= 0)
            erros.Add("O volume coletado para doações realizadas deve ser maior que zero.");

        if (EhRecusada() && string.IsNullOrWhiteSpace(MotivoRecusa))
            erros.Add("O motivo da recusa é obrigatório quando o status for 'Recusada'.");

        return erros;
    }
}
