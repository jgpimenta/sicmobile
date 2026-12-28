﻿using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Common.Exceptions;

// Exceções esperadas, convertidas em resposta HTTP pelo tratamento de erro do Program.cs.

public sealed class NaoEncontradoException(string mensagem)
    : AppException(StatusCodes.Status404NotFound, ErrorCode.NaoEncontrado, "Não encontrado", mensagem);

public sealed class ValidacaoException(string mensagem)
    : AppException(StatusCodes.Status400BadRequest, ErrorCode.Validacao, "Dados inválidos", mensagem);

public sealed class SemPermissaoException(string mensagem = "Você não tem permissão para esta operação.")
    : AppException(StatusCodes.Status403Forbidden, ErrorCode.SemPermissao, "Sem permissão", mensagem);

public sealed class RegraNegocioException(string mensagem)
    : AppException(StatusCodes.Status422UnprocessableEntity, ErrorCode.RegraNegocio, "Regra de negócio", mensagem);

public sealed class TransicaoStatusInvalidaException(string mensagem)
    : AppException(StatusCodes.Status409Conflict, ErrorCode.TransicaoStatusInvalida, "Status inválido", mensagem);

public sealed class ConflitoException(string mensagem)
    : AppException(StatusCodes.Status409Conflict, ErrorCode.Conflito, "Conflito", mensagem);
