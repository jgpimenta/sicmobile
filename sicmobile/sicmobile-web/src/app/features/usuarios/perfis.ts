import { Perfil } from '../../core/api/modelos';

export const NOMES_PERFIS: Record<Perfil, string> = {
  Admin: 'Administrador',
  Gestao: 'Gestão',
  Colaborador: 'Colaborador',
  Usuario: 'Usuário'
};

/** Do menor para o maior acesso. Colaborador e Usuario têm hoje o mesmo acesso na API. */
export const DESCRICOES_PERFIS: { perfil: Perfil; descricao: string }[] = [
  { perfil: 'Usuario', descricao: 'Usuário (entidade conveniada): executa os checklists' },
  { perfil: 'Colaborador', descricao: 'Colaborador (fiscal da Secretaria): executa os checklists' },
  { perfil: 'Gestao', descricao: 'Gestão: cria e avalia checklists e cadastra usuários' },
  { perfil: 'Admin', descricao: 'Administrador: também cadastra outros administradores' }
];
