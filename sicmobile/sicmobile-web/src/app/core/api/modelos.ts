export type GrupoItem = 'Critico' | 'NaoCritico';

export interface Projeto {
  id: string;
  numeroSicmobile: number;
  numeroProcesso: string;
  objeto: string;
  status: string;
}

export interface UsuarioResumo {
  id: string;
  nome: string;
  email: string;
  perfil: string;
}

export type Perfil = 'Admin' | 'Gestao' | 'Colaborador' | 'Usuario';

/** Linha da tela de cadastro de usuários. */
export interface UsuarioLista {
  id: string;
  nome: string;
  email: string;
  cpfMascarado: string;
  perfil: Perfil;
  ativo: boolean;
  jaAcessou: boolean;
  /** Falso quando o usuário é Admin e quem consulta não é. */
  podeEditar: boolean;
}

export interface DadosUsuario {
  cpf: string;
  nome: string;
  email: string;
  telefone?: string;
  perfil: Perfil;
}

export interface Usuario extends DadosUsuario {
  id: string;
  ativo: boolean;
  jaAcessou: boolean;
  /** É o cadastro de quem está logado: perfil e situação não podem mudar. */
  ehVoce: boolean;
}

export interface CriarChecklist {
  projetoId: string;
  nome: string;
  /** Formato AAAA-MM-DD. */
  dataEntrega: string;
  executoresIds: string[];
  itens: { grupo: GrupoItem; pergunta: string }[];
}

/** Validado: quem criou o checklist já o finalizou. */
export type SituacaoChecklist = 'EmAndamento' | 'Validado';

export interface Checklist {
  id: string;
  codigo: string;
  nome: string;
  dataEntrega: string;
  situacao: SituacaoChecklist;
  executores: { usuarioId: string; nome: string }[];
  itens: ItemChecklist[];
}

export interface ItemChecklist {
  id: string;
  grupo: GrupoItem;
  pergunta: string;
  situacao: 'Pendente' | 'Concluida' | 'Validada';
  /** Preenchido quando o criador reprovou a execução anterior e a tarefa voltou a pendente. */
  motivoReprovacao?: string;
  execucao?: Execucao;
}

export interface Execucao {
  resultado: 'FotoEnviada' | 'NaoFoiPossivelExecutar';
  justificativa?: string;
  nomeExecutor: string;
  fotos: { id: string }[];
}

export interface ChecklistResumo {
  id: string;
  codigo: string;
  nome: string;
  tituloProjeto: string;
  dataEntrega?: string;
  situacao: SituacaoChecklist;
  qtdItens: number;
  /** Inclui as já aprovadas. */
  qtdConcluidos: number;
  qtdValidados: number;
}

export interface FotoCapturada {
  /** Identifica o envio: repetir com o mesmo valor não registra a foto duas vezes. */
  clientId: string;
  arquivo: Blob;
  latitude: number;
  longitude: number;
}
