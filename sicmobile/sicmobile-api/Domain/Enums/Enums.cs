namespace SicMobile.Api.Domain.Enums;

public enum PerfilUsuario
{
    Admin = 1,
    Gestao = 2,
    Colaborador = 3,
    Usuario = 4
}

public enum StatusProjeto 
{ 
    Rascunho = 1,
    Ativo = 2, 
    EmVistoria = 3, 
    Concluido = 4, 
    Cancelado = 5 
}

public enum StatusVistoria
{
    EmAndamento = 1,
    Concluida = 2,
    Cancelada = 3
}

public enum GrupoItemChecklist 
{ 
    Critico = 1, 
    NaoCritico = 2 
}

public enum SituacaoChecklist
{
    EmAndamento = 1,
    Validado = 2      // o criador validou a finalização
}

public enum SituacaoItem
{
    Pendente = 1,
    Concluida = 2,    // executada, aguardando o criador
    Validada = 3
}

public enum ResultadoExecucao
{
    FotoEnviada = 1,
    NaoFoiPossivelExecutar = 2
}

// Legado: respostas anteriores à v4.0.
public enum ValorResposta 
{ 
    NaoRespondido = 0, 
    Sim = 1, 
    Nao = 2, 
    NaoSeAplica = 3 
}

public enum ErrorCode
{
    ErroInterno = 0,
    Validacao = 1,
    NaoEncontrado = 2,
    Conflito = 3,
    NaoAutenticado = 4,
    SemPermissao = 5,
    RegraNegocio = 6,
    TransicaoStatusInvalida = 7,
    ArquivoInvalido = 8,
    TooManyRequests = 9
}