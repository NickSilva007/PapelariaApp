namespace PapelariaApp.Util;

/// <summary>Converte valores gravados no banco (ENUM) em textos amigáveis para a tela.</summary>
public static class Formatadores
{
    public static string FormaPagamento(string valor) => valor switch
    {
        "DINHEIRO" => "Dinheiro",
        "CARTAO_CREDITO" => "Cartão de crédito",
        "CARTAO_DEBITO" => "Cartão de débito",
        "PIX" => "PIX",
        _ => valor
    };

    public static string Status(string valor) => valor switch
    {
        "CONCLUIDA" => "Concluída",
        "CANCELADA" => "Cancelada",
        _ => valor
    };
}
