import { HttpErrorResponse } from '@angular/common/http';

/** Texto para mostrar ao usuário a partir de um erro da API. */
export function mensagemDeErroApi(erro: unknown): string {
  if (erro instanceof HttpErrorResponse) {
    if (erro.status === 0) {
      return 'Não foi possível conectar com a API. Verifique se ela está em execução.';
    }
    if (erro.status === 403) {
      return 'Seu perfil não tem permissão para esta ação.';
    }
    if (typeof erro.error?.message === 'string') {
      return erro.error.message;
    }
    if (erro.status === 400) {
      const motivos = motivosDeValidacao(erro.error);
      return motivos
        ? `A API recusou os dados enviados: ${motivos}`
        : 'A API recusou os dados enviados. Revise os campos.';
    }
  }
  return 'Ocorreu um erro inesperado. Tente novamente.';
}

/** Junta os motivos da validação automática da API, que vêm em { errors: { campo: [mensagens] } }. */
function motivosDeValidacao(corpo: { errors?: Record<string, string[]> } | null): string {
  return Object.values(corpo?.errors ?? {}).flat().join(' ');
}
