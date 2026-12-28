import { AbstractControl, ValidationErrors } from '@angular/forms';

function digitos(texto: string): string {
  return texto.replace(/[.\-\s]/g, '');
}

/** 000.000.000-00. Um texto incompleto volta como foi digitado. */
export function formatarCpf(texto: string): string {
  return digitos(texto).replace(/^(\d{3})(\d{3})(\d{3})(\d{2})$/, '$1.$2.$3-$4') || texto;
}

export function cpfValido(controle: AbstractControl<string>): ValidationErrors | null {
  const cpf = digitos(controle.value);
  const valido =
    /^\d{11}$/.test(cpf) &&
    !/^(\d)\1+$/.test(cpf) &&
    digitoVerificador(cpf, 9) === Number(cpf[9]) &&
    digitoVerificador(cpf, 10) === Number(cpf[10]);
  return valido ? null : { cpf: true };
}

/** Calculado sobre os primeiros "tamanho" dígitos. */
function digitoVerificador(cpf: string, tamanho: number): number {
  let soma = 0;
  for (let i = 0; i < tamanho; i++) {
    soma += Number(cpf[i]) * (tamanho + 1 - i);
  }
  const resto = soma % 11;
  return resto < 2 ? 0 : 11 - resto;
}
